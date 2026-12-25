using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using ProfileMod.Api.Info;
using ProfileMod.Api.MiniLang;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Internal;

internal static class ModCatalog
{
  public static IReadOnlyCollection<ModInfo> Mods { get; private set; } = Array.Empty<ModInfo>();
  public static IReadOnlyDictionary<string, ModInfo> ModsById { get; private set; } = new Dictionary<string, ModInfo>();
  public static ModContentInfo GlobalContent { get; private set; }

  public static readonly Dictionary<string, Func<ModMetadata, ModInfo>> RegisteredInfoProviders = new(StringComparer.Ordinal)
  {
    ["com.sinai.unityexplorer"] = metadata => ModInfoBuilder.For(metadata)
      .LocalizedDescription(
        builder => builder
          .English("An in-game developer tool for inspecting, debugging, and manipulating Unity games and environments in real time.")
          .Russian("Внутриигровой инструмент разработчика для инспектирования, отладки и изменения Unity-игр в режиме реального времени.")
          .Build()
      )
      .Authors("Sinai")
      .Tags(ModTag.Utility, ModTag.Development)
      .ProgressionImpact(ProgressionImpact.Potential)
      .Build(),
    
    ["peglin.core.Core"] = metadata => ModInfoBuilder.For(metadata)
      .LocalizedDescription(
        builder => builder
          .English("A core plugin that simply sets a flag to let the base game know that mods are enabled.")
          .Russian("Базовый плагин, который просто устанавливает флаг, сообщающий игре об активации модов.")
          .Build()
      )
      .Authors("PeglinCore")
      .Tags(ModTag.Utility)
      .ProgressionImpact(ProgressionImpact.None)
      .Build()
  };


  internal static void Init()
  {
    var plugins = Chainloader.PluginInfos;
    var mods = new List<ModInfo>();

    foreach (var (_, plugin) in plugins)
    {
      var metadata = CreateMetadata(plugin);
      string? unknownDesc = null;

      if (plugin.Instance is IModInfoHolder holder)
      {
        try
        {
          var info = holder.BuildModInfo(metadata);
          mods.Add(ApplyDefaultIcon(info, metadata));
          continue;
        }
        catch (Exception e)
        {
          ProfileModPlugin.Logger.LogError(e);
          unknownDesc = "Failed to read info.";
        }
      }
      else if (RegisteredInfoProviders.TryGetValue(plugin.Metadata.GUID, out var providerFactory) && providerFactory != null)
      {
        try
        {
          var provided = providerFactory(metadata);
          if (provided != null)
          {
            mods.Add(ApplyDefaultIcon(provided, metadata));
            continue;
          }
          
          unknownDesc = "Registered info provider returned null.";
        }
        catch (Exception e)
        {
          ProfileModPlugin.Logger.LogError(e);
          unknownDesc = "Failed to read registered info.";
        }
      }
      else
      {
        unknownDesc = "Basic BepInEx plugin.";
      }

      var unknownInfo = ModInfo.CreateUnknown(metadata, unknownDesc, null);
      mods.Add(ApplyDefaultIcon(unknownInfo, metadata));
    }

    Mods = mods;
    ModsById = mods.ToDictionary(x => x.Id);
    GlobalContent = mods.Aggregate(new ModContentInfo(), (acc, mod) => acc.Merge(mod.ContentInfo));

    ProfileModPlugin.Logger.LogInfo("Found mods:");

    foreach (var mod in mods)
    {
      var message =
        $"  - {mod.Kind} Id: {mod.Id}, Name: {mod.Name}, v{mod.Version}; " +
        $"Tags: {string.Join(", ", mod.ContentInfo.ToStringArray())}, " +
        $"Progression: {mod.ContentInfo.Progression}, " +
        $"Difficulty: {mod.ContentInfo.Difficulty}";

      ProfileModPlugin.Logger.LogInfo(message);
    }

    ProfileModPlugin.Logger.LogInfo($"Found {mods.Count} mods.");
  }

  private static ModMetadata CreateMetadata(PluginInfo plugin)
  {
    string? directory = null;

    if (!string.IsNullOrEmpty(plugin.Location))
      directory = Path.GetDirectoryName(plugin.Location);

    return new ModMetadata(
      plugin.Metadata.GUID,
      plugin.Metadata.Name,
      plugin.Metadata.Version,
      plugin.Location,
      directory
    );
  }

  private static ModInfo ApplyDefaultIcon(ModInfo info, ModMetadata metadata)
  {
    if (info.Icon == null)
      info.Icon = TryLoadIcon(metadata.Directory);

    return info;
  }

  private static IRefResource<Sprite>? TryLoadIcon(string? directory)
  {
    if (string.IsNullOrEmpty(directory))
      return null;

    var iconPath = Path.Combine(directory, "icon.png");

    if (!File.Exists(iconPath))
      return null;

    return Utils.RefCountedResource.LoadSprite(iconPath).sprite;
  }
}
