using System.Text;
using Battle.Attacks;
using Battle.StatusEffects;
using HarmonyLib;
using I2.Loc;
using PeglinUI;
using PeglinUI.OrbDisplay;
using Relics;

namespace DevMod.Patches;

[HarmonyPatch(typeof(Tooltip))]
public static class TooltipPatch
{
  public static Tooltip? Instance;
  internal static bool IsEnabled { get; set; }

  [HarmonyPostfix]
  [HarmonyPatch(nameof(Tooltip.Initialize), typeof(Relic))]
  private static void InitializeRelicPostfix(Tooltip __instance, Relic relic)
  {
    InitInstanceIfNull(__instance);
    if (IsEnabled)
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
    if (IsEnabled)
    {
      DevMod.Logger.LogInfo($"Attack: '{attack.locNameString}, Translation: '{attack.Description}'");
    }
  }

  [HarmonyPostfix]
  [HarmonyPatch(nameof(Tooltip.Initialize), typeof(StatusEffectType), typeof(bool))]
  private static void InitializeStatusEffectPostfix(Tooltip __instance, StatusEffectType type,
    bool isOnPlayer)
  {
    if (IsEnabled)
    {
      DevMod.Logger.LogInfo($"StatusEffect: '{type}', IsPlayer: '{isOnPlayer}'");
      var key = "Statuses/" + __instance.EffectData.GetStatusEffectDesc(type, isOnPlayer);
      DevMod.Logger.LogInfo($"Key: '{key}', Translation: '{LocalizationManager.GetTranslation(key)}'");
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
