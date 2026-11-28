using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using Battle;
using Battle.Attacks;
using Battle.Enemies;
using Battle.StatusEffects;
using HarmonyLib;
using UnityEngine;

namespace MoreStatusEffects;

public static class Patches
{
  [HarmonyPatch(typeof(Enemy), nameof(Enemy.GetDamageBuff))]
  // ReSharper disable once InconsistentNaming
  internal static class Enemy_GetDamageBuff_Patch
  {
    public static void Postfix(Enemy __instance, ref float __result)
    {
      if (MoreStatusEffects.Ballrenaline is { } buff)
      {
        __result += __instance.GetEffectIntensity(buff.Type);
      }
      if (MoreStatusEffects.DebuffStrength is { } debuff)
      {
        __result -= __instance.GetEffectIntensity(debuff.Type);
      }
    }
  }

  [HarmonyPatch(typeof(BattleController))]
  internal static class ShotBuffCleanup
  {
    [HarmonyPatch("Update")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> BeforeEnemyTurns(IEnumerable<CodeInstruction> instructions)
    {
      var takeTurns = AccessTools.Method(typeof(EnemyManager), nameof(EnemyManager.TakeTurns));
      var attackedField = AccessTools.Field(typeof(BattleController), "_actuallyAttacked");
      var controllerField = AccessTools.Field(typeof(BattleController), "_playerStatusEffectController");
      var cleanup = AccessTools.Method(typeof(ShotBuffCleanup), nameof(AfterOrbAttack));

      foreach (var instruction in instructions)
      {
        if (instruction.Calls(takeTurns))
        {
          // Consume the buffs before enemies can apply any effects for the next shot.
          var loadBattle = new CodeInstruction(OpCodes.Ldarg_0);
          loadBattle.labels.AddRange(instruction.labels);
          instruction.labels.Clear();
          yield return loadBattle;
          yield return new CodeInstruction(OpCodes.Ldfld, attackedField);
          yield return new CodeInstruction(OpCodes.Ldarg_0);
          yield return new CodeInstruction(OpCodes.Ldfld, controllerField);
          yield return new CodeInstruction(OpCodes.Call, cleanup);
        }
        yield return instruction;
      }
    }

    private static void AfterOrbAttack(bool actuallyAttacked, PlayerStatusEffectController controller)
    {
      if (actuallyAttacked)
      {
        RemoveShotBuffs(controller, afterShot: true);
      }
    }

    [HarmonyPatch(nameof(BattleController.EndBattle))]
    [HarmonyPrefix]
    private static void BeforeBattleEnds(PlayerStatusEffectController ____playerStatusEffectController)
    {
      RemoveShotBuffs(____playerStatusEffectController);
    }

    private static void RemoveShotBuffs(PlayerStatusEffectController controller, bool afterShot = false)
    {
      if (controller == null || MoreStatusEffects.Ballrenaline == null || MoreStatusEffects.Spinrush == null)
      {
        return;
      }

      var ballrenaline = MoreStatusEffects.Ballrenaline.Type;
      var spinrush = MoreStatusEffects.Spinrush.Type;
      int regularBonus = controller.EffectStrength(ballrenaline);
      int criticalBonus = controller.EffectStrength(spinrush);
      if (afterShot)
      {
        int ballrenalineToRemove = regularBonus;
        int spinrushToRemove = criticalBonus;
        ShotBuffs.Modify(BattleController.criticalActive, ref ballrenalineToRemove, ref spinrushToRemove);
        regularBonus = Mathf.Clamp(ballrenalineToRemove, 0, regularBonus);
        criticalBonus = Mathf.Clamp(spinrushToRemove, 0, criticalBonus);
      }
      if (regularBonus > 0)
      {
        controller.RemoveStatusEffectIntensity(ballrenaline, regularBonus);
      }
      if (criticalBonus > 0)
      {
        controller.RemoveStatusEffectIntensity(spinrush, criticalBonus);
      }
      if (regularBonus > 0 || criticalBonus > 0)
      {
        PlayerStatusEffectController.BroadcastStatusEffectsModified?.Invoke();
      }
    }
  }

  [HarmonyPatch(typeof(BattleController), "DamageEnemyWithBomb")]
  internal static class BombDamagePatch
  {
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
      var damageMethod = AccessTools.Method(typeof(Enemy), nameof(Enemy.Damage));
      var bombDamageMethod = AccessTools.Method(typeof(BombDamagePatch), nameof(DamageWithExplosiballity));
      foreach (var instruction in instructions)
      {
        // The game damages the target and its shield in separate calls.
        if (instruction.Calls(damageMethod))
        {
          instruction.opcode = OpCodes.Call;
          instruction.operand = bombDamageMethod;
        }
        yield return instruction;
      }
    }

    private static void DamageWithExplosiballity(Enemy enemy, long damage, bool screenshake, float audioScale,
      float damageMod, bool unblockable, Enemy.EnemyDamageSource damageSource, bool sourceIsPlayer, bool dealMaxHPDamage)
    {
      int bonus = MoreStatusEffects.Explosiballity == null
        ? 0
        : enemy.GetEffectIntensity(MoreStatusEffects.Explosiballity.Type);
      if (bonus > 0)
      {
        // Apply the target's bomb multiplier before adding the flat bonus for this hit.
        long boostedDamage = (long)((float)damage * damageMod) + bonus;
        enemy.Damage(boostedDamage, screenshake, audioScale, 1f, unblockable, damageSource, sourceIsPlayer, dealMaxHPDamage);
        return;
      }
      enemy.Damage(damage, screenshake, audioScale, damageMod, unblockable, damageSource, sourceIsPlayer, dealMaxHPDamage);
    }
  }

  [HarmonyPatch(typeof(Attack))]
  public static class AttackPatchStatusEffect
  {
    private static readonly MethodInfo EffectStrengthMethod =
      AccessTools.Method(
        typeof(PlayerStatusEffectController),
        nameof(PlayerStatusEffectController.EffectStrength),
        [typeof(StatusEffectType)]
      );

    private static readonly FieldInfo PlayerStatusEffectControllerField =
      AccessTools.Field(typeof(Attack), "_playerStatusEffectController");

    private static readonly MethodInfo StrengthBonusMethod =
      AccessTools.Method(typeof(AttackPatchStatusEffect), nameof(GetAdditionalStrengthDamage));

    private static readonly MethodInfo FinesseBonusMethod =
      AccessTools.Method(typeof(AttackPatchStatusEffect), nameof(GetAdditionalFinesseDamage));

    private static int GetShotDamageBonus(PlayerStatusEffectController controller, bool critical)
    {
      var effect = critical ? MoreStatusEffects.Spinrush : MoreStatusEffects.Ballrenaline;
      return controller != null && effect != null ? controller.EffectStrength(effect.Type) : 0;
    }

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
        foreach (var instruction in instructions)
        {
          yield return instruction;
        }
        yield break;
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

      var regularDamageField = AccessTools.Field(typeof(Attack.StaticDamageModifierData),
        nameof(Attack.StaticDamageModifierData.baseDamage));
      var criticalDamageField = AccessTools.Field(typeof(Attack.StaticDamageModifierData),
        nameof(Attack.StaticDamageModifierData.critDamage));
      var shotDamageBonus = AccessTools.Method(typeof(AttackPatchStatusEffect), nameof(GetShotDamageBonus));

      // Add the current shot buffs to Peglin's flat modifiers so orb rules can convert them or ignore them.
      foreach (var instruction in codes)
      {
        yield return instruction;
        bool critical = instruction.LoadsField(criticalDamageField);
        if (critical || instruction.LoadsField(regularDamageField))
        {
          yield return new CodeInstruction(OpCodes.Ldarg_0);
          yield return new CodeInstruction(OpCodes.Ldfld, PlayerStatusEffectControllerField);
          yield return new CodeInstruction(critical ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
          yield return new CodeInstruction(OpCodes.Call, shotDamageBonus);
          yield return new CodeInstruction(OpCodes.Add);
        }
      }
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
