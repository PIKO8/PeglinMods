using System.Collections.Generic;
using Battle.Enemies;
using Battle.StatusEffects;
using HarmonyLib;
using TestLibMod.Index;

namespace TestLibMod.Patches;

[HarmonyPatch(typeof(Enemy))]
internal static class EnemyPatch
{
  [HarmonyPatch(nameof(Enemy.GetDamageBuff))]
  [HarmonyPostfix]
  public static void GetDamageBuffPostfix(ref float __result, List<StatusEffect> ____statusEffects)
  {
    foreach (var effect in ____statusEffects)
    {
      if (effect.EffectType != ModStatusEffects.DebuffStrength.Type) continue;
      __result -= effect.Intensity;
      return;
    }
  }
}