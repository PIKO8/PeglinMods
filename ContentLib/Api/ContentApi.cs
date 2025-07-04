using System;
using ContentLib.Custom;
using Relics;

namespace ContentLib.Api;

public static class ContentApi
{

  public static void RegisterContent(this IContentPlugin plugin)
  {
    StaticData.Register(plugin);
  }
  

  public static RelicEffect RelicEffectFromInt(int relicEffect, IContentPlugin plugin)
  {
    return StaticData.RelicEffectFromInt(relicEffect, plugin.GetPluginId());
  }
  
}