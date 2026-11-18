using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Battle.Attacks;
using Battle.Enemies;
using Battle.StatusEffects;
using HarmonyLib;

namespace MoreStatusEffects;

public static class Patches
{
  [HarmonyPatch(typeof(Enemy), nameof(Enemy.GetDamageBuff))]
  // ReSharper disable once InconsistentNaming
  internal static class Enemy_GetDamageBuff_Patch
  {
    public static void Postfix(ref float __result, List<StatusEffect> ____statusEffects)
    {
      foreach (var effect in ____statusEffects)
      {
        if (effect.EffectType != MoreStatusEffects.DebuffStrength.Type) continue;
        __result -= effect.Intensity;
        return;
      }
    }
  }

  [HarmonyPatch(typeof(Attack))]
  public static class AttackPatchStatusEffect
  {
    private static readonly MethodInfo EffectStrengthMethod =
      AccessTools.Method(
        typeof(PlayerStatusEffectController),
        nameof(PlayerStatusEffectController.EffectStrength),
        new[] { typeof(StatusEffectType) }
      );

    private static readonly FieldInfo PlayerStatusEffectControllerField =
      AccessTools.Field(typeof(Attack), "_playerStatusEffectController");

    private static readonly MethodInfo StrengthBonusMethod =
      AccessTools.Method(typeof(AttackPatchStatusEffect), nameof(GetAdditionalStrengthDamage));

    private static readonly MethodInfo FinesseBonusMethod =
      AccessTools.Method(typeof(AttackPatchStatusEffect), nameof(GetAdditionalFinesseDamage));

    public static int GetAdditionalStrengthDamage(PlayerStatusEffectController controller)
    {
      if (controller == null)
      {
        return 0;
      }

      return -(controller.EffectStrength(MoreStatusEffects.DebuffStrength.Type) +
               controller.EffectStrength(MoreStatusEffects.DebuffBalance.Type));
    }

    public static int GetAdditionalFinesseDamage(PlayerStatusEffectController controller)
    {
      if (controller == null)
      {
        return 0;
      }

      return -(controller.EffectStrength(MoreStatusEffects.DebuffCrit.Type) +
               controller.EffectStrength(MoreStatusEffects.DebuffBalance.Type));
    }

    [HarmonyPatch(nameof(Attack.GetModifiedDamagePerPeg))]
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> GetModifiedDamagePerPegTranspiler(
      IEnumerable<CodeInstruction> instructions)
    {
      if (EffectStrengthMethod == null ||
          PlayerStatusEffectControllerField == null ||
          StrengthBonusMethod == null ||
          FinesseBonusMethod == null)
      {
        return instructions;
      }

      List<CodeInstruction> codes = instructions.ToList();
      List<Insertion> insertions = new List<Insertion>();

      for (int i = 0; i < codes.Count; i++)
      {
        if (!IsCallToEffectStrength(codes[i]))
        {
          continue;
        }

        int statusValue = GetNearbyLdcI4Value(codes, i, 5);

        if (statusValue != (int)StatusEffectType.Strength &&
            statusValue != (int)StatusEffectType.Finesse)
        {
          continue;
        }

        int stlocIndex = FindNextStloc(codes, i + 1, 30);

        if (stlocIndex < 0)
        {
          continue;
        }

        insertions.Add(new Insertion
        {
          Index = stlocIndex,
          IsStrength = statusValue == (int)StatusEffectType.Strength
        });
      }

      foreach (Insertion insertion in insertions.OrderByDescending(x => x.Index))
      {
        CodeInstruction stloc = codes[insertion.Index];

        MethodInfo targetMethod = insertion.IsStrength
          ? StrengthBonusMethod
          : FinesseBonusMethod;

        List<CodeInstruction> newInstructions = new List<CodeInstruction>
        {
          CreateLoadLocal(stloc),

          new CodeInstruction(OpCodes.Ldarg_0),
          new CodeInstruction(OpCodes.Ldfld, PlayerStatusEffectControllerField),

          new CodeInstruction(OpCodes.Call, targetMethod),

          new CodeInstruction(OpCodes.Add),

          CreateStoreLocal(stloc)
        };

        codes.InsertRange(insertion.Index + 1, newInstructions);
      }

      return codes;
    }

    private sealed class Insertion
    {
      public int Index;
      public bool IsStrength;
    }

    private static bool IsCallToEffectStrength(CodeInstruction instruction)
    {
      if (instruction.opcode != OpCodes.Call && instruction.opcode != OpCodes.Callvirt)
      {
        return false;
      }

      if (instruction.operand is not MethodBase method)
      {
        return false;
      }

      return method.DeclaringType == typeof(PlayerStatusEffectController) &&
             method.Name == nameof(PlayerStatusEffectController.EffectStrength);
    }

    private static int GetNearbyLdcI4Value(List<CodeInstruction> codes, int callIndex, int maxDistance)
    {
      int minIndex = Math.Max(0, callIndex - maxDistance);

      for (int i = callIndex - 1; i >= minIndex; i--)
      {
        int value = GetLdcI4Value(codes[i]);

        if (value != int.MinValue)
        {
          return value;
        }
      }

      return int.MinValue;
    }

    private static int GetLdcI4Value(CodeInstruction instruction)
    {
      if (instruction.opcode == OpCodes.Ldc_I4)
      {
        return Convert.ToInt32(instruction.operand);
      }

      if (instruction.opcode == OpCodes.Ldc_I4_S)
      {
        return Convert.ToInt32(instruction.operand);
      }

      if (instruction.opcode == OpCodes.Ldc_I4_0)
      {
        return 0;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_1)
      {
        return 1;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_2)
      {
        return 2;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_3)
      {
        return 3;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_4)
      {
        return 4;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_5)
      {
        return 5;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_6)
      {
        return 6;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_7)
      {
        return 7;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_8)
      {
        return 8;
      }

      if (instruction.opcode == OpCodes.Ldc_I4_M1)
      {
        return -1;
      }

      return int.MinValue;
    }

    private static int FindNextStloc(List<CodeInstruction> codes, int startIndex, int maxDistance)
    {
      int maxIndex = Math.Min(codes.Count - 1, startIndex + maxDistance);

      for (int i = startIndex; i <= maxIndex; i++)
      {
        if (IsStloc(codes[i]))
        {
          return i;
        }
      }

      return -1;
    }

    private static bool IsStloc(CodeInstruction instruction)
    {
      return instruction.opcode == OpCodes.Stloc ||
             instruction.opcode == OpCodes.Stloc_S ||
             instruction.opcode == OpCodes.Stloc_0 ||
             instruction.opcode == OpCodes.Stloc_1 ||
             instruction.opcode == OpCodes.Stloc_2 ||
             instruction.opcode == OpCodes.Stloc_3;
    }

    private static CodeInstruction CreateLoadLocal(CodeInstruction stloc)
    {
      if (stloc.opcode == OpCodes.Stloc_0)
      {
        return new CodeInstruction(OpCodes.Ldloc_0);
      }

      if (stloc.opcode == OpCodes.Stloc_1)
      {
        return new CodeInstruction(OpCodes.Ldloc_1);
      }

      if (stloc.opcode == OpCodes.Stloc_2)
      {
        return new CodeInstruction(OpCodes.Ldloc_2);
      }

      if (stloc.opcode == OpCodes.Stloc_3)
      {
        return new CodeInstruction(OpCodes.Ldloc_3);
      }

      if (stloc.opcode == OpCodes.Stloc_S)
      {
        return new CodeInstruction(OpCodes.Ldloc_S, stloc.operand);
      }

      if (stloc.opcode == OpCodes.Stloc)
      {
        return new CodeInstruction(OpCodes.Ldloc, stloc.operand);
      }

      throw new InvalidOperationException("Unsupported stloc instruction.");
    }

    private static CodeInstruction CreateStoreLocal(CodeInstruction stloc)
    {
      if (stloc.opcode == OpCodes.Stloc_0 ||
          stloc.opcode == OpCodes.Stloc_1 ||
          stloc.opcode == OpCodes.Stloc_2 ||
          stloc.opcode == OpCodes.Stloc_3 ||
          stloc.opcode == OpCodes.Stloc_S ||
          stloc.opcode == OpCodes.Stloc)
      {
        return new CodeInstruction(stloc.opcode, stloc.operand);
      }

      throw new InvalidOperationException("Unsupported stloc instruction.");
    }
  }
}