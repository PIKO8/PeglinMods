using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Battle.StatusEffects;
using HarmonyLib;
using Stats;
using ToolBox.Serialization;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch]
internal static class RunStatsSaveDataPatch
{
  [HarmonyPatch(typeof(RunStats.RunStatsSaveData), MethodType.Constructor, typeof(RunStats))]
  [HarmonyTranspiler]
  private static IEnumerable<CodeInstruction> FilterVanillaStatusEffectKeys(IEnumerable<CodeInstruction> instructions)
  {
    var codes = new List<CodeInstruction>(instructions);
    var statsField = typeof(RunStats).GetField(nameof(RunStats.stacksPerStatusEffect));
    var keysGetter = typeof(Dictionary<StatusEffectType, int>)
      .GetProperty(nameof(Dictionary<StatusEffectType, int>.Keys))!.GetMethod;
    var filter = typeof(RunStatsSaveDataPatch).GetMethod(nameof(GetVanillaStatusEffectKeys),
      BindingFlags.NonPublic | BindingFlags.Static);

    for (int i = 1; i < codes.Count; i++)
    {
      if (!codes[i - 1].LoadsField(statsField) || !codes[i].Calls(keysGetter))
        continue;

      codes[i].opcode = OpCodes.Call;
      codes[i].operand = filter;
      return codes;
    }

    ContentLib.Logger.LogWarning("Could not find the status-effect statistics loop in RunStatsSaveData.");
    return codes;
  }

  private static Dictionary<StatusEffectType, int>.KeyCollection GetVanillaStatusEffectKeys(
    Dictionary<StatusEffectType, int> effects)
  {
    // The constructor still reads the counts from the original dictionary.
    var vanilla = new Dictionary<StatusEffectType, int>();
    foreach (var effect in effects)
    {
      if (StatusEffectStatsStorage.IsVanilla(effect.Key))
        vanilla.Add(effect.Key, effect.Value);
    }

    return vanilla.Keys;
  }

  [HarmonyPatch(typeof(RunStats.RunStatsSaveData), MethodType.Constructor, typeof(RunStats))]
  [HarmonyPostfix]
  private static void CaptureStatusEffectStats(RunStats.RunStatsSaveData __instance, RunStats __0) =>
    StatusEffectStatsStorage.Capture(__instance, __0);

  [HarmonyPatch(typeof(RunStats), MethodType.Constructor, typeof(RunStats.RunStatsSaveData))]
  [HarmonyPostfix]
  private static void RestoreStatusEffectStats(RunStats __instance, RunStats.RunStatsSaveData __0) =>
    StatusEffectStatsStorage.Restore(__0, __instance);

  [HarmonyPatch(typeof(DataSerializer), nameof(DataSerializer.SaveFile))]
  [HarmonyPrefix]
  private static void SaveStatusEffectStats(DataSerializer.SaveType __0) => StatusEffectStatsStorage.StageSave(__0);
}
