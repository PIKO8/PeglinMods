using ContentLib.Api.Relics;
using ContentLib.Api.Relics.Countdown;
using HarmonyLib;
using Relics;

namespace ContentLib.Patches.Relic;

[HarmonyPatch(typeof(RelicManager))]
public static class RelicManagerPatch
{
  [HarmonyPatch(nameof(RelicManager.SaveRelicData))]
  [HarmonyPostfix]
  public static void SaveRelicData() => CustomRelicManager.Instance.Save();
  
  [HarmonyPatch(nameof(RelicManager.LoadRelicData))]
  [HarmonyPostfix]
  public static void LoadRelicData() => CustomRelicManager.Instance.Load();
  
  [HarmonyPatch(nameof(RelicManager.ResetPerShotRelics))]
  [HarmonyPostfix]
  public static void ResetPerShotRelics() => CustomRelicManager.Instance.ResetDrivers(RelicCountdownResetScope.Shot);
  
  [HarmonyPatch(nameof(RelicManager.ResetBattleRelics))]
  [HarmonyPostfix]
  public static void ResetBattleRelics() => CustomRelicManager.Instance.ResetDrivers(RelicCountdownResetScope.Battle);
  
  [HarmonyPatch(nameof(RelicManager.Reset))]
  [HarmonyPostfix]
  public static void Reset() => CustomRelicManager.Instance.OnReset();
}