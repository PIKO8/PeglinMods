using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(PlayerStatusEffectController), nameof(PlayerStatusEffectController.ApplyStatusEffect))]
internal static class ApplyStatusEffectPatch
{
  private static bool Prefix(
    PlayerStatusEffectController __instance,
    StatusEffect statusEffect,
    StatusEffectSource source,
    ref int __state)
  {
    __state = __instance.EffectStrength(statusEffect.EffectType);

    if (!StatusEffectRuntime.TryGet(statusEffect.EffectType, out CustomStatusEffect effect))
    {
      return true;
    }

    if (!effect.IsEphemeralEffect())
    {
      return true;
    }

    StatusEffect requestedEffect = new StatusEffect(statusEffect.EffectType, statusEffect.Intensity);

    StatusEffectContext context = StatusEffectContext.ForPlayer(
      __instance,
      requestedEffect,
      source,
      __state
    );

    effect.OnEphemeralApplied(context);
    effect.OnApplied(context);

    return false;
  }

  private static void Postfix(
    PlayerStatusEffectController __instance,
    StatusEffect statusEffect,
    StatusEffectSource source,
    int __state)
  {
    if (!StatusEffectRuntime.TryGet(statusEffect.EffectType, out CustomStatusEffect effect))
    {
      return;
    }

    if (effect.IsEphemeralEffect())
    {
      return;
    }

    int currentIntensity = __instance.EffectStrength(statusEffect.EffectType);

    if (currentIntensity <= 0)
    {
      return;
    }

    StatusEffect currentEffect = new StatusEffect(statusEffect.EffectType, currentIntensity);

    StatusEffectContext context = StatusEffectContext.ForPlayer(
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

[HarmonyPatch(typeof(Enemy), nameof(Enemy.SetEffectIntensity))]
internal static class EnemySetEffectIntensityPatch
{
  private static void Prefix(
    Enemy __instance,
    StatusEffectType type,
    int intensity,
    StatusEffectSource source,
    ref int __state)
  {
    __state = __instance.GetEffectIntensity(type);
  }

  private static void Postfix(
    Enemy __instance,
    StatusEffectType type,
    int intensity,
    StatusEffectSource source,
    int __state)
  {
    if (__state <= 0)
    {
      return;
    }

    if (!StatusEffectRuntime.TryGet(type, out CustomStatusEffect effect))
    {
      return;
    }

    if (!effect.CanApplyToEnemy)
    {
      return;
    }

    int currentIntensity = __instance.GetEffectIntensity(type);

    StatusEffect currentEffect = new StatusEffect(type, currentIntensity);

    StatusEffectContext context = StatusEffectContext.ForEnemy(
      __instance,
      currentEffect,
      source,
      __state
    );

    if (context.IsRemoved)
    {
      effect.OnRemoved(context);
      return;
    }

    if (context.Intensity != context.PreviousIntensity)
    {
      effect.OnIntensityChanged(context);
    }
  }
}