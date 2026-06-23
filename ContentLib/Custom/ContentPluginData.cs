using System;
using System.Collections.Generic;
using BepInEx;
using ContentLib.Api;
using ProfileMod.Api.Info;
using Relics;

namespace ContentLib.Custom;

public class ContentPluginData
{
  public IContentPlugin<ACustomContentObj> Plugin { get; }
  public ACustomContentObj ContentObj { get; }
  public Dictionary<int, RelicEffect> CustomToVanillaEffects { get; }

  public int StartRelicIndex { get; private set; }
  public int EndRelicIndex { get; private set; }
  public int ActualEndRelicIndex { get; private set; }
  public int MaxRelics => ContentObj.MaxRelics;
  public int CurrentMaxRelics => ContentObj.Relics.Length;


  public ContentPluginData(IContentPlugin<ACustomContentObj> plugin)
  {
    Plugin = plugin;
    ContentObj = plugin.Content;
    CustomToVanillaEffects = new Dictionary<int, RelicEffect>();
    if (ContentObj.Relics.Length > 0)
    {
      if (ContentObj.Relics.Length > ContentObj.MaxRelics)
        throw new Exception($"Content plugin {plugin.ModInfo.Id} has more relics than the maximum allowed.");
      int currentFreeIndex = StaticData.GetFreeIndex();
      StartRelicIndex = currentFreeIndex;
      foreach (var relic in ContentObj.Relics)
      {
        if (relic.Effect != null)
        {
          var effect = (RelicEffect)currentFreeIndex++;
          CustomToVanillaEffects.Add(relic.Effect.Index, effect);

          // Register modifier
          if (relic.Modifier != null)
            StaticData.RegisterModifier(effect, relic.Modifier);
        }
      }

      ActualEndRelicIndex = currentFreeIndex - 1;
      currentFreeIndex += ContentObj.MaxRelics - ContentObj.Relics.Length;
      EndRelicIndex = currentFreeIndex - 1;
      StaticData.UpdateFreeIndex(currentFreeIndex);
    }
  }

  public RelicEffect GetEffect(int customEffectId)
  {
    if (CustomToVanillaEffects.TryGetValue(customEffectId, out var effect)) return effect;
    throw new KeyNotFoundException($"No effect found for custom effect ID {customEffectId}");
  }
}