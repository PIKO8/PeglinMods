using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using ProfileMod.Api;
using ProfileMod.Api.Info;

namespace ContentLib;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class ContentLib : BaseUnityPlugin, IModInfoHolder
{
  internal new static ManualLogSource Logger { get; private set; }
  
  public ModInfo ModInfo { get; } = new ModInfo.Content(
    new ModContentInfo(content: true, lib: true, util: true),
    description: "Content Lib provides convenient addition of content.",
    authors: ["PIKO8"]
  );
  
  internal static ContentLib Instance { get; private set; }

  private Harmony Harmony { get; set; }

  private void Awake()
  {
    Instance = this;
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

    Harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
    Harmony.PatchAll();
  }
}