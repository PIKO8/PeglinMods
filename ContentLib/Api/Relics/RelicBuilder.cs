using System;
using ContentLib.Api;
using ContentLib.Api.Relics.Countdown;
using ContentLib.Internal;
using ContentLib.Utils;
using Peglin.ClassSystem;
using global::Relics;
using UnityEngine;

namespace ContentLib.Api.Relics;

public sealed class RelicBuilder<T>(Registration.View view, Func<CustomRelic.Properties, T> ctor)
  where T : CustomRelic
{
  private readonly CustomRelic.Properties _properties = new(view.ModId);
  private RelicEffect? _type;

  public RelicBuilder<T> WithAdditionalData(string key, object value)
  {
    _properties.AdditionalData[key] = value;
    return this;
  }
  
  public RelicBuilder<T> WithId(string id)
  {
    _properties.Id = id;
    return this;
  }

  public RelicBuilder<T> WithIcon(string icon)
  {
    _properties.Icon = () => view.GetSprite($"Relics/{icon}");
    return this;
  }

  public RelicBuilder<T> WithIcon(Func<Sprite?> icon)
  {
    _properties.Icon = icon;
    return this;
  }

  public RelicBuilder<T> WithGlobalRarity(RelicRarity rarity)
  {
    _properties.GlobalRarity = rarity;
    return this;
  }

  public RelicBuilder<T> WithClassRarity(Class characterClass, RelicRarity rarity)
  {
    _properties.ClassRarities[characterClass] = rarity;
    return this;
  }

  public RelicBuilder<T> WithCountdownDriver(Func<RelicCountdownDriver> factory)
  {
    _properties.CountdownDriverFactory = factory;
    return this;
  }
  public RelicBuilder<T> WithModifier(RelicModifier modifier)
  {
    _properties.CountdownDriverFactory = 
      modifier is RelicModifier.Cooldown cooldown 
        ? () => RelicCountdownDrivers.Countdown(cooldown.InnerData)
        : modifier is RelicModifier.UsesPerBattle perBattle 
          ? () => RelicCountdownDrivers.PerBattle(perBattle.InnerData)
          : modifier is RelicModifier.UsesPerRun perRun
            ? () => RelicCountdownDrivers.PerRun(perRun.InnerData)
            : null
        ;
    return this;
  }

  public RelicBuilder<T> LocalizeName(Lang lang, string translation)
  {
    string postfix = $"{_properties.Id}_name";
    _properties.NameLocalizationKey = view.LocalizationKey("Relics/", postfix);
    if (lang == Lang.English) _properties.EnglishName = translation;
    ContentBuilderUtils.Localize(view, "Relics/", postfix, lang, translation);
    return this;
  }

  public RelicBuilder<T> LocalizeDescription(Lang lang, string translation)
  {
    string postfix = $"{_properties.Id}_desc";
    _properties.DescriptionLocalizationKey = view.LocalizationKey("Relics/", postfix);
    if (lang == Lang.English) _properties.EnglishDescription = translation;
    ContentBuilderUtils.Localize(view, "Relics/", postfix, lang, translation);
    return this;
  }

  public RelicBuilder<T> LocalizeLockedInfo(Lang lang, string translation)
  {
    string postfix = $"{_properties.Id}_desc_locked";
    _properties.LockedInfoLocalizationKey = view.LocalizationKey("Relics/", postfix);
    if (lang == Lang.English) _properties.EnglishLockedInfo = translation;
    ContentBuilderUtils.Localize(view, "Relics/", postfix, lang, translation);
    return this;
  }

  public RelicBuilder<T> SetSeed(uint seed)
  {
    _type = view.RelicEffect(_properties.Id, seed);
    return this;
  }

  public RelicEntry<T> Register()
  {
    _type ??= view.RelicEffect(_properties.Id);

    var relic = ctor(_properties);
    relic.Type = _type.Value;

    var modRelic = ModRelic.Create(relic);
    relic.ModRelic = modRelic;
    
    var entry = new RelicEntry<T>(_type.Value, relic, view.ModId);
    view.Registries.Relic.Add(_properties.Id, _type.Value, entry);

    return entry;
  }
}

public abstract class RelicEntry(RelicEffect type)
{
  public RelicEffect Type { get; } = type;
  public abstract string RelicKey { get; }
  public abstract string RelicId { get; }
  public abstract string ModId { get; }
  public abstract string IconId { get; }

  public abstract CustomRelic CustomRelic { get; }

  public static implicit operator RelicEffect(RelicEntry entry) => entry.Type;
}

public class RelicEntry<T>(RelicEffect type, T relic, string modid) : RelicEntry(type)
  where T : CustomRelic
{
  public T Relic { get; } = relic;

  public override CustomRelic CustomRelic => Relic;

  public override string RelicKey => Relic.Key;
  public override string RelicId => Relic.Id;
  public override string ModId { get; } = modid;

  public override string IconId { get; } = (modid + ":" + relic.Id).ToUpper();
}

public static class RelicEntryExtensions
{
  public static TData Data<TData>(this RelicEntry<CustomRelic<TData>> entry) => entry.Relic.Data;
}