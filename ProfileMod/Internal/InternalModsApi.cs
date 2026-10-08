using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using JetBrains.Annotations;
using ProfileMod.Api.Info;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Internal;

internal class InternalModsApi
{
  public static InternalModsApi Instance { get; } = new();
  
  public IReadOnlyCollection<ModInfo> Mods { get; private set; } = null!;
  public IReadOnlyDictionary<string, ModInfo> ModsById { get; private set; } = null!;
  public ModContentInfo GlobalContent { get; private set; }
  internal void Init()
  {
    var plugins = Chainloader.PluginInfos;
    var mods = new List<ModInfo>();
    foreach (var (_, plugin) in plugins)
    {
      string? unknownDesc = null;
      // ReSharper disable once SuspiciousTypeConversion.Global
      if (plugin.Instance is IModInfoHolder holder)
      {
        try
        {
          var info = holder.ModInfo;
          info.Init(plugin);
          mods.Add(info);
        }
        catch (Exception e)
        {
          ProfileMod.Logger.LogError(e);
          unknownDesc = "Failed to read info.";
        }
      }
      else
      {
        unknownDesc = "Basic BepInEx plugin.";
      }

      if (unknownDesc != null)
      {
        var refIcon = RefCountedResource(plugin);
        var unknownInfo = new ModInfo.Unknown(unknownDesc, refIcon);
        unknownInfo.Init(plugin);
        mods.Add(unknownInfo);
      }
    }
    Mods = mods;
    ModsById = mods.ToDictionary(x => x.Id);
    GlobalContent = mods.Aggregate(new ModContentInfo(), (acc, mod) => acc.Merge(mod.ContentInfo));
    
    ProfileMod.Logger.LogInfo("Found mods:");
    foreach (var mod in mods)
    {
      var message = $"  - {(mod is ModInfo.Unknown unknown ? $"Unknown({unknown.Description})" : "Content")} Id: {mod.Id}, Name: {mod.Name}, v{mod.Version};";
      ProfileMod.Logger.LogInfo(message);
    }
    ProfileMod.Logger.LogInfo($"Found {mods.Count} mods.");
  }

  public static RefCountedResource<Sprite>? RefCountedResource(PluginInfo plugin)
  {
    string? pluginDir = Path.GetDirectoryName(plugin.Location);
    if (string.IsNullOrEmpty(pluginDir)) return null;
    var iconPath = Path.Combine(pluginDir, "icon.png");
    return File.Exists(iconPath) ? Utils.RefCountedResource.LoadSprite(iconPath).sprite : null;
  }
}