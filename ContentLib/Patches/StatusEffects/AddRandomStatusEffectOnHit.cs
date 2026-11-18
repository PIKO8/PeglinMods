using Battle.Attacks.AttackBehaviours;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using Relics;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(AddRandomStatusEffectOnHit), nameof(AddRandomStatusEffectOnHit.AffectEnemy))]
internal static class AddRandomStatusEffectOnHitPatch
{
  private static bool Prefix(Enemy enemy, RelicManager rm, int critCount)
  {
    if (rm != null)
    {
      rm.AttemptUseRelic(RelicEffect.RANDOM_STATUS_EFFECT_ON_HIT);
    }

    if (!RandomEnemyStatusPool.TryChoose(enemy, out StatusEffectType type, out int intensity))
    {
      return false;
    }

    enemy.ApplyStatusEffect(
      new StatusEffect(type, intensity),
      StatusEffectSource.PLAYER,
      true,
      false
    );

    return false;
  }
}