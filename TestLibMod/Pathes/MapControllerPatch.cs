using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using ContentLib.Api;
using HarmonyLib;
using Map;
using Relics;
using TestLibMod.Relic;
using UnityEngine;
using Worldmap;

namespace TestLibMod.Pathes;

[HarmonyPatch(typeof(MapController))]
public static class MapControllerPatch
{
  private static bool PatchCondition()
  {
    return ContentApi.RelicManager.RelicEffectActive(TestRelicEffect.OnlyBosses);
  }

  private static void PatchExecute(List<MapNode> nodes)
  {
    foreach (var mapNode in nodes)
    {
      mapNode.RoomType = RoomType.BOSS;
      mapNode.GenerateIcon();
    }
  }

  [HarmonyTranspiler]
  [HarmonyPatch("Start")]
  static IEnumerable<CodeInstruction> StartTranspiler(IEnumerable<CodeInstruction> instructions)
  {
    var codes = new List<CodeInstruction>(instructions);

    // Ищем место: if (this._relicManager.AttemptUseRelic(RelicEffect.ONLY_MINIBOSSES))
    int patchPos = -1;
    for (int i = 0; i < codes.Count - 4; i++)
    {
      if (codes[i].opcode == OpCodes.Ldarg_0 &&
          codes[i + 1].opcode == OpCodes.Ldfld && (codes[i + 1].operand as FieldInfo)?.Name == "_relicManager" &&
          codes[i + 2].opcode == OpCodes.Ldc_I4 && (int)codes[i + 2].operand == (int)RelicEffect.ONLY_MINIBOSSES &&
          codes[i + 3].opcode == OpCodes.Callvirt)
      {
        patchPos = i + 4; // После callvirt AttemptUseRelic
        break;
      }
    }

    if (patchPos == -1)
    {
      Debug.LogError("Не найдена проверка ONLY_MINIBOSSES!");
      return instructions;
    }

    // Ищем конец оригинального if-блока (после закрывающей скобки)
    int endOfOriginalIf = -1;
    for (int i = patchPos; i < codes.Count; i++)
    {
      if (codes[i].opcode == OpCodes.Nop || codes[i].opcode == OpCodes.Ldarg_0)
      {
        endOfOriginalIf = i;
        break;
      }
    }

    if (endOfOriginalIf == -1)
    {
      Debug.LogError("Не найден конец оригинального if-блока!");
      return instructions;
    }

    // Создаем метку для перехода (если наше условие не сработает)
    var skipLabel = new Label();
    codes[endOfOriginalIf].labels.Add(skipLabel);

    // Подготавливаем IL-код для вставки:
    var newInstructions = new List<CodeInstruction>
    {
      // if (!PatchCondition()) goto skipLabel;
      new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(MapControllerPatch), nameof(PatchCondition))),
      new CodeInstruction(OpCodes.Brfalse, skipLabel),

      // PatchExecute(this._nodes);
      new CodeInstruction(OpCodes.Ldarg_0),
      new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(MapController), "_nodes")),
      new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(MapControllerPatch), nameof(PatchExecute)))
    };

    // Вставляем код сразу после оригинального if-блока
    codes.InsertRange(endOfOriginalIf, newInstructions);

    return codes;
  }
}