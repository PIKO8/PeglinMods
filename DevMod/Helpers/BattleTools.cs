using System;
using System.Collections.Generic;
using System.Linq;
using Battle;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using I2.Loc;
using Loading;
using Map;

namespace DevMod.Helpers;

internal static class BattleTools
{
  private static readonly AccessTools.FieldRef<BattleController, PlayerStatusEffectController> PlayerStatuses =
    AccessTools.FieldRefAccess<BattleController, PlayerStatusEffectController>("_playerStatusEffectController");
  private static readonly AccessTools.FieldRef<BattleController, StatusEffectData> StatusData =
    AccessTools.FieldRefAccess<BattleController, StatusEffectData>("_statusEffectData");
  private static readonly StatusEffectType[] VanillaEffects = ((StatusEffectType[])Enum.GetValues(typeof(StatusEffectType)))
    .Where(type => type != StatusEffectType.None).ToArray();

  internal static BattleController? ReadyBattle
  {
    get
    {
      var battle = ContentApi.BattleController;
      return battle != null && battle.isActiveAndEnabled && !BattleController.PreBattlePause &&
             BattleController.CurrentBattleState == BattleController.BattleState.AWAITING_SHOT &&
             battle.enemyManager != null && PlayerStatuses(battle) != null
        ? battle
        : null;
    }
  }

  internal static Enemy[] LivingEnemies(BattleController battle) =>
    battle.enemyManager.Enemies.Where(enemy => enemy != null && enemy.isActiveAndEnabled && enemy.CurrentHealth > 0).ToArray();

  internal static string EnemyName(Enemy enemy) =>
    string.IsNullOrEmpty(enemy.enemyName) ? enemy.name : enemy.enemyName;

  internal static IEnumerable<StatusChoice> Effects(BattleController battle, bool forPlayer)
  {
    var data = StatusData(battle);
    foreach (var effect in StatusEffectRuntime.All.OrderBy(effect => effect.ModId).ThenBy(effect => effect.Id))
    {
      if (forPlayer ? effect.CanApplyToPlayer : effect.CanApplyToEnemy)
      {
        string name = LocalizedName(effect.GetNameKey(), effect.Id);
        yield return new StatusChoice(effect.Type, name, $"{effect.ModName} / {effect.Id}", effect.ModId);
      }
    }

    foreach (var type in VanillaEffects)
    {
      string id = type.ToString();
      string? key = data != null ? data.GetStatusEffectName(type) : null;
      yield return new StatusChoice(type, LocalizedName(key, id), $"Peglin / {id}", "Peglin");
    }
  }

  internal static string Apply(BattleController expectedBattle, StatusChoice choice, int intensity,
    StatusEffectSource source, bool forPlayer, bool allEnemies, Enemy? enemy)
  {
    var battle = ReadyBattle;
    if (battle == null || battle != expectedBattle)
      return "Wait until the current battle is ready for a shot.";

    if (forPlayer)
    {
      PlayerStatuses(battle).ApplyStatusEffect(new StatusEffect(choice.Type, intensity), source);
      return $"Sent {choice.Name} ×{intensity} to the player.";
    }

    var targets = LivingEnemies(battle);
    if (!allEnemies)
      targets = targets.Where(target => target == enemy).ToArray();
    if (targets.Length == 0)
      return "The selected target is no longer available.";

    string enemyName = allEnemies ? "" : EnemyName(targets[0]);
    int count = 0;
    foreach (var target in targets)
    {
      // A mod's status callback can kill or remove another target.
      if (ReadyBattle != battle)
        break;
      if (target == null || !target.isActiveAndEnabled || target.CurrentHealth <= 0 ||
          !battle.enemyManager.Enemies.Contains(target))
        continue;
      target.ApplyStatusEffect(new StatusEffect(choice.Type, intensity), source);
      count++;
    }

    string destination = allEnemies ? $"{count} enemies" : enemyName;
    return $"Sent {choice.Name} ×{intensity} to {destination}.";
  }

  internal static void ProceedToCoreMap()
  {
    var map = MapController.instance;
    if (map == null || ContentApi.BattleController == null)
      throw new InvalidOperationException("This action needs an active battle with a map controller.");
    map.nextScene = PeglinSceneLoader.Scene.CORE_MAP;
    StaticGameData.loadNextScene = true;
    map.ProceedAfterBattle();
  }

  private static string LocalizedName(string? key, string fallback)
  {
    if (string.IsNullOrWhiteSpace(key))
      return fallback;
    string term = key!.StartsWith("Statuses/", StringComparison.Ordinal) ? key : $"Statuses/{key}";
    var name = LocalizationManager.GetTranslation(term);
    return string.IsNullOrWhiteSpace(name) || name == term ? fallback : name;
  }

  internal sealed class StatusChoice(StatusEffectType type, string name, string detail, string modId)
  {
    internal StatusEffectType Type { get; } = type;
    internal string Name { get; } = name;
    internal string Detail { get; } = detail;

    internal bool Matches(string query) =>
      Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
      Detail.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
      modId.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
  }
}
