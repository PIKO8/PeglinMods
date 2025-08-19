using Battle;
using ContentLib.Api;
using HarmonyLib;

namespace ContentLib.Patches;

[HarmonyPatch(typeof(BattleController))]
public static class BattleControllerPatch
{
  
  [HarmonyPostfix]
  [HarmonyPatch("OnEnable")]
  public static void OnEnable(BattleController __instance)
  {
    ContentApi.InvokeBattleControllerEnable(__instance);
  }

  [HarmonyPostfix]
  [HarmonyPatch("OnDisable")]
  public static void OnDisable()
  {
    ContentApi.InvokeBattleControllerDisable();
  }
  
}