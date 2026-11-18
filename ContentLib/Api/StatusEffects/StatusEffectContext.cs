using Battle.Enemies;
using Battle.StatusEffects;

namespace ContentLib.Api.StatusEffects;

public enum StatusEffectActor
{
  Player,
  Enemy
}

public readonly struct StatusEffectContext
{
  private StatusEffectContext(
    StatusEffectActor actor,
    PlayerStatusEffectController? player,
    Enemy? enemy,
    StatusEffect effect,
    StatusEffectSource? source,
    int previousIntensity)
  {
    Actor = actor;
    Player = player;
    Enemy = enemy;
    Effect = effect;
    Source = source;
    PreviousIntensity = previousIntensity;
  }

  public StatusEffectActor Actor { get; }

  public PlayerStatusEffectController? Player { get; }

  public Enemy? Enemy { get; }

  public StatusEffect Effect { get; }

  public StatusEffectSource? Source { get; }

  public int PreviousIntensity { get; }

  public StatusEffectType Type => Effect.EffectType;

  public int Intensity => Effect.Intensity;

  public bool IsPlayer => Actor == StatusEffectActor.Player;

  public bool IsEnemy => Actor == StatusEffectActor.Enemy;

  public bool IsNew => PreviousIntensity <= 0 && Intensity > 0;

  public bool IsRemoved => Intensity <= 0;

  public static StatusEffectContext ForPlayer(
    PlayerStatusEffectController controller,
    StatusEffect effect,
    StatusEffectSource? source,
    int previousIntensity)
  {
    return new StatusEffectContext(
      StatusEffectActor.Player,
      controller,
      null,
      effect,
      source,
      previousIntensity
    );
  }

  public static StatusEffectContext ForEnemy(
    Enemy enemy,
    StatusEffect effect,
    StatusEffectSource? source,
    int previousIntensity)
  {
    return new StatusEffectContext(
      StatusEffectActor.Enemy,
      null,
      enemy,
      effect,
      source,
      previousIntensity
    );
  }
}