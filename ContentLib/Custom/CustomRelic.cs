// using System.Collections.Generic;
// using ContentLib.Api;
// using JetBrains.Annotations;
// using Peglin.ClassSystem;
// using Relics;
// using UnityEngine;
//
// namespace ContentLib.Custom;
//
// public class CustomRelic
// {
//   public string Id;
//   public string ModId;
//   public AbstractRelicEffect? Effect;
//   public Sprite Icon;
//   // public AudioClip UseSfx; // Does not want to install
//
//   public RelicRarity GlobalRarity;
//   public Dictionary<Class, RelicRarity> ClassRarities;
//   public RelicModifier Modifier;
//
//   public string EnglishName;
//   public string EnglishDescription;
//
//   public Dictionary<Lang, string> LocalizedNames;
//   public Dictionary<Lang, string> LocalizedDescriptions;
//
//   public string DescriptionModifier;
//
//   private Relic? _relic;
//
//   public string LocKey => $"Mod:{ModId}/{Id}";
//   public string NameKey => GetRelic().nameKey;
//   public string DescKey => GetRelic().descKey;
//   public string LockedInfoKey => GetRelic().lockedInfoKey;
//
//   public Relic GetRelic()
//   {
//     if (_relic) return _relic!;
//     var relic = ScriptableObject.CreateInstance<Relic>();
//     relic.locKey = LocKey;
//     relic.name = EnglishName;
//     relic.englishDisplayName = EnglishName;
//     relic.englishDescription = EnglishDescription;
//     relic.globalRarity = GlobalRarity;
//     relic.sprite = Icon;
//     if (Effect != null)
//     {
//       relic.effect = Effect;
//     }
//     else
//     {
//       Debug.LogWarning($"Effect is null for relic {Id}");
//       relic.effect = new RelicEffect();
//     }
//
//     // TODO: ClassRarities
//
//     _relic = relic;
//     return _relic;
//   }
//
//   public class Builder(string id)
//   {
//     private readonly string _id = id;
//     private AbstractRelicEffect? _effect;
//     private RelicRarity _globalRarity = RelicRarity.COMMON;
//     private Sprite? _icon;
//     private readonly Dictionary<Class, RelicRarity> _classRarities = new();
//     private RelicModifier _modifier = RelicModifier.None;
//     private string _englishName = id;
//     private string _englishDescription = "Description for " + id;
//
//     private readonly Dictionary<Lang, string> _localizedNames = new();
//     private readonly Dictionary<Lang, string> _localizedDescriptions = new();
//
//     private string _descriptionModifier = "";
//     private bool _isEnglishAdd = true;
//
//     public Builder SetEffect(AbstractRelicEffect effect)
//     {
//       _effect = effect;
//       return this;
//     }
//
//     public Builder SetIcon(Sprite icon)
//     {
//       _icon = icon;
//       return this;
//     }
//
//     public Builder SetGlobalRarity(RelicRarity rarity)
//     {
//       _globalRarity = rarity;
//       return this;
//     }
//
//     public Builder SetClassRarity(Class characterClass, RelicRarity rarity)
//     {
//       _classRarities[characterClass] = rarity;
//       return this;
//     }
//
//     public Builder SetModifier(RelicModifier modifier)
//     {
//       _modifier = modifier;
//       return this;
//     }
//
//     public Builder SetEnglishName(string name)
//     {
//       _englishName = name;
//       return this;
//     }
//
//     public Builder SetEnglishDescription(string description)
//     {
//       _englishDescription = description;
//       return this;
//     }
//
//     public Builder SetLocalization(Lang language, string name, string description)
//     {
//       _localizedNames[language] = name;
//       _localizedDescriptions[language] = description;
//       return this;
//     }
//
//     public Builder SetLocalizedName(Lang language, string name)
//     {
//       _localizedNames[language] = name;
//       return this;
//     }
//
//     public Builder SetLocalizedDescription(Lang language, string description)
//     {
//       _localizedDescriptions[language] = description;
//       return this;
//     }
//
//     /// Embedding into a localized string in this way: $"Relics/{Id}_desc{DescriptionModifier}".
//     /// More often than not, you don't need to.
//     public Builder SetDescriptionModifier(string modifier)
//     {
//       _descriptionModifier = modifier;
//       return this;
//     }
//
//     public Builder SetEnglishAdd(bool isEnglishAdd)
//     {
//       _isEnglishAdd = isEnglishAdd;
//       return this;
//     }
//
//     public CustomRelic Build()
//     {
//       if (_isEnglishAdd)
//       {
//         _localizedNames.TryAdd(Lang.English, _englishName);
//         _localizedDescriptions.TryAdd(Lang.English, _englishDescription);
//       }
//
//       return new CustomRelic
//       {
//         Id = _id,
//         Effect = _effect,
//         Icon = _icon,
//         GlobalRarity = _globalRarity,
//         ClassRarities = new Dictionary<Class, RelicRarity>(_classRarities),
//         Modifier = _modifier,
//         EnglishName = _englishName,
//         EnglishDescription = _englishDescription,
//         LocalizedNames = new Dictionary<Lang, string>(_localizedNames),
//         LocalizedDescriptions = new Dictionary<Lang, string>(_localizedDescriptions),
//         DescriptionModifier = _descriptionModifier
//       };
//     }
//   }
// }