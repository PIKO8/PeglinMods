using HarmonyLib;
using PeglinUI.LoadoutManager;
using Relics;

namespace DevMod.Patches;

[HarmonyPatch(typeof(LoadoutManager))]
internal static class LoadoutManagerPatches
{

  [HarmonyPrefix]
  [HarmonyPatch("Awake")]
  public static bool Awake_Prefix(RelicSet ____globalRelics)
  {
    DevModMono.Instance.globalRelics = ____globalRelics;
    return true;
  }
}