using System.Collections.Generic;
using Battle;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Api.Relics;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using MoreStatusEffects;
using Relics;
using UnityEngine;
using Effects = MoreStatusEffects.MoreStatusEffects;

namespace MoreRelics;

internal static class RelicEffects
{
  private static readonly AccessTools.FieldRef<BattleController, PlayerStatusEffectController> PlayerStatuses =
    AccessTools.FieldRefAccess<BattleController, PlayerStatusEffectController>("_playerStatusEffectController");
  private static readonly AccessTools.FieldRef<BattleController, TargetingManager> Targeting =
    AccessTools.FieldRefAccess<BattleController, TargetingManager>("_targetingManager");

  private static readonly HashSet<Enemy> SpawnedEnemies = new();
  private static readonly HashSet<Enemy> DefeatedEnemies = new();
  private static readonly Queue<Vector3> EnemyDeaths = new();
  private static readonly HashSet<Enemy> DemolitionTargets = new();
  private static bool _battleStarted;
  private static bool _battleEnded;
  private static bool _shotInProgress;
  private static bool _coldCalculationPending;
  private static bool _reloadedSinceShot;
  private static bool _enemyDamageSinceShot;
  private static bool _previousShotWasNonCritical;
  private static float _fractionalHealthLoss;

  internal static bool HasBattle => BattleController.BattleActive && !_battleEnded && ContentApi.BattleController != null;

  internal static void Subscribe()
  {
    ContentApi.OnBattleControllerEnable += _ => ResetBattle();
    ContentApi.OnBattleControllerDisable += _ => ResetBattle();
    BattleController.OnBattleStarted += StartBattle;
    BattleController.OnBattleEnded += EndBattle;
    BattleController.OnReloadStarted += OnReload;
    BattleController.OnOrbDiscarded += OnDiscard;
    BattleController.onRefreshPotionActivated += OnRefresh;
    EnemyManager.OnEnemySpawned += OnEnemySpawn;
    Enemy.OnEnemyDamaged += OnEnemyDamaged;
    ShotBuffs.ModifyConsumption += FinishShot;
  }

  private static void ResetBattle()
  {
    _battleStarted = false;
    _battleEnded = false;
    _shotInProgress = false;
    _coldCalculationPending = false;
    _reloadedSinceShot = false;
    _enemyDamageSinceShot = false;
    _previousShotWasNonCritical = false;
    _fractionalHealthLoss = 0;
    SpawnedEnemies.Clear();
    DefeatedEnemies.Clear();
    EnemyDeaths.Clear();
    DemolitionTargets.Clear();
  }

  private static void StartBattle()
  {
    if (_battleStarted || !HasBattle)
      return;

    _battleStarted = true;
    _coldCalculationPending = true;
    UpdateConditionalIcons();

    // Initial enemies are added in BattleController.Awake, before ContentApi has a battle controller.
    foreach (var enemy in ContentApi.BattleController.enemyManager.Enemies.ToArray())
      OnEnemySpawn(enemy);

    GainStatus(ModRelics.ColdCalculation, Effects.Spinrush, 5);
  }

  private static void EndBattle()
  {
    ResolveEnemyDeaths();
    ResetBattle();
    _battleEnded = true;
    UpdateConditionalIcons();
  }

  internal static void StartShot()
  {
    if (!HasBattle || !_battleStarted || _shotInProgress ||
        BattleController.CurrentBattleState != BattleController.BattleState.AWAITING_SHOT)
      return;

    _shotInProgress = true;
    DemolitionTargets.Clear();
    if (_reloadedSinceShot)
    {
      _reloadedSinceShot = false;
      GainStatus(ModRelics.HeavyBurden, Effects.Ballrenaline, 2);
      GainStatus(ModRelics.AceInTheHole, Effects.Spinrush, 2);
    }
    if (_enemyDamageSinceShot)
    {
      _enemyDamageSinceShot = false;
      GainStatus(ModRelics.HotPepper, Effects.Ballrenaline, 1);
    }
    if (_previousShotWasNonCritical)
    {
      _previousShotWasNonCritical = false;
      GainStatus(ModRelics.ReflectedGleam, Effects.Spinrush, 1);
    }
    UpdateConditionalIcons();

    if (IsActive(ModRelics.LuckyFace) && Random.Range(0, 6) == 0)
      GainStatus(ModRelics.LuckyFace, Effects.Spinrush, 3);
  }

  private static void FinishShot(bool critical, ref int ballrenalineToRemove, ref int spinrushToRemove)
  {
    if (!_shotInProgress)
      return;

    _shotInProgress = false;
    _coldCalculationPending = false;
    _previousShotWasNonCritical = !critical;
    UpdateConditionalIcons();

    // The battery prevents Spinrush consumption entirely, including Borrowed Time's partial consumption.
    bool keepSpinrush = !critical && spinrushToRemove > 0 && Use(ModRelics.RechargeableBattery);
    if ((ballrenalineToRemove > 1 || (!keepSpinrush && spinrushToRemove > 1)) && Use(ModRelics.BorrowedTime))
    {
      ballrenalineToRemove -= ballrenalineToRemove / 2;
      if (!keepSpinrush)
        spinrushToRemove -= spinrushToRemove / 2;
    }
    if (keepSpinrush)
      spinrushToRemove = 0;
  }

  private static void OnDiscard()
  {
    if (HasBattle)
      GainStatus(ModRelics.BattleCry, Effects.Ballrenaline, 1);
  }

  private static void OnReload()
  {
    if (!HasBattle)
      return;

    _reloadedSinceShot = true;
    SetReady(ModRelics.HeavyBurden, true);
    SetReady(ModRelics.AceInTheHole, true);
    var enemies = ContentApi.BattleController.enemyManager.Enemies;
    if (!enemies.Exists(IsAlive) || !Use(ModRelics.PowderMortar))
      return;

    foreach (var enemy in enemies.ToArray())
    {
      if (IsAlive(enemy))
        ApplyExplosiballity(enemy, 3);
    }
  }

  private static void OnRefresh()
  {
    if (!HasBattle)
      return;

    var target = Targeting(ContentApi.BattleController)?.currentTarget;
    if (IsAlive(target) && Use(ModRelics.Blowtorch))
      ApplyExplosiballity(target!, 2);
  }

  internal static void OnEnemyAttackDamage()
  {
    if (IsActive(ModRelics.HotPepper))
    {
      _enemyDamageSinceShot = true;
      SetReady(ModRelics.HotPepper, true);
    }
  }

  internal static void OnHealthLost(float amount)
  {
    if (!_battleStarted || !IsActive(ModRelics.Adrenaline))
      return;

    _fractionalHealthLoss += amount;
    int wholeHealthLost = Mathf.FloorToInt(_fractionalHealthLoss);
    _fractionalHealthLoss -= wholeHealthLost;
    if (ContentApi.CustomRelicManager.TryAttemptManyUseRelic(ModRelics.Adrenaline, out int activations, wholeHealthLost))
      for (int i = 0; i < activations; i++)
        ApplyPlayerStatus(Effects.Ballrenaline, 2);
  }

  private static void OnEnemySpawn(Enemy enemy)
  {
    if (_battleStarted && HasBattle && enemy != null && enemy.CurrentHealth > 0f && IsActive(ModRelics.VolatileMixture) && SpawnedEnemies.Add(enemy) &&
        Use(ModRelics.VolatileMixture))
      ApplyExplosiballity(enemy, 5);
  }

  private static void OnEnemyDamaged(Enemy enemy, long damage, Enemy.EnemyDamageSource source)
  {
    if (HasBattle && enemy.CurrentHealth <= 0f && IsActive(ModRelics.DominoEffect) && DefeatedEnemies.Add(enemy))
      EnemyDeaths.Enqueue(enemy.transform.position);
  }

  internal static void ResolveEnemyDeaths()
  {
    if (EnemyDeaths.Count == 0 || !HasBattle)
      return;

    // Wait until the end of the frame so one hit can defeat several enemies before targets are chosen.
    var enemies = ContentApi.BattleController.enemyManager.Enemies;
    while (EnemyDeaths.Count > 0)
    {
      var position = EnemyDeaths.Dequeue();
      Enemy? nearest = null;
      float nearestDistance = float.PositiveInfinity;
      foreach (var enemy in enemies)
      {
        if (!IsAlive(enemy))
          continue;

        float distance = ((Vector2)enemy.transform.position - (Vector2)position).sqrMagnitude;
        if (distance < nearestDistance)
        {
          nearest = enemy;
          nearestDistance = distance;
        }
      }
      if (nearest != null && Use(ModRelics.DominoEffect))
        ApplyExplosiballity(nearest, 3);
    }
  }

  internal static void OnOrbAttackHit(Enemy enemy)
  {
    if (_shotInProgress && IsAlive(enemy) && IsActive(ModRelics.DemolitionPick) &&
        DemolitionTargets.Add(enemy) && Use(ModRelics.DemolitionPick))
      ApplyExplosiballity(enemy, 2);
  }

  internal static void BoostExplosiballity(ref StatusEffect effect, StatusEffectSource source)
  {
    if (HasBattle && source == StatusEffectSource.PLAYER && effect.Intensity > 0 &&
        Effects.Explosiballity != null && effect.EffectType == Effects.Explosiballity.Type &&
        Use(ModRelics.PressureGauge))
      effect = new StatusEffect(effect.EffectType, effect.Intensity + 2);
  }

  private static bool IsAlive(Enemy? enemy) =>
    enemy != null && enemy.gameObject.activeInHierarchy && enemy.CurrentHealth > 0f;

  private static bool IsActive(RelicEntry? relic) =>
    relic != null && ContentApi.RelicManager != null && ContentApi.RelicManager.RelicEffectActive(relic.Type);

  private static bool Use(RelicEntry? relic) =>
    IsActive(relic) && ContentApi.RelicManager.AttemptUseRelic(relic!.Type);

  private static bool TryGetOwned(RelicEntry? entry, out Relic? relic)
  {
    relic = null;
    return entry != null && ContentApi.RelicManager != null &&
           ContentApi.RelicManager.TryGetOwnedRelic(entry.Type, out relic);
  }

  private static void UpdateConditionalIcons()
  {
    SetReady(ModRelics.ColdCalculation, _coldCalculationPending);
    SetReady(ModRelics.HeavyBurden, _reloadedSinceShot);
    SetReady(ModRelics.AceInTheHole, _reloadedSinceShot);
    SetReady(ModRelics.HotPepper, _enemyDamageSinceShot);
    SetReady(ModRelics.ReflectedGleam, _previousShotWasNonCritical);
  }

  private static void SetReady(RelicEntry? entry, bool ready)
  {
    if (!IsActive(entry) || !TryGetOwned(entry, out var relic))
      return;

    if (ready)
      RelicManager.OnRelicEnabled?.Invoke(relic!);
    else
      RelicManager.OnRelicDisabled?.Invoke(relic!);
  }

  internal static bool? GetIconReadiness(RelicEffect effect)
  {
    if (!_battleStarted)
      return null;

    if (effect == ModRelics.ColdCalculation.Type) return _coldCalculationPending;
    if (effect == ModRelics.HeavyBurden.Type || effect == ModRelics.AceInTheHole.Type) return _reloadedSinceShot;
    if (effect == ModRelics.HotPepper.Type) return _enemyDamageSinceShot;
    if (effect == ModRelics.ReflectedGleam.Type) return _previousShotWasNonCritical;
    return null;
  }

  private static void GainStatus(RelicEntry? relic, StatusEffectEntry? effect, int amount)
  {
    if (effect != null && ContentApi.BattleController != null && Use(relic))
      ApplyPlayerStatus(effect, amount);
  }

  private static void ApplyPlayerStatus(StatusEffectEntry effect, int amount)
  {
    PlayerStatuses(ContentApi.BattleController)?.ApplyStatusEffect(new StatusEffect(effect.Type, amount), StatusEffectSource.PLAYER);
  }

  private static void ApplyExplosiballity(Enemy enemy, int amount)
  {
    enemy.ApplyStatusEffect(new StatusEffect(Effects.Explosiballity.Type, amount), StatusEffectSource.PLAYER);
  }
}
