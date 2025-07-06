using Battle.Attacks;
using HarmonyLib;
using I2.Loc;
using PeglinUI;
using Relics;

namespace DevMod.Patches;

[HarmonyPatch(typeof(Tooltip))]
public static class TooltipPatch
{

  [HarmonyPostfix]
  [HarmonyPatch(nameof(Tooltip.Initialize), typeof(Relic))]
  private static void InitializeRelicPostfix(Tooltip __instance, Relic relic)
  {
    if (DevModMono.IsTooltipDubug)
    {
      string translation = LocalizationManager.GetTranslation(relic.descKey, true, 0, true, true, null, "English");
      DevMod.Logger.LogInfo($"Relic: '{relic.locKey}', Translation: '{translation}'");
    }
  }

  [HarmonyPostfix]
  [HarmonyPatch(nameof(Tooltip.Initialize), typeof(Attack))]
  private static void InitializeAttackPostfix(Tooltip __instance, Attack attack)
  {
    if (DevModMono.IsTooltipDubug)
    {
      DevMod.Logger.LogInfo($"Attack: '{attack.locNameString}, Translation: '{attack.Description}'");
    }
  }
  
}