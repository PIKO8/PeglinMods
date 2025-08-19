using System.Text;
using Battle.Attacks;
using HarmonyLib;
using I2.Loc;
using PeglinUI;
using PeglinUI.OrbDisplay;
using Relics;

namespace DevMod.Patches;

[HarmonyPatch(typeof(Tooltip))]
public static class TooltipPatch
{
  
  public static Tooltip Instance;

  [HarmonyPostfix]
  [HarmonyPatch(nameof(Tooltip.Initialize), typeof(Relic))]
  private static void InitializeRelicPostfix(Tooltip __instance, Relic relic)
  {
    InitInstanceIfNull(__instance);
    if (DevModMono.IsTooltipDebug)
    {
      string translation = LocalizationManager.GetTranslation(relic.descKey, true, 0, true, true, null, "English");
      DevMod.Logger.LogInfo($"Relic: '{relic.locKey}', Translation: '{translation}'");
    }
  }

  [HarmonyPostfix]
  [HarmonyPatch(nameof(Tooltip.Initialize), typeof(Attack))]
  private static void InitializeAttackPostfix(Tooltip __instance, Attack attack)
  {
    InitInstanceIfNull(__instance);
    if (DevModMono.IsTooltipDebug)
    {
      DevMod.Logger.LogInfo($"Attack: '{attack.locNameString}, Translation: '{attack.Description}'");
    }
  }

  private static void InitInstanceIfNull(Tooltip instance)
  {
    if (Instance == null)
    {
      Instance = instance;
    }
  }
  
}