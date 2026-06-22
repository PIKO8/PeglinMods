using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
        RefCountedResource<Sprite>? refIcon = null;
        string? pluginDir = Path.GetDirectoryName(plugin.Location);
        if (!string.IsNullOrEmpty(pluginDir))
        {
          var iconPath = Path.Combine(pluginDir, "icon.png");
          refIcon = File.Exists(iconPath) ? RefCountedResource.LoadSprite(iconPath).Item2 : null; 
        }
        var unknownInfo = new ModInfo.Unknown(unknownDesc, refIcon);
        unknownInfo.Init(plugin);
        mods.Add(unknownInfo);
      }
    }
    Mods = mods;
    ModsById = mods.ToDictionary(x => x.Id);
    
    ProfileMod.Logger.LogInfo("Found mods:");
    foreach (var mod in mods)
    {
      var message = $"  - {(mod is ModInfo.Unknown unknown ? $"Unknown({unknown.Description})" : "Content")} Id: {mod.Id}, Name: {mod.Name}, v{mod.Version};";
      ProfileMod.Logger.LogInfo(message);
    }
    ProfileMod.Logger.LogInfo($"Found {mods.Count} mods.");
  }
  
}