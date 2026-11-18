using System;
using System.Collections.Generic;
using ProfileMod.Api.Info;
using ProfileMod.Api.Profile;
using ProfileMod.Internal;
using ProfileMod.Systems;

namespace ProfileMod.Api;

public static class ProfileModApi
{
  public static bool IsBeta => true;
  public static bool IsLoadingProfile => CurrentProfile != null;
  public static IReadOnlyProfile? CurrentProfile => ProfileSystem.CurrentProfile;
  public static IReadOnlyDictionary<string, IReadOnlyProfile> Profiles => ProfileSystem.Profiles;

  public static event Action<IReadOnlyProfile>? OnProfileLoaded
  {
    add => ProfileSystem.OnProfileLoaded += value;
    remove => ProfileSystem.OnProfileLoaded -= value;
  }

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
    ModCatalog.RegisteredInfoProviders[pluginGuid] = factory;
  }
}
