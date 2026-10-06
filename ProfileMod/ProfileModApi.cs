using System;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using ProfileMod.Api.Profile;
using ProfileMod.Component;
using ProfileMod.Component.Entry;
using ProfileMod.Systems;
using ProfileMod.Systems.SaveProfile;
using UnityEngine.Device;

namespace ProfileMod;

public static class ProfileModApi
{
  public static ProfileModApiImpl Instance => ProfileModApiImpl.Instance;
  public static bool IsLoadingProfile => Instance.IsLoadingProfile;
  public static IReadOnlyProfile? GetCurrentProfile() => Instance.CurrentProfile;
  
  public static event Action<IReadOnlyProfile>? OnProfileLoaded
  {
    add => Instance.OnProfileLoaded += value;
    remove => Instance.OnProfileLoaded -= value;
  }
  public static IReadOnlyDictionary<string, IReadOnlyProfile>? Profiles => Instance.Profiles;
}

public class ProfileModApiImpl
{
  #region Public

  public bool IsLoadingProfile { get; private set; }
  public IReadOnlyProfile? CurrentProfile { get; private set; }
  public event Action<IReadOnlyProfile>? OnProfileLoaded;

  public IReadOnlyDictionary<string, IReadOnlyProfile>? Profiles
  {
    get
    {
      if (_profiles != null) return _profiles;
      ProfileMod.Logger.LogError("ProfileModApi.Profiles is not initialized");
      return null;
    }
  }
  
  #endregion

  #region Internal

  // ReSharper disable once InconsistentNaming
  internal Dictionary<string, IReadOnlyProfile>? _profiles = null;

  internal static ProfileModApiImpl Instance { get; } = new();
  
  private ProfileModApiImpl()
  {
  }

  internal void Bootstrap()
  {
    AbstractEntry.Bootstrap();
    AbstractSaveProfile.Bootstrap();
    CreateProfileManager.Bootstrap();
    
    
    
    _profiles = ProfileSystem.GetProfiles();
  }

  internal void LoadProfile(IReadOnlyProfile profile)
  {
    IsLoadingProfile = true;
    CurrentProfile = profile;
    try
    {
      OnProfileLoaded?.Invoke(profile);
    }
    catch (Exception e)
    {
      ProfileMod.Logger.LogError(e);
    }
  }
  
  internal void NewProfile(IReadOnlyProfile profile)
  {
    if (_profiles == null)
    {
      ProfileMod.Logger.LogError("ProfileModApi.Profiles is not initialized");
      return;
    }
    if (!_profiles.TryAdd(profile.Id, profile))
    {
      ProfileMod.Logger.LogError($"Profile '{profile.Id}' already exists");
      return;
    }
    ProfileMod.Logger.LogInfo($"New profile '{profile.Id}' created");
  }
  #endregion

}