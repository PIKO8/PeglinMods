using ContentLib.Api;
using Currency;
using HarmonyLib;
using TestLibMod.Index;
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
    if (!ContentApi.CustomRelicManager.RelicEffectActive(ModRelics.WeakeningGreed)) return;
    amount = Mathf.RoundToInt(ModRelics.WeakeningGreed.Relic.Data.goldMultiplier * amount);
  }
  
}