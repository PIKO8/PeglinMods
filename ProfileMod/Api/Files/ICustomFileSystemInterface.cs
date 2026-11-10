using System;
using System.Collections.Generic;
using System.IO;
using ProfileMod.Api.Files.Type;
using ProfileMod.Patches;
using ProfileMod.Systems;
using ToolBox.Serializer.Platforms;

namespace ProfileMod.Api.Files;

public interface ICustomFileSystemInterface
{
  public void SaveFile(CustomSaveType type, byte[] bytes);
  public bool LoadFile(CustomSaveType type, ref byte[] bytes);
  public void CreateBackupSave(CustomSaveType type);
  public void RestoreBackupSave(CustomSaveType type);
  public void DeleteFile(CustomSaveType type);
}

public class StandardCustomFileSystemInterface(string profileId) : ICustomFileSystemInterface
{
  public string Path(CustomSaveType type) => ProfileFileSystem.GetProfileSavePath(type, profileId);
  public void SaveFile(CustomSaveType type, byte[] bytes)
  {
    File.WriteAllBytes(Path(type), bytes);
  }

  public bool LoadFile(CustomSaveType type, ref byte[] bytes)
  {
    var filepath = Path(type);
    if (!File.Exists(filepath))
      File.Create(filepath)?.Close();
    bytes = File.ReadAllBytes(filepath);
    return true;
  }

  public void CreateBackupSave(CustomSaveType type)
  {
    var filepath = Path(type);
    var backupFilepath = type.Backup == null ? filepath + ".bak" : Path(type.Backup);
    ProfileModPlugin.Logger.LogInfo($"Backup file for '{filepath}' called");
    File.Copy(filepath, backupFilepath, true);
  }

  public void RestoreBackupSave(CustomSaveType type)
  {
    var filepath = Path(type);
    var backupFilepath = type.Backup == null ? filepath + ".bak" : Path(type.Backup);
    if (File.Exists(backupFilepath))
    {
      File.Copy(backupFilepath, filepath, true);
    }
    else
    {
      ProfileModPlugin.Logger.LogWarning($"Found no backup for '{filepath}'. We're forced to delete the base file and start over");
      File.Delete(filepath);
    }
  }

  public void DeleteFile(CustomSaveType type) => File.Delete(Path(type));
}

public class FileSystemInterfaceFromCustom(ICustomFileSystemInterface custom) : IFileSystemInterface
{
  public void SaveFile(string filepath, byte[] bytes) => custom.SaveFile(InferSaveType(filepath), bytes);

  public bool LoadFile(string filepath, ref byte[] bytes) => custom.LoadFile(InferSaveType(filepath), ref bytes);

  public void CreateBackupSave(string filepath) => custom.CreateBackupSave(CustomSaveTypes.Base);

  public void RestoreBackupSave(string filepath) => custom.RestoreBackupSave(CustomSaveTypes.Base);

  public void DeleteFile(string filepath) => custom.DeleteFile(InferSaveType(filepath));

  private static CustomSaveType InferSaveType(string originalPath)
  {
    var type = DataSerializerPatch.GetTypeFromPath(originalPath);
    if (type != null) return type;
//     ReadOnlySpan<char> name = Path.GetFileName(originalPath.AsSpan());
// #pragma warning disable CS0612 // Type or member is obsolete
//     if (name.EndsWith(".bak.base")) return CustomSaveTypes.OldBase;
// #pragma warning restore CS0612 // Type or member is obsolete
//     if (name.EndsWith("r.data")) return CustomSaveTypes.Run;
//     if (name.EndsWith(".bak")) return CustomSaveTypes.Backup;
//     if (name.StartsWith("Stats_")) return CustomSaveTypes.Stats;
//     if (name.EndsWith(".data")) return CustomSaveTypes.Base;
    throw new ArgumentException($"Could not infer save type for file '{originalPath}'");
  }
}