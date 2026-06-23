using System;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using ContentLib.Api;
using ContentLib.Custom;
using HarmonyLib;
using ProfileMod;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Api.Profile;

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
    
    ProfileModApi.OnProfileLoaded += OnProfileLoaded;
    
  }

  private void OnProfileLoaded(IReadOnlyProfile profile)
  {
    var plugins = Chainloader.PluginInfos;
    foreach (var (_, info) in plugins)
    {
      var instance = info.Instance;
      if (instance is IContentPlugin<ACustomContentObj> content)
      {
        if (content.ModInfo is not ModInfo.Content { ContentInfo: { Content: true } })
        {
          Logger.LogError($"Content {info.Metadata.GUID} is not marked as content");
        }
        Logger.LogInfo($"Registering content from {info.Metadata.GUID}");
        StaticData.Register(content);
      }
    }
  }
  
}