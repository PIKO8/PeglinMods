using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using ContentLib.Api;
using ContentLib.Custom;
using ContentLib.Custom.Style;
using ContentLib.Patches;
using ContentLib.Patches.StatusEffects;
using HarmonyLib;
using MonoMod.Utils;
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
    var styles = new Dictionary<string, string>();
    foreach (var (_, info) in plugins)
    {
      var instance = info.Instance;
      if (instance is not IContentPlugin<ACustomContentObj> content) continue;
      if (content.ModInfo is not ModInfo.Content { ContentInfo: { Content: true } })
      {
        Logger.LogError($"Plugin {info.Metadata.GUID} is not marked as content");
      }
      Logger.LogInfo($"Registering content from {info.Metadata.GUID}");
      StaticData.Register(content);
      try
      {
        content.ContentRegister();
      }
      catch (Exception e)
      {
        Logger.LogError($"Error while registering content from plugin {info.Metadata.GUID}.");
        Logger.LogError(e);
      }
      content.Registration.ModRegistries.Frozen();

      content.Registration
        .ModRegistries
        .Localization
        .Values
        .ToList()
        .ForEach(x => LocalizationManagerPatch.AddTerm(x.Key, x.Value));
        
      foreach (var (key, value) in content.Registration.ModRegistries.Style.Values) 
        styles[key] = value;
    }
    TooltipKeywordDescriptionsPatch.RegisterKeywordDescriptions(styles);
    TmpContentRegistrar.Instance.RegisterAll();
  }
  
}