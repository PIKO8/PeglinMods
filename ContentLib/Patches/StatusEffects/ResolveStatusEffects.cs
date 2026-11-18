using System.Collections.Generic;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(PlayerStatusEffectController), nameof(PlayerStatusEffectController.ResolveStatusEffects))]
internal static class ResolveStatusEffectsPatch
{
  private static void Prefix(
    PlayerStatusEffectController __instance,
    out Dictionary<StatusEffectType, int> __state)
  {
    __state = new Dictionary<StatusEffectType, int>();

    StatusEffect[] effects = __instance.GetStatusEffects();

    if (effects == null)
    {
      return;
    }

    foreach (StatusEffect effect in effects)
    {
      if (StatusEffectRuntime.TryGet(effect.EffectType, out _))
      {
        __state[effect.EffectType] = effect.Intensity;
      }
    }
  }

  private static void Postfix(
    PlayerStatusEffectController __instance,
    Dictionary<StatusEffectType, int>? __state)
  {
    if (__state == null)
    {
      return;
    }

    foreach (KeyValuePair<StatusEffectType, int> pair in __state)
    {
      if (!StatusEffectRuntime.TryGet(pair.Key, out CustomStatusEffect effect))
      {
        continue;
      }

      int currentIntensity = __instance.EffectStrength(pair.Key);

      StatusEffect currentEffect = new StatusEffect(pair.Key, currentIntensity);

      StatusEffectContext context = StatusEffectContext.ForPlayer(
        __instance,
        currentEffect,
        null,
        pair.Value
      );

      if (context.IsRemoved)
      {
        effect.OnRemoved(context);
        continue;
      }

      effect.OnTurnResolved(context);

      if (context.Intensity != context.PreviousIntensity)
      {
        effect.OnIntensityChanged(context);
      }
    }
  }
}

[HarmonyPatch(typeof(Enemy), nameof(Enemy.ResolveStatusEffects))]
internal static class EnemyResolveStatusEffectsPatch
{
  private static void Prefix(Enemy __instance, out Dictionary<StatusEffectType, int> __state)
  {
    __state = new Dictionary<StatusEffectType, int>();

    foreach (StatusEffect effect in __instance.StatusEffects)
    {
      if (StatusEffectRuntime.TryGet(effect.EffectType, out _))
      {
        __state[effect.EffectType] = effect.Intensity;
      }
    }
  }

  private static void Postfix(Enemy __instance, Dictionary<StatusEffectType, int>? __state)
  {
    if (__state == null)
    {
      return;
    }

    foreach (KeyValuePair<StatusEffectType, int> pair in __state)
    {
      if (!StatusEffectRuntime.TryGet(pair.Key, out CustomStatusEffect effect))
      {
        continue;
      }

      if (!effect.CanApplyToEnemy)
      {
        continue;
      }

      int currentIntensity = __instance.GetEffectIntensity(pair.Key);

      StatusEffect currentEffect = new StatusEffect(pair.Key, currentIntensity);

      StatusEffectContext context = StatusEffectContext.ForEnemy(
        __instance,
        currentEffect,
        null,
        pair.Value
      );

      if (context.IsRemoved)
      {
        effect.OnRemoved(context);
        continue;
      }

      effect.OnTurnResolved(context);

      if (context.Intensity != context.PreviousIntensity)
      {
        effect.OnIntensityChanged(context);
      }
    }
  }
}