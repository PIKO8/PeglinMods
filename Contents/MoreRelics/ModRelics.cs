using System;
using ContentLib.Api;
using ContentLib.Api.Relics;
using ContentLib.Api.Relics.Countdown;
using Relics;
using Effects = MoreStatusEffects.MoreStatusEffects;

namespace MoreRelics;

internal static class ModRelics
{
  internal const int AdrenalineThreshold = 10;

  internal static RelicEntry<CustomRelic> HeavyBurden { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> BattleCry { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> ColdCalculation { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> LuckyFace { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> DominoEffect { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> ReflectedGleam { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> HotPepper { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> Adrenaline { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> AceInTheHole { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> VolatileMixture { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> PowderMortar { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> DemolitionPick { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> Blowtorch { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> PressureGauge { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> BorrowedTime { get; private set; } = null!;
  internal static RelicEntry<CustomRelic> RechargeableBattery { get; private set; } = null!;

  internal static void Register(Registration registration)
  {
    var ballrenaline = Effects.Ballrenaline;
    var spinrush = Effects.Spinrush;
    var explosiballity = Effects.Explosiballity;

    HeavyBurden = RegisterRelic(registration, "heavy_burden", RelicRarity.COMMON,
      "Heavy Burden", "Тяжкое бремя",
      $"Gain {ballrenaline.StyleDesc("2 Ballrenaline")} before the first shot after each reload.",
      $"Перед первым выстрелом после каждой перезарядки получите {ballrenaline.StyleDesc("2 Шареналина")}.");

    BattleCry = RegisterRelic(registration, "battle_cry", RelicRarity.COMMON,
      "Battle Cry", "Боевой сигнал",
      $"Whenever you discard an orb, gain {ballrenaline.StyleDesc("1 Ballrenaline")}.",
      $"При сбросе шара получите {ballrenaline.StyleDesc("1 Шареналин")}.");

    ColdCalculation = RegisterRelic(registration, "cold_calculation", RelicRarity.COMMON,
      "Cold Calculation", "Холодный расчёт",
      $"Gain {spinrush.StyleDesc("5 Spinrush")} at the start of each battle.",
      $"В начале каждого боя получите {spinrush.StyleDesc("5 Шарокуража")}.");

    LuckyFace = RegisterRelic(registration, "lucky_face", RelicRarity.COMMON,
      "Lucky Face", "Счастливая грань",
      $"Each shot has a 1 in 6 chance to start with {spinrush.StyleDesc("3 Spinrush")}.",
      $"Каждый выстрел с шансом 1 из 6 получает {spinrush.StyleDesc("3 Шарокуража")}.");

    DominoEffect = RegisterRelic(registration, "domino_effect", RelicRarity.COMMON,
      "Domino Effect", "Эффект домино",
      $"Whenever an enemy is defeated, apply {explosiballity.StyleDesc("3 Explosiballity", player: false)} to the nearest surviving enemy.",
      $"При победе над врагом наложите {explosiballity.StyleDesc("3 Взрывоязвимости", player: false)} на ближайшего оставшегося врага.");

    ReflectedGleam = RegisterRelic(registration, "reflected_gleam", RelicRarity.COMMON,
      "Reflected Gleam", "Отражённый блеск",
      $"If your previous shot was not a crit, gain {spinrush.StyleDesc("1 Spinrush")} before your next shot.",
      $"Если предыдущий выстрел не был критическим, перед следующим выстрелом получите {spinrush.StyleDesc("1 Шарокураж")}.");

    HotPepper = RegisterRelic(registration, "hot_pepper", RelicRarity.COMMON,
      "Hot Pepper", "Острый перчик",
      $"Gain {ballrenaline.StyleDesc("1 Ballrenaline")} before the first shot after taking damage from an enemy attack.",
      $"Первый выстрел после получения урона от вражеской атаки получает {ballrenaline.StyleDesc("1 Шареналин")}.");

    Adrenaline = RegisterRelic(registration, "adrenaline", RelicRarity.COMMON,
      "Adrenaline", "Адреналин",
      $"Gain {ballrenaline.StyleDesc("2 Ballrenaline")} for every 10 HP lost.",
      $"За каждые 10 потерянных ОЗ получите {ballrenaline.StyleDesc("2 Шареналина")}.",
      CreateAdrenalineCountdown);

    AceInTheHole = RegisterRelic(registration, "ace_in_the_hole", RelicRarity.COMMON,
      "Ace in the Hole", "Туз в рукаве",
      $"Gain {spinrush.StyleDesc("2 Spinrush")} before the first shot after each reload.",
      $"Первый выстрел после каждой перезарядки получает {spinrush.StyleDesc("2 Шарокуража")}.");

    VolatileMixture = RegisterRelic(registration, "volatile_mixture", RelicRarity.COMMON,
      "Volatile Mixture", "Летучая смесь",
      $"Enemies spawn with {explosiballity.StyleDesc("5 Explosiballity", player: false)}.",
      $"Враги появляются с {explosiballity.StyleDesc("5 Взрывоязвимости", player: false)}.");

    PowderMortar = RegisterRelic(registration, "powder_mortar", RelicRarity.COMMON,
      "Powder Mortar", "Пороховая ступка",
      $"When you reload, apply {explosiballity.StyleDesc("3 Explosiballity", player: false)} to all enemies.",
      $"При перезарядке наложите {explosiballity.StyleDesc("3 Взрывоязвимости", player: false)} на всех врагов.");

    DemolitionPick = RegisterRelic(registration, "demolition_pick", RelicRarity.COMMON,
      "Demolition Pick", "Кирка подрывника",
      $"Attacks apply {explosiballity.StyleDesc("2 Explosiballity", player: false)} to enemies hit.",
      $"Атаки накладывают {explosiballity.StyleDesc("2 Взрывоязвимости", player: false)} на поражённых врагов.");

    Blowtorch = RegisterRelic(registration, "blowtorch", RelicRarity.COMMON,
      "Blowtorch", "Паяльная лампа",
      $"When the board refreshes, apply {explosiballity.StyleDesc("2 Explosiballity", player: false)} to the targeted enemy.",
      $"При обновлении стола наложите {explosiballity.StyleDesc("2 Взрывоязвимости", player: false)} на выбранного врага.");

    PressureGauge = RegisterRelic(registration, "pressure_gauge", RelicRarity.RARE,
      "Pressure Gauge", "Манометр",
      $"Apply 2 additional stacks whenever you apply {explosiballity.StyleDesc("Explosiballity", player: false)}.",
      $"При наложении {explosiballity.StyleDesc("Взрывоязвимости", player: false)} увеличивайте её количество на 2.");

    BorrowedTime = RegisterRelic(registration, "borrowed_time", RelicRarity.RARE,
      "Borrowed Time", "Время взаймы",
      $"After each shot, retain half your {ballrenaline.StyleDesc("Ballrenaline")} and {spinrush.StyleDesc("Spinrush")}, rounded down.",
      $"После выстрела сохраняется половина {ballrenaline.StyleDesc("Шареналина")} и {spinrush.StyleDesc("Шарокуража")}, округлённая вниз.");

    RechargeableBattery = RegisterRelic(registration, "rechargeable_battery", RelicRarity.RARE,
      "Rechargeable Battery", "Аккумулятор",
      $"{spinrush.StyleDesc("Spinrush")} does not wear off after non-critical shots.",
      $"{spinrush.StyleDesc("Шарокураж")} не исчезает после некритических выстрелов.");
  }

  private static RelicEntry<CustomRelic> RegisterRelic(Registration registration, string id, RelicRarity rarity,
    string englishName, string russianName, string englishDescription, string russianDescription,
    Func<RelicCountdownDriver>? countdown = null)
  {
    var builder = registration.Relic(id)
      .WithIcon(id)
      .WithGlobalRarity(rarity)
      .LocalizeName(Lang.English, englishName)
      .LocalizeDescription(Lang.English, englishDescription)
      .LocalizeName(Lang.Russian, russianName)
      .LocalizeDescription(Lang.Russian, russianDescription);
    if (countdown != null)
      builder.WithCountdownDriver(countdown);
    return builder.Register();
  }

  internal static RelicCountdownDriver CreateAdrenalineCountdown() =>
    RelicCountdownDrivers.Countdown(AdrenalineThreshold);
}
