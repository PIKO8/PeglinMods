using ContentLib.Api;
using Currency;
using HarmonyLib;
using TestLibMod.Relic;
using UnityEngine;

namespace TestLibMod.Patches;

[HarmonyPatch(typeof(CurrencyManager))]
public class CurrencyManagerPatch
{

  [HarmonyPrefix]
  [HarmonyPatch(nameof(CurrencyManager.AddGold))]
  public static void AddGoldPrefix(ref int amount)
  {
    if (!ContentApi.RelicManager.RelicEffectActive(TestRelicEffect.WeakeningGreed)) return;
    amount = Mathf.RoundToInt(TestRelicEffect.WeakeningGreed.Data.goldMultiplier * amount);
  }
  
}