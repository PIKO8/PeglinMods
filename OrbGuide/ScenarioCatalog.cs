using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using I2.Loc;

namespace OrbGuide;

internal static partial class Catalog
{
  // Use only known conversation IDs. Do not expose arbitrary unused dialogue or evaluate game scripts.
  private static readonly Dictionary<string, string> ScenarioTitles = new()
  {
    ["Castle.AggressiveBrickSlimes"] = "Агрессивные слизни",
    ["Castle.OldBrickSlime"] = "Старый слизень",
    ["Castle.PeglinChef"] = "Повар-пеглин",
    ["CrowClearing"] = "Воронья поляна",
    ["Forest.BrambleTree"] = "Колючее дерево",
    ["Forest.HealingClearing"] = "Целебная поляна",
    ["General.DuplicationAltar"] = "Алтарь удвоения",
    ["General.EldritchAltar"] = "Потусторонний алтарь",
    ["General.Gambler"] = "Азартный игрок",
    ["General.GamblerInvestmentReturn"] = "Возврат вложений",
    ["General.HelpfulSpirits"] = "Добрые духи",
    ["General.MidasOrb"] = "Шар Мидаса",
    ["General.MirrorDuplication"] = "Зеркало удвоения",
    ["General.MirrorRemove"] = "Зеркало удаления",
    ["General.Orbelisk"] = "Шарелиск",
    ["General.Orbelisk2"] = "Шарелиск II",
    ["General.PeglinEcho"] = "Эхо пеглина",
    ["General.PortableForge"] = "Походная кузница",
    ["General.RemoveOrUpgradeStones"] = "Судьба камней",
    ["General.ScaryHaglin"] = "Жуткая ведьма",
    ["General.SecretTunnel"] = "Тайный тоннель",
    ["General.Vampire"] = "Вампир",
    ["General.Waterfall"] = "Водопад",
    ["HaglinScouting"] = "Разведка ведьмы",
    ["Inferno"] = "Пожар",
    ["Mines.ForestPortal"] = "Портал в лес",
    ["Mines.Minecart"] = "Вагонетка",
    ["Mines.MirrorTunnel"] = "Зеркальный тоннель",
    ["MysteriousAltar"] = "Таинственный алтарь",
    ["ShinyOre"] = "Сверкающая руда",
    ["SlimyPath"] = "Скользкая тропа",
    ["SunnyClearing"] = "Солнечная поляна",
    ["Thunderstorm"] = "Гроза",
    ["General.RainbowSlime"] = "Радужный слизень",
    ["Mines.GiantBrickSlime"] = "Гигантский слизень",
    ["Act4.FriendlyPresence"] = "Дружелюбное присутствие",
    ["General.AncientBattle"] = "Древняя битва"
  };

  private static IEnumerable<GuideEntry> Scenarios()
  {
    const string prefix = "Dialogue System/Conversation/Scenario.";
    var introductions = LocalizationManager.GetTermsList()
      .Where(k => k.StartsWith(prefix, StringComparison.Ordinal) && k.EndsWith("/Dialogue Text", StringComparison.Ordinal))
      .OrderBy(k => k, StringComparer.Ordinal)
      .ToLookup(k => k.Substring(prefix.Length).Split('/')[0]);
    foreach (var (id, russian) in ScenarioTitles)
    {
      if (!introductions.Contains(id)) continue;
      var area = id.Split('.')[0] switch
      {
        "Castle" => T("Castle", "Замок"),
        "Mines" => T("Mines", "Шахты"),
        "Forest" => T("Forest", "Лес"),
        "Act4" => T("Core", "Ядро"),
        _ => T("Other", "Прочее")
      };
      string Intro()
      {
        var line = introductions[id].Select(k => Text(k)).FirstOrDefault(s => !string.IsNullOrWhiteSpace(s));
        return Regex.Replace(line ?? "", @"\[[^\]]*\]", "…");
      }
      var name = Regex.Replace(id.Split('.').Last(), @"(?<=[a-z])(?=[A-Z0-9])", " ");
      yield return new GuideEntry(T(name, russian), area, BaseGame, Icons.GetValueOrDefault("q-mark"), Intro) { Discovered = Discoveries.Visited(id) };
    }
  }
}
