using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using JetBrains.Annotations;
using Newtonsoft.Json;
using ProfileMod.Api.Profile;
using ProfileMod.Component;
using ProfileMod.Systems.SaveProfile;
using UnityEngine;

namespace ProfileMod.Systems;

internal static class ProfileSystem
{
  internal static void NewProfile(ProfileCreateHolder holder)
  {
    bool isCopyVanilla = holder is IProfileCopySave { IsCopySave: true };
    var profile = holder.ReadProfile;
    if (!profile.IsVanilla && profile.DirectoryPath != null)
    {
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
        // TODO create empty files
      }
      var save = holder.SaveData();
      WriteProfileMetadata(save, dir);
      ProfileModApi.Instance.NewProfile(profile);
      CanvasManager.Instance.CreateProfileEntry(profile);
    }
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
      ProfileMod.Logger.LogWarning($"Profile '{profileFolder}' already exists. Old profile saved to '{old}'");
    }
    File.WriteAllText(path, json);
  }
  
  [CanBeNull] 
  internal static AbstractSaveProfile ReadProfileMetadata(string profileFolder)
  {
    var path = Path.Combine(profileFolder, "profile.json");
    if (!File.Exists(path))
    {
      ProfileMod.Logger.LogWarning($"Profile '{profileFolder}' does not exist");
      return null;
    }
    string json = File.ReadAllText(path);
    try
    {
      return JsonConvert.DeserializeObject<AbstractSaveProfile>(json);
    }
    catch (JsonSerializationException e)
    {
      ProfileMod.Logger.LogError($"Failed to deserialize '{path}'. Error:");
      ProfileMod.Logger.LogError(e);
      return null;
    }
  }

  internal static Dictionary<string, IReadOnlyProfile> GetProfiles()
  {
    var profiles = new Dictionary<string, IReadOnlyProfile>();
    foreach (var folder in ProfileFileSystem.GetFoldersWithProfile())
    {
      try
      {
        var save = ReadProfileMetadata(folder);
        if (save == null) continue;
        var profile = save.LoadProfile();
        if (!folder.EndsWith(profile.Id))
        {
          ProfileMod.Logger.LogWarning($"Profile '{folder}' does not match its id '{profile.Id}'");
          continue;
        }
        profiles.Add(profile.Id, profile);
      }
      catch (Exception e)
      {
        ProfileMod.Logger.LogError($"Failed to load profile '{folder}'. Error:");
        ProfileMod.Logger.LogError(e);
        continue;
      }
    }
    return profiles;
  }
}