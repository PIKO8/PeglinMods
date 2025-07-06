using System;
using ContentLib.Api;
using HarmonyLib;
using TestLibMod.Relic;

namespace TestLibMod.Pathes;

[HarmonyPatch(typeof(PachinkoBall))]
public class PachinkoBallPatch
{
  [HarmonyPostfix]
  [HarmonyPatch(nameof(PachinkoBall.InitPredictionAffectingRelicsThatAddComponents))]
  public static void InitPostfix(PachinkoBall __instance)
  {
    if (ContentApi.RelicManager.RelicEffectActive(TestRelicEffect.GravityReduction))
    {
      var oldGravity = __instance.GravityScale;
      var newGravity = oldGravity - TestRelicEffect.GravityReduction.Data;
      __instance.GravityScale = newGravity < 0 && oldGravity > 0 ? oldGravity : newGravity;
    }
  }
}