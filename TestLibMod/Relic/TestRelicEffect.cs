using System;
using System.Collections.Generic;
using System.Linq;
using ContentLib.Api;
using Peglin.ClassSystem;
using Relics;

namespace TestLibMod.Relic;

public static class TestRelicEffect
{
  public static EffectObject<int> CollectingGoldCausesDamage { get; } = new(2); // Sharp Coin, data - damage

  public static EffectObject<TestEffectData.LightningOnHitData> LightningOnHit { get; }
    = new(new TestEffectData.LightningOnHitData(15, 2, 3f, 0.2f));

  public static EffectObject<float> GravityReduction { get; } = new(0.25f);

  public static EffectObject<TestEffectData.SlimeUpDamageData> SlimeUpDamage { get; }
    = new(new TestEffectData.SlimeUpDamageData(3, [Peg.SlimeType.Web, Peg.SlimeType.Slow, Peg.SlimeType.Yolk]));

  public static EffectObject OnlyBosses { get; } = new();

  public static EffectObject<TestEffectData.AmplifierCharacterRelicData> AmplifierCharacterRelic { get; } = new(
    new TestEffectData.AmplifierCharacterRelicData(
      new Dictionary<Class, object>
      {
        { Class.Peglin, 1 }, // additional choice
        { Class.Balladin, 1 }, // shield count modifier for crit
        { Class.Spinventor, 1 }, // additional unic orbs
        { Class.Roundrel, 1 } // additional proc relic
      }
    ));

  public static EffectObject<(float goldMultiplier, int weakTimer)> WeakeningGreed { get; } = new((2f, 32));
  public static EffectObject<int> WeakeningGold { get; } = new(1);
  
  private static int _nextIndex = 0;

  public class EffectObject : AbstractRelicEffect
  {
    public EffectObject()
    {
      Index = _nextIndex++;
    }

    public override int Index { get; }

    protected override RelicEffect ToEffect()
    {
      return ContentApi.RelicEffectFromInt(Index, TestLibMod.Instance);
    }
  }

  public class EffectObject<TData>(TData data) : EffectObject
  {
    public TData Data { get; } = data;
  }
}

public static class TestEffectData
{
  public class LightningOnHitData(int cooldown, int countZip, float distance, float duration)
  {
    public int Cooldown { get; } = cooldown;
    public int CountZip { get; } = countZip;
    public float Distance { get; } = distance;
    public float Duration { get; } = duration;
  }

  public class SlimeUpDamageData(int mult, Peg.SlimeType[] slimeTypes)
  {
    public int Mult { get; } = mult;
    public List<Peg.SlimeType> SlimeTypes { get; } = slimeTypes.ToList();
  }

  public class AmplifierCharacterRelicData(Dictionary<Class, object> subData)
  {
    // public class SpinventorAmplifierData(int damage, int crit, int unicOrbs)
    // {
    //   public int Damage { get; } = damage; // additional damage
    //   public int Crit { get; } = crit; // additional crit
    //   public int UnicOrbs { get; } = unicOrbs; // additional unic orbs
    // }


    public readonly Dictionary<Class, object> SubData = subData;

    public int Peglin => (int)SubData[Class.Peglin];
    public int Balladin => (int)SubData[Class.Balladin];
    public int Spinventor => (int)SubData[Class.Spinventor];
    public int Roundrel => (int)SubData[Class.Roundrel];

    public T GetData<T>(Class characterClass) where T : class => (T)SubData[characterClass];
    public void SetData(Class characterClass, object data) => SubData[characterClass] = data;
  }
}