using System;
using System.Collections.Generic;
using System.Linq;
using ContentLib.Api;
using Peglin.ClassSystem;
using Relics;

namespace TestLibMod.Relic;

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