using System;
using System.Collections.Concurrent;
using System.IO;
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
  public static void EnableProfilePaths(Profile profile)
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
  
}