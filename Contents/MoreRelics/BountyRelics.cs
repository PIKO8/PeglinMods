using System.Collections.Generic;
using Battle;
using Battle.Attacks;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Api.Relics;
using HarmonyLib;
using MoreStatusEffects;
using Relics;
using Effects = MoreStatusEffects.MoreStatusEffects;

namespace MoreRelics;

internal static class BountyRelics
{
  private static RelicEntry _wantedPoster = null!;
  private static RelicEntry _bountyContract = null!;
  private static RelicEntry _goldenMark = null!;
  private static RelicEntry _deadOrAlive = null!;
  private static RelicEntry _debtLedger = null!;
  private static RelicEntry _increasedBounty = null!;
  private static RelicEntry _advancePayment = null!;
  private static RelicEntry _lemon = null!;

  private static readonly HashSet<Enemy> MarkedEnemies = new();
  private static bool _battleStarted;

  private static readonly AccessTools.FieldRef<BattleController, TargetingManager> Targeting =
    AccessTools.FieldRefAccess<BattleController, TargetingManager>("_targetingManager");
  private static readonly AccessTools.FieldRef<BattleController, PlayerStatusEffectController> PlayerStatuses =
    AccessTools.FieldRefAccess<BattleController, PlayerStatusEffectController>("_playerStatusEffectController");

  internal static void Register(Registration registration)
  {
    var bountiball = Effects.Bountiball;
    string Mark(string text) => bountiball.StyleDesc(text, player: false);

    RelicBuilder<CustomRelic> Relic(string id, RelicRarity rarity, string nameEn, string nameRu, string descEn, string descRu) =>
      registration.Relic(id).WithIcon(id).WithGlobalRarity(rarity)
        .LocalizeName(Lang.English, nameEn).LocalizeName(Lang.Russian, nameRu)
        .LocalizeDescription(Lang.English, descEn).LocalizeDescription(Lang.Russian, descRu);

    _wantedPoster = Relic("wanted_poster", RelicRarity.COMMON, "Wanted Poster", "Объявление о розыске",
      $"All enemies spawn with {Mark("2 Bountiball")}.",
      $"Все враги появляются с {Mark("2 Шаронаграды")}.").Register();

    _bountyContract = Relic("bounty_contract", RelicRarity.COMMON, "Bounty Contract", "Охотничий контракт",
      $"Attacks apply {Mark("1 Bountiball")} to enemies.",
      $"Атаки накладывают на врагов {Mark("1 Шаронаграду")}.").Register();

    _goldenMark = Relic("golden_mark", RelicRarity.COMMON, "Golden Mark", "Золотое клеймо",
      $"Whenever a crit {StyleApi.CritPeg} is triggered, apply {Mark("1 Bountiball")} to the targeted enemy.",
      $"При активации крита {StyleApi.CritPeg} наложите {Mark("1 Шаронаграду")} на выбранного врага.").Register();

    _deadOrAlive = Relic("dead_or_alive", RelicRarity.COMMON, "Dead or Alive", "Мёртвый или живой",
      $"When an enemy damages you with an attack, apply {Mark("2 Bountiball")} to that enemy.",
      $"Когда враг наносит вам урон атакой, наложите на него {Mark("2 Шаронаграды")}.").Register();

    _debtLedger = Relic("debt_ledger", RelicRarity.RARE, "Debt Ledger", "Книга должников",
      $"Whenever the board is refreshed {StyleApi.RefreshPeg}, apply {Mark("1 Bountiball")} to all enemies.",
      $"При обновлении стола {StyleApi.RefreshPeg} наложите {Mark("1 Шаронаграду")} на всех врагов.").Register();

    _increasedBounty = Relic("increased_bounty", RelicRarity.RARE, "Increased Bounty", "Повышенная награда",
      $"Whenever you apply {Mark("Bountiball")}, increase the amount applied by 1.",
      $"При наложении {Mark("Шаронаграды")} увеличивайте её количество на 1.").Register();

    Relic("blank_check", RelicRarity.RARE, "Blank Check", "Чек без суммы",
      $"Increases the maximum stacks of {Mark("Bountiball")} per enemy to 100.",
      $"Увеличивает максимальное количество {Mark("Шаронаграды")} на каждом враге до 100.").Register();

    _advancePayment = Relic("advance_payment", RelicRarity.RARE, "Advance Payment", "Досрочная выплата",
      $"Attacking an enemy with {Mark("Bountiball")} removes 1 stack and creates 1 coin {StyleApi.CoinOnly} on the pegboard.",
      $"При атаке врага с {Mark("Шаронаградой")} снимите 1 стак и создайте 1 монету {StyleApi.CoinOnly} на столе.").Register();

    _lemon = Relic("lemon", RelicRarity.COMMON, "Lemon", "Лимон",
      $"Gain {StyleApi.Balance("1 Ballance")} for every 4 crits {StyleApi.CritPeg} triggered and 4 board refreshes {StyleApi.RefreshPeg}.",
      $"Получите {StyleApi.Balance("1 Шаравновесие")} за каждые 4 активации крита {StyleApi.CritPeg} и 4 обновления стола {StyleApi.RefreshPeg}.")
      .WithCountdownDriver(() => new LemonCountdown())
      .Register();
  }

  internal static void Subscribe()
  {
    ContentApi.OnBattleControllerDisable += _ => EndBattle();
    BattleController.OnBattleStarted += StartBattle;
    BattleController.OnBattleEnded += EndBattle;
    BattleController.onCriticalHitActivated += OnCrit;
    BattleController.onRefreshPotionActivated += OnRefresh;
    EnemyManager.OnEnemySpawned += OnSpawn;
  }

  private static void StartBattle()
  {
    if (!RelicEffects.HasBattle)
      return;

    _battleStarted = true;
    foreach (var enemy in ContentApi.BattleController.enemyManager.Enemies.ToArray())
      OnSpawn(enemy);
  }

  private static void EndBattle()
  {
    _battleStarted = false;
    MarkedEnemies.Clear();
  }

  private static void OnSpawn(Enemy enemy)
  {
    if (_battleStarted && enemy != null && enemy.CurrentHealth > 0 && IsActive(_wantedPoster) && MarkedEnemies.Add(enemy))
      ApplyMark(enemy, _wantedPoster, 2);
  }

  private static void OnCrit()
  {
    if (!_battleStarted || !RelicEffects.HasBattle)
      return;

    var enemy = Targeting(ContentApi.BattleController)?.currentTarget;
    if (IsAlive(enemy))
      ApplyMark(enemy!, _goldenMark, 1);
    AdvanceLemon(LemonCountdown.Crits);
  }

  private static void OnRefresh()
  {
    if (!_battleStarted || !RelicEffects.HasBattle)
      return;

    if (IsActive(_debtLedger))
    {
      var enemies = ContentApi.BattleController.enemyManager.Enemies;
      if (enemies.Exists(IsAlive) && Use(_debtLedger))
      {
        foreach (var enemy in enemies.ToArray())
        {
          if (IsAlive(enemy))
            enemy.ApplyStatusEffect(NewMark(1), StatusEffectSource.PLAYER);
        }
      }
    }
    AdvanceLemon(LemonCountdown.Refreshes);
  }

  private static void AdvanceLemon(byte route)
  {
    var statuses = PlayerStatuses(ContentApi.BattleController);
    if (statuses != null && IsActive(_lemon) && ContentApi.CustomRelicManager.AttemptUseRelic(_lemon, route))
      statuses.ApplyStatusEffect(new StatusEffect(StatusEffectType.Balance, 1), StatusEffectSource.PLAYER);
  }

  private static bool IsAlive(Enemy? enemy) => enemy != null && enemy.gameObject.activeInHierarchy && enemy.CurrentHealth > 0;

  private static bool IsActive(RelicEntry? relic) =>
    relic != null && ContentApi.RelicManager != null && ContentApi.CustomRelicManager.RelicEffectActive(relic);

  private static bool Use(RelicEntry? relic) => IsActive(relic) && ContentApi.RelicManager.AttemptUseRelic(relic!.Type);

  private static StatusEffect NewMark(int amount) => new(Effects.Bountiball.Type, amount);

  private static void ApplyMark(Enemy enemy, RelicEntry relic, int amount)
  {
    if (Use(relic))
      enemy.ApplyStatusEffect(NewMark(amount), StatusEffectSource.PLAYER);
  }

  [HarmonyPatch(typeof(Attack), nameof(Attack.GetStatusEffects))]
  private static class AttackStatuses
  {
    private static void Postfix(List<StatusEffect> __result)
    {
      // The vanilla attack resolves projectile, targeted and area recipients before consuming this list.
      if (_battleStarted && Use(_bountyContract))
        __result.Add(NewMark(1));
    }
  }

  [HarmonyPatch(typeof(Enemy), nameof(Enemy.DamageWithTypeMods))]
  private static class AttackPayment
  {
    private static void Prefix(Enemy __instance, Enemy.EnemyDamageSource damageSource)
    {
      if (!_battleStarted || !IsActive(_advancePayment) || !IsAlive(__instance) ||
          damageSource is not (Enemy.EnemyDamageSource.ProjectileAttack or Enemy.EnemyDamageSource.TargetedAttack or Enemy.EnemyDamageSource.AOE))
        return;

      // This runs before damage and before the attack applies its on-hit statuses, including Bounty Contract.
      var type = Effects.Bountiball.Type;
      int before = __instance.GetEffectIntensity(type);
      if (before <= 0)
        return;

      __instance.ReduceEffectIntensity(type, 1);
      if (__instance.GetEffectIntensity(type) < before && Use(_advancePayment))
        BountiballEffect.AddBoardCoins(1);
    }
  }

  [HarmonyPatch(typeof(PlayerHealthController), nameof(PlayerHealthController.Damage))]
  private static class PlayerHitByEnemy
  {
    private static void Prefix(PlayerHealthController __instance, Enemy enemy, PlayerHealthController.DamageSource source,
      out (bool Eligible, float Health, float MaxHealth) __state)
    {
      bool eligible = _battleStarted && IsActive(_deadOrAlive) && IsAlive(enemy) &&
        source == PlayerHealthController.DamageSource.ENEMY_ATTACK && ContentApi.BattleController.PlayerHealthController == __instance;
      __state = (eligible, __instance.CurrentHealth, __instance.MaxHealth);
    }

    private static void Postfix(PlayerHealthController __instance, Enemy enemy,
      (bool Eligible, float Health, float MaxHealth) __state)
    {
      var (eligible, health, maxHealth) = __state;
      if (eligible && enemy != null && (__instance.CurrentHealth < health || __instance.MaxHealth < maxHealth))
        ApplyMark(enemy, _deadOrAlive, 2);
    }
  }

  [HarmonyPatch(typeof(Enemy), nameof(Enemy.ApplyStatusEffect))]
  private static class IncreaseMarkAmount
  {
    [HarmonyPriority(Priority.Last)]
    private static void Prefix(ref StatusEffect statusEffect, StatusEffectSource source)
    {
      if (_battleStarted && source == StatusEffectSource.PLAYER && Effects.Bountiball is { } mark &&
          statusEffect.EffectType == mark.Type && statusEffect.Intensity > 0 && Use(_increasedBounty))
        statusEffect = new StatusEffect(statusEffect) { Intensity = statusEffect.Intensity + 1 };
    }
  }
}
