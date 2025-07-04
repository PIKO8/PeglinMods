using System;
using System.Collections.Generic;
using ContentLib.Api;
using Relics;

namespace ContentLib.Custom;

public class ContentPluginData
{
  public IContentPlugin Plugin { get; }
  public ACustomContentObj ContentObj { get; }
  public Dictionary<int, RelicEffect> CustomToVanillaEffects { get; }

  public ContentPluginData(IContentPlugin plugin)
  {
    Plugin = plugin;
    ContentObj = plugin.GetObj();
    CustomToVanillaEffects = new Dictionary<int, RelicEffect>();
    if (ContentObj.Relics.Length > 0)
    {
      foreach (var relic in ContentObj.Relics)
      {
        if (relic.Effect != null)
          CustomToVanillaEffects.Add(relic.Effect.Index, (RelicEffect)relic.Effect);
      }
    }
  }

  public RelicEffect GetEffect(int customEffectId)
  {
    if (CustomToVanillaEffects.TryGetValue(customEffectId, out var effect)) return effect;
    throw new KeyNotFoundException($"No effect found for custom effect ID {customEffectId}");
  }
  
}