using System;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using ProfileMod.Api.Info;
using ProfileMod.Api.Profile;
using ProfileMod.Component;
using ProfileMod.Component.Entry;
using ProfileMod.Internal;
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

  public static bool IsBeta => true;
  
  /// <summary>
  /// Registers a mod info provider factory for the specified plugin GUID.
  /// The factory may return either <see cref="ProfileMod.Api.Info.ModInfo"/>
  /// or <see cref="ProfileMod.Api.Info.IModInfoHolder"/> as <see cref="object"/>.
  /// </summary>
  /// <param name="pluginGuid">GUID of the BepInEx plugin.</param>
  /// <param name="infoProviderFactory">Factory that creates the mod info provider.</param>
  public static void RegisterModInfo(string pluginGuid, Func<object> infoProviderFactory)
  {
    if (string.IsNullOrWhiteSpace(pluginGuid))
      return;

    object? infoProvider = null;
    try
    {
      infoProvider = infoProviderFactory();
    }
    catch (Exception e)
    {
      ProfileModPlugin.Logger.LogError(e);
    }

    Func<ModMetadata, ModInfo>? factory = infoProvider switch
    {
      IModInfoHolder holder => holder.BuildModInfo,
      ModInfo info => _ => info,
      _ => null
    };
    if (factory == null) return;
    InternalModsApi.RegisteredInfoProviders[pluginGuid] = factory;
  }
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
      ProfileModPlugin.Logger.LogError("ProfileModApi.Profiles is not initialized");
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
    ProfileSystem.Bootstrap();
    
    
    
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
      ProfileModPlugin.Logger.LogError(e);
    }
  }
  
  internal void NewProfile(IReadOnlyProfile profile)
  {
    if (_profiles == null)
    {
      ProfileModPlugin.Logger.LogError("ProfileModApi.Profiles is not initialized");
      return;
    }
    if (!_profiles.TryAdd(profile.Id, profile))
    {
      ProfileModPlugin.Logger.LogError($"Profile '{profile.Id}' already exists");
      return;
    }
    ProfileModPlugin.Logger.LogInfo($"New profile '{profile.Id}' created");
  }
  #endregion

}