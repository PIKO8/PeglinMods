using System;
using ContentLib.Api;
using DevMod.Extract;
using DevMod.Helpers;
using DevMod.Patches;
using Relics;
using Saving;
using UnityEngine;

namespace DevMod.UI;

internal sealed class DevPanel
{
  private static readonly string[] Tabs = ["Battle", "Profile", "Exports", "Diagnostics"];

  private readonly BattlePanel _battle = new();
  private LoadoutIconPatch.Selection? _loadoutSelection;
  private Action? _pendingAction;
  private int _tab;
  private Vector2 _scroll;
  private string _message = "";
  private GUIStyle? _messageStyle;

  internal bool IsOpen { get; private set; }

  internal void Open(LoadoutIconPatch.Selection? selection)
  {
    _loadoutSelection = selection;
    _message = "";
    IsOpen = true;
  }

  internal void Close()
  {
    _loadoutSelection = null;
    IsOpen = false;
  }

  internal void RunPendingAction()
  {
    var action = _pendingAction;
    _pendingAction = null;
    action?.Invoke();
  }

  internal bool Draw(RelicSet? relics)
  {
    var previousMatrix = GUI.matrix;
    var previousDepth = GUI.depth;
    const float width = 600;
    const float height = 520;
    float scale = Mathf.Min(1f, (Screen.width - 16f) / width, (Screen.height - 16f) / height);
    if (scale <= 0)
      return false;

    GUI.depth = -100;
    GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - width * scale) / 2, (Screen.height - height * scale) / 2),
      Quaternion.identity, new Vector3(scale, scale, 1));

    try
    {
      GUI.DrawTexture(new Rect(-Screen.width / scale, -Screen.height / scale,
        Screen.width * 2 / scale, Screen.height * 2 / scale), Texture2D.blackTexture, ScaleMode.StretchToFill,
        true, 0, new Color(0, 0, 0, 0.35f), 0, 0);
      GUI.Box(new Rect(0, 0, width, height), GUIContent.none, GUI.skin.window);

      GUILayout.BeginArea(new Rect(18, 14, width - 36, height - 28));
      GUILayout.BeginHorizontal();
      GUILayout.Label("DevMod", GUI.skin.box);
      GUILayout.FlexibleSpace();
      bool close = GUILayout.Button($"Close  [{DevMod.Instance.PanelKey.Value}]", GUILayout.Width(110));
      GUILayout.EndHorizontal();
      GUILayout.Space(8);

      int tab = GUILayout.Toolbar(_tab, Tabs, GUILayout.Height(28));
      if (tab != _tab)
      {
        _tab = tab;
        _scroll = Vector2.zero;
        _message = "";
        GUI.FocusControl(null);
      }

      GUILayout.Space(8);
      if (_tab == 0)
      {
        _battle.Draw(Queue);
      }
      else
      {
        _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandHeight(true));
        DrawTools(relics);
        GUILayout.EndScrollView();
      }

      GUILayout.Space(6);
      _messageStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = true };
      GUILayout.Label(_message, _messageStyle, GUILayout.Height(34));
      GUILayout.EndArea();
      return close;
    }
    finally
    {
      GUI.matrix = previousMatrix;
      GUI.depth = previousDepth;
    }
  }

  private void DrawTools(RelicSet? relics)
  {
    var relicManager = ContentApi.RelicManager;
    if (relics == null && relicManager != null)
      relics = relicManager.globalRelics;

    var deck = ContentApi.DeckManager;
    var player = PersistentPlayerData.Instance;
    switch (_tab)
    {
      case 1:
        DrawProfile(player, deck, relics);
        break;
      case 2:
        DrawExports(deck, relics);
        break;
      case 3:
        bool tooltipDebug = GUILayout.Toggle(TooltipPatch.IsEnabled, "Log tooltip keys and translations");
        if (tooltipDebug != TooltipPatch.IsEnabled)
        {
          TooltipPatch.IsEnabled = tooltipDebug;
          _message = tooltipDebug ? "Tooltip logging enabled." : "Tooltip logging disabled.";
        }

        Tool("Log first relic sprite info", () => AssetExports.LogFirstRelicSprite(relics!),
          "Sprite information written to the BepInEx log.", relics != null && relics.relics.Count > 0);
        Tool("Proceed to Core map as a victory", BattleTools.ProceedToCoreMap,
          "Proceeding to the Core map.", Map.MapController.instance != null && ContentApi.BattleController != null);
        break;
    }
  }

  private void DrawProfile(PersistentPlayerData? player, DeckManager? deck, RelicSet? relics)
  {
    var selection = _loadoutSelection;
    bool hasSelection = selection is { IsAvailable: true };
    GUILayout.Label(hasSelection ? $"Loadout entry: {selection!.Name}" :
      "Hover over a loadout entry before opening DevMod to select it.");
    GUILayout.BeginHorizontal();
    SelectionButton("Unlock selected", selection, true, player != null && hasSelection);
    SelectionButton("Lock selected", selection, false, player != null && hasSelection);
    GUILayout.EndHorizontal();

    GUILayout.Space(12);
    GUILayout.Label("Active profile");
    Tool("Unlock all relics", () => ProgressionTools.UnlockAllRelics(player!, relics!),
      "All available relics unlocked.", player != null && relics != null);
    Tool("Unlock all orbs", () => ProgressionTools.UnlockAllOrbs(player!, deck!),
      "All available orbs unlocked.", player != null && deck != null);
  }

  private void SelectionButton(string label, LoadoutIconPatch.Selection? selection, bool unlock, bool available)
  {
    using (new GUIEnabledScope(available))
    {
      if (GUILayout.Button(label))
        Queue(() => selection!.SetUnlocked(unlock) ? $"{label}: {selection.Name}." : "No change to the selected entry.");
    }
  }

  private void DrawExports(DeckManager? deck, RelicSet? relics)
  {
    GUILayout.Label("Output folder: Extract/ beside DevMod.dll");
    Tool("Orb components", () => AssetExports.OrbComponents(deck!), "Orb component export finished.", deck != null);
    Tool("Orb sprites", () => AssetExports.OrbSprites(deck!), "Orb sprite export finished.", deck != null);
    Tool("Status effect data and sprites", () => AssetExports.StatusEffects(), "Status effect export finished.");
    Tool("Relic sprites", () => AssetExports.RelicSprites(relics!), "Relic sprite export finished.", relics != null);
    Tool("Relic sprites with verbose logging", () => AssetExports.RelicSprites(relics!, true),
      "Relic sprite export finished.", relics != null);
    Tool("Relic localization", () => RelicHelper.ExtractAllRelicLocalizations(relics!),
      "Relic localization export finished.", relics != null);
    Tool("Class data and sprites", AssetExports.Classes, "Class export finished.");
    Tool("TextMeshPro styles", AssetExports.TmpStyles, "Style sheet export finished.");
    Tool("TextMeshPro sprite sheets", AssetExports.TmpSpriteSheets, "Sprite sheet export finished.");
    Tool("Map data", MapDataExtract.Extract, "Map data export finished.");
    Tool("Decode active profile saves", SaveHelper.DecodeSaveFiles, "Save decoding finished. See the BepInEx log for details.",
      PersistentPlayerData.Instance != null);
  }

  private void Tool(string label, Action action, string message, bool available = true)
  {
    using (new GUIEnabledScope(available))
    {
      if (GUILayout.Button(label))
      {
        Queue(() =>
        {
          action();
          return message;
        });
      }
    }
  }

  private void Queue(Func<string> action)
  {
    _pendingAction = () =>
    {
      try
      {
        _message = action();
        DevMod.Logger.LogInfo(_message);
      }
      catch (Exception exception)
      {
        _message = $"Action failed. See the BepInEx log. {exception.Message}";
        DevMod.Logger.LogError(exception);
      }
    };
  }
}
