using ContentLib.Api;
using ContentLib.Custom.Relic;
using HarmonyLib;

namespace ContentLib.Patches.Relic;

[HarmonyPatch(typeof(RelicIcon))]
public class RelicIconPatch
{
  [HarmonyPatch(nameof(RelicIcon.ResetCountdownText))]
  [HarmonyPrefix]
  public static bool ResetCountdownTextPrefix(RelicIcon __instance)
  {
    if (__instance.relic is ModRelic modRelic)
    {
      var text = CustomRelicManager.Instance.GetCountdownText(modRelic);
      if (text == null)
      {
        __instance.HideCountdownText();
      }
      else
      {
        __instance.SetCountdownText(text);
      }
      return false;
    }
    return true;
  }
}