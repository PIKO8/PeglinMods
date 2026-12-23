using ProfileMod.Api;
using ProfileMod.Api.MiniLang;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static ProfileMod.UI.Ui;

namespace ProfileMod.Component;

public class ModsListManager : MonoBehaviour
{
  private CanvasManager _canvasManager = null!;
  private ModEntry? _selectedEntry;
  private TMP_Text _hint = null!;
  private RectTransform _details = null!;
  private RefImage _icon = null!;
  private MiniLocalizedText _metadata = null!;
  private MiniLocalizedText _description = null!;

  internal void Init(CanvasManager canvasManager)
  {
    _canvasManager = canvasManager;
    var panel = Center(transform, "Mods", 1280, 750);
    Local(Label(Box(panel, "Title", 0, 0, 880, 72),
      Loc("panel.mods_list", "Mods") + "  (" + ModsApi.Mods.Count + ")", 52, color: Leaf));
    ActionButton(Box(panel, "Back", 1090, 8, 190, 56), Loc("panel.back", "Back")).onClick.AddListener(Close);
    var column = Box(panel, "ModsList", 0, 96, 402, 650);
    Card(column);
    var scroll = List(Box(column, "List", 18, 18, 366, 614), 6, Ink, Muted);
    var deselect = scroll.viewport.gameObject.AddComponent<Button>();
    deselect.transition = Selectable.Transition.None;
    deselect.onClick.AddListener(() => Select(null));
    foreach (var info in ModsApi.Mods)
    {
      var row = Box(scroll.content, info.Name, 0, 0, 0, 48);
      var entry = row.gameObject.AddComponent<ModEntry>();
      entry.Init(info);
      entry.OnClick += Select;
    }

    var card = Box(panel, "ModCard", 426, 96, 854, 650);
    Card(card);
    _hint = Label(Fill(card, "Hint", 32, 0, 32), Loc("panel.choose_mod", "Choose a mod to see its details"),
      30, TextAlignmentOptions.Center, Muted, true);
    Local(_hint);
    _details = Fill(card, "Details");
    var icon = Box(_details, "Icon", 34, 48, 128, 128);
    Paint(icon, Color.white).preserveAspect = true;
    _icon = icon.gameObject.AddComponent<RefImage>();
    var metadata = ModLabel(Box(_details, "Metadata", 194, 20, 630, 182), 24, 15, TextAlignmentOptions.Left);
    metadata.enableWordWrapping = true;
    _metadata = Local(metadata);
    Round(Box(_details, "Divider", 32, 222, 790, 3), Tile);
    var description = ModLabel(Box(_details, "Description", 32, 252, 790, 368), 24, 16, TextAlignmentOptions.TopLeft);
    description.enableWordWrapping = true;
    _description = Local(description);
    _details.gameObject.SetActive(false);
  }

  internal static TMP_Text ModLabel(RectTransform rect, float size, float min, TextAlignmentOptions align)
  {
    var label = Label(rect, "", size, align);
    var font = UiUtils.ModListFont;
    if (font != null) label.font = font;
    label.enableAutoSizing = true;
    label.fontSizeMin = min;
    label.fontSizeMax = size;
    return label;
  }

  private void Select(ModEntry? entry)
  {
    if (_selectedEntry == entry) return;
    _selectedEntry?.Deselect();
    _selectedEntry = entry;
    _hint.gameObject.SetActive(entry == null);
    _details.gameObject.SetActive(entry != null);
    _icon.SetResource(entry?.Info.Icon);
    if (entry == null) return;
    _icon.Image.enabled = entry.Info.Icon != null;
    _metadata.Target!.rectTransform.offsetMin = new Vector2(entry.Info.Icon == null ? 32 : 194,
      _metadata.Target.rectTransform.offsetMin.y);
    _metadata.Template = entry.CreateText();
    _description.Template = entry.Info.Description;
  }

  private void NonWindowClick()
  {
    if (_selectedEntry != null) Select(null);
    else Close();
  }

  private void OnDisable()
  {
    if (_canvasManager != null)
      _canvasManager.NonWindowClickManager.OnClick -= NonWindowClick;
  }

  private void Close()
  {
    _canvasManager.BaseState(true);
    gameObject.SetActive(false);
  }

  public void Open()
  {
    _canvasManager.NonWindowClickManager.OnClick += NonWindowClick;
    gameObject.SetActive(true);
  }
}
