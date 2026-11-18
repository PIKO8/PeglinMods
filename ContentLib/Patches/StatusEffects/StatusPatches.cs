using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using Relics;
using UnityEngine;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(StatusEffect), nameof(StatusEffect.GetMaxIntensityForEffect))]
internal static class GetMaxIntensityForEffectPatch
{
  private static void Postfix(StatusEffectType effectType, RelicManager relicManager, ref int __result)
  {
    if (!StatusEffectRuntime.TryGet(effectType, out CustomStatusEffect effect))
    {
      return;
    }

    __result = effect.GetMaxIntensity(relicManager);
  }
}

[HarmonyPatch(typeof(StatusEffect), nameof(StatusEffect.IsStatusEffectBuff))]
internal static class IsStatusEffectBuffPatch
{
  private static void Postfix(StatusEffectType effectType, ref bool __result)
  {
    if (!StatusEffectRuntime.TryGet(effectType, out CustomStatusEffect effect))
    {
      return;
    }

    __result = effect.IsBuffEffect();
  }
}

[HarmonyPatch(typeof(StatusEffect), nameof(StatusEffect.IsStatusEffectDebuff))]
internal static class IsStatusEffectDebuffPatch
{
  private static void Postfix(StatusEffectType effectType, ref bool __result)
  {
    if (!StatusEffectRuntime.TryGet(effectType, out CustomStatusEffect effect))
    {
      return;
    }

    __result = effect.IsDebuffEffect();
  }
}

[HarmonyPatch(typeof(StatusEffect), nameof(StatusEffect.IsStatusEffectPerishable))]
internal static class IsStatusEffectPerishablePatch
{
  private static void Postfix(StatusEffectType effectType, ref bool __result)
  {
    if (!StatusEffectRuntime.TryGet(effectType, out CustomStatusEffect effect))
    {
      return;
    }

    __result = effect.IsPerishableEffect();
  }
}

[HarmonyPatch(typeof(StatusEffect), nameof(StatusEffect.IsStatusEffectEphemeral))]
internal static class IsStatusEffectEphemeralPatch
{
  private static void Postfix(StatusEffectType effectType, ref bool __result)
  {
    if (!StatusEffectRuntime.TryGet(effectType, out CustomStatusEffect effect))
    {
      return;
    }

    __result = effect.IsEphemeralEffect();
  }
}

[HarmonyPatch(typeof(StatusEffectData), nameof(StatusEffectData.GetStatusEffectIcon))]
internal static class GetStatusEffectIconPatch
{
  private static void Postfix(StatusEffectType type, ref Sprite __result)
  {
    if (!StatusEffectRuntime.TryGet(type, out CustomStatusEffect effect))
    {
      return;
    }

    Sprite? sprite = effect.GetIcon();

    if (sprite != null)
    {
      __result = sprite;
    }
  }
}

[HarmonyPatch(typeof(StatusEffectData), nameof(StatusEffectData.GetStatusEffectName))]
internal static class GetStatusEffectNamePatch
{
  private static void Postfix(StatusEffectType type, ref string __result)
  {
    if (!StatusEffectRuntime.TryGet(type, out CustomStatusEffect effect))
    {
      return;
    }

    string? key = effect.GetNameKey();

    if (!string.IsNullOrWhiteSpace(key))
    {
      __result = key;
    }
  }
}

[HarmonyPatch(typeof(StatusEffectData), nameof(StatusEffectData.GetStatusEffectDescOnPlayer))]
internal static class GetStatusEffectDescOnPlayerPatch
{
  private static void Postfix(StatusEffectType type, ref string __result)
  {
    if (!StatusEffectRuntime.TryGet(type, out CustomStatusEffect effect))
    {
      return;
    }

    string? key = effect.GetPlayerDescriptionKey();

    if (!string.IsNullOrWhiteSpace(key))
    {
      __result = key;
    }
  }
}

[HarmonyPatch(typeof(StatusEffectData), nameof(StatusEffectData.GetStatusEffectDescOnEnemy))]
internal static class GetStatusEffectDescOnEnemyPatch
{
  private static void Postfix(StatusEffectType type, ref string __result)
  {
    if (!StatusEffectRuntime.TryGet(type, out CustomStatusEffect effect))
    {
      return;
    }

    string? key = effect.GetEnemyDescriptionKey();

    if (!string.IsNullOrWhiteSpace(key))
    {
      __result = key;
    }
  }
}