using System.Collections.Generic;
using System.Linq;
using ContentLib.Custom;
using HarmonyLib;
using PeglinUI.LoadoutManager;
using Relics;

namespace ContentLib.Patches;

[HarmonyPatch(typeof(LoadoutManager))]
internal static class LoadoutManagerPatch
{
  private static bool _isInitialized = false;
  private static readonly List<CustomRelic> CustomRelics = new List<CustomRelic>();

  [HarmonyPrefix]
  [HarmonyPatch("Awake")]
  public static bool AwakePrefix(ref RelicSet ____globalRelics)
  {
    if (!_isInitialized)
    {
      _isInitialized = true;
      ____globalRelics.relics.AddRange(CustomRelics.Select(x => x.GetRelic()));
    }
    return true;
  }

  public static void AddCustomRelics(CustomRelic[] customRelics)
  {
    if (_isInitialized) throw new System.Exception("Cannot add custom relics after the game has started.");
    CustomRelics.AddRange(customRelics);
  }
}