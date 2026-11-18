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
    // 1. Отбираем только content-плагины
    var contentPlugins = Chainloader.PluginInfos.Values
      .Where(info => info.Instance is IContentPlugin)
      .ToList();

    // 2. Топологическая сортировка по BepInDependency
    var ordered = SortContentPluginsByDependencies(contentPlugins);
    
    var styles = new Dictionary<string, string>();
    var relics = new List<CustomRelic>();
    var customRelicManager = CustomRelicManager.Instance;
    
    foreach (var info in ordered)
    {
      var instance = info.Instance;
      if (instance is not IContentPlugin content) continue;
      if (ModsApi.Instance.ModsById.TryGetValue(info.Metadata.GUID, out var mod) &&
          !mod.ContentInfo.Has(ModTag.Content))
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

  private static List<PluginInfo> SortContentPluginsByDependencies(IReadOnlyList<PluginInfo> contentPlugins)
  {
    // Карта всех загруженных плагинов — для прохода через не-content промежуточные звенья
    var allByGuid = new Dictionary<string, PluginInfo>(StringComparer.OrdinalIgnoreCase);
    foreach (var (guid, info) in Chainloader.PluginInfos)
      allByGuid[guid] = info;

    var contentGuids = new HashSet<string>(
      contentPlugins.Select(p => p.Metadata.GUID),
      StringComparer.OrdinalIgnoreCase);

    // 0 — не посещён, 1 — в стеке (цикл), 2 — обработан
    var state = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    var result = new List<PluginInfo>(contentPlugins.Count);

    void Visit(string guid)
    {
      if (state.TryGetValue(guid, out var s))
      {
        if (s == 1)
        {
          Logger.LogError($"Circular BepInDependency detected involving plugin '{guid}'");
          return;
        }

        if (s == 2) return;
      }

      if (!allByGuid.TryGetValue(guid, out var info))
        return;

      state[guid] = 1;

      if (info.Dependencies != null)
      {
        foreach (var dep in info.Dependencies)
        {
          if (dep == null) continue;

          var depGuid = dep.DependencyGUID;
          if (string.IsNullOrEmpty(depGuid)) continue;

          if (!allByGuid.TryGetValue(depGuid, out var depInfo))
          {
            if ((dep.Flags & BepInDependency.DependencyFlags.HardDependency) != 0)
              Logger.LogWarning($"Plugin '{guid}' references missing hard dependency '{depGuid}'");
            continue;
          }

          if (dep.MinimumVersion != null
              && depInfo.Metadata.Version != null
              && depInfo.Metadata.Version < dep.MinimumVersion)
          {
            Logger.LogWarning(
              $"Plugin '{guid}' requires '{depGuid}' >= {dep.MinimumVersion}, " +
              $"loaded version is {depInfo.Metadata.Version}");
          }

          Visit(depGuid);
        }
      }

      state[guid] = 2;

      if (contentGuids.Contains(guid))
        result.Add(info);
    }

    foreach (var plugin in contentPlugins)
      Visit(plugin.Metadata.GUID);

    return result;
  }
}