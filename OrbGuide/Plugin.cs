using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using I2.Loc;
using PeglinUI;
using PeglinUI.ControllerSupport;
using PeglinUI.MainMenu;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static OrbGuide.Catalog;
using static OrbGuide.Widgets;

namespace OrbGuide;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
[DefaultExecutionOrder(-100)]
public sealed class Plugin : BaseUnityPlugin, IModInfoHolder
{
  internal static ManualLogSource Log = null!;
  internal static bool InRun { get; private set; }
  private static bool _open;
  private static int _closedFrame = -1;
  private static bool Blocking => _open || _closedFrame == Time.frameCount;
  private ConfigEntry<KeyCode> _key = null!;
  private RectTransform? _canvas;
  private Button _launcher = null!;
  private Button? _play;
  private RectTransform? _overlay;
  private GameObject? _previousSelection;
  private float _speed;

  public void BuildModInfo(ModInfoBuilder builder) => builder.Authors("PIKO8")
    .LocalizedDescription(b => b
      .English("Browse the field guide and check which relics you passed up this run.")
      .Russian("Справочник по игре со списком пропущенных за забег реликвий.").Build())
    .Tag(ModTag.QoL).ProgressionImpact(ProgressionImpact.None);

  private void Awake()
  {
    Log = Logger;
    _key = Config.Bind("Interface", "ToggleKey", KeyCode.F7, "Open or close Orb Guide.");
    Catalog.Register();
    new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
    SceneManager.activeSceneChanged += OnSceneChanged;
    LocalizationManager.OnLocalizeEvent += RefreshLabel;
  }

  private void OnDestroy()
  {
    SceneManager.activeSceneChanged -= OnSceneChanged;
    LocalizationManager.OnLocalizeEvent -= RefreshLabel;
    Close();
    if (_canvas != null) Destroy(_canvas.gameObject);
  }

  private void OnSceneChanged(Scene previous, Scene next)
  {
    Close();
    if (_canvas != null) Destroy(_canvas.gameObject);
    _canvas = null;
    InRun = next.name is "PostMainMenu" or "ForestMap" or "CastleMap" or "MinesMap" or "CoreMap"
      or "Battle" or "TextScenario" or "Treasure" or "PegMinigame" or "ShopScenario";
    if (!InRun && next.name != "MainMenu") return;

    _play = InRun ? null : FindObjectOfType<PlayButton>()?.GetComponent<Button>();
    _canvas = CanvasRoot();
    var rect = Box(_canvas, "OpenGuide", 20, 20, 292, 60);
    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, .5f);
    rect.anchoredPosition = new Vector2(20, 0);
    _launcher = Action(rect, Caption, Open, Accent);
    _launcher.gameObject.SetActive(!InRun);
  }

  private string Caption => $"{T("Orb Guide", "Шаропедия")}   [{_key.Value}]";

  private void RefreshLabel()
  {
    if (_launcher != null)
      _launcher.GetComponentInChildren<TMP_Text>(true).text = Caption;
  }

  private void Update()
  {
    if (_canvas == null) return;
    var show = InRun ? PauseMenu.Paused : _play == null || (_play.isActiveAndEnabled && _play.IsInteractable());
    _launcher.gameObject.SetActive(!_open && show);
    if (_open)
    {
      if (Input.GetKeyDown(_key.Value) || Input.GetKeyDown(KeyCode.Escape)) Close();
    }
    else if (Input.GetKeyDown(_key.Value) && !UIInputGuard.IsTypingInUI && !Input.GetMouseButton(0))
      Open();
  }

  private void Open()
  {
    if (_open || _canvas == null) return;
    _open = true;
    _previousSelection = EventSystem.current?.currentSelectedGameObject;
    _speed = Time.timeScale;
    if (InRun) Time.timeScale = 0;
    try
    {
      EventSystem.current?.SetSelectedGameObject(null);
      _overlay = Fill(_canvas, "Reader");
      new Reader(_overlay, Close);
    }
    catch (Exception e)
    {
      Log.LogError(e);
      Close();
    }
  }

  private void Close()
  {
    if (!_open) return;
    _open = false;
    _closedFrame = Time.frameCount;
    if (InRun) Time.timeScale = _speed;
    if (_overlay != null) Destroy(_overlay.gameObject);
    if (_previousSelection != null && _previousSelection.activeInHierarchy)
      EventSystem.current?.SetSelectedGameObject(_previousSelection);
  }

  [HarmonyPatch]
  private static class BlockShots
  {
    private static IEnumerable<MethodBase> TargetMethods()
    {
      yield return AccessTools.PropertyGetter(typeof(GameBlockingWindow), nameof(GameBlockingWindow.windowOpen));
      yield return AccessTools.PropertyGetter(typeof(GameBlockingWindow), nameof(GameBlockingWindow.wasOpenThisFrame));
      yield return AccessTools.PropertyGetter(typeof(GameBlockingWindow), nameof(GameBlockingWindow.cursorChangeWindowOpen));
    }

    private static void Postfix(ref bool __result) => __result |= Blocking;
  }

  // These shortcuts are polled independently of the active Unity UI selection.
  [HarmonyPatch]
  private static class BlockShortcuts
  {
    private static IEnumerable<MethodBase> TargetMethods()
    {
      yield return AccessTools.Method(typeof(PauseMenu), "Update");
      yield return AccessTools.Method(typeof(TimescaleManager), "Update");
      yield return AccessTools.Method(typeof(MapButtonToInput), "Update");
      yield return AccessTools.Method(typeof(MapToggleToInput), "Update");
    }

    private static bool Prefix() => !Blocking;
  }
}
