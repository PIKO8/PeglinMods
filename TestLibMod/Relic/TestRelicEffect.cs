using ContentLib.Api;
using Relics;

namespace TestLibMod.Relic;

public class TestRelicEffect(int effect) : AbstractRelicEffect {

  public static TestRelicEffect CollectingGoldCausesDamage => new TestRelicEffect(0); // Sharp Coin


  public override int Index { get; } = effect;

  protected override RelicEffect ToEffect()
  {
    return ContentApi.RelicEffectFromInt(Index, TestLibMod.Inst);
  }
}