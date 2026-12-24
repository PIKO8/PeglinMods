using System.Collections.Generic;
using System.Linq;
using Battle.Attacks;
using Challenges;
using Cruciball;
using ClassSystem;
using Saving;
using UnityEngine;

namespace OrbGuide;

internal static partial class Catalog
{
  private static ClassInfo[] _classes = [];
  private static ChallengeData[] _challenges = [];
  private static readonly Dictionary<string, Sprite> Icons = new();

  // Class assets are unloaded when leaving the menu. Keep the assets, never the profile's unlock state.
  internal static void CacheMenuAssets()
  {
    _classes = Resources.FindObjectsOfTypeAll<ClassInfo>().OrderBy(c => c.characterClass).ToArray();
    _challenges = Resources.FindObjectsOfTypeAll<ChallengeData>()
      .Where(c => c.effect != ChallengeEffect.NONE && !string.IsNullOrEmpty(c.locKey))
      .GroupBy(c => c.effect).Select(g => g.First()).OrderBy(c => c.effect).ToArray();
    Icons.Clear();
    var names = Pegs().Concat(Nodes()).Select(e => e.IconKey).ToHashSet();
    foreach (var sprite in Resources.FindObjectsOfTypeAll<Sprite>())
      if (names.Contains(sprite.name)) Icons[sprite.name] = sprite;
  }

  private static IEnumerable<GuideEntry> Classes()
  {
    foreach (var info in _classes)
    {
      string Description()
      {
        var description = Text(info.classNameLocKey.Replace("_title", "_desc"));
        var loadout = StaticGameData.classLoadouts?.FirstOrDefault(p => p.Class == info.characterClass).Loadout;
        if (loadout == null) return description;
        var orbs = loadout.StartingOrbs.Where(o => o != null).Select(o => o.GetComponent<Attack>().Name)
          .GroupBy(name => name).Select(g => $"{g.Key} ×{g.Count()}");
        description += $"\n\n<color=#FFD77B>{T("Starting deck", "Стартовая колода")}</color>\n{string.Join(", ", orbs)}";
        foreach (var relic in loadout.StartingRelics.Where(r => r != null))
          description += $"\n\n<color=#FFD77B>{Text(relic.nameKey)}</color>\n{Text(relic.descKey)}";
        return description;
      }

      yield return new GuideEntry(Text(info.classNameLocKey, info.characterClass.ToString()),
        T("Characters", "Персонажи"), BaseGame, info.classSprite, Description)
      {
        Discovered = CruciballManager.IsClassUnlocked(info.characterClass)
      };
    }
  }

  private static IEnumerable<GuideEntry> ChallengeRelics()
  {
    foreach (var challenge in _challenges)
      yield return new GuideEntry(Text(challenge.nameKey), T("Challenge relics", "Реликвии-испытания"),
        BaseGame, challenge.sprite, () => Text(challenge.descKey))
      {
        Discovered = PersistentPlayerData.Instance.UnlockedChallenges.Contains(challenge.effect)
      };
  }

  private static GuideEntry Card(string icon, string category, string en, string ru, string description, string russian) =>
    new(T(en, ru), category, BaseGame, Icons.GetValueOrDefault(icon), () => T(description, russian)) { IconKey = icon };

  private static IEnumerable<GuideEntry> Pegs()
  {
    var peg = T("Peg types", "Типы штырей");
    var overlay = T("Overlays", "Покрытия");
    var slime = T("Slime", "Слизь");
    yield return Card("greypeg", peg, "Regular peg", "Обычный штырь",
      "Adds the orb's damage when activated. Refresh the board to bring it back.", "При активации добавляет урон шара. Возвращается при обновлении доски.");
    yield return Card("Refresh Peg", peg, "Refresh (R)", "Обновление (R)",
      "Restores spent pegs on the board.", "Возвращает использованные штыри на доску.");
    yield return Card("Crit Peg", peg, "Critical (!)", "Критический (!)",
      "Uses the orb's critical damage for the entire shot, including earlier hits.", "Весь выстрел рассчитывается по критическому урону шара, включая предыдущие попадания.");
    yield return Card("BOMB_REGULAR", peg, "Bomb", "Бомба",
      "The first hit lights the fuse. The next one detonates the bomb and damages all enemies.", "Первое попадание поджигает фитиль. Второе взрывает бомбу и наносит урон всем врагам.");
    yield return Card("DULL_PEG", peg, "Dull peg", "Тусклый штырь",
      "Deflects orbs without adding normal peg damage.", "Меняет траекторию шара, не добавляя обычный урон штыря.");
    yield return Card("VINE_PEG", peg, "Vine peg", "Штырь с лозой",
      "Activate a supporting peg to break the vine between two pegs.", "Активируйте опорный штырь, чтобы разорвать лозу между штырями.");
    yield return Card("SPINFECTION_PEG", peg, "Spinfection peg", "Заражённый штырь",
      "Applies 1 Spinfection to you and becomes a regular peg.", "Накладывает на вас 1 Заражарие и становится обычным штырём.");
    yield return Card("MAX_HP_PEG", peg, "Max HP peg", "Штырь максимума ОЗ",
      "Can increase maximum health by 1. Turns back into a regular peg.", "Может увеличить максимум ОЗ на 1. Затем становится обычным штырём.");
    yield return Card("crystal_peg", peg, "Crystal peg", "Кристалл",
      "Breaking a crystal changes the enemy's Intangiball stacks.", "Разрушение кристалла меняет число зарядов неосязаемости врага.");
    yield return Card("bouncyball", peg, "Bouncer", "Отбойник",
      "Bounces the orb away without counting as a regular damage peg.", "Отбрасывает шар, не добавляя обычный урон штыря.");
    yield return Card("PEG_COIN", overlay, "Coin", "Монета",
      "Hit the peg to collect the gold on it.", "Попадите по штырю, чтобы собрать золото.");
    yield return Card("PEG_SHIELDED", overlay, "Shield", "Щит",
      "Break the shield to reach the peg underneath.", "Разбейте щит, чтобы добраться до штыря под ним.");
    yield return Card("peg_fire 0", overlay, "Fire", "Огонь",
      "Hitting a burning peg deals 2 damage to you and puts out the fire.", "Попадание по горящему штырю наносит вам 2 урона и гасит огонь.");
    yield return Card("spider_web", overlay, "Web", "Паутина",
      "The orb does not bounce off the web. The coated peg is fragile.", "Шар не отскакивает от паутины. Покрытый ею штырь становится хрупким.");
    yield return Card("peg_slime 2", slime, "Sticky slime", "Липкая слизь",
      "Slows the orb on contact.", "Замедляет шар при контакте.");
    yield return Card("peg_slime 4", slime, "Yolk", "Яичный желток",
      "Eggs coat pegs with yolk, changing how orbs bounce.", "Яйца покрывают штыри желтком, меняя отскок шаров.");
    yield return Card("SLIME_RUBBER", slime, "Bouncy slime", "Прыгучая слизь",
      "Makes the peg durable and increases the bounce.", "Делает штырь прочным и усиливает отскок.");
    yield return Card("SLIME_HEAL", slime, "Healing slime", "Лечащая слизь",
      "Heals 1 HP when activated. Upgrades can increase the healing.", "При активации восстанавливает 1 ОЗ. Усиление штыря может увеличить лечение.");
    yield return Card("SLIME_LIGHTNING", slime, "Lightning slime", "Электрическая слизь",
      "A hit also activates nearby pegs. Peg upgrades affect the number of targets.", "При попадании активирует соседние штыри. Число целей зависит от усиления штыря.");
    yield return Card("SLIME_DAMAGE", slime, "Double damage slime", "Слизь двойного урона",
      "Makes the peg durable and doubles its damage on hit.", "Делает штырь прочным и удваивает его урон при попадании.");
    yield return Card("SLIME_POISON", slime, "Poison slime", "Ядовитая слизь",
      "Each active coated peg damages the targeted enemy after movement.", "После перемещения выбранный враг получает урон за каждый активный штырь с этой слизью.");
    yield return Card("SLIME_SHIELD", slime, "Protective slime", "Защитная слизь",
      "Each coated peg reduces incoming damage. The slime melts away after use.", "Каждый покрытый штырь снижает входящий урон. После использования слизь тает.");
  }

  private static IEnumerable<GuideEntry> Nodes()
  {
    var combat = T("Combat", "Сражения");
    var travel = T("Exploration", "Путешествие");
    yield return Card("skull", combat, "Battle", "Бой", "Defeat the enemies to choose a reward.", "Победите врагов, чтобы выбрать награду.");
    yield return Card("boss_skull", combat, "Miniboss", "Мини-босс", "A tougher encounter with a relic reward.", "Сложный бой с реликвией в награду.");
    yield return Card("boss_skull", combat, "Boss", "Босс", "Defeat the area's guardian to finish the act.", "Победите стража области, чтобы завершить акт.");
    yield return Card("shop", travel, "Shop", "Магазин", "Spend gold on orbs, relics or removing an orb.", "Потратьте золото на шары, реликвии или удаление шара из колоды.");
    yield return Card("chest", travel, "Treasure", "Сокровище", "Open a chest to find a relic. Beware of mimics.", "В сундуке можно найти реликвию. Остерегайтесь мимиков.");
    yield return Card("q-mark", travel, "Unknown", "Неизвестность", "The encounter is revealed when you enter the node.", "Содержимое узла откроется при посещении.");
    yield return Card("q-mark", travel, "Scenario", "Событие", "Make a choice in a story encounter. Options can depend on your deck.", "Выберите действие в сюжетном событии. Варианты могут зависеть от колоды.");
    yield return Card("q-mark", travel, "Peg minigame", "Мини-игра", "Aim on a special pegboard to earn a reward.", "Получите награду за меткий выстрел на особой доске.");
  }
}
