using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx.Logging;
using ContentLib.Api;
using HarmonyLib;
using Map;
using Relics;
using TestLibMod.Relic;
using UnityEngine;
using Worldmap;

namespace TestLibMod.Patches;
/*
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

  private static ManualLogSource Logger = TestLibMod.Logger;

  static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
  {
    var codes = new List<CodeInstruction>(instructions);
    // Поиск целевой последовательности инструкций для конфигурации 0
    int startPos0 = -1;
    const int len0 = 4;
    // Поиск последовательности из 4 инструкций
    for (int i = 0; i < codes.Count - len0; i++)
    {
      if (
        // Проверка 0 - на this.
        codes[i].opcode == OpCodes.Ldarg_0 &&
        // Проверка 1 - на поле `_relicManager`.
        codes[i + 1].opcode == OpCodes.Ldfld && (codes[i + 1].operand as FieldInfo)?.Name == "_relicManager" &&
        // Проверка 2 - на константу `(int)RelicEffect.ONLY_MINIBOSSES`.
        codes[i + 2].opcode == OpCodes.Ldc_I4 && (int)codes[i + 2].operand == (int)RelicEffect.ONLY_MINIBOSSES &&
        // Проверка 3 - на код `OpCodes.Callvirt`.
        codes[i + 3].opcode == OpCodes.Callvirt
      )
      {
        startPos0 = i;
        break;
      }
    }
    if (startPos0 == -1) {
      Logger.LogError("Не удалось найти целевую последовательность для конфигурации 0");
      return codes;
    }
    // Вставка после 0
    var newCodes0 = new List<CodeInstruction>();
    newCodes0.Add(new CodeInstruction(OpCodes.Ldarg_0));
    newCodes0.Add(new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(MapController), "_nodes")));
#pragma warning disable CS8519 // Pattern always matches by design
    // ReSharper disable once ConditionIsAlwaysTrueOrFalse
    newCodes0.Add(new CodeInstruction((int)RelicEffect.ONLY_MINIBOSSES is >= -128 and <= 127 ? OpCodes.Ldc_I4_S : OpCodes.Ldc_I4, (int)RelicEffect.ONLY_MINIBOSSES));
#pragma warning restore CS8519
    newCodes0.Add(new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(MapControllerPatch), "Replace")));
    codes.InsertRange(startPos0 + len0, newCodes0);
    // Конфигурация 0 завершена
    return codes;
  }

}
*/
//
// [HarmonyPatch(typeof(MapController))]
// public class MapControllerPatch
// {
//   private static readonly ManualLogSource Logger = TestLibMod.Logger;
//
//   public static string TranslationCapture(string original, string mapNameLocKey, MapController __instance)
//   {
//     throw new NotImplementedException();
//   }
//
//   [HarmonyTranspiler]
//   [HarmonyPatch("Start")]
//   static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
//   {
//     var codes = new List<CodeInstruction>(instructions);
//     // Поиск целевой последовательности инструкций для конфигурации 0
//     int startPos0 = -1;
//     const int len0 = 4;
//     // Поиск последовательности из 4 инструкций
//     for (int i = 0; i < codes.Count - len0; i++)
//     {
//       if (
//         // Проверка 0 - на this.
//         codes[i].opcode == OpCodes.Ldarg_0 &&
//         // Проверка 1 - на поле `_relicManager`.
//         codes[i + 1].opcode == OpCodes.Ldfld && (codes[i + 1].operand as FieldInfo)?.Name == "_relicManager" &&
//         // Проверка 2 - на константу `(int)RelicEffect.ONLY_MINIBOSSES`.
//         codes[i + 2].opcode == OpCodes.Ldc_I4 && (int)codes[i + 2].operand == (int)RelicEffect.ONLY_MINIBOSSES &&
//         // Проверка 3 - на код `OpCodes.Callvirt`.
//         codes[i + 3].opcode == OpCodes.Callvirt
//       )
//       {
//         startPos0 = i;
//         break;
//       }
//     }
//
//     if (startPos0 == -1)
//     {
//       Logger.LogError("Не удалось найти целевую последовательность для конфигурации 0");
//       return codes;
//     }
//
//     // Вставка после найденной позиции для конфигурации 0
//     var newCodes0 = new List<CodeInstruction>();
//     newCodes0.Add(new CodeInstruction(OpCodes.Ldarg_0));
//     newCodes0.Add(new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(MapController), "_nodes")));
//     newCodes0.Add(new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(MapControllerPatch), "Replace")));
//     codes.InsertRange(startPos0 + len0, newCodes0);
//     // Конфигурация 0 завершена
//     return codes;
//   }
//
//   public static void Replace(List<MapNode> nodes)
//   {
//     // TODO
//     Logger.LogInfo("MapController#Replace");
//   }
//
//   [HarmonyTranspiler]
//   [HarmonyPatch("Awake")]
//   static IEnumerable<CodeInstruction> TestTranspiler(IEnumerable<CodeInstruction> instructions)
//   {
//     var codes = new List<CodeInstruction>(instructions);
//     // Поиск целевой последовательности инструкций для конфигурации 0
//     int startPos0 = -1;
//     const int len0 = 1;
//     // Поиск последовательности из 1 инструкций
//     for (int i = 0; i < codes.Count - len0; i++)
//     {
//       if (
//         // Проверка 0 - на статический метод `LocalizationManager.GetTranslation`.
//         codes[i].opcode == OpCodes.Call && codes[i].operand is MethodInfo methodInfo0 &&
//         methodInfo0.Name == "GetTranslation" && methodInfo0.DeclaringType?.Name == "LocalizationManager" &&
//         methodInfo0.IsStatic
//       )
//       {
//         startPos0 = i;
//         break;
//       }
//     }
//
//     if (startPos0 == -1)
//     {
//       Logger.LogError("Не удалось найти целевую последовательность для конфигурации 0");
//       return codes;
//     }
//
//     // Вставка после найденной позиции для конфигурации 0
//     var newCodes0 = new List<CodeInstruction>();
//     newCodes0.Add(new CodeInstruction(OpCodes.Ldarg_0));
//     newCodes0.Add(new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(MapController), "mapNameLocKey")));
//     newCodes0.Add(new CodeInstruction(OpCodes.Ldarg_0));
//     newCodes0.Add(new CodeInstruction(OpCodes.Call,
//       AccessTools.Method(typeof(MapControllerPatch), "TranslationCapture")));
//     codes.InsertRange(startPos0 + len0, newCodes0);
//     // Конфигурация 0 завершена
//     return codes;
//   }
// }