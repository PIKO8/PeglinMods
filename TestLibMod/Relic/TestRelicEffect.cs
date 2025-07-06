using System;
using ContentLib.Api;
using Relics;

namespace TestLibMod.Relic;

public static class TestRelicEffect
{
  public static EffectObject<int> CollectingGoldCausesDamage { get; } = new(2); // Sharp Coin, data - damage
  public static EffectObject<TestEffectData.LightningOnHitData> LightningOnHit { get; } 
    = new(new TestEffectData.LightningOnHitData(15, 3, 2f, 0.2f));
  
  public static EffectObject<float> GravityReduction { get; } = new(0.25f);
  
  private static int _nextIndex = 0;
  public class EffectObject<TData> : AbstractRelicEffect {
    public EffectObject(TData data = default)
    {
      Index = _nextIndex++;
      Data = data;
    }

    public override int Index { get; }
    public TData Data { get; }

    protected override RelicEffect ToEffect()
    {
      return ContentApi.RelicEffectFromInt(Index, TestLibMod.Instance);
    }
  }
}

public static class TestEffectData
{
  public class LightningOnHitData(int cooldown, int countZip, float radius, float duration)
  {
    public int Cooldown { get; } = cooldown;
    public int CountZip { get; } = countZip;
    public float Radius { get; } = radius;
    public float Duration { get; } = duration;
  }
}