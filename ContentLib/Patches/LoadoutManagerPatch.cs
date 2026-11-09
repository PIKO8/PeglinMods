using System;
using System.Collections.Generic;
using System.Linq;
using ContentLib.Api;
using ContentLib.Custom;
using ContentLib.Custom.Relic;
using HarmonyLib;
using PeglinUI.LoadoutManager;
using Relics;

namespace ContentLib.Patches;

[HarmonyPatch(typeof(LoadoutManager))]
internal static class LoadoutManagerPatch
{
  private static bool _isInitialized = false;
  private static CustomRelic[]? CustomRelics = null;

  [HarmonyPrefix]
  [HarmonyPatch("Awake")]
  public static bool AwakePrefix(ref RelicSet ____globalRelics, RelicManager ____relicManager)
  {
    if (!_isInitialized)
    {
      ContentApi.InvokeRelicManagerInit(____relicManager);

      _isInitialized = true;

      if (CustomRelics == null) return true;
      ____globalRelics.relics.AddRange(CustomRelics.Select(x => x.ModRelic));
      ContentLib.Logger.LogInfo("CustomRelics added");

      // if (StaticData._modifiers.Count > 0)
      // {
      //   foreach (var modifier in StaticData._modifiers)
      //   {
      //     RelicModifier value = modifier.Value;
      //     if (value.Modifier == "none") continue;
      //     switch (value)
      //     {
      //       case RelicModifier.Cooldown cooldown:
      //         RelicManager.relicCountdownValues[modifier.Key] = cooldown.InnerData;
      //         break;
      //       default:
      //         continue;
      //     }
      //   }
      // }
    }

    return true;
  }

  internal static void SetCustomRelics(List<CustomRelic> relics)
  {
    if (_isInitialized) throw new System.Exception("Cannot add custom relics after the game has started.");
    if (CustomRelics != null) throw new System.Exception("Cannot add custom relics twice.");
    CustomRelics = relics.ToArray();
    relics.ForEach(x => ContentLib.Logger.LogInfo("Added custom relic: " + x.Id));
  }
}