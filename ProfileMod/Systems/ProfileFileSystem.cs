using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using ProfileMod.Api;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
using ProfileMod.Api.Profile;
using ProfileMod.Data;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Systems;

public static class ProfileFileSystem
{
  public static void EnableProfilePaths(IReadOnlyProfile profile)
  {
    if (profile.IsVanilla) return;
    var field = typeof(ToolBox.Serialization.DataSerializer)
      .GetField("_saveInterface", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

    if (field != null)
    {
      // field.SetValue(null, new ProfileAwareFileSystem(profile.Id));
      var customFileSystem = new StandardCustomFileSystemInterface(profile.Id);
      field.SetValue(null, new FileSystemInterfaceFromCustom(customFileSystem));
      SaveApi.Init(customFileSystem);
      ProfileModPlugin.Logger.LogInfo($"FileSystem switched to profile: {profile.Id}");
    }
  }
  
  private static readonly string ProfilesPath = Path.Combine(Application.persistentDataPath, "Profiles");
  
  private static readonly ConcurrentDictionary<string /*profileId*/, ConcurrentDictionary<CustomSaveType, string>> ProfilePathsCache = new();
  
  public static string GetProfileSavePath(CustomSaveType type, string profileId)
  {
    if (ProfilePathsCache.TryGetValue(profileId, out var paths) && 
        paths.TryGetValue(type, out var path0)) return path0;
    var path = Path.Combine(ProfilesPath, profileId, type.File);
    ProfilePathsCache.GetOrAdd(profileId, _ => new ConcurrentDictionary<CustomSaveType, string>())[type] = path;
    return path;
  }  
  public static string? GetProfileSavePath(CustomSaveType type)
  {
    var profileId = ProfileModApi.CurrentProfile?.Id;
    if (profileId == null)
    {
      ProfileModPlugin.Logger.LogError("ProfileId is null");
      return null;
    }
    return GetProfileSavePath(type, profileId);
  }
  
  public static IEnumerable<string> GetFoldersWithProfile()
  {
    var rootPath = Path.Combine(Application.persistentDataPath, "Profiles");
    if (!Directory.Exists(rootPath)) return [];

    return Directory.GetDirectories(rootPath)
      .Where(dir => File.Exists(Path.Combine(dir, "profile.json")));
  }

  public static bool HasProfileDirectory(string profileId)
  {
    return Directory.Exists(Path.Combine(Application.persistentDataPath, "Profiles", profileId));
  }
  
  public static int GetNextUniqueNum(string prefix = "profile_")
  {
    int num = 1;
    // Цикл идет до тех пор, пока папка с таким ID существует
    while (HasProfileDirectory($"{prefix}{num}"))
    {
      num++;
    }
    return num;
  }
  
  public static int GetFirstAvailableNum(string prefix = "profile_")
  {
    var rootPath = Path.Combine(Application.persistentDataPath, "Profiles");
    if (!Directory.Exists(rootPath)) return 0;

    var existingNums = Directory.GetDirectories(rootPath)
      .Select(TryParseDirNumber)
      .OfType<int>()
      .ToHashSet();

    int nextNum = 0;
    while (existingNums.Contains(nextNum)) nextNum++;

    return nextNum;

    int? TryParseDirNumber(string path) =>
      Path.GetFileName(path) is { } name &&
      name.StartsWith(prefix) &&
      int.TryParse(name.AsSpan(prefix.Length), out int n) &&
      n >= 0 ? n : null;
  }

  
  public static void OpenFolder()
  {
    Application.OpenURL("file://" + Path.Combine(Application.persistentDataPath, "Profiles"));
  }

  public static SaveModsList? LoadPreviousModsListFromProfile(string profileId)
  {
    return Path.Combine(ProfilesPath, profileId, "mods_list.json") is var path && File.Exists(path) 
      ? SaveModsList.FromJson(JObject.Parse(File.ReadAllText(path))) 
      : null;
  }

  public static SaveModsList GenerateModsList()
  {
    Dictionary<string, Version> mods = new();
    foreach (var mod in ModsApi.Mods)
      mods[mod.Name] = mod.Version;
    
    return new SaveModsList(mods) { GameVersion = Application.version };
  }
  
  public static void SaveModsListToProfile(string profileId)
  {
    var modsList = GenerateModsList();
    var profilePath = Path.Combine(ProfilesPath, profileId);
    var path = Path.Combine(profilePath, "mods_list.json");
    var backup = Path.Combine(profilePath, "mods_list.json.bak");
    var temp = Path.Combine(profilePath, "mods_list.json.tmp");

    try
    {
      File.WriteAllText(temp, modsList.ToJson().ToString());
      FileUtilities.TempReplaceWithBackup(temp, path, backup);
    }
    catch (Exception e)
    {
      ProfileModPlugin.Logger.LogError($"Failed to save mods list to profile.");
      ProfileModPlugin.Logger.LogError(e);
      if (File.Exists(temp)) File.Delete(temp);
      throw;
    }
  }
  
}