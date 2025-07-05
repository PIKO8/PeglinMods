using ContentLib.Api;
using Relics;

namespace TestLibMod.Relic;

public static class TestRelicEffect
{
  public static EffectObject<int> CollectingGoldCausesDamage => new(0, 1); // Sharp Coin, data - damage
  
  public class EffectObject<TData>(int effect, TData data = default) : AbstractRelicEffect {
    public override int Index { get; } = effect;
    public TData Data { get; } = data;

    protected override RelicEffect ToEffect()
    {
      return ContentApi.RelicEffectFromInt(Index, TestLibMod.Instance);
    }
  
  }
}