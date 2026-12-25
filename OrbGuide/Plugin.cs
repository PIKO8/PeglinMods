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
  private Button? _launcher;
  private TMP_Text? _menuText;
  private RectTransform? _overlay;
  private GameObject? _previousSelection;
  private float _speed;
  private Reader? _reader;

  public void BuildModInfo(ModInfoBuilder builder) => builder.Authors("PIKO8")
    .LocalizedDescription(b => b
      .English("Open Orb Guide from the menu or press F7 (default). Search nine chapters by name or filter by category or mod. Compare orb upgrades, check monster research and review relics you skipped this run. Reveal hidden cards without changing your unlocks.")
      .Russian("Откройте Шаропедию из меню или клавишей F7 (по умолчанию). В девяти разделах можно искать по названию и фильтровать записи по категории или моду. Сравнивайте улучшения шаров, следите за изучением монстров и проверяйте, какие реликвии пропустили в забеге. Просмотр скрытых записей не меняет прогресс игры.").Build())
    .Tag(ModTag.QoL).ProgressionImpact(ProgressionImpact.None);

  private void Awake()
  {
    Log = Logger;
    _key = Config.Bind("Interface", "ToggleKey", KeyCode.F7, "Open or close Orb Guide.");
    Catalog.Register();
    ProfileModApi.OnProfileLoaded += Discoveries.Load;
    new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
    SceneManager.activeSceneChanged += OnSceneChanged;
    LocalizationManager.OnLocalizeEvent += RefreshLabel;
  }

  private void OnDestroy()
  {
    ProfileModApi.OnProfileLoaded -= Discoveries.Load;
    SceneManager.activeSceneChanged -= OnSceneChanged;
    if (_launcher != null) Destroy(_launcher.gameObject);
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

    if (next.name == "TextScenario" && StaticGameData.dataToLoad is Data.Scenarios.MapDataScenario scenario)
      Discoveries.Visit(scenario.scenarioName);
    _canvas = CanvasRoot();
    _menuText = null;
    if (InRun)
    {
      var rect = Box(_canvas, "OpenGuide", 36, 36, 304, 70);
      _launcher = Action(rect, Caption, Open);
      _launcher.gameObject.SetActive(false);
    }
    else
    {
      Catalog.CacheMenuAssets();
      _launcher = AddMenuButton();
    }
  }

  private Button? AddMenuButton()
  {
    var panel = FindObjectOfType<PlayButton>()?.buttonParent;
    var original = panel?.Find("EncirclepediaButton")?.GetComponent<Button>();
    if (original == null)
    {
      Log.LogWarning("Could not locate the main menu. The guide hotkey remains available.");
      return null;
    }

    // Keep Peglin's layout, hover animation, sound and menu transitions.
    var button = Instantiate(original, panel, false);
    button.name = "OpenGuide";
    button.onClick = new Button.ButtonClickedEvent();
    button.onClick.AddListener(Open);
    button.transform.SetSiblingIndex(original.transform.GetSiblingIndex() + 1);
    var label = button.GetComponentInChildren<TMP_Text>(true);
    var localize = label.GetComponent<Localize>();
    if (localize != null) localize.enabled = false;
    _menuText = original.GetComponentInChildren<TMP_Text>(true);
    label.font = _menuText.font;
    label.text = Caption;

    var nav = original.navigation;
    if (nav.mode == Navigation.Mode.Explicit)
    {
      var next = nav.selectOnDown;
      nav.selectOnUp = original;
      button.navigation = nav;
      nav = original.navigation;
      nav.selectOnDown = button;
      original.navigation = nav;
      if (next != null)
      {
        nav = next.navigation;
        nav.selectOnUp = button;
        next.navigation = nav;
      }
    }
    return button;
  }

  private string Caption => T("Orb Guide", "Шаропедия") + (InRun ? $"   [{_key.Value}]" : "");

  private void RefreshLabel()
  {
    if (_launcher == null) return;
    var label = _launcher.GetComponentInChildren<TMP_Text>(true);
    if (_menuText != null) label.font = _menuText.font;
    label.text = Caption;
  }

  private void Update()
  {
    if (_canvas == null) return;
    if (InRun && _launcher != null) _launcher.gameObject.SetActive(!_open && PauseMenu.Paused);
    if (_open)
    {
      if (Input.GetKeyDown(_key.Value) ||
          (Input.GetKeyDown(KeyCode.Escape) && _reader?.DismissSettings() != true)) Close();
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
      _reader = new Reader(_overlay, Close);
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
    _reader = null;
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
