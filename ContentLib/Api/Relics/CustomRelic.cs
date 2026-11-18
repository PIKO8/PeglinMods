using System;
using System.Collections.Generic;
using ContentLib.Api;
using ContentLib.Api.Relics.Countdown;
using ContentLib.Internal;
using Peglin.ClassSystem;
using global::Relics;
using UnityEngine;

namespace ContentLib.Api.Relics;

public class CustomRelic(CustomRelic.Properties properties)
{
  protected CustomRelic.Properties Data { get; } = properties;

  public RelicEffect Type { get; internal set; }
  public ModRelic ModRelic { get; internal set; } = null!;

  public string Id => Data.Id;
  public string ModId => Data.ModId;
  public string ModName => ContentRegistrations.GetInfoFromModContentId(Data.ModId)?.Name ?? Data.ModId;
  public string Key => $"{Data.ModId}:{Data.Id}";
  public string LocKeyRaw => $"Mod:{Data.ModId}/{Data.Id}";
  
  public object? GetAdditionalData(string key) => Data.AdditionalData.GetValueOrDefault(key);

  public virtual Sprite? GetIcon() => Data.Icon?.Invoke();

  public virtual string? GetNameKey() => Data.NameLocalizationKey;

  public virtual string? GetDescriptionKey() => Data.DescriptionLocalizationKey;

  public virtual string? GetLockedInfoKey() => Data.LockedInfoLocalizationKey;

  public virtual string? GetEnglishName() => Data.EnglishName;
  public virtual string? GetEnglishDescription() => Data.EnglishDescription;
  public virtual string? GetEnglishLockedInfo() => Data.EnglishLockedInfo;
  
  public virtual RelicRarity GetGlobalRarity() => Data.GlobalRarity;

  public virtual Dictionary<Class, RelicRarity> GetClassRarities() => Data.ClassRarities;

  public virtual RelicCountdownDriver? CreateCountdownDriver() => Data.CountdownDriverFactory?.Invoke();
  
  public virtual void OnReset() { }
  public virtual void OnAdded() { }
  public virtual void OnRemoved() { }
  public virtual void OnUsed() { }
  public virtual void OnFlash() { }
  public virtual void OnEnabled() { }
  public virtual void OnDisabled() { }
  public virtual void OnPaused() { }
  public virtual void OnUnpaused() { }
  
  public virtual string? GetCooldownText() => "";

  public static CustomRelic New(Properties properties) => new(properties);

  public class Properties(string modId)
  {
    public string Id { get; set; } = null!;
    public string ModId { get; set; } = modId;
    public Func<Sprite?>? Icon;
    public RelicRarity GlobalRarity = RelicRarity.COMMON;
    public readonly Dictionary<Class, RelicRarity> ClassRarities = new();
    public RelicModifier Modifier = RelicModifier.None;
    
    public string? NameLocalizationKey;
    public string? DescriptionLocalizationKey;
    public string? LockedInfoLocalizationKey;
    
    public string? EnglishName;
    public string? EnglishDescription;
    public string? EnglishLockedInfo;
    
    public Func<RelicCountdownDriver>? CountdownDriverFactory;
    
    public readonly Dictionary<string, object> AdditionalData = new();
  }
}

public sealed class CustomRelic<TData>(CustomRelic.Properties properties, TData data) : CustomRelic(properties)
{
  public TData Data { get; } = data;
  
  public static Func<CustomRelic.Properties, CustomRelic<TData>> New(TData data) => properties => new CustomRelic<TData>(properties, data);
}