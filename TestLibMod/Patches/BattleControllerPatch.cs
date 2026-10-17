using Battle;
using Battle.Enemies;
using Battle.StatusEffects;
using HarmonyLib;
using Relics;
using TestLibMod.Index;
using TestLibMod.Relic;

namespace TestLibMod.Patches;

[HarmonyPatch(typeof(BattleController))]
public class BattleControllerPatch
{
  [HarmonyPostfix]
  [HarmonyPatch("HandleCoinCollected")]
  public static void HandleCoinCollectedPostfix(
    BattleController __instance,
    RelicManager ____relicManager,
    TargetingManager ____targetingManager,
    PlayerStatusEffectController ____playerStatusEffectController
  )
  {
    if (BattleController.CurrentBattleState != BattleController.BattleState.NAVIGATION)
    {
      // TestLibMod.Logger.LogInfo("CoinCollected");
      if (____relicManager.AttemptUseRelic(TestRelicEffect.CollectingGoldCausesDamage))
      {
        // TestLibMod.Logger.LogInfo("CoinCollected - Relic used");
        Enemy.OnAllEnemiesDamaged?.Invoke(TestRelicEffect.CollectingGoldCausesDamage.Data,
          Enemy.EnemyDamageSource.Unspecified);
      }

      if (____relicManager.AttemptUseRelic(TestRelicEffect.WeakeningGold) && ____targetingManager.currentTarget)
      {
        ____targetingManager.currentTarget.ApplyStatusEffect(
          new StatusEffect(
            UnityEngine.Random.Range(0f, 1f) > 0.5f ? ModStatusEffects.DebuffStrength.Type : StatusEffectType.Strength,
            TestRelicEffect.WeakeningGold.Data
          ),
          StatusEffectSource.PLAYER
        );
      }

      if (____relicManager.AttemptUseRelic(TestRelicEffect.WeakeningGreed))
      {
        ____playerStatusEffectController.ApplyStatusEffect(
          new StatusEffect(ModStatusEffects.DebuffStrength.Type, 1), 
          StatusEffectSource.PLAYER
        );
      }
    }
  }
}