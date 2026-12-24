using System;
using System.Collections.Generic;
using System.Linq;
using Battle.Attacks;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Api.Relics;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using I2.Loc;
using Loading;
using Peglin.ClassSystem;
using Relics;
using Saving;
using UnityEngine;

namespace OrbGuide;

internal static partial class Catalog
{
  internal static string T(string en, string ru) =>
    LocalizationManager.CurrentLanguageCode == "ru" || LocalizationManager.CurrentLanguage == "Русский" ? ru : en;

  private static string Text(string key, string fallback = "") =>
    LocalizationManager.TryGetTranslation(key, out var value, applyParameters: true) &&
    !string.IsNullOrWhiteSpace(value) ? value : fallback;

  private static string BaseGame => T("Base game", "Основная игра");

  internal static void Register()
  {
    GuideApi.RegisterChapter("relics", () => T("Relics", "Реликвии"), Relics);
    GuideApi.RegisterChapter("orbs", () => T("Orbs", "Шары"), Orbs);
    GuideApi.RegisterChapter("monsters", () => T("Monsters", "Монстры"), Monsters);
    GuideApi.RegisterChapter("statuses", () => T("Statuses", "Статусы"), Statuses);
    GuideApi.RegisterChapter("pegs", () => T("Pegs", "Штыри"), Pegs);
    GuideApi.RegisterChapter("classes", () => T("Classes", "Классы"), Classes);
    GuideApi.RegisterChapter("challenges", () => T("Challenges", "Испытания"), ChallengeRelics);
    GuideApi.RegisterChapter("scenarios", () => T("Scenarios", "Сценарии"), Scenarios);
    GuideApi.RegisterChapter("nodes", () => T("Map nodes", "Узлы карты"), Nodes);
  }

  // Read the same class pools as the loadout editor. Rebuilding them would change the run.
  private static IEnumerable<GuideEntry> Relics()
  {
    var manager = ContentApi.RelicManager ?? Resources.FindObjectsOfTypeAll<RelicManager>().First();
    var selected = AccessTools.FieldRefAccess<RelicManager, Class>("_selectedClass")(manager);
    var loadout = StaticGameData.classLoadouts?.FirstOrDefault(pair => pair.Class == selected).Loadout;
    var seen = new HashSet<RelicEffect>();

    IEnumerable<GuideEntry> Pool(IEnumerable<Relic> pool, string category, bool shop = false)
    {
      foreach (var relic in pool)
      {
        if (relic == null || relic.effect == RelicEffect.NONE ||
            (!shop && manager.ShopRelicPool.Contains(relic)) || !seen.Add(relic.effect)) continue;
        var source = relic is ModRelic mod ? mod.Custom.ModName : BaseGame;
        yield return new GuideEntry(Text(relic.nameKey, relic.englishDisplayName ?? relic.name),
          Text($"Menu/{category}_relics_label", category), source, relic.sprite,
          () => Text(relic.descKey, relic.englishDescription ?? "")
            .Replace("{[DECK_SIZE_HEAL_TOTAL]}", Plugin.InRun ? RelicManager.GetDeckSizeHealValue().ToString() : "X"))
        {
          Discovered = PersistentPlayerData.Instance.UnlockedRelics.Contains(relic.effect),
          Skipped = Plugin.InRun && RunJournal.Contains(relic.effect),
          Owned = Plugin.InRun && manager.IsOwned(relic.effect)
        };
      }
    }

    bool OtherClass(Relic r) =>
      (r.globalRarity != RelicRarity.UNAVAILABLE || r.effect is RelicEffect.ADDITIONAL_PEGLIN_CHOICES
        or RelicEffect.START_WITH_BALLWARK_FOR_ORBS_IN_DECK or RelicEffect.RANDOM_STATUS_EFFECT_ON_HIT
        or RelicEffect.UNIQUE_ORBS_BUFF) && loadout?.StartingRelics.Contains(r) != true;

    return Pool(manager.CommonRelicPool, "common")
      .Concat(Pool(manager.RareRelicPool, "rare"))
      .Concat(Pool(manager.BossRelicPool, "boss"))
      .Concat(Pool(manager.ShopRelicPool, "shop", true))
      .Concat(Pool(manager.RareScenarioRelicPool, "scenario"))
      .Concat(Pool(manager.UnavailableRelicPool.Where(OtherClass), "other_classes"))
      .Concat(Pool(manager.UnavailableRelicPool, "unavailable"))
      .Concat(Pool(manager.globalRelics.relics, "unavailable"));
  }

  private static IEnumerable<GuideEntry> Orbs()
  {
    var deck = ContentApi.DeckManager ?? Resources.FindObjectsOfTypeAll<DeckManager>().First();
    var pools = new (string Category, List<GameObject> Items)[]
    {
      ("common", deck.CommonOrbPool), ("uncommon", deck.UncommonOrbPool),
      ("rare", deck.RareOrbPool), ("scenario_only", deck.SpecialOrbPool),
      ("unavailable", deck.UnavailableOrbPool)
    };
    foreach (var (category, items) in pools)
    {
      if (items == null) continue;
      foreach (var prefab in items)
      {
        if (!prefab || !prefab.TryGetComponent<Attack>(out var attack) ||
            !prefab.TryGetComponent<PachinkoBall>(out var ball)) continue;
        yield return new GuideEntry(attack.Name ?? prefab.name, Text($"Menu/{category}_orbs_label", category),
          BaseGame, ball.sprite, () => OrbLevels(attack))
        {
          Discovered = PersistentPlayerData.Instance.UnlockedOrbs.Contains(attack.locNameString)
        };
      }
    }
  }

  private static string OrbLevels(Attack? attack)
  {
    var levels = new List<string>();
    var visited = new HashSet<Attack>();
    while (attack != null && visited.Add(attack))
    {
      var stats = $"{T("Damage", "Урон")} {attack.DamagePerPeg}     {T("Crit", "Крит")} {attack.CritDamagePerPeg}";
      levels.Add($"<color=#FFD77B>{attack.LevelAsRomanNumeral}   {stats}</color>\n{attack.Description}".TrimEnd());
      attack = attack.NextLevelPrefab?.GetComponent<Attack>();
    }
    return string.Join("\n\n", levels);
  }

  private static IEnumerable<GuideEntry> Monsters()
  {
    foreach (var enemy in AssetLoading.Instance.Bestiary.enemyDataList.OrderBy(e => e.location))
    {
      var area = enemy.location switch
      {
        EnemyData.LocationTypes.FOREST => T("Forest", "Лес"),
        EnemyData.LocationTypes.CASTLE => T("Castle", "Замок"),
        EnemyData.LocationTypes.MINES => T("Mines", "Шахты"),
        EnemyData.LocationTypes.CORE => T("Core", "Ядро"),
        _ => T("Other", "Прочее")
      };
      string Summary()
      {
        var hp = enemy.LocKey is "mimic_miniboss" or "slime_painbow" ? "???" : enemy.MaxHealth.ToString();
        return $"{T("Health", "Здоровье")}   {hp}     {T("Defeated", "Побеждено")}   {enemy.Killed}";
      }

      yield return new GuideEntry(enemy.NameLocalized ?? enemy.LocKey, area, BaseGame, enemy.encirclepediaSprite,
        () => $"{Summary()}\n\n{enemy.DescriptionLocalized}\n\n{enemy.LoreLocalized}".TrimEnd())
      {
        Discovered = enemy.Seen,
        PartialDescription = enemy.ResearchProgress < enemy.ResearchPointTotal / 2f
          ? () => $"{Summary()}\n\n{T("Research", "Исследование")}   {enemy.ResearchProgress} / {enemy.ResearchPointTotal}"
          : null
      };
    }
  }

  private static IEnumerable<GuideEntry> Statuses()
  {
    var data = Resources.FindObjectsOfTypeAll<StatusEffectData>().FirstOrDefault();
    string Translate(string? key) => string.IsNullOrEmpty(key) ? "" : Text("Statuses/" + key);
    foreach (var type in Enum.GetValues(typeof(StatusEffectType)).Cast<StatusEffectType>()
               .Concat(StatusEffectRuntime.All.Select(s => s.Type)).Distinct())
    {
      if (Discoveries.Excluded(type)) continue;
      StatusEffectRuntime.TryGet(type, out var mod);
      var key = mod?.GetNameKey() ?? data?.GetStatusEffectName(type);
      if (data != null && type == StatusEffectType.Lifelink) key = data.LifelinkLocKey + "_name";
      if (data != null && type == StatusEffectType.Multiattack) key = data.BalltiplierLocKey + "_name";
      var name = Translate(key);
      if (name.Length == 0 && mod == null) continue;
      var player = Translate(mod != null ? mod.GetPlayerDescriptionKey() : data?.GetStatusEffectDescOnPlayer(type));
      var enemy = Translate(mod != null ? mod.GetEnemyDescriptionKey() : data?.GetStatusEffectDescOnEnemy(type));
      var category = StatusEffect.IsStatusEffectBuff(type) ? T("Buffs", "Усиления") :
        StatusEffect.IsStatusEffectDebuff(type) ? T("Debuffs", "Ослабления") : T("Other", "Прочее");
      yield return new GuideEntry(name.Length == 0 ? mod!.Id : name, category, mod?.ModName ?? BaseGame,
        mod?.GetIcon() ?? data?.GetStatusEffectIcon(type), () =>
          player == enemy || enemy.Length == 0 ? player : player.Length == 0 ? enemy :
          $"<color=#FFD77B>{T("Player", "Игрок")}</color>\n{player}\n\n<color=#FFD77B>{T("Enemy", "Враг")}</color>\n{enemy}")
      {
        Discovered = Discoveries.Known(type)
      };
    }
  }
}
