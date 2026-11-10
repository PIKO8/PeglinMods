using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProfileMod.Api;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
using ProfileMod.Api.Profile;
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
      SaveApi.Instance.Init(customFileSystem);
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
    var profileId = ProfileModApi.Instance.CurrentProfile?.Id;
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
      .Select(Path.GetFileName)
      .Where(name => name != null && name.StartsWith(prefix))
      .Select(name => int.TryParse(name.AsSpan(prefix.Length), out var n) ? n : -1)
      .Where(n => n >= 0)
      .ToHashSet();

    int nextNum = 0;
    while (existingNums.Contains(nextNum)) nextNum++;

    return nextNum;
  }

  
  public static void OpenFolder()
  {
    Application.OpenURL("file://" + Path.Combine(Application.persistentDataPath, "Profiles"));
  }
  
}