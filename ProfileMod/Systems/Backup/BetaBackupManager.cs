using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Peglin.OdinSerializer;
using ProfileMod.Utils;
using ToolBox.Serialization;
using UnityEngine;

namespace ProfileMod.Systems.Backup;

#nullable disable

public class BetaBackupManager
{
  public static BetaBackupManager Instance { get; } = new();
  private BetaBackupManager() { }

  public const int Version = 1;

  public const string BackupPath = "BetaBackups";

  private const string ProfilesFolder = "Profiles";
  private const string DataExtension = ".data";
  private const string DataPattern = "*.data";
  private const string IndexFileName = "index.json";
  private const string IndexBackupFileName = "index.json.bak";
  private const string IndexTempFileName = "index.json.tmp";
  private const string StampFormat = "yyyyMMdd-HHmmssfff";
  private const int ShortHashLength = 16;

  private static readonly StringComparison PathComparison =
    Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

  private static readonly StringComparer PathComparer =
    StringComparer.FromComparison(PathComparison);

  private static readonly SerializationContext SerializationIndexContext = CreateSerializationIndexContext();
  private static readonly DeserializationContext DeserializationIndexContext = CreateDeserializationIndexContext();

  private static SerializationContext CreateSerializationIndexContext()
  {
    var context = new SerializationContext();
    context.Config.DebugContext.ErrorHandlingPolicy = ErrorHandlingPolicy.ThrowOnErrors;
    context.Config.DebugContext.LoggingPolicy = LoggingPolicy.LogWarningsAndErrors;
    return context;
  }
  private static DeserializationContext CreateDeserializationIndexContext()
  {
    var context = new DeserializationContext();
    context.Config.DebugContext.ErrorHandlingPolicy = ErrorHandlingPolicy.ThrowOnErrors;
    context.Config.DebugContext.LoggingPolicy = LoggingPolicy.LogWarningsAndErrors;
    return context;
  }

  private readonly object _sync = new();

  private string _persistentRoot;
  private BackupIndex _index;
  private Dictionary<string, BackupEntry> _entries;
  private bool _dirty;

  private string BackupRoot => Path.Combine(_persistentRoot, BackupPath);
  private string ProfilesRoot => Path.Combine(_persistentRoot, ProfilesFolder);

  public BackupResult BackupVanilla()
  {
    lock (_sync)
    {
      var result = new BackupResult();
      if (!TryEnsureLoaded())
      {
        result.Failed++;
        return result;
      }

      try
      {
        foreach (var file in EnumerateDataFiles(_persistentRoot, SearchOption.TopDirectoryOnly))
          BackupFile(file, ref result);
      }
      catch (Exception e)
      {
        result.Failed++;
        ProfileModPlugin.Logger.LogError($"[BetaBackup] Failed to enumerate vanilla saves: {e}");
      }

      SaveIndex();
      return result;
    }
  }

  public BackupResult BackupProfile(string profileFolder)
  {
    lock (_sync)
    {
      var result = new BackupResult();

      if (!TryEnsureLoaded() || !TryResolveProfileFolder(profileFolder, out var profileRoot))
      {
        result.Failed++;
        return result;
      }

      try
      {
        foreach (var file in EnumerateDataFiles(profileRoot, SearchOption.AllDirectories))
          BackupFile(file, ref result);
      }
      catch (Exception e)
      {
        result.Failed++;
        ProfileModPlugin.Logger.LogError($"[BetaBackup] Failed to enumerate files in profile '{profileRoot}': {e}");
      }

      SaveIndex();
      return result;
    }
  }

  private void BackupFile(string sourcePath, ref BackupResult result)
  {
    string tempPath = null;

    try
    {
      var key = MakeRelativeKey(_persistentRoot, sourcePath);
      var writeTicks = File.GetLastWriteTimeUtc(sourcePath).Ticks;
      var size = new FileInfo(sourcePath).Length;

      _entries.TryGetValue(key, out var entry);
      var last = entry != null && entry.Versions.Count > 0 ? entry.Versions[entry.Versions.Count - 1] : null;

      // Быстрый путь: время и размер не изменились, копия на месте
      if (last != null && last.SourceWriteUtcTicks == writeTicks && last.Size == size &&
          File.Exists(GetBackupFullPath(last.File)))
      {
        result.Skipped++;
        return;
      }

      var hash = ComputeHash(sourcePath);

      // Время изменилось, но содержимое то же самое
      if (last != null && string.Equals(last.Hash, hash, StringComparison.OrdinalIgnoreCase) &&
          File.Exists(GetBackupFullPath(last.File)))
      {
        last.SourceWriteUtcTicks = writeTicks;
        last.Size = size;
        _dirty = true;
        result.Skipped++;
        return;
      }

      // Поиск такой же копии в истории (откат сохранения к предыдущему состоянию)
      var known = entry?.Versions.FindLast(v =>
        string.Equals(v.Hash, hash, StringComparison.OrdinalIgnoreCase) && File.Exists(GetBackupFullPath(v.File)));

      if (entry == null)
      {
        entry = new BackupEntry { Key = key };
        _index.Entries.Add(entry);
        _entries[key] = entry;
      }

      if (known != null)
      {
        entry.Versions.Add(new BackupVersion
        {
          File = known.File,
          Hash = hash,
          Size = size,
          SourceWriteUtcTicks = writeTicks,
          CreatedUtcTicks = DateTime.UtcNow.Ticks
        });
        _dirty = true;
        result.Skipped++;
        return;
      }

      var relative = key + "/" +
                     DateTime.UtcNow.ToString(StampFormat, CultureInfo.InvariantCulture) + "_" +
                     hash.Substring(0, ShortHashLength) + DataExtension;
      var targetPath = GetBackupFullPath(relative);

      Directory.CreateDirectory(Path.GetDirectoryName(targetPath));

      tempPath = targetPath + ".tmp";
      CopyWithVerification(sourcePath, tempPath, hash, size);

      if (File.Exists(targetPath))
        File.Delete(targetPath);
      File.Move(tempPath, targetPath);
      tempPath = null;

      entry.Versions.Add(new BackupVersion
      {
        File = relative,
        Hash = hash,
        Size = size,
        SourceWriteUtcTicks = writeTicks,
        CreatedUtcTicks = DateTime.UtcNow.Ticks
      });
      _dirty = true;
      result.Added++;
    }
    catch (Exception e)
    {
      result.Failed++;
      ProfileModPlugin.Logger.LogError($"[BetaBackup] Failed to back up '{sourcePath}': {e}");
    }
    finally
    {
      if (tempPath != null)
        TryDelete(tempPath);
    }
  }

  private static void CopyWithVerification(string source, string temp, string expectedHash, long expectedSize)
  {
    using (var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
    using (var output = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
    {
      input.CopyTo(output);
      output.Flush(true);
    }

    if (new FileInfo(temp).Length != expectedSize ||
        !string.Equals(ComputeHash(temp), expectedHash, StringComparison.OrdinalIgnoreCase))
      throw new IOException("Copy did not match the original: the file changed while it was being read.");
  }

  private static string ComputeHash(string path)
  {
    using var sha = SHA256.Create();
    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

    var bytes = sha.ComputeHash(stream);
    var builder = new StringBuilder(bytes.Length * 2);
    foreach (var b in bytes)
      builder.Append(b.ToString("x2", CultureInfo.InvariantCulture));

    return builder.ToString();
  }

  private static IEnumerable<string> EnumerateDataFiles(string root, SearchOption option)
  {
    if (!Directory.Exists(root))
      yield break;

    foreach (var file in Directory.EnumerateFiles(root, DataPattern, option))
      if (string.Equals(Path.GetExtension(file), DataExtension, StringComparison.OrdinalIgnoreCase))
        yield return file;
  }

  private bool TryResolveProfileFolder(string folder, out string resolved)
  {
    resolved = null;

    if (string.IsNullOrWhiteSpace(folder))
    {
      ProfileModPlugin.Logger.LogError("[BetaBackup] Profile folder is not specified.");
      return false;
    }

    string candidate;
    try
    {
      candidate = Path.IsPathRooted(folder)
        ? Path.GetFullPath(folder)
        : Path.GetFullPath(Path.Combine(ProfilesRoot, folder));
    }
    catch (Exception e)
    {
      ProfileModPlugin.Logger.LogError($"[BetaBackup] Invalid profile path '{folder}': {e.Message}");
      return false;
    }

    candidate = TrimSeparators(candidate);

    // После нормализации путь обязан остаться строго внутри Profiles
    if (!candidate.StartsWith(ProfilesRoot + Path.DirectorySeparatorChar, PathComparison))
    {
      ProfileModPlugin.Logger.LogError($"[BetaBackup] Folder '{folder}' is outside '{ProfilesRoot}'.");
      return false;
    }

    if (!Directory.Exists(candidate))
    {
      ProfileModPlugin.Logger.LogError($"[BetaBackup] Profile folder '{candidate}' was not found.");
      return false;
    }

    resolved = candidate;
    return true;
  }

  private bool TryEnsureLoaded()
  {
    try
    {
      EnsureLoaded();
      return true;
    }
    catch (Exception e)
    {
      _index = null;
      ProfileModPlugin.Logger.LogError($"[BetaBackup] Failed to initialize backups: {e}");
      return false;
    }
  }

  private void EnsureLoaded()
  {
    if (_index != null)
      return;

    var persistentDataPath = Application.persistentDataPath;
    if (string.IsNullOrWhiteSpace(persistentDataPath))
      throw new IOException("Unity did not provide a persistent data path.");

    _persistentRoot = TrimSeparators(Path.GetFullPath(persistentDataPath));
    Directory.CreateDirectory(BackupRoot);

    var indexPath = Path.Combine(BackupRoot, IndexFileName);
    var indexBackupPath = Path.Combine(BackupRoot, IndexBackupFileName);

    _index = TryLoadIndex(indexPath);
    _dirty = _index == null;

    if (_index == null)
    {
      _index = TryLoadIndex(indexBackupPath) ?? RebuildIndex();
      ProfileModPlugin.Logger.LogWarning("[BetaBackup] Primary index is unavailable; restored from backup or files.");
    }

    _entries = new Dictionary<string, BackupEntry>(PathComparer);
    foreach (var entry in _index.Entries)
    {
      if (entry == null || string.IsNullOrEmpty(entry.Key))
        continue;

      entry.Versions ??= new List<BackupVersion>();
      _entries[entry.Key] = entry;
    }

    if (_entries.Count != _index.Entries.Count)
    {
      _index.Entries = new List<BackupEntry>(_entries.Values);
      _dirty = true;
    }
  }

  private static BackupIndex? TryLoadIndex(string path)
  {
    try
    {
      if (!File.Exists(path))
        return null;

      var index = SerializationUtility.DeserializeValue<BackupIndex>(File.ReadAllBytes(path), DataFormat.JSON, DeserializationIndexContext);
      if (index?.Entries == null)
        return null;

      if (index.Version != Version)
      {
        ProfileModPlugin.Logger.LogWarning($"[BetaBackup] Index version in '{path}' = {index.Version}, expected {Version}.");
        return null;
      }

      return index;
    }
    catch (Exception e)
    {
      ProfileModPlugin.Logger.LogWarning($"[BetaBackup] Index '{path}' cannot be read: {e.Message}");
      return null;
    }
  }

  // Восстановление индекса по самим файлам копий
  private BackupIndex RebuildIndex()
  {
    var index = new BackupIndex { Version = Version };
    var map = new Dictionary<string, BackupEntry>(PathComparer);

    foreach (var path in EnumerateDataFiles(BackupRoot, SearchOption.AllDirectories))
    {
      try
      {
        var name = Path.GetFileNameWithoutExtension(path);
        var split = name.LastIndexOf('_');
        if (split <= 0)
          continue;

        if (!DateTime.TryParseExact(name.Substring(0, split), StampFormat, CultureInfo.InvariantCulture,
              DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var created))
          continue;

        var key = MakeRelativeKey(BackupRoot, Path.GetDirectoryName(path));
        if (!map.TryGetValue(key, out var entry))
        {
          entry = new BackupEntry { Key = key };
          map[key] = entry;
        }

        entry.Versions.Add(new BackupVersion
        {
          File = MakeRelativeKey(BackupRoot, path),
          Hash = ComputeHash(path),
          Size = new FileInfo(path).Length,
          SourceWriteUtcTicks = 0,
          CreatedUtcTicks = created.Ticks
        });
      }
      catch (Exception e)
      {
        ProfileModPlugin.Logger.LogWarning($"[BetaBackup] File '{path}' was skipped while rebuilding the index: {e.Message}");
      }
    }

    foreach (var entry in map.Values)
    {
      entry.Versions.Sort((a, b) => a.CreatedUtcTicks.CompareTo(b.CreatedUtcTicks));
      index.Entries.Add(entry);
    }

    return index;
  }
  
  private void SaveIndex()
  {
    if (!_dirty)
      return;

    var indexPath = Path.Combine(BackupRoot, IndexFileName);
    var indexBackupPath = Path.Combine(BackupRoot, IndexBackupFileName);
    var tempPath = Path.Combine(BackupRoot, IndexTempFileName);

    try
    {
      _index.Entries.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
      
      var bytes = SerializationUtility.SerializeValue(_index, DataFormat.JSON, SerializationIndexContext);

      var verified = SerializationUtility.DeserializeValue<BackupIndex>(bytes, DataFormat.JSON, DeserializationIndexContext);
      var expected = CountVersions(_index);
      var actual = CountVersions(verified);
      if (actual != expected || verified.Entries.Count != _index.Entries.Count)
        throw new InvalidDataException($"Index self-check failed: {actual} of {expected} versions.");

      File.WriteAllBytes(tempPath, bytes);
      
      FileUtilities.TempReplaceWithBackup(tempPath, indexPath, indexBackupPath);
      _dirty = false;
    }
    catch (Exception e)
    {
      ProfileModPlugin.Logger.LogError($"[BetaBackup] Failed to write index: {e}");
      TryDelete(tempPath);
    }
  }

  private static int CountVersions(BackupIndex index)
  {
    if (index?.Entries == null)
      return -1;

    var total = 0;
    foreach (var entry in index.Entries)
      total += entry?.Versions?.Count ?? 0;
    return total;
  }

  private string GetBackupFullPath(string relative) =>
    Path.Combine(BackupRoot, relative.Replace('/', Path.DirectorySeparatorChar));

  private static string MakeRelativeKey(string root, string fullPath)
  {
    var prefix = root + Path.DirectorySeparatorChar;
    if (!fullPath.StartsWith(prefix, PathComparison))
      throw new InvalidOperationException($"Путь '{fullPath}' находится вне '{root}'.");

    return fullPath.Substring(prefix.Length).Replace('\\', '/');
  }

  private static string TrimSeparators(string path) =>
    path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

  private static void TryDelete(string path)
  {
    try
    {
      if (File.Exists(path))
        File.Delete(path);
    }
    catch (Exception e)
    {
      ProfileModPlugin.Logger.LogWarning($"[BetaBackup] Temporary file '{path}' was not deleted: {e.Message}");
    }
  }
}

[Serializable]
public class BackupIndex : ISerializable
{
  public int Version = BetaBackupManager.Version;
  public List<BackupEntry> Entries = new();
}

[Serializable]
public class BackupEntry : ISerializable
{
  public string Key;
  public List<BackupVersion> Versions = new();
}

[Serializable]
public class BackupVersion : ISerializable
{
  public string File;
  public string Hash;
  public long Size;
  public long SourceWriteUtcTicks;
  public long CreatedUtcTicks;
}

public struct BackupResult
{
  public int Added;
  public int Skipped;
  public int Failed;
}
