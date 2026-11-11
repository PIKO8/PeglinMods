using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using ContentLib.Api;
using ContentLib.Custom.Relic;
using ContentLib.Custom.Style;
using ContentLib.Patches;
using ContentLib.Patches.StatusEffects;
using HarmonyLib;
using ProfileMod;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Api.Profile;
using ToolBox.Serialization;

namespace ContentLib;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class ContentLib : BaseUnityPlugin, IModInfoHolder
{
  internal new static ManualLogSource Logger { get; private set; }
  
  public void BuildModInfo(ModInfoBuilder builder)
  {
    builder
      .Authors("PIKO8")
      .LocalizedDescription(b => b
        .English("Content Lib provides convenient addition of content.")
        .Russian("Content Lib обеспечивает удобное добавление контента.")
        .Build())
      .Tags(ModTag.Library, ModTag.Content, ModTag.Utility) 
      ;
  }


  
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

  private void OnEnable()
  {
    RelicEvents.RegisterEvents();
  }

  private void OnDisable()
  {
    RelicEvents.UnregisterEvents();
  }
  
  private void OnProfileLoaded(IReadOnlyProfile profile)
  {
    var plugins = Chainloader.PluginInfos;
    var styles = new Dictionary<string, string>();
    var relics = new List<CustomRelic>();
    var customRelicManager = CustomRelicManager.Instance;
    foreach (var (_, info) in plugins)
    {
      var instance = info.Instance;
      if (instance is not IContentPlugin content) continue;
      if (ModsApi.Instance.ModsById.TryGetValue(info.Metadata.GUID, out var mod) && !mod.ContentInfo.Has(ModTag.Content))
      {
        Logger.LogError($"Plugin '{info.Metadata.GUID}' is not marked as content");
      }
      Logger.LogInfo($"Registering content from {info.Metadata.GUID}");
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
      
      foreach (var relic in content.Registration.ModRegistries.Relic.Values.Values)
      {
        relics.Add(relic.CustomRelic);
        customRelicManager.RegisterRelic(relic);
      }
        
      foreach (var (key, value) in content.Registration.ModRegistries.Style.Values) 
        styles[key] = value;
    }
    LoadoutManagerPatch.SetCustomRelics(relics);
    TooltipKeywordDescriptionsPatch.RegisterKeywordDescriptions(styles);
    TmpContentRegistrar.Instance.RegisterAll();
  }
  
}