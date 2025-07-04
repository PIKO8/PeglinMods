using Relics;

namespace ContentLib.Api;

public abstract class AbstractRelicEffect
{
  public abstract int Index { get; }
  protected abstract RelicEffect ToEffect();
  
  public static implicit operator RelicEffect(AbstractRelicEffect effect) => effect.ToEffect();
}