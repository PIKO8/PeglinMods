using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx.Logging;
using ContentLib.Custom.Relic;
using HarmonyLib;
using Relics;

namespace ContentLib.Patches.Relic;

[HarmonyPatch(typeof(RelicUI))]
public static class RelicUIPatch
{
  [HarmonyPatch("UpdateRelicCountdown")]
  [HarmonyPrefix]
  public static bool UpdateRelicCountdownPatch(Dictionary<RelicEffect, RelicIcon> ___icons, Relics.Relic relic,
    int countdown)
  {
    if (relic is ModRelic modRelic && countdown == -1)
    {
      if (___icons.TryGetValue(modRelic.effect, out var icon))
      {
        icon.ResetCountdownText();
      }

      return false;
    }

    return true;
  }

  [HarmonyPatch("UseRelic")]
  [HarmonyTranspiler]
  // ReSharper disable once InconsistentNaming
  static IEnumerable<CodeInstruction> UseRelicTranspiler(IEnumerable<CodeInstruction> instructions,
    ILGenerator generator)
  {
    var codes = new List<CodeInstruction>(instructions);

    for (int i = 0; i < codes.Count; i++)
    {
      // Find the start of the countdown check sequence: ldsfld RelicManager::relicCountdownValues
      if (codes[i].opcode == OpCodes.Ldsfld && codes[i].operand.ToString().Contains("relicCountdownValues"))
      {
        // Ensure the sequence has enough instructions
        if (i + 5 >= codes.Count) continue;

        // Original sequence:
        // i  : ldsfld
        // i+1: ldarg.1
        // i+2: ldfld
        // i+3: callvirt ContainsKey
        // i+4: brfalse.s END_BLOCK
        // i+5: ... body ...

        // Get the original branch target for the false condition
        var endBlockLabel = codes[i + 4].operand;

        // Create a new label for the start of the body if the first condition is true
        var doResetLabel = generator.DefineLabel();

        // Attach the new label to the first instruction of the body
        codes[i + 5].labels.Add(doResetLabel);

        var newInstructions = new List<CodeInstruction>
        {
          // Check: relic is ContentLib.Custom.Relic.ModRelic
          new CodeInstruction(OpCodes.Ldarg_1),
          new CodeInstruction(OpCodes.Isinst, typeof(ModRelic)),
          new CodeInstruction(OpCodes.Ldnull),
          new CodeInstruction(OpCodes.Cgt_Un),
          new CodeInstruction(OpCodes.Brtrue_S, doResetLabel),

          // Check: RelicManager.relicCountdownValues.ContainsKey(relic.effect)
          codes[i], // ldsfld
          codes[i + 1], // ldarg.1
          codes[i + 2], // ldfld
          codes[i + 3], // callvirt ContainsKey
          new CodeInstruction(OpCodes.Brfalse_S, endBlockLabel)
        };

        // Remove the original 5 instructions
        codes.RemoveRange(i, 5);

        // Insert the new sequence
        codes.InsertRange(i, newInstructions);

        break;
      }
    }

    return codes;
  }
}