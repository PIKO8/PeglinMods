using Battle;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using Relics;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(TargetingManager), "OnCritActivated")]
internal static class TargetingManagerOnCritActivatedPatch
{
  private static bool Prefix(TargetingManager __instance, RelicManager ____relicManager)
  {
    if (____relicManager == null)
    {
      return false;
    }

    if (!____relicManager.AttemptUseRelic(RelicEffect.RANDOM_STATUS_EFFECT_ON_CRIT))
    {
      return false;
    }

    Enemy target = __instance.currentTarget;

    if (target == null)
    {
      return false;
    }

    if (!RandomEnemyStatusPool.TryChoose(target, out StatusEffectType type, out int intensity))
    {
      return false;
    }

    target.ApplyStatusEffect(
      new StatusEffect(type, intensity),
      StatusEffectSource.PLAYER,
      true,
      false
    );

    return false;
  }
}