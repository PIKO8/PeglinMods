using System;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Internal;
using global::Relics;
using UnityEngine;

namespace ContentLib.Api.StatusEffects;

public class CustomStatusEffect(CustomStatusEffect.Properties properties)
{
  public CustomStatusEffect.Properties Data { get; } = properties;

  public StatusEffectType Type { get; internal set; }

  public string Id => Data.Id;
  
  public string ModId => Data.ModId;
  
  public string ModName => ContentRegistrations.GetInfoFromModContentId(Data.ModId)?.Name ?? Data.ModId;

  public bool CanApplyToPlayer =>
    (Data.AllowedTargets & StatusEffectTarget.Player) != 0;

  public bool CanApplyToEnemy =>
    (Data.AllowedTargets & StatusEffectTarget.Enemy) != 0;

  public virtual bool IsBuffEffect() =>
    Data.IsBuff || Data.IsPositive;

  public virtual bool IsDebuffEffect() =>
    Data.IsDebuff || Data.IsNegative;

  public virtual bool IsPositiveEffect() =>
    Data.IsPositive || Data.IsBuff;

  public virtual bool IsNegativeEffect() =>
    Data.IsNegative || Data.IsDebuff;

  public virtual bool IsPerishableEffect() =>
    Data.IsPerishable;

  public virtual bool IsEphemeralEffect() =>
    Data.IsEphemeral;

  public virtual Sprite? GetIcon() =>
    Data.Icon?.Invoke();

  public virtual string? GetNameKey()
  {
    return Data.NameLocalizationKey;
  }

  public virtual string? GetPlayerDescriptionKey()
  {
    return Data.PlayerDescriptionLocalizationKey;
  }

  public virtual string? GetEnemyDescriptionKey()
  {
    return Data.EnemyDescriptionLocalizationKey;
  }

  public virtual int GetMaxIntensity(RelicManager? relicManager = null) =>
    Data.MaxStack;

  public virtual void OnApplied(StatusEffectContext context)
  {
  }

  public virtual void OnRemoved(StatusEffectContext context)
  {
  }

  public virtual void OnIntensityChanged(StatusEffectContext context)
  {
  }

  public virtual void OnTurnResolved(StatusEffectContext context)
  {
  }

  public virtual void OnEphemeralApplied(StatusEffectContext context)
  {
  }

  public static CustomStatusEffect New(Properties properties) =>
    new(properties);


  public class Properties(string modid)
  {
    public string Id { get; set; } = null!;
    
    public string ModId { get; } = modid;

    public int MaxStack = 999;

    public bool IsBuff;

    public bool IsDebuff;

    public bool IsPerishable;

    public bool IsEphemeral;

    public bool IsPositive;

    public bool IsNegative;

    public Func<Sprite?>? Icon;

    public StatusEffectTarget AllowedTargets = StatusEffectTarget.All;

    public int RandomEnemyDebuffWeight;

    public int RandomEnemyDebuffIntensity = 1;

    public Func<Enemy, int>? RandomEnemyDebuffIntensityGetter;

    public string? NameLocalizationKey;

    public string? PlayerDescriptionLocalizationKey;

    public string? EnemyDescriptionLocalizationKey;
  }
}