using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(PlayerStatusEffectController), nameof(PlayerStatusEffectController.RemoveStatusEffectIntensity))]
internal static class RemoveStatusEffectIntensityPatch
{
  private static void Prefix(
    PlayerStatusEffectController __instance,
    StatusEffectType effectType,
    out int __state)
  {
    __state = __instance.EffectStrength(effectType);
  }

  private static void Postfix(
    PlayerStatusEffectController __instance,
    StatusEffectType effectType,
    int intensity,
    int __state)
  {
    if (!StatusEffectRuntime.TryGet(effectType, out CustomStatusEffect effect))
    {
      return;
    }

    int currentIntensity = __instance.EffectStrength(effectType);

    StatusEffect currentEffect = new StatusEffect(effectType, currentIntensity);

    StatusEffectContext context = StatusEffectContext.ForPlayer(
      __instance,
      currentEffect,
      null,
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

[HarmonyPatch(typeof(Enemy), nameof(Enemy.RemoveEffect))]
internal static class EnemyRemoveEffectPatch
{
  private static void Prefix(Enemy __instance, StatusEffectType type, out int __state)
  {
    __state = __instance.GetEffectIntensity(type);
  }

  private static void Postfix(Enemy __instance, StatusEffectType type, int __state)
  {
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
      null,
      __state
    );

    if (context.IsRemoved)
    {
      effect.OnRemoved(context);
    }
  }
}