using System;
using System.Collections.Generic;
using Battle.StatusEffects;
using ContentLib.Api.Relics;
using ContentLib.Api.StatusEffects;
using ContentLib.Internal;
using ContentLib.Utils;
using global::Relics;
using UnityEngine;

namespace ContentLib.Api;

public class Registration
{
  public string ModId { get; }
  public string ModGuid { get; }

  public readonly string ModLocalizationKey;
  public readonly AssetsLoader? Assets;
  private readonly View _view;
  public Registries ModRegistries { get; }

  public Registration(string mod, string modGuid, AssetsLoader? assets)
  {
    ModId = mod;
    ModGuid = modGuid;
    ModLocalizationKey = $"Mod:{ModId}/";
    Assets = assets;
    _view = new View(this);
    ModRegistries = new Registries();
    ContentRegistrations.Register(mod, this);
  }

  public int Id(string id, uint offset = 1000U, uint seed = 0U) => MurmurHash3.HashOffset($"{ModId}:{id}", offset, seed);
  public string LocalizationKey(string prefix, string postfix) => $"{prefix}{ModLocalizationKey}{postfix}";

  public StatusEffectBuilder<CustomStatusEffect> StatusEffect(string id) 
    => new StatusEffectBuilder<CustomStatusEffect>(_view, CustomStatusEffect.New).WithId(id);
  
  public StatusEffectBuilder<T> StatusEffect<T>(string id, Func<CustomStatusEffect.Properties, T> constructor) 
    where T : CustomStatusEffect 
    => new StatusEffectBuilder<T>(_view, constructor).WithId(id);

  public RelicBuilder<CustomRelic> Relic(string id)
    => new RelicBuilder<CustomRelic>(_view, CustomRelic.New).WithId(id);

  public RelicBuilder<T> Relic<T>(string id, Func<CustomRelic.Properties, T> constructor)
    where T : CustomRelic
    => new RelicBuilder<T>(_view, constructor).WithId(id);

  public RelicBuilder<CustomRelic<TData>> Relic<TData>(string id, TData data)
    => new RelicBuilder<CustomRelic<TData>>(_view, props => new CustomRelic<TData>(props, data)).WithId(id);
  
  public class Registries
  {
    public readonly Registry<Dictionary<Lang, string>> Localization = new();
    public readonly Registry<string> Style = new();
    public readonly EnumRegistry<StatusEffectEntry, StatusEffectType> StatusEffects = new();
    public readonly EnumRegistry<RelicEntry, RelicEffect> Relic = new();

    internal void Freeze()
    {
      Localization.Freeze();
      Style.Freeze();
      StatusEffects.Freeze();
      Relic.Freeze();
    }
  }
  public readonly struct View(Registration registration)
  {
    public Sprite? GetSprite(string key) => registration.Assets?.GetSprite(key) ?? null;
    public string LocalizationKey(string prefix, string postfix) => registration.LocalizationKey(prefix, postfix);
  
    public RelicEffect RelicEffect(string id, uint seed = 0U) => (RelicEffect)registration.Id(id, 2000U, seed);
    public StatusEffectType StatusEffect(string id, uint seed = 0U) => (StatusEffectType)registration.Id(id, 200U, seed);
  
    public Registries Registries => registration.ModRegistries;
    public string ModId => registration.ModId;
  }
}