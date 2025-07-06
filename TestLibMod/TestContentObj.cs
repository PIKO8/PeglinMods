using ContentLib.Api;
using ContentLib.Custom;
using ContentLib.Utils;
using Relics;
using TestLibMod.Relic;

namespace TestLibMod;

public class TestContentObj : ACustomContentObj
{
  private const int maxRelics = 15;
  public override int MaxRelics => maxRelics;

  public override CustomRelic[] Relics { get; } =
  [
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
    new CustomRelic.Builder("Feather Thunder Bird")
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
    new CustomRelic.Builder("Euphoria")
      .SetLocalization(Lang.Russian, "Эйфория", $"Снижает силу гравитации для шаров на {TestRelicEffect.GravityReduction.Data}%")
      .SetLocalization(Lang.English, "Euphoria", $"Reduces gravity strength for balls by {(int)(TestRelicEffect.GravityReduction.Data * 100)}%")
      .SetIcon(TestLibMod.Instance.AssetsLoader.GetSprite("euphoria"))
      .SetEffect(TestRelicEffect.GravityReduction)
      .SetGlobalRarity(RelicRarity.BOSS)
      .Build()
  ];
}