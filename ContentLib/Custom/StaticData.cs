using System;
using System.Collections.Generic;
using Battle;
using ContentLib.Api;
using ContentLib.Patches;
using Relics;

namespace ContentLib.Custom;

internal static class StaticData
{
  private static Dictionary<string, ContentPluginData> _data = new();
  private static int _freeIndex = 2000;

  internal static Dictionary<RelicEffect, RelicModifier> _modifiers = new();

  internal static void Register(IContentPlugin<ACustomContentObj> plugin)
  {
    var data = new ContentPluginData(plugin);
    _data.Add(plugin.ModInfo.Id, data);
    LoadoutManagerPatch.AddCustomRelics(data.ContentObj.Relics);
    LocalizationManagerPatch.AddCustomRelics(data.ContentObj.Relics);
  }

  internal static RelicEffect RelicEffectFromInt(int relicEffect, string plugin)
  {
    if (_data.TryGetValue(plugin, out var data))
    {
      return data.GetEffect(relicEffect);
    }

    throw new KeyNotFoundException("No data found for plugin: " + plugin);
  }

  internal static int GetFreeIndex()
  {
    return _freeIndex;
  }

  internal static void UpdateFreeIndex(int index)
  {
    _freeIndex = index;
  }

  internal static void RegisterModifier(RelicEffect effect, RelicModifier modifier)
  {
    _modifiers.Add(effect, modifier);
  }
}