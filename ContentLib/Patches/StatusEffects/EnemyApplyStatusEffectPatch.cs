using System;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(Enemy), nameof(Enemy.ApplyStatusEffect))]
internal static class EnemyApplyStatusEffectPatch
{
  private static bool Prefix(
    Enemy __instance,
    StatusEffect statusEffect,
    StatusEffectSource source,
    bool allowKnockOnEffects,
    bool ignoreStats,
    ref int __state)
  {
    __state = __instance.GetEffectIntensity(statusEffect.EffectType);

    if (!StatusEffectRuntime.TryGet(statusEffect.EffectType, out CustomStatusEffect effect))
    {
      return true;
    }

    if (!effect.CanApplyToEnemy || statusEffect.Intensity <= 0)
    {
      return false;
    }

    if (EnemyImmunityHelper.IsImmune(__instance, statusEffect.EffectType))
    {
      return false;
    }

    if (!effect.IsEphemeralEffect())
    {
      return true;
    }

    int intensity = Math.Min(
      statusEffect.Intensity,
      StatusEffect.GetMaxIntensityForEffect(statusEffect.EffectType, __instance.relicManager)
    );

    StatusEffect ephemeralEffect = new StatusEffect(statusEffect.EffectType, intensity);

    StatusEffectContext context = StatusEffectContext.ForEnemy(
      __instance,
      ephemeralEffect,
      source,
      __state
    );

    effect.OnEphemeralApplied(context);
    effect.OnApplied(context);

    return false;
  }

  private static void Postfix(
    Enemy __instance,
    StatusEffect statusEffect,
    StatusEffectSource source,
    bool allowKnockOnEffects,
    bool ignoreStats,
    int __state)
  {
    if (!StatusEffectRuntime.TryGet(statusEffect.EffectType, out CustomStatusEffect effect))
    {
      return;
    }

    if (!effect.CanApplyToEnemy || effect.IsEphemeralEffect())
    {
      return;
    }

    int currentIntensity = __instance.GetEffectIntensity(statusEffect.EffectType);

    if (currentIntensity <= 0)
    {
      return;
    }

    StatusEffect currentEffect = new StatusEffect(statusEffect.EffectType, currentIntensity);

    StatusEffectContext context = StatusEffectContext.ForEnemy(
      __instance,
      currentEffect,
      source,
      __state
    );

    if (context.IsNew)
    {
      effect.OnApplied(context);
    }

    if (context.Intensity != context.PreviousIntensity)
    {
      effect.OnIntensityChanged(context);
    }
  }
}