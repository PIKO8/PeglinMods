using System;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Internal;
using ContentLib.Api.Text;
using UnityEngine;

namespace ContentLib.Api.StatusEffects;

public sealed class StatusEffectBuilder<T>(Registration.View view, Func<CustomStatusEffect.Properties, T> ctor)
  where T : CustomStatusEffect
{
  private readonly CustomStatusEffect.Properties _properties = new(view.ModId);
  private (string open, string close)? _style;
  private bool _styleIcon;
  private StatusEffectType? _type;
  private string Id => _properties.Id;
  
  private StatusStyle StyleRef => new(view.ModId, Id);

  public StatusEffectBuilder<T> WithId(string id)
  {
    _properties.Id = id;
    return this;
  }

  public StatusEffectBuilder<T> WithMaxStack(int maxStack)
  {
    _properties.MaxStack = maxStack;
    return this;
  }

  public StatusEffectBuilder<T> WithIsBuff(bool isBuff)
  {
    _properties.IsBuff = isBuff;
    return this;
  }

  public StatusEffectBuilder<T> WithIsDebuff(bool isDebuff)
  {
    _properties.IsDebuff = isDebuff;
    return this;
  }

  public StatusEffectBuilder<T> WithIsPerishable(bool isPerishable)
  {
    _properties.IsPerishable = isPerishable;
    return this;
  }

  public StatusEffectBuilder<T> WithIsEphemeral(bool isEphemeral)
  {
    _properties.IsEphemeral = isEphemeral;
    return this;
  }

  public StatusEffectBuilder<T> WithIsPositive(bool isPositive)
  {
    _properties.IsPositive = isPositive;
    return this;
  }

  public StatusEffectBuilder<T> WithIsNegative(bool isNegative)
  {
    _properties.IsNegative = isNegative;
    return this;
  }

  public StatusEffectBuilder<T> WithIcon(string icon)
  {
    _properties.Icon = () => view.GetSprite($"StatusEffect/{icon}");
    return this;
  }

  public StatusEffectBuilder<T> WithIcon(Func<Sprite?> icon)
  {
    _properties.Icon = icon;
    return this;
  }


  public StatusEffectBuilder<T> WithTargets(StatusEffectTarget targets)
  {
    _properties.AllowedTargets = targets;
    return this;
  }

  public StatusEffectBuilder<T> WithCanApplyToPlayer(bool value)
  {
    if (value)
      _properties.AllowedTargets |= StatusEffectTarget.Player;
    else
      _properties.AllowedTargets &= ~StatusEffectTarget.Player;

    return this;
  }

  public StatusEffectBuilder<T> WithCanApplyToEnemy(bool value)
  {
    if (value)
      _properties.AllowedTargets |= StatusEffectTarget.Enemy;
    else
      _properties.AllowedTargets &= ~StatusEffectTarget.Enemy;

    return this;
  }

  public StatusEffectBuilder<T> WithRandomEnemyDebuff(int intensity = 1, int weight = 100)
  {
    _properties.RandomEnemyDebuffWeight = Mathf.Max(0, weight);
    _properties.RandomEnemyDebuffIntensity = Mathf.Max(1, intensity);
    _properties.RandomEnemyDebuffIntensityGetter = null;
    return this;
  }

  public StatusEffectBuilder<T> WithRandomEnemyDebuff(Func<Enemy, int> intensity, int weight = 100)
  {
    _properties.RandomEnemyDebuffWeight = Mathf.Max(0, weight);
    _properties.RandomEnemyDebuffIntensityGetter = intensity;
    return this;
  }

  public StatusEffectBuilder<T> WithStyle(string color, bool icon = true)
  {
    _style = ($"<color={color}>", "</color>");
    _styleIcon = icon;
    return this;
  }

  public StatusEffectBuilder<T> WithStyleIcon(bool icon)
  {
    _styleIcon = icon;
    return this;
  }

  public StatusEffectBuilder<T> WithStyleText(string open, string close)
  {
    _style = (open, close);
    return this;
  }

  public StatusEffectBuilder<T> WithStyleText(string color, string open, string close)
  {
    _style = ($"<color={color}>{open}", $"{close}</color>");
    return this;
  }

  public StatusEffectBuilder<T> SetSeed(uint seed)
  {
    _type = view.StatusEffect(_properties.Id, seed);
    return this;
  }

  public StatusEffectBuilder<T> LocalizeName(Lang lang, string translation)
    => LocalizeName(lang, _ => translation);
  public StatusEffectBuilder<T> LocalizeName(Lang lang, Func<StatusStyle, string> translation)
  {
    string postfix = $"{Id}_name";
    _properties.NameLocalizationKey = view.LocalizationKey("", postfix);
    ContentBuilderUtils.Localize(view, "Statuses/", postfix, lang, translation(StyleRef));
    return this;
  }

  public StatusEffectBuilder<T> LocalizePlayerDesc(Lang lang, string translation)
    => LocalizePlayerDesc(lang, _ => translation);
  public StatusEffectBuilder<T> LocalizePlayerDesc(Lang lang, Func<StatusStyle, string> translation)
  {
    string postfix = $"player_{Id}_desc";
    _properties.PlayerDescriptionLocalizationKey = view.LocalizationKey("", postfix);
    ContentBuilderUtils.Localize(view, "Statuses/", postfix, lang, translation(StyleRef));
    return this;
  }

  public StatusEffectBuilder<T> LocalizeEnemyDesc(Lang lang, string translation)
    => LocalizeEnemyDesc(lang, _ => translation);
  public StatusEffectBuilder<T> LocalizeEnemyDesc(Lang lang, Func<StatusStyle, string> translation)
  {
    string postfix = $"enemy_{Id}_desc";
    _properties.EnemyDescriptionLocalizationKey = view.LocalizationKey("", postfix);
    ContentBuilderUtils.Localize(view, "Statuses/", postfix, lang, translation(StyleRef));
    return this;
  }

  public StatusEffectEntry<T> Register()
  {
    _type ??= view.StatusEffect(_properties.Id);
    var effect = ctor(_properties);
    effect.Type = _type.Value;

    var entry = new StatusEffectEntry<T>(_type.Value, effect, view.ModId);
    view.Registries.StatusEffects.Add(_properties.Id, _type.Value, entry);
    if (_properties.PlayerDescriptionLocalizationKey != null)
      view.Registries.Style.Add(view.ModId + ":" + _properties.Id + "_player",
        "Statuses/" + _properties.PlayerDescriptionLocalizationKey);
    if (_properties.EnemyDescriptionLocalizationKey != null)
      view.Registries.Style.Add(view.ModId + ":" + _properties.Id + "_enemy",
        "Statuses/" + _properties.EnemyDescriptionLocalizationKey);

    StatusEffectRuntime.Register(_type.Value, effect);

    if (effect.CanApplyToEnemy && _properties.RandomEnemyDebuffWeight > 0)
    {
      if (_properties.RandomEnemyDebuffIntensityGetter != null)
        RandomEnemyStatusPool.Add(
          _type.Value,
          _properties.RandomEnemyDebuffIntensityGetter,
          _properties.RandomEnemyDebuffWeight
        );
      else
        RandomEnemyStatusPool.Add(
          _type.Value,
          _properties.RandomEnemyDebuffIntensity,
          _properties.RandomEnemyDebuffWeight
        );
    }

    if (_styleIcon)
    {
      var icon = effect.GetIcon();
      if (icon != null)
        TmpContentRegistrar.Instance.RegisterSprite(entry.IconId, icon);
    }

    if (_style != null)
    {
      TmpContentRegistrar.Instance.RegisterStyle(entry.StyleId, _style.Value.open, _style.Value.close);
      TmpContentRegistrar.Instance.RegisterStyle(entry.StyleIdPlayer, _style.Value.open, _style.Value.close);
      TmpContentRegistrar.Instance.RegisterStyle(entry.StyleIdEnemy, _style.Value.open, _style.Value.close);
    }

    return entry;
  }
}

public abstract class StatusEffectEntry(StatusEffectType type)
{
  public StatusEffectType Type { get; } = type;
  public abstract string TextIcon { get; }
  public abstract string StyleId { get; }
  public abstract string IconId { get; }
  public abstract string StyleIdPlayer { get; }
  public abstract string StyleIdEnemy { get; }

  public abstract string StyleDesc(string content, bool player = true);
  public abstract string Style(string content);
}

public class StatusEffectEntry<T>(StatusEffectType type, T effect, string modid) : StatusEffectEntry(type)
  where T : CustomStatusEffect
{
  public T Effect { get; } = effect;

  /// <summary>
  ///   No description in tooltip, only style
  /// </summary>
  public override string StyleId { get; } = modid + ":" + effect.Id;

  public override string IconId { get; } = (modid + ":" + effect.Id).ToUpper();
  public override string StyleIdPlayer { get; } = modid + ":" + effect.Id + "_player";
  public override string StyleIdEnemy { get; } = modid + ":" + effect.Id + "_enemy";
  public override string TextIcon { get; } = StyleApi.Sprite((modid + ":" + effect.Id).ToUpper());

  public override string Style(string content)
  {
    return StyleApi.Style(StyleId, content);
  }

  public override string StyleDesc(string content, bool player = true)
  {
    return StyleApi.Style(player ? StyleIdPlayer : StyleIdEnemy, content);
  }
}

public readonly record struct StatusStyle(string ModId, string Id)
{
  public string StyleId => $"{ModId}:{Id}";
  public string StyleIdPlayer => $"{ModId}:{Id}_player";
  public string StyleIdEnemy => $"{ModId}:{Id}_enemy";
  public string IconId => $"{ModId}:{Id}".ToUpperInvariant();
  public string TextIcon => StyleApi.Sprite(IconId);

  public string Style(string content)
  {
    return $"<style={StyleId}>{content}</style>";
  }

  public string StyleDesc(string content, bool player = true)
  {
    return $"<style={(player ? StyleIdPlayer : StyleIdEnemy)}>{content}</style>";
  }
}