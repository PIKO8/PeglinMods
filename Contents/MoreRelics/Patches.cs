using System.Collections.Generic;
using System.Reflection.Emit;
using Battle;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Api.Relics;
using HarmonyLib;
using Relics;

namespace MoreRelics;

internal static class Patches
{
  [HarmonyPatch(typeof(RelicUI), "AddRelic")]
  private static class AddRelicIcon
  {
    private static void Postfix(Dictionary<RelicEffect, RelicIcon> ___icons, Relic toAdd)
    {
      if (toAdd is not ModRelic modRelic || modRelic.Custom.ModId != "morerelics" ||
          !___icons.TryGetValue(toAdd.effect, out var icon))
        return;

      if (ContentApi.CustomRelicManager.GetRelicCountdownDriver(modRelic.Custom.Key) != null)
        icon.ResetCountdownText();
      RefreshRelicIcon(icon, toAdd.effect);
    }
  }

  [HarmonyPatch(typeof(RelicUI), "UnpauseRelic")]
  private static class UnpauseRelicIcon
  {
    private static void Postfix(Dictionary<RelicEffect, RelicIcon> ___icons, Relic relic)
    {
      if (___icons.TryGetValue(relic.effect, out var icon))
        RefreshRelicIcon(icon, relic.effect);
    }
  }

  private static void RefreshRelicIcon(RelicIcon icon, RelicEffect effect)
  {
    if (icon.paused)
      return;

    if (RelicEffects.GetIconReadiness(effect) is false)
      icon.ApplyGrayscale();
  }

  [HarmonyPatch(typeof(BattleController), "ShotFired")]
  private static class ShotFired
  {
    private static void Prefix() => RelicEffects.StartShot();
  }

  [HarmonyPatch(typeof(PlayerHealthController), nameof(PlayerHealthController.Damage))]
  private static class EnemyAttackDamage
  {
    private static void Prefix(PlayerHealthController __instance, out (float Health, float MaxHealth) __state)
    {
      __state = (__instance.CurrentHealth, __instance.MaxHealth);
    }

    private static void Postfix(PlayerHealthController __instance, PlayerHealthController.DamageSource source,
      (float Health, float MaxHealth) __state)
    {
      var (health, maxHealth) = __state;
      if (source == PlayerHealthController.DamageSource.ENEMY_ATTACK &&
          (__instance.CurrentHealth < health || __instance.MaxHealth < maxHealth) &&
          RelicEffects.HasBattle && ContentApi.BattleController.PlayerHealthController == __instance)
        RelicEffects.OnEnemyAttackDamage();
    }
  }

  [HarmonyPatch(typeof(PlayerHealthController), "PlayerHealthChanged")]
  private static class PlayerHealthChanged
  {
    private static void Postfix(PlayerHealthController __instance, float __0, float __1)
    {
      // FloatVariable sends the new value first, despite the callback's parameter names.
      if (__1 > __0 && RelicEffects.HasBattle && ContentApi.BattleController.PlayerHealthController == __instance)
        RelicEffects.OnHealthLost(__1 - __0);
    }
  }

  [HarmonyPatch(typeof(Enemy), nameof(Enemy.Damage))]
  private static class OrbAttackHit
  {
    private static void Prefix(bool sourceIsPlayer, Enemy.EnemyDamageSource damageSource, out bool __state)
    {
      __state = sourceIsPlayer && damageSource == Enemy.EnemyDamageSource.RelicChip && DirectOrbAttack.TakeHit();
    }

    private static void Postfix(Enemy __instance, bool sourceIsPlayer, Enemy.EnemyDamageSource damageSource, bool __state)
    {
      if (__state || damageSource == Enemy.EnemyDamageSource.AOE ||
          (sourceIsPlayer && damageSource is Enemy.EnemyDamageSource.ProjectileAttack or Enemy.EnemyDamageSource.TargetedAttack))
        RelicEffects.OnOrbAttackHit(__instance);
    }
  }

  [HarmonyPatch(typeof(BattleController))]
  private static class DirectOrbAttack
  {
    private static bool _pendingHit;

    [HarmonyTranspiler]
    [HarmonyPatch("AddPeg")]
    private static IEnumerable<CodeInstruction> AddPeg(IEnumerable<CodeInstruction> instructions) =>
      TrackDirectHit(instructions);

    [HarmonyTranspiler]
    [HarmonyPatch(nameof(BattleController.GrantAdditionalBasicPeg))]
    private static IEnumerable<CodeInstruction> GrantAdditionalBasicPeg(IEnumerable<CodeInstruction> instructions) =>
      TrackDirectHit(instructions);

    private static IEnumerable<CodeInstruction> TrackDirectHit(IEnumerable<CodeInstruction> instructions)
    {
      var invoke = AccessTools.Method(typeof(TargetingManager.DamageTargetedEnemyRequest), "Invoke");
      var dispatch = AccessTools.Method(typeof(DirectOrbAttack), nameof(Dispatch));
      foreach (var instruction in instructions)
      {
        // These two peg handlers send the orb's direct attack using the generic RelicChip damage source.
        if (instruction.Calls(invoke))
        {
          instruction.opcode = OpCodes.Call;
          instruction.operand = dispatch;
        }
        yield return instruction;
      }
    }

    private static void Dispatch(TargetingManager.DamageTargetedEnemyRequest attack, long damage, Enemy.EnemyDamageSource source)
    {
      bool previous = _pendingHit;
      _pendingHit = true;
      try
      {
        attack(damage, source);
      }
      finally
      {
        _pendingHit = previous;
      }
    }

    internal static bool TakeHit()
    {
      if (!_pendingHit)
        return false;

      _pendingHit = false;
      return true;
    }
  }

  [HarmonyPatch(typeof(Enemy), nameof(Enemy.ApplyStatusEffect))]
  private static class EnemyStatusApplication
  {
    [HarmonyPriority(Priority.Last)]
    private static void Prefix(ref StatusEffect statusEffect, StatusEffectSource source)
    {
      RelicEffects.BoostExplosiballity(ref statusEffect, source);
    }
  }
}
