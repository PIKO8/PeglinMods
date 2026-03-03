using Battle;
using Battle.Enemies;
using HarmonyLib;
using Relics;
using TestLibMod.Relic;

namespace TestLibMod.Pathes;

[HarmonyPatch(typeof(BattleController))]
public class BattleControllerPatch
{
  [HarmonyPostfix]
  [HarmonyPatch("HandleCoinCollected")]
  public static void HandleCoinCollectedPostfix(BattleController __instance, RelicManager ____relicManager)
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
    }
  }
}