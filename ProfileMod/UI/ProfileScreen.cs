using System;
using ProfileMod.Api;
using ProfileMod.Api.MiniLang;
using ProfileMod.Api.Profile;
using ProfileMod.Component;
using ProfileMod.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static ProfileMod.UI.Ui;

namespace ProfileMod.UI;

internal sealed class ProfileScreen
{
  internal readonly RectTransform Root;
  internal readonly Button Create;
  internal readonly Button Mods;
  internal readonly Button Play;
  internal readonly ScrollRect Profiles;
  private readonly MiniLocalizedText _name;
  private readonly MiniLocalizedText _status;
  private readonly TMP_Text _id;
  private readonly RectTransform _history;
  private readonly TMP_Text _previousVersion;
  private readonly TMP_Text _previousCount;
  private ProfileEntry? _selected;
  internal IReadOnlyProfile Selected => _selected!.Profile;

  internal ProfileScreen(Transform canvas)
  {
    Root = Fill(canvas, "Profiles");
    var frame = Center(Root, "Launcher", 1280, 750);
    Label(Box(frame, "Game", 0, 0, 210, 72), "PEGLIN", 64, color: Leaf);
    Local(Label(Box(frame, "Title", 216, 10, 438, 56), Loc("panel.choice_profile", "Choose a profile"), 38));
    Mods = ActionButton(Box(frame, "Mods", 684, 8, 226, 56),
      Loc("panel.mods_list", "Mods") + "  (" + ModsApi.Mods.Count + ")");
    ActionButton(Box(frame, "Language", 926, 8, 190, 56),
      MiniLocalizedText.BuildPlaceholder("lang", "English")).onClick.AddListener(() => CanvasManager.Instance.SelectLanguage(true));
    ActionButton(Box(frame, "Exit", 1132, 8, 148, 56), Loc("panel.exit", "Exit")).onClick.AddListener(Application.Quit);

    var sidebar = Box(frame, "Sidebar", 0, 96, 466, 570);
    Card(sidebar);
    Profiles = List(Box(sidebar, "List", 20, 20, 426, 450), 8, Ink, Muted);
    Create = ActionButton(Box(sidebar, "Create", 20, 486, 426, 64), "+  " + Loc("panel.createprofile", "Create profile"));

    var details = Box(frame, "Details", 490, 96, 790, 570);
    Card(details);
    _name = Local(Label(Box(details, "Name", 40, 28, 710, 64), "", 48));
    _id = Label(Box(details, "Id", 40, 92, 710, 38), "", 26, color: Muted);
    _history = Box(details, "History", 40, 154, 710, 166);
    Round(_history, Ink, radius: 18);
    Local(Label(Box(_history, "Title", 24, 10, 662, 44), Loc("panel.last_launch", "Last launch"), 30, color: Leaf));
    _previousCount = Detail(_history, 58, Loc("panel.loaded", "Mods loaded"));
    _previousVersion = Detail(_history, 104, Loc("panel.version", "Game version"));
    _status = Local(Label(Box(details, "Status", 40, 328, 710, 114), "", 28, wrap: true));
    var play = Box(details, "Play", 40, 458, 710, 76);
    Play = ActionButton(play, Loc("panel.play", "Play"), true, 38);
    Icon(Box(play, "Arrow", 24, 22, 32, 32), SpriteResource("play"));

    Label(Box(frame, "Version", 0, 690, 920, 56),
      "Peglin v" + Application.version + "     /     ProfileMod v" + MyPluginInfo.PLUGIN_VERSION +
      (ProfileModApi.IsBeta ? " (Beta)" : ""), 26, color: Muted);
    ActionButton(Box(frame, "Folder", 980, 690, 300, 56), Loc("panel.open_folder", "Open folder"))
      .onClick.AddListener(ProfileFileSystem.OpenFolder);
  }

  private static TMP_Text Detail(Transform parent, int y, string caption)
  {
    Local(Label(Box(parent, "Caption", 24, y, 420, 42), caption, 28, color: Muted));
    return Label(Box(parent, "Value", 436, y, 250, 42), "", 28, TextAlignmentOptions.Right);
  }

  internal ProfileEntry Add(IReadOnlyProfile profile)
  {
    var row = Box(Profiles.content, profile.Id, 0, 0, 0, 70);
    var entry = row.gameObject.AddComponent<ProfileEntry>();
    entry.Init(row, profile, () => Select(entry));
    return entry;
  }

  internal void Select(ProfileEntry entry)
  {
    _selected?.Highlight(false);
    _selected = entry;
    entry.Highlight(true);
    _name.Template = ProfileEntry.Caption(Selected);
    _id.text = Selected.Id;
    var status = _status.Target!;
    _history.gameObject.SetActive(false);
    status.rectTransform.anchoredPosition = new Vector2(40, -218);
    status.color = Muted;
    Play.interactable = true;
    if (Selected.IsVanilla && ProfileModApi.IsBeta)
    {
      status.color = Leaf;
      _status.Template = Loc("panel.beta", "Default saves are locked in beta. Create a profile to play.");
      Play.interactable = false;
      return;
    }

    try
    {
      var previous = Selected.DirectoryPath is { } path ? ProfileFileSystem.LoadPreviousModsListFromProfile(path) : null;
      if (previous != null)
      {
        _previousCount.text = previous.Mods.Count.ToString();
        _previousVersion.text = string.IsNullOrEmpty(previous.GameVersion) ? "—" : previous.GameVersion;
        _history.gameObject.SetActive(true);
        status.rectTransform.anchoredPosition = new Vector2(40, -328);
      }
      var changed = previous != null && ProfileFileSystem.GenerateModsList().DiffFrom(previous).Count > 0;
      if (changed) status.color = Warning;
      _status.Template = changed ? Loc("panel.changed", "Review mod changes before starting.")
        : previous != null ? Loc("panel.same", "Mod list unchanged since last launch.")
        : Loc("panel.first", "No previous mod list for this profile.");
    }
    catch (Exception ex)
    {
      ProfileModPlugin.Logger.LogError(ex);
      status.color = Warning;
      _status.Template = Loc("panel.invalid", "Could not read mods_list.json.");
      Play.interactable = false;
    }
  }

  internal static void DisplayCurrent(Transform canvas, IReadOnlyProfile profile)
  {
    var display = Center(canvas, "MainProfileDisplay", 400, 50);
    display.anchorMin = display.anchorMax = display.pivot = new Vector2(.5f, 0);
    display.localScale = Vector3.one * .3f;
    var label = Label(Fill(display, "ProfileName"), profile.Name, 20, TextAlignmentOptions.Center);
    if (profile.RefIcon != null)
    {
      var icon = Center(display, "Icon", 32, 32);
      Icon(icon, profile.RefIcon);
      icon.anchoredPosition = new Vector2(-Mathf.Min(label.preferredWidth, 400) / 2 - 24, 0);
    }
  }
}
