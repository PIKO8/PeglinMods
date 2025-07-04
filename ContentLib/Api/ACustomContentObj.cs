using System.Collections.Generic;
using ContentLib.Custom;

namespace ContentLib.Api;

public abstract class ACustomContentObj
{
  public virtual CustomRelic[] Relics => [];
  // public virtual int MaxRelics => Relics.Length;

}