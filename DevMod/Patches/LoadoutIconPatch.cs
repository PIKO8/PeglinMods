using Battle.Attacks;
using DevMod.Utils;
using HarmonyLib;
using PeglinUI.LoadoutManager;
using Relics;
using Saving;

namespace DevMod.Patches;

[HarmonyPatch(typeof(LoadoutIcon))]
public static class LoadoutIconPatch
{
  internal static Relic? SelectedRelic { get; private set; }
  internal static Attack? SelectedOrb { get; private set; }
  internal static LoadoutIcon? SelectedLoadoutIcon { get; private set; }
  internal static bool IsRelicSelected => SelectedRelic != null;

  [HarmonyPostfix]
  [HarmonyPatch("HideTooltip")]
  static void HideTooltipPostfix()
  {
    SelectedRelic = null;
    SelectedOrb = null;
    SelectedLoadoutIcon = null;
  }

  [HarmonyPostfix]
  [HarmonyPatch("ShowTooltipOrb")]
  private static void ShowTooltipOrbPostfix(LoadoutIcon __instance, Attack ____attack)
  {
    SelectedLoadoutIcon = __instance;
    SelectedRelic = null;
    SelectedOrb = ____attack;
  }

  [HarmonyPostfix]
  [HarmonyPatch("ShowTooltipRelic")]
  private static void ShowTooltipRelicPostfix(LoadoutIcon __instance, Relic ____relic)
  {
    SelectedLoadoutIcon = __instance;
    SelectedOrb = null;
    SelectedRelic = ____relic;
  }

  [HarmonyPostfix]
  [HarmonyPatch("ShowTooltipControllerRelic")]
  private static void ShowTooltipControllerRelicPostfix(LoadoutIcon __instance, Relic ____relic)
  {
    SelectedLoadoutIcon = __instance;
    SelectedOrb = null;
    SelectedRelic = ____relic;
  }

  [HarmonyPostfix]
  [HarmonyPatch("ShowTooltipControllerOrb")]
  private static void ShowTooltipControllerOrbPostfix(LoadoutIcon __instance, Attack ____attack)
  {
    SelectedLoadoutIcon = __instance;
    SelectedRelic = null;
    SelectedOrb = ____attack;
  }

  internal static Selection? Capture() => SelectedLoadoutIcon != null
    ? new Selection(SelectedLoadoutIcon, SelectedRelic, SelectedOrb)
    : null;

  public static bool UnlockSelectedRelic() => ChangeSelected(true, true);
  public static bool LockSelectedRelic() => ChangeSelected(false, true);
  public static bool UnlockSelectedOrb() => ChangeSelected(true, false);
  public static bool LockSelectedOrb() => ChangeSelected(false, false);
  public static bool UnlockSelected() => ChangeSelected(true, IsRelicSelected);
  public static bool LockSelected() => ChangeSelected(false, IsRelicSelected);

  private static bool ChangeSelected(bool unlock, bool forRelic) =>
    Capture() is { } selection && selection.IsRelic == forRelic && selection.SetUnlocked(unlock);

  internal sealed class Selection(LoadoutIcon icon, Relic? relic, Attack? orb)
  {
    internal bool IsRelic => relic != null;
    internal bool IsAvailable => icon != null && icon.isActiveAndEnabled && (relic != null || orb != null);
    internal string Name => relic != null ? relic.name : orb != null ? orb.name : "";

    internal bool SetUnlocked(bool unlock)
    {
      var data = PersistentPlayerData.Instance;
      if (!IsAvailable || data == null)
        return false;

      if (relic != null)
      {
        if (data.IsRelicUnlocked(relic.effect) == unlock)
          return false;
        data.SetRelicState(relic.effect, unlock);
        if (unlock) data.QueuedRelicUnlocks.Remove(relic.effect); // not span in end game screen
        icon.InitializeRelic(relic);
      }
      else if (orb != null)
      {
        if (data.IsOrbUnlocked(orb.locNameString) == unlock)
          return false;
        data.SetOrbState(orb.locNameString, unlock);
        if (unlock) data.QueuedOrbUnlocks.Remove(orb.locNameString); // not span in end game screen

        string? text = icon.text?.text;
        int amount = 0;
        if (!string.IsNullOrEmpty(text) && text!.StartsWith("x"))
          int.TryParse(text.Substring(1), out amount);
        icon.InitializeOrb(orb.gameObject, amount);
      }

      return true;
    }
  }
}
