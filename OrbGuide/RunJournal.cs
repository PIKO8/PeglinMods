using System;
using System.Collections.Generic;
using System.Linq;
using ContentLib.Api.Relics;
using HarmonyLib;
using Peglin.PegMinigame;
using PeglinUI;
using PeglinUI.PostBattle;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
using Relics;
using Scenarios;
using Scenarios.Shop;
using UnityEngine;

namespace OrbGuide;

[HarmonyPatch]
internal static class RunJournal
{
  [Serializable]
  private sealed class SaveData
  {
    public int[] Skipped = [];
  }

  private static readonly HashSet<RelicEffect> Skipped = [];
  internal static bool Contains(RelicEffect effect) => Skipped.Contains(effect);

  [HarmonyPostfix, HarmonyPatch(typeof(RelicManager), nameof(RelicManager.Reset))]
  private static void Reset() => Skipped.Clear();

  [HarmonyPostfix, HarmonyPatch(typeof(RelicManager), nameof(RelicManager.SaveRelicData))]
  private static void Save()
  {
    try
    {
      var data = new SaveData { Skipped = Skipped.Select(x => (int)x).ToArray() };
      new SaveModDataContainer(ModDataContainer.Create(data), CustomSaveTypes.Run, true).Save();
    }
    catch (Exception e)
    {
      Plugin.Log.LogWarning($"Could not save skipped relics. {e}");
    }
  }

  [HarmonyPostfix, HarmonyPatch(typeof(RelicManager), nameof(RelicManager.LoadRelicData))]
  private static void Load()
  {
    Reset();
    try
    {
      var data = SaveModDataContainer.Load(CustomSaveTypes.Run, ModDataContainer.GetKey<SaveData>());
      if (data != null && ModDataContainer.Load<SaveData>(data.Container) is { Skipped: { } effects })
        Skipped.UnionWith(effects.Select(x => (RelicEffect)x));
    }
    catch (Exception e)
    {
      Plugin.Log.LogWarning($"Could not restore skipped relics. {e}");
    }
  }

  [HarmonyPostfix, HarmonyPatch(typeof(RelicManager), nameof(RelicManager.AddRelic))]
  private static void Acquired(Relic relic) => Skipped.Remove(relic.effect);

  // Observe the final set shown to the player. Generating a seeded offer is not a decision.
  private static void Record(IEnumerable<Relic> offered, RelicManager manager)
  {
    foreach (var relic in offered)
      if (relic != null && relic.effect != RelicEffect.NONE && relic != manager.consolationPrize &&
          !manager.IsOwned(relic.effect))
        Skipped.Add(relic.effect);
  }

  private static IEnumerable<Relic> Visible(GameObject panel) =>
    panel.GetComponentsInChildren<RelicIcon>().Select(icon => icon.relic);

  // Both "take" and "skip" end here, after the chosen relic has been added.
  [HarmonyPrefix, HarmonyPatch(typeof(GameInit), "SkipRelic")]
  private static void Intro(RelicIcon[] ____chooseRelicIcons, RelicManager ____relicManager)
  {
    Record(____chooseRelicIcons.Where(icon => icon.gameObject.activeInHierarchy).Select(icon => icon.relic),
      ____relicManager);
  }

  [HarmonyPrefix, HarmonyPatch(typeof(TextScenarioInteractions), "EndInteraction")]
  private static void Event(TextScenarioInteractions __instance)
  {
    if (__instance.relicPanel.activeInHierarchy)
      Record(Visible(__instance.relicPanel), __instance.relicManager);
  }

  // The challenge transition can hide the panel before the skip handler returns.
  [HarmonyPrefix, HarmonyPatch(typeof(BattleUpgradeCanvas), "HandleUpgradeOptionClicked")]
  private static void BeforeBattleChoice(UpgradeOption.UpgradeType type, GameObject clickedButton,
    GameObject ____relicPanel, out Relic[]? __state)
  {
    var confirmed = type == UpgradeOption.UpgradeType.SKIP ||
      (type == UpgradeOption.UpgradeType.ACCEPT_RELIC && clickedButton);
    __state = confirmed && !PauseMenu.Paused && !InventoryViewController.isOpen &&
      ____relicPanel != null && ____relicPanel.activeInHierarchy ? Visible(____relicPanel).ToArray() : null;
  }

  [HarmonyPostfix, HarmonyPatch(typeof(BattleUpgradeCanvas), "HandleUpgradeOptionClicked")]
  private static void AfterBattleChoice(RelicManager ____relicManager, Relic[]? __state)
  {
    if (__state != null) Record(__state, ____relicManager);
  }

  private static readonly AccessTools.FieldRef<PurchasableRelic, Relic> ShopRelic =
    AccessTools.FieldRefAccess<PurchasableRelic, Relic>("_relic");

  [HarmonyPrefix, HarmonyPatch(typeof(ShopManager), nameof(ShopManager.CloseStore))]
  private static void Shop(ShopManager __instance, IPurchasableItem[] ____purchasableRelics)
  {
    // Purchased slots have been cleared by ShopManager.PurchaseItem.
    Record(____purchasableRelics.OfType<PurchasableRelic>().Select(item => ShopRelic(item)), __instance.relicManager);
  }

  [HarmonyPrefix, HarmonyPatch(typeof(PegMinigameManager), "HandleUpgradeOptionClicked")]
  private static void BeforeMinigame(int ____indexSelected, out int __state) => __state = ____indexSelected;

  [HarmonyPostfix, HarmonyPatch(typeof(PegMinigameManager), "HandleUpgradeOptionClicked")]
  private static void AfterMinigame(int ____indexSelected, int __state, MapDataPegMinigame ____mapData)
  {
    if (__state >= 0 && ____indexSelected == -1 && ____mapData is MapDataPegMinigameRelics rewards)
      Record(rewards.Rewards.OfType<RelicReward>().Select(item => item.Relic), rewards.relicManager);
  }
}
