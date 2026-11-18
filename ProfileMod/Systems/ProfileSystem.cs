using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using JetBrains.Annotations;
using Newtonsoft.Json;
using ProfileMod.Api.Profile;
using ProfileMod.Component;
using ProfileMod.Systems.ProfileType;
using ProfileMod.Systems.SaveProfile;
using UnityEngine;

namespace ProfileMod.Systems;

public static class ProfileSystem
{
  private static readonly Dictionary<string, IReadOnlyProfile> ProfilesById = new();
  internal static IReadOnlyDictionary<string, IReadOnlyProfile> Profiles { get; } =
    new ReadOnlyDictionary<string, IReadOnlyProfile>(ProfilesById);
  internal static IReadOnlyProfile? CurrentProfile { get; private set; }
  internal static event Action<IReadOnlyProfile>? OnProfileLoaded;

  private static readonly Dictionary<string, AbstractProfileType> _profileTypes = [];
  public static AbstractProfileType[] ProfileTypes => _profileTypes.Values.ToArray();
  public static void RegisterProfileType(AbstractProfileType profileType) => _profileTypes[profileType.Id] = profileType;
  public static AbstractProfileType? GetProfileType(string id) => _profileTypes.GetValueOrDefault(id, null);
  internal static void Bootstrap()
  {
    RegisterProfileType(SimpleProfileType.Instance);
    ReadProfiles();
  }

  internal static void LoadProfile(IReadOnlyProfile profile)
  {
    CurrentProfile = profile;
    try
    {
      OnProfileLoaded?.Invoke(profile);
    }
    catch (Exception e)
    {
      ProfileModPlugin.Logger.LogError(e);
    }
  }
  
  internal static void NewProfile(ProfileCreateHolder holder)
  {
    bool isCopyVanilla = holder is IProfileCopySave { IsCopySave: true };
    var profile = holder.ReadProfile;
    if (profile is not { IsVanilla: false, DirectoryPath: not null }) return;
    var rootDir = Path.Combine(Application.persistentDataPath, "Profiles");
    var dir = Path.Combine(rootDir, profile.DirectoryPath);
    if (Directory.Exists(dir))
    {
      throw new Exception($"Profile with id {profile.Id} already exists");
    }
    Directory.CreateDirectory(dir);
    if (isCopyVanilla)
    {
      CopyVanillaSave(dir);
    }
    else
    {
      // TODO create empty files?
    }
    var save = holder.SaveData();
    WriteProfileMetadata(save, dir);
    if (!ProfilesById.TryAdd(profile.Id, profile))
    {
      ProfileModPlugin.Logger.LogError($"Profile '{profile.Id}' already exists");
      return;
    }

    ProfileModPlugin.Logger.LogInfo($"New profile '{profile.Id}' created");
    CanvasManager.Instance.CreateProfileEntry(profile);
  }

  internal static void CopyVanillaSave(string dir)
  {
    (string, string)[] files = [("Save_0.data", "Base.data"), ("Stats_0.data", "Stats.data")];
    foreach (var file in files)
    {
      var src = Path.Combine(Application.persistentDataPath, file.Item1);
      if (!File.Exists(src)) continue;
      var dst = Path.Combine(dir, file.Item2);
      File.Copy(src, dst, true);
    }
  }

  internal static void WriteProfileMetadata(AbstractSaveProfile save, string profileFolder)
  {
    string json = JsonConvert.SerializeObject(
      save,
      Formatting.Indented
    );
    var path = Path.Combine(profileFolder, "profile.json");
    if (File.Exists(path))
    {
      var old = Path.Combine(profileFolder, "profile.json.old");
      File.Move(path, old);
      ProfileModPlugin.Logger.LogWarning($"Profile '{profileFolder}' already exists. Old profile saved to '{old}'");
    }
    File.WriteAllText(path, json);
  }
  
  internal static AbstractSaveProfile? ReadProfileMetadata(string profileFolder)
  {
    var path = Path.Combine(profileFolder, "profile.json");
    if (!File.Exists(path))
    {
      ProfileModPlugin.Logger.LogWarning($"Profile '{profileFolder}' does not exist");
      return null;
    }
    string json = File.ReadAllText(path);
    try
    {
      return JsonConvert.DeserializeObject<AbstractSaveProfile>(json);
    }
    catch (JsonSerializationException e)
    {
      ProfileModPlugin.Logger.LogError($"Failed to deserialize '{path}'. Error:");
      ProfileModPlugin.Logger.LogError(e);
      return null;
    }
  }

  private static void ReadProfiles()
  {
    foreach (var folder in ProfileFileSystem.GetFoldersWithProfile())
    {
      try
      {
        var save = ReadProfileMetadata(folder);
        if (save == null) continue;
        var profile = save.LoadProfile();
        if (!folder.EndsWith(profile.Id))
        {
          ProfileModPlugin.Logger.LogWarning($"Profile '{folder}' does not match its id '{profile.Id}'");
          continue;
        }
        ProfilesById.Add(profile.Id, profile);
      }
      catch (Exception e)
      {
        ProfileModPlugin.Logger.LogError($"Failed to load profile '{folder}'. Error:");
        ProfileModPlugin.Logger.LogError(e);
      }
    }
  }
}