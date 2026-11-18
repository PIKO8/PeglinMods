using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(Enemy), nameof(Enemy.ReduceEffectIntensity))]
internal static class EnemyReduceEffectIntensityPatch
{
  private static void Prefix(Enemy __instance, StatusEffectType type, int reduction, ref int __state)
  {
    __state = __instance.GetEffectIntensity(type);
  }

  private static void Postfix(Enemy __instance, StatusEffectType type, int reduction, int __state)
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
      return;
    }

    if (context.Intensity != context.PreviousIntensity)
    {
      effect.OnIntensityChanged(context);
    }
  }
}