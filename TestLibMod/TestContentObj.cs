using ContentLib.Api;
using ContentLib.Custom;
using TestLibMod.Relic;

namespace TestLibMod;

public class TestContentObj : ACustomContentObj
{
  private const int maxRelics = 15;
  public override int MaxRelics => maxRelics;

  public override CustomRelic[] Relics { get; } =
  [
    new CustomRelic.Builder("Sharp Coin")
      .SetIcon(TestLibMod.Instance.AssetsLoader.GetSprite("sharp_coin"))
      .SetEffect(TestRelicEffect.CollectingGoldCausesDamage)
      .SetLocalization(
        Lang.Russian, "Острая монетка", 
        $"<style=damage>Наносит всем врагам {TestRelicEffect.CollectingGoldCausesDamage.Data} урона</style> за каждое собранное <sprite name=\"COIN_ONLY\">"
        )
      .SetLocalization(
        Lang.English, "Sharp Coin",
        $"<style=damage>Deals {TestRelicEffect.CollectingGoldCausesDamage.Data} damage to all enemies</style> to each <sprite name=\"COIN_ONLY\"> collected"
        )
      .Build()
  ];
}