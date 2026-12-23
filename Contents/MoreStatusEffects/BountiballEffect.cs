using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using Battle;
using Battle.Enemies;
using Battle.PegBehaviour;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using PeglinUtils;
using Relics;
using UnityEngine;

namespace MoreStatusEffects;

public sealed class BountiballEffect(CustomStatusEffect.Properties properties) : CustomStatusEffect(properties)
{
  private const string BlankCheckKey = "morerelics:blank_check";
  private static readonly HashSet<Enemy> PaidEnemies = new();
  private const int CoinsPerPeg = 9; // Peg.CanAddCoin in Peglin 2.0.20
  private static readonly Queue<Vector3?> PendingOrigins = new();
  private static readonly List<(Peg Target, FlyingCoinEffect Effect)> Flights = new();
  private static bool _coinCollected;
  private static bool _battleEnded;

  public override int GetMaxIntensity(RelicManager? relicManager = null)
  {
    relicManager ??= ContentApi.RelicManager;
    var blankCheck = ContentApi.CustomRelicManager.GetRelicEntry(BlankCheckKey);
    return relicManager != null && blankCheck != null && relicManager.RelicEffectActive(blankCheck.Type)
      ? 100 : base.GetMaxIntensity(relicManager);
  }

  public override void OnIntensityChanged(StatusEffectContext context)
  {
    if (context.Intensity <= Data.MaxStack || context.Intensity <= context.PreviousIntensity || context.Enemy == null)
      return;

    var blankCheck = ContentApi.CustomRelicManager.GetRelicEntry(BlankCheckKey);
    if (blankCheck != null)
      context.Enemy.relicManager.AttemptUseRelic(blankCheck.Type);
  }

  internal static void Subscribe()
  {
    ContentApi.OnBattleControllerEnable += _ => Reset();
    ContentApi.OnBattleControllerDisable += _ => Reset();
    BattleController.OnBattleEnded += () => Reset(battleEnded: true);
    BattleController.onRefreshPotionActivated += FlushCoins;
    PegCoinOverlay.OnCoinCollected += _ => _coinCollected = true;
    Enemy.OnEnemyDestroyed += OnEnemyDestroyed;
  }

  private static void Reset(bool battleEnded = false)
  {
    PaidEnemies.Clear();
    PendingOrigins.Clear();
    Flights.Clear();
    _coinCollected = false;
    _battleEnded = battleEnded;
  }

  private static void OnEnemyDestroyed(Enemy enemy)
  {
    // This event also fires when an enemy flees. OnEnemyKilled only reports a localization key.
    if (!_battleEnded && MoreStatusEffects.Bountiball != null && enemy != null && enemy.CurrentHealth <= 0f && PaidEnemies.Add(enemy))
      AddBoardCoins(enemy.GetEffectIntensity(MoreStatusEffects.Bountiball.Type), enemy.transform.position);
  }

  public static void AddBoardCoins(int count) => AddBoardCoins(count, null);

  private static void AddBoardCoins(int count, Vector3? origin)
  {
    if (count <= 0 || _battleEnded || !BattleController.BattleActive || ContentApi.BattleController == null)
      return;

    for (var i = 0; i < count; i++)
      PendingOrigins.Enqueue(origin);
    FlushCoins();
  }

  internal static void FlushCoinsAfterCollection()
  {
    if (_coinCollected && PegCoinOverlay.ongoingCoinCollections == 0)
    {
      _coinCollected = false;
      FlushCoins();
    }
  }

  private static void FlushCoins()
  {
    var battle = ContentApi.BattleController;
    if (PendingOrigins.Count == 0 || battle == null || !battle.pegManager.PegsLoaded)
      return;

    // FlyingCoinEffect hides its sprite after resolving the payout, before destroying itself.
    Flights.RemoveAll(f => f.Effect == null || !f.Effect.spriteRenderer.enabled);
    var incoming = Flights.ToLookup(f => f.Target);
    var eligible = battle.pegManager.allPegs.Where(peg => peg != null && !peg.IsDisabled() &&
      (peg is not RegularPeg regular || !regular.coinBlocker) &&
      (peg is not LongPeg longPeg || !longPeg.hit) && peg.CanAddCoin()).ToList();
    var animate = battle.flyingCoinEffect != null && battle.flyingCoinEffect.GetComponent<FlyingCoinEffect>() != null;
    if (animate && PendingOrigins.Peek().HasValue)
      eligible.Shuffle();

    var targets = eligible.Select(peg => (peg, count: peg.NumCoins() + incoming[peg].Count()))
      .Where(target => target.count < CoinsPerPeg).OrderBy(target => target.count);
    var pegs = new Queue<(Peg peg, int count)>(targets);
    while (PendingOrigins.Count > 0 && pegs.Count > 0)
    {
      var (peg, count) = pegs.Dequeue();
      if (animate && PendingOrigins.Peek() is Vector3 start)
      {
        // The vanilla effect awards the coin on arrival, including its fallback for a lost target.
        var effect = battle.CreateFlyingCoinEffect().GetComponent<FlyingCoinEffect>();
        effect.DoCoinAdditionAnimation(start, peg);
        Flights.Add((peg, effect));
      }
      else if (!peg.AddCoin())
        continue;

      PendingOrigins.Dequeue();
      if (count + 1 < CoinsPerPeg)
        pegs.Enqueue((peg, count + 1));
    }
  }

  [HarmonyPatch(typeof(Enemy), nameof(Enemy.ApplyStatusEffect))]
  private static class InitialStackCap
  {
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
      var add = AccessTools.Method(typeof(List<StatusEffect>), nameof(List<StatusEffect>.Add));
      var clamp = AccessTools.Method(typeof(InitialStackCap), nameof(Clamp));
      foreach (var instruction in instructions)
      {
        // Peglin clamps existing stacks, but the new entry stores the boosted value directly.
        if (instruction.Calls(add))
        {
          yield return new CodeInstruction(OpCodes.Ldarg_0).MoveLabelsFrom(instruction);
          yield return new CodeInstruction(OpCodes.Call, clamp);
        }
        yield return instruction;
      }
    }

    private static StatusEffect Clamp(StatusEffect effect, Enemy enemy)
    {
      if (MoreStatusEffects.Bountiball is { } bountiball && effect.EffectType == bountiball.Type)
        effect.Intensity = Mathf.Min(effect.Intensity, bountiball.Effect.GetMaxIntensity(enemy.relicManager));

      return effect;
    }
  }
}
