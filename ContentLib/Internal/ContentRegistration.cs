using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Bootstrap;
using ContentLib.Api;
using ContentLib.Api.Relics;
using ContentLib.Api.Text;
using ContentLib.Patches;
using ContentLib.Patches.StatusEffects;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Api.Profile;

namespace ContentLib.Internal;

internal static class ContentRegistration
{
  internal static void RegisterAll(IReadOnlyProfile _)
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
      if (info.Instance is not IContentPlugin content) continue;
      if (ModsApi.Get(info.Metadata.GUID) is { } mod &&
          !mod.ContentInfo.Has(ModTag.Content))
      {
        ContentLib.Logger.LogError($"Plugin '{info.Metadata.GUID}' is not marked as content");
      }

      ContentLib.Logger.LogInfo($"Registering content from {info.Metadata.GUID}");
      try
      {
        content.ContentRegister();
      }
      catch (Exception e)
      {
        ContentLib.Logger.LogError($"Error while registering content from plugin {info.Metadata.GUID}.");
        ContentLib.Logger.LogError(e);
      }

      var registries = content.Registration.ModRegistries;
      registries.Freeze();

      foreach (var (key, translations) in registries.Localization.Values)
        LocalizationManagerPatch.AddTerm(key, translations);

      foreach (var relic in registries.Relic.Values.Values)
      {
        relics.Add(relic.CustomRelic);
        customRelicManager.RegisterRelic(relic);
      }

      foreach (var (key, value) in registries.Style.Values)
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
          ContentLib.Logger.LogError($"Circular BepInDependency detected involving plugin '{guid}'");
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
              ContentLib.Logger.LogWarning($"Plugin '{guid}' references missing hard dependency '{depGuid}'");
            continue;
          }

          if (dep.MinimumVersion != null
              && depInfo.Metadata.Version != null
              && depInfo.Metadata.Version < dep.MinimumVersion)
          {
            ContentLib.Logger.LogWarning(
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
