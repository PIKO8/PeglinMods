using HarmonyLib;
using ProfileMod.Api.Files;

namespace ProfileMod.Patches;

[HarmonyPatch(typeof(SaveObjectData))]
public static class SaveObjectDataPatch
{

  [HarmonyPatch(nameof(SaveObjectData.Save))]
  [HarmonyPrefix]
  public static bool SavePrefix(SaveObjectData __instance, int ____saveType)
  {
    // ProfileMod.Logger.LogInfo($"[SaveObjectDataPatch.SavePrefix] Save called, SaveObjectData.Type: {__instance.GetType().Name}, SaveType: {____saveType}");
    if (____saveType == -1 && __instance is SaveModDataContainer modDataContainer)
    {
      modDataContainer.Save();
      return false;
    }
    return true;
  }
  
}