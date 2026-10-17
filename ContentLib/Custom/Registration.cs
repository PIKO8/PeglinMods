using System;
using System.Collections.Generic;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Custom.Status;
using ContentLib.Utils;
using Relics;
using UnityEngine;

namespace ContentLib.Custom;

public class Registration
{
  private readonly string _mod;
  public readonly string ModLocalizationKey;
  public readonly AssetsLoader? Assets;
  public readonly View view;
  public readonly Registries ModRegistries;

  public Registration(string mod, AssetsLoader? assets)
  {
    InternalRegistration.Register(mod, this);
    _mod = mod;
    ModLocalizationKey = $"Mod:{_mod}/";
    Assets = assets;
    view = new View(this);
    ModRegistries = new Registries();
  }

  public int Id(string id, uint offset = 1000U, uint seed = 0U) => MurmurHash3.HashOffset($"{_mod}:{id}", offset, seed);
  public string LocalizationKey(string prefix, string postfix) => $"{prefix}{ModLocalizationKey}{postfix}";

  public StatusEffectBuilder<CustomStatusEffect> StatusEffect(string id) 
    => new StatusEffectBuilder<CustomStatusEffect>(view, CustomStatusEffect.New).WithId(id);
  
  public StatusEffectBuilder<T> StatusEffect<T>(string id, Func<CustomStatusEffect.Properties, T> constructor) 
    where T : CustomStatusEffect 
    => new StatusEffectBuilder<T>(view, constructor).WithId(id);


  public class Registries
  {
    public readonly Registry<Dictionary<Lang, string>> Localization = new();
    public readonly Registry<string> Style = new();
    public readonly EnumRegistry<StatusEffectEntry, StatusEffectType> StatusEffects = new();
    public readonly EnumRegistry<CustomRelic, RelicEffect> RelicEffects = new();

    internal void Frozen()
    {
      Localization.Frozen();
      Style.Frozen();
      StatusEffects.Frozen();
      RelicEffects.Frozen();
    }
  }
  public readonly struct View(Registration registration)
  {
    public Sprite? GetSprite(string key) => registration.Assets?.GetSprite(key) ?? null;
    public string LocalizationKey(string prefix, string postfix) => registration.LocalizationKey(prefix, postfix);
  
    public RelicEffect RelicEffect(string id, uint seed = 0U) => (RelicEffect)registration.Id(id, 2000U, seed);
    public StatusEffectType StatusEffect(string id, uint seed = 0U) => (StatusEffectType)registration.Id(id, 200U, seed);
  
    public Registries Registries => registration.ModRegistries;
    public string ModId => registration._mod;
  }
}