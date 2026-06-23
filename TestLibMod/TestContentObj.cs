using ContentLib.Api;
using ContentLib.Custom;
using ContentLib.Utils;
using Relics;
using TestLibMod.Relic;

namespace TestLibMod;

public class TestContentObj : ACustomContentObj
{
  private const int maxRelics = 100;
  public override int MaxRelics => maxRelics;

  public override CustomRelic[] Relics { get; } =
  [
    // Sharp Coin / Острая монетка
    new CustomRelic.Builder("Sharp Coin")
      .SetLocalization(
        Lang.Russian, "Острая монетка",
        $"{StyleApi.Damage($"Наносит всем врагам {TestRelicEffect.CollectingGoldCausesDamage.Data} урона")} за каждое собранное {StyleApi.CoinOnly}"
      )
      .SetLocalization(
        Lang.English, "Sharp Coin",
        $"{StyleApi.Damage($"Deals {TestRelicEffect.CollectingGoldCausesDamage.Data} damage to all enemies")} to each {StyleApi.CoinOnly} collected"
      )
      .SetIcon(TestLibMod.Instance.AssetsLoader.GetSprite("sharp_coin"))
      .SetEffect(TestRelicEffect.CollectingGoldCausesDamage)
      .Build(),
    
    // Feather Lightning Bird / Перо Гром-птицы
    new CustomRelic.Builder("Feather Lightning Bird")
      .SetEnglishDescription(TestRelicEffect.LightningOnHit.Data.Let(it =>
        $"Every {it.Cooldown} {StyleApi.Peg} {StyleApi.Hit("hits")} {it.CountZip} nearest {StyleApi.Peg}"
      ))
      .SetLocalization(
        Lang.Russian, "Перо Гром-птицы",
        TestRelicEffect.LightningOnHit.Data.Let(it =>
          $"Каждые {it.Cooldown} {StyleApi.Peg} {StyleApi.Hit("задевает")} {it.CountZip} ближайших {StyleApi.Peg}"
        ))
      .SetIcon(TestLibMod.Instance.AssetsLoader.GetSprite("feather_thunder_bird"))
      .SetEffect(TestRelicEffect.LightningOnHit)
      .SetModifier(new RelicModifier.Cooldown(TestRelicEffect.LightningOnHit.Data.Cooldown))
      .SetGlobalRarity(RelicRarity.RARE)
      .Build(),
    
    // Euphoria / Эйфория
    new CustomRelic.Builder("Euphoria")
      .SetLocalization(Lang.Russian, "Эйфория",
        $"Снижает силу гравитации для шаров на {(int)(TestRelicEffect.GravityReduction.Data * 100)}%")
      .SetLocalization(Lang.English, "Euphoria",
        $"Reduces gravity strength for balls by {(int)(TestRelicEffect.GravityReduction.Data * 100)}%")
      .SetIcon(TestLibMod.Instance.AssetsLoader.GetSprite("euphoria"))
      .SetEffect(TestRelicEffect.GravityReduction)
      .SetGlobalRarity(RelicRarity.BOSS)
      .Build(),
    
    // Slime King / Король Слизней
    new CustomRelic.Builder("Slime King")
      .SetEnglishName("The King of Slimes")
      .SetLocalization(Lang.Russian, "Король Слизней",
        $"{StyleApi.Activate("Активация")} {StyleApi.Peg} покрытых паутиной или желе, увеличивает урон в {TestRelicEffect.SlimeUpDamage.Data.Mult} раза")
      .SetEnglishDescription(
        $"{StyleApi.Activate("Activate")} {StyleApi.Peg} covered by slime or jelly, increases damage by {TestRelicEffect.SlimeUpDamage.Data.Mult}x")
      .SetIcon(TestLibMod.Instance.AssetsLoader.GetSprite("slime_king"))
      .SetEffect(TestRelicEffect.SlimeUpDamage)
      .Build(),
    
    // Boss Rush / Босс-Раш
    new CustomRelic.Builder("Boss Rush")
      .SetGlobalRarity(RelicRarity.UNAVAILABLE) // Not working
      .SetEnglishDescription("All rooms are replaced with boss rooms")
      .SetLocalization(Lang.Russian, "Босс-Раш", "Все комнаты заменены на босс-комнаты")
      .SetIcon(TestLibMod.Instance.AssetsLoader.GetSprite("boss_rush"))
      .SetEffect(TestRelicEffect.OnlyBosses)
      .Build(),
    
    // Amplifier / Усилитель
    new CustomRelic.Builder("Amplifier")
      .SetEnglishDescription("Increases the power of the character's relics.")
      .SetLocalization(Lang.Russian, "Усилитель", "Усиливает реликвию персонажа.")
      .SetEffect(TestRelicEffect.AmplifierCharacterRelic)
      .SetIcon(TestLibMod.Instance.AssetsLoader.GetSprite("amplifier"))
      .Build(),
    
    // The Mirror Shield / Зеркальный щит
    new CustomRelic.Builder("The Mirror Shield")
      .SetGlobalRarity(RelicRarity.UNAVAILABLE) // Not working
      .SetEnglishDescription($"{StyleApi.ReflectIcon}Reflection 10 at the start of the battle")
      .SetLocalization(Lang.Russian, "Зеркальный щит", $"В начале боя даёт {StyleApi.ReflectIcon}Отражение 10")
      .Build(),
  ];
}