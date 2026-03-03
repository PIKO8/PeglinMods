using Battle.Attacks;
using DevMod.Utils;
using HarmonyLib;
using JetBrains.Annotations;
using PeglinUI.LoadoutManager;
using Relics;
using Saving;

namespace DevMod.Patches;

[HarmonyPatch(typeof(LoadoutIcon))]
public static class LoadoutIconPatch
{
  [CanBeNull] internal static Relic SelectedRelic { get; private set; }
  [CanBeNull] internal static Attack SelectedOrb { get; private set; }
  [CanBeNull] internal static LoadoutIcon SelectedLoadoutIcon { get; private set; }
  internal static bool IsSelected => SelectedLoadoutIcon != null;
  internal static bool IsRelicSelected => SelectedRelic != null;

  [HarmonyPostfix]
  [HarmonyPatch("HideTooltip")]
  static void HideTooltipPostfix()
  {
    if (IsRelicSelected) SelectedRelic = null;
    else SelectedOrb = null;
    SelectedLoadoutIcon = null;
  }

  [HarmonyPostfix]
  [HarmonyPatch("ShowTooltipOrb")]
  private static void ShowTooltipOrbPostfix(LoadoutIcon __instance, Attack ____attack)
  {
    SelectedLoadoutIcon = __instance;
    SelectedOrb = ____attack;
  }

  [HarmonyPostfix]
  [HarmonyPatch("ShowTooltipRelic")]
  private static void ShowTooltipRelicPostfix(LoadoutIcon __instance, Relic ____relic)
  {
    SelectedLoadoutIcon = __instance;
    SelectedRelic = ____relic;
  }

  [HarmonyPostfix]
  [HarmonyPatch("ShowTooltipControllerRelic")]
  private static void ShowTooltipControllerRelicPostfix(LoadoutIcon __instance, Relic ____relic)
  {
    SelectedLoadoutIcon = __instance;
    SelectedRelic = ____relic;
  }

  [HarmonyPostfix]
  [HarmonyPatch("ShowTooltipControllerOrb")]
  private static void ShowTooltipControllerOrbPostfix(LoadoutIcon __instance, Attack ____attack)
  {
    SelectedLoadoutIcon = __instance;
    SelectedOrb = ____attack;
  }

  public static bool UnlockSelectedRelic()
  {
    if (SelectedLoadoutIcon != null && SelectedRelic != null &&
        !PersistentPlayerData.Instance.IsRelicUnlocked(SelectedRelic.effect))
    {
      PersistentPlayerData.Instance.SetRelicUnlocked(SelectedRelic.effect);
      SelectedLoadoutIcon.InitializeRelic(SelectedRelic);
      DevMod.Logger.LogInfo($"Unlocking Relic '{SelectedRelic.name}'");
      return true;
    }

    DevMod.Logger.LogInfo($"Failed to unlock relic '{SelectedRelic?.name}'");
    return false;
  }

  public static bool LockSelectedRelic()
  {
    if (SelectedLoadoutIcon != null && SelectedRelic != null &&
        PersistentPlayerData.Instance.IsRelicUnlocked(SelectedRelic.effect))
    {
      PersistentPlayerData.Instance.SetRelicLocked(SelectedRelic.effect);
      SelectedLoadoutIcon.InitializeRelic(SelectedRelic);
      DevMod.Logger.LogInfo($"Locking Relic '{SelectedRelic.name}'");
      return true;
    }

    DevMod.Logger.LogInfo($"Failed to lock relic '{SelectedRelic?.name}'");
    return false;
  }

  private static int GetAmountFromIcon(LoadoutIcon icon)
  {
    string textValue = icon.text?.text;
    if (string.IsNullOrEmpty(textValue))
      return 0;

    if (textValue.StartsWith("x") && int.TryParse(textValue.Substring(1), out int amount))
    {
      return amount;
    }

    return 0;
  }

  public static bool UnlockSelectedOrb()
  {
    if (SelectedLoadoutIcon != null && SelectedOrb != null &&
        !PersistentPlayerData.Instance.IsOrbUnlocked(SelectedOrb.locNameString))
    {
      PersistentPlayerData.Instance.SetOrbUnlocked(SelectedOrb.locNameString);
      SelectedLoadoutIcon.InitializeOrb(SelectedOrb.gameObject, GetAmountFromIcon(SelectedLoadoutIcon));
      DevMod.Logger.LogInfo($"Unlocking Orb '{SelectedOrb.name}'");
      return true;
    }

    DevMod.Logger.LogInfo($"Failed to unlock orb '{SelectedOrb?.name}'");
    return false;
  }

  public static bool LockSelectedOrb()
  {
    if (SelectedLoadoutIcon != null && SelectedOrb != null &&
        PersistentPlayerData.Instance.IsOrbUnlocked(SelectedOrb.locNameString))
    {
      PersistentPlayerData.Instance.SetOrbLocked(SelectedOrb.locNameString);
      SelectedLoadoutIcon.InitializeOrb(SelectedOrb.gameObject, GetAmountFromIcon(SelectedLoadoutIcon));
      DevMod.Logger.LogInfo($"Locking Orb '{SelectedOrb.name}'");
      return true;
    }

    DevMod.Logger.LogInfo($"Failed to lock orb '{SelectedOrb?.name}'");
    return false;
  }

  public static bool UnlockSelected()
  {
    if (!IsSelected) return false;
    return IsRelicSelected ? UnlockSelectedRelic() : UnlockSelectedOrb();
  }

  public static bool LockSelected()
  {
    if (!IsSelected) return false;
    return IsRelicSelected ? LockSelectedRelic() : LockSelectedOrb();
  }
}