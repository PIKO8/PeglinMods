using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ContentLib.Api;
using HarmonyLib;
using JetBrains.Annotations;
using TestLibMod.Index;
using TestLibMod.Relic;
using UnityEngine;

namespace TestLibMod.Patches;

[HarmonyPatch(typeof(PachinkoBall))]
public static class PachinkoBallPatch
{
  public static readonly ConditionalWeakTable<GameObject, WeakReference<PachinkoBall>> PegToLastBall = new();

  public static PachinkoBall? GetLastBall(GameObject obj)
  {
    if (PegToLastBall.TryGetValue(obj, out var weakRef) && weakRef.TryGetTarget(out var ball))
    {
      return ball;
    }
    return null;
  }

  [HarmonyPrefix]
  [HarmonyPatch("WaitAndTrackLastPegHit", typeof(GameObject))]
  public static void WaitAndTrackLastPegHitPrefix(GameObject? hitPeg, PachinkoBall __instance)
  {
    if (hitPeg is null) return;
    PegToLastBall.AddOrUpdate(hitPeg, new WeakReference<PachinkoBall>(__instance));
  }
  
  [HarmonyPostfix]
  [HarmonyPatch(nameof(PachinkoBall.InitPredictionAffectingRelicsThatAddComponents))]
  public static void InitPostfix(PachinkoBall __instance)
  {
    if (ContentApi.CustomRelicManager.RelicEffectActive(ModRelics.Euphoria))
    {
      var oldGravity = __instance.GravityScale;
      var newGravity = oldGravity - ModRelics.Euphoria.Relic.Data;
      __instance.GravityScale = newGravity < 0 && oldGravity > 0 ? oldGravity : newGravity;
    }
  }
}