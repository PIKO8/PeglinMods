using ContentLib.Api;
using HarmonyLib;

namespace ContentLib.Patches;

[HarmonyPatch(typeof(GameInit))]
public class GameInitPatch
{
  [HarmonyPostfix]
  [HarmonyPatch("Start")]
  public static void StartPostfix(DeckManager ____deckManager)
  {
    if (____deckManager == null)
    {
      ContentLib.Logger.LogWarning("DeckManager is null in GameInit.Start");
      return;
    }

    ContentApi.InvokeDeckManagerInit(____deckManager);
  }
}