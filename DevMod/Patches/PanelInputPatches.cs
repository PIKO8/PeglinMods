using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using PeglinUI;
using UnityEngine.EventSystems;

namespace DevMod.Patches;

[HarmonyPatch]
internal static class BattleInputPatch
{
  private static IEnumerable<MethodBase> TargetMethods()
  {
    yield return AccessTools.PropertyGetter(typeof(GameBlockingWindow), nameof(GameBlockingWindow.windowOpen));
    yield return AccessTools.PropertyGetter(typeof(GameBlockingWindow), nameof(GameBlockingWindow.wasOpenThisFrame));
  }

  private static void Postfix(ref bool __result)
  {
    __result |= DevModMono.BlocksGameInput;
  }
}

[HarmonyPatch(typeof(EventSystem), nameof(EventSystem.RaycastAll))]
internal static class PointerInputPatch
{
  private static void Postfix(List<RaycastResult> raycastResults)
  {
    if (DevModMono.BlocksGameInput)
      raycastResults.Clear();
  }
}
