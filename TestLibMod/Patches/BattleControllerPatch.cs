using Battle;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api;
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
    // RelicManager ____relicManager,
    TargetingManager ____targetingManager,
    PlayerStatusEffectController ____playerStatusEffectController
  )
  {
    if (BattleController.CurrentBattleState != BattleController.BattleState.NAVIGATION)
    {
      // TestLibMod.Logger.LogInfo("CoinCollected");
      if (CustomRelicManager.Instance.AttemptUseRelic(ModRelics.SharpCoin))
      {
        // TestLibMod.Logger.LogInfo("CoinCollected - Relic used");
        Enemy.OnAllEnemiesDamaged?.Invoke(ModRelics.SharpCoin.Relic.Data,
          Enemy.EnemyDamageSource.Unspecified);
      }

      if (CustomRelicManager.Instance.AttemptUseRelic(ModRelics.WeakeningGold) && ____targetingManager.currentTarget != null)
      {
        ____targetingManager.currentTarget.ApplyStatusEffect(
          new StatusEffect(
            UnityEngine.Random.Range(0f, 1f) > 0.5f ? ModStatusEffects.DebuffStrength.Type : StatusEffectType.Strength,
            ModRelics.WeakeningGold.Relic.Data
          ),
          StatusEffectSource.PLAYER
        );
      }

      if (CustomRelicManager.Instance.AttemptUseRelic(ModRelics.WeakeningGreed))
      {
        ____playerStatusEffectController.ApplyStatusEffect(
          new StatusEffect(ModStatusEffects.DebuffStrength.Type, 1), 
          StatusEffectSource.PLAYER
        );
      }
    }
  }
}