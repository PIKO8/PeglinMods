using System.Collections.Generic;
using ContentLib.Api;
using ContentLib.Custom;
using ContentLib.Custom.Relic;
using ContentLib.Custom.Relic.Countdown;
using Peglin.ClassSystem;
using Relics;
using TestLibMod.Relic;

namespace TestLibMod.Index;

using static TestLibMod;

public static class ModRelics
{
  private const int SharpCoinDamage = 2;
  private static readonly TestEffectData.LightningOnHitData LightningData = new(15, 2, 3f, 0.2f);
  private const float GravityReduction = 0.25f;

  private static readonly TestEffectData.SlimeUpDamageData SlimeData = new(3,
    [Peg.SlimeType.Web, Peg.SlimeType.Slow, Peg.SlimeType.Yolk]);

  private static readonly TestEffectData.AmplifierCharacterRelicData AmplifierData = new(new Dictionary<Class, object>
  {
    { Class.Peglin, 1 },
    { Class.Balladin, 1 },
    { Class.Spinventor, 1 },
    { Class.Roundrel, 1 }
  });

  private static readonly (float goldMultiplier, int weakTimer) WeakeningGreedData = (10f, 8);
  private const int WeakeningGoldStrength = 1;

  public static RelicEntry<CustomRelic<int>> SharpCoin { get; private set; } = null!;
  public static RelicEntry<CustomRelic<TestEffectData.LightningOnHitData>> FeatherLightningBird { get; private set; } = null!;
  public static RelicEntry<CustomRelic<float>> Euphoria { get; private set; } = null!;
  public static RelicEntry<CustomRelic<TestEffectData.SlimeUpDamageData>> SlimeKing { get; private set; } = null!;
  public static RelicEntry<CustomRelic> BossRush { get; private set; } = null!;
  public static RelicEntry<CustomRelic<TestEffectData.AmplifierCharacterRelicData>> Amplifier { get; private set; } = null!;
  public static RelicEntry<CustomRelic> MirrorShield { get; private set; } = null!;
  public static RelicEntry<CustomRelic<(float goldMultiplier, int weakTimer)>> WeakeningGreed { get; private set; } = null!;
  public static RelicEntry<CustomRelic<int>> WeakeningGold { get; private set; } = null!;

  public static void Register()
  {
    SharpCoin = Reg
      .Relic("sharp_coin", SharpCoinDamage)
      .LocalizeName(Lang.English, "Sharp Coin")
      .LocalizeDescription(Lang.English,
        $"{StyleApi.Damage($"Deals {SharpCoinDamage} damage to all enemies")} to each {StyleApi.CoinOnly} collected")
      .LocalizeName(Lang.Russian, "Острая монетка")
      .LocalizeDescription(Lang.Russian,
        $"{StyleApi.Damage($"Наносит всем врагам {SharpCoinDamage} урона")} за каждое собранное {StyleApi.CoinOnly}")
      .WithIcon("sharp_coin")
      .Register();

    FeatherLightningBird = Reg
      .Relic("feather_lightning_bird", LightningData)
      .LocalizeName(Lang.English, "Feather Lightning Bird")
      .LocalizeDescription(Lang.English,
        $"Every {LightningData.Cooldown} {StyleApi.Peg} {StyleApi.Hit("hits")} {LightningData.CountZip} nearest {StyleApi.Peg}")
      .LocalizeName(Lang.Russian, "Перо Гром-птицы")
      .LocalizeDescription(Lang.Russian,
        $"Каждые {LightningData.Cooldown} {StyleApi.Peg} {StyleApi.Hit("задевает")} {LightningData.CountZip} ближайших {StyleApi.Peg}")
      .WithIcon("feather_thunder_bird")
      // .WithModifier(new RelicModifier.Cooldown(LightningData.Cooldown))
      .WithCountdownDriver(() => RelicCountdownDrivers.Countdown(LightningData.Cooldown))
      .WithGlobalRarity(RelicRarity.RARE)
      .Register();

    Euphoria = Reg
      .Relic("euphoria", GravityReduction)
      .LocalizeName(Lang.English, "Euphoria")
      .LocalizeDescription(Lang.English, $"Reduces gravity strength for balls by {(int)(GravityReduction * 100)}%")
      .LocalizeName(Lang.Russian, "Эйфория")
      .LocalizeDescription(Lang.Russian, $"Снижает силу гравитации для шаров на {(int)(GravityReduction * 100)}%")
      .WithIcon("euphoria")
      .WithGlobalRarity(RelicRarity.BOSS)
      .Register();

    SlimeKing = Reg
      .Relic("slime_king", SlimeData)
      .LocalizeName(Lang.English, "The King of Slimes")
      .LocalizeDescription(Lang.English,
        $"{StyleApi.Activate("Activate")} {StyleApi.Peg} covered by slime or jelly, increases damage by {SlimeData.Mult}x")
      .LocalizeName(Lang.Russian, "Король Слизней")
      .LocalizeDescription(Lang.Russian,
        $"{StyleApi.Activate("Активация")} {StyleApi.Peg} покрытых паутиной или желе, увеличивает урон в {SlimeData.Mult} раза")
      .WithIcon("slime_king")
      .Register();

    BossRush = Reg
      .Relic("boss_rush")
      .LocalizeName(Lang.English, "Boss Rush")
      .LocalizeDescription(Lang.English, "All rooms are replaced with boss rooms")
      .LocalizeName(Lang.Russian, "Босс-Раш")
      .LocalizeDescription(Lang.Russian, "Все комнаты заменены на босс-комнаты")
      .WithIcon("boss_rush")
      .WithGlobalRarity(RelicRarity.UNAVAILABLE)
      .Register();

    Amplifier = Reg
      .Relic("amplifier", AmplifierData)
      .LocalizeName(Lang.English, "Amplifier")
      .LocalizeDescription(Lang.English, "Increases the power of the character's relics.")
      .LocalizeName(Lang.Russian, "Усилитель")
      .LocalizeDescription(Lang.Russian, "Усиливает реликвию персонажа.")
      .WithIcon("amplifier")
      .Register();

    MirrorShield = Reg
      .Relic("mirror_shield")
      .LocalizeName(Lang.English, "The Mirror Shield")
      .LocalizeDescription(Lang.English, $"{StyleApi.ReflectIcon}Reflection 10 at the start of the battle")
      .LocalizeName(Lang.Russian, "Зеркальный щит")
      .LocalizeDescription(Lang.Russian, $"В начале боя даёт {StyleApi.ReflectIcon}Отражение 10")
      .WithGlobalRarity(RelicRarity.UNAVAILABLE)
      .Register();

    WeakeningGreed = Reg
      .Relic("weakening_greed", WeakeningGreedData)
      .LocalizeName(Lang.English, "Weakening Greed")
      .LocalizeDescription(Lang.English,
        $"Gives {ModStatusEffects.DebuffStrength?.StyleDesc("Deflataball 1")} for every {WeakeningGreedData.weakTimer} collected {StyleApi.CoinOnly}. {StyleApi.Gold} received x{WeakeningGreedData.goldMultiplier}{ModStatusEffects.DebuffCrit?.StyleDesc("")}{ModStatusEffects.DebuffBalance?.StyleDesc("")}")
      .LocalizeName(Lang.Russian, "Ослабляющая жадность")
      .LocalizeDescription(Lang.Russian,
        $"Даёт {ModStatusEffects.DebuffStrength?.StyleDesc("Сдутошарие 1")} за каждое {WeakeningGreedData.weakTimer} собранное {StyleApi.CoinOnly}. Получаемое {StyleApi.Gold} x{WeakeningGreedData.goldMultiplier}")
      // .WithModifier(new RelicModifier.Cooldown(WeakeningGreedData.weakTimer))
      .WithCountdownDriver(() => RelicCountdownDrivers.Countdown(WeakeningGreedData.weakTimer))
      .WithGlobalRarity(RelicRarity.COMMON)
      .Register();

    WeakeningGold = Reg
      .Relic("weakening_gold", WeakeningGoldStrength)
      .LocalizeName(Lang.English, "Weakening Gold")
      .LocalizeDescription(Lang.English,
        $"Gives the targeted enemy {StyleApi.Strength($"Muscircle {WeakeningGoldStrength}")} or {ModStatusEffects.DebuffStrength?.TextIcon} {ModStatusEffects.DebuffStrength?.StyleDesc($"Deflataball {WeakeningGoldStrength}", false)} for every collected {StyleApi.CoinOnly}")
      .LocalizeName(Lang.Russian, "Ослабляющее золото")
      .LocalizeDescription(Lang.Russian,
        $"Даёт выбранному врагу {StyleApi.Strength($"Круглипцис {WeakeningGoldStrength}")} или {ModStatusEffects.DebuffStrength?.TextIcon} {ModStatusEffects.DebuffStrength?.StyleDesc($"Сдутошарие {WeakeningGoldStrength}", false)} за каждое собранное {StyleApi.CoinOnly}")
      .WithGlobalRarity(RelicRarity.COMMON)
      .Register();
  }
}