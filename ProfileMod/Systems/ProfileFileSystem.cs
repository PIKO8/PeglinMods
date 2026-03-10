using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using JetBrains.Annotations;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
using ProfileMod.Api.Profile;
using ToolBox.Serializer.Platforms;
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
      field.SetValue(null, new FileSystemInterfaceFromCustom(new StandardCustomFileSystemInterface(profile.Id)));
      ProfileMod.Logger.LogInfo($"FileSystem switched to profile: {profile.Id}");
    }
  }
  
  private static readonly string ProfilesPath = Path.Combine(Application.persistentDataPath, "Profiles");
  
  public static string GetProfileSavePath(CustomSaveType type, [CanBeNull] string profileId = null)
  {
    if (profileId == null)
    {
      profileId = ProfileModApi.Instance.CurrentProfile?.Id;
      if (profileId == null)
      {
        ProfileMod.Logger.LogError("ProfileId is null");
        return null;
      }
    }
    return Path.Combine(ProfilesPath, profileId, type.File);
  }
  
  private static readonly ConcurrentDictionary<CustomSaveType, IDataSerializer> Serializers = new();

  public static IDataSerializer GetSerializer(CustomSaveType type)
  {
    if (!ProfileModApi.Instance.IsLoadingProfile)
    {
      ProfileMod.Logger.LogError("Serializer can be used only while loading profile");
      return null;
    }
    return Serializers.GetOrAdd(type, CreateSerializer);
  }

  private static IDataSerializer CreateSerializer(CustomSaveType type)
  {
    return type.Original.HasValue
      ? new OriginalDataSerializer(type) 
      : new CustomDataSerializer(type, CreateFileSystemInterface(type))
      ;
  }
  
  private static ICustomFileSystemInterface CreateFileSystemInterface(CustomSaveType type)
  {
    return new StandardCustomFileSystemInterface(ProfileModApi.Instance.CurrentProfile!.Id);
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
      .Where(name => name.StartsWith(prefix))
      .Select(name => int.TryParse(name.Substring(prefix.Length), out var n) ? n : -1)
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