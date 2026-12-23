using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static ProfileMod.UI.Ui;

namespace ProfileMod.UI;

internal static class Fields
{
  internal static TMP_Dropdown Dropdown(RectTransform root)
  {
    var background = Round(root, Tile, true);
    var dropdown = root.gameObject.AddComponent<TMP_Dropdown>();
    dropdown.targetGraphic = background;
    dropdown.captionText = Label(Fill(root, "Caption", 16, 0, 50), "", 28);
    Label(Fill(root, "Arrow", 0, 0, 16), "v", 24, TextAlignmentOptions.Right, Leaf);

    // TMP clones this inactive subtree and positions one toggle per option.
    var template = Fill(root, "Template");
    template.anchorMax = new Vector2(1, 0);
    template.pivot = new Vector2(.5f, 1);
    template.sizeDelta = new Vector2(0, 200);
    template.anchoredPosition = Vector2.zero;
    template.gameObject.SetActive(false);
    Round(template, Ink, true);
    var scroll = template.gameObject.AddComponent<ScrollRect>();
    scroll.horizontal = false;
    scroll.scrollSensitivity = 30;
    scroll.movementType = ScrollRect.MovementType.Clamped;
    var viewport = scroll.viewport = Fill(template, "Viewport");
    viewport.gameObject.AddComponent<RectMask2D>();
    var content = scroll.content = Fill(viewport, "Content");
    content.anchorMin = new Vector2(0, 1);
    content.pivot = new Vector2(.5f, 1);
    content.sizeDelta = new Vector2(0, 50);
    content.anchoredPosition = Vector2.zero;
    var item = Fill(content, "Item");
    item.anchorMin = new Vector2(0, .5f);
    item.anchorMax = new Vector2(1, .5f);
    item.sizeDelta = new Vector2(0, 50);
    var image = Round(item, Tile, true);
    var toggle = item.gameObject.AddComponent<Toggle>();
    toggle.targetGraphic = image;
    toggle.graphic = Round(Box(item, "Mark", 12, 19, 12, 12), Leaf);
    dropdown.itemText = Label(Fill(item, "Label", 36, 0, 12), "", 28);
    dropdown.template = template;
    return dropdown;
  }

  private static TMP_InputField Input(Transform parent)
  {
    var root = Box(parent, "Input", 300, 0, 400, 56);
    var background = Round(root, Ink, true);
    var viewport = Fill(root, "Text Area", 12, 3, 12, 3);
    viewport.gameObject.AddComponent<RectMask2D>();
    var placeholder = Label(Fill(viewport, "Placeholder"), "", 28, color: Muted);
    var text = Label(Fill(viewport, "Value"), "", 28);
    text.richText = false;
    text.overflowMode = TextOverflowModes.Overflow;
    var input = root.gameObject.AddComponent<TMP_InputField>();
    input.targetGraphic = background;
    input.textViewport = viewport;
    input.textComponent = text;
    input.placeholder = placeholder;
    input.richText = false;
    input.lineType = TMP_InputField.LineType.SingleLine;
    return input;
  }

  private static Toggle Check(Transform row, bool value)
  {
    var box = Box(row, "Toggle", 722, 10, 36, 36);
    var background = Round(box, Ink, true, 9);
    var toggle = box.gameObject.AddComponent<Toggle>();
    toggle.targetGraphic = background;
    toggle.graphic = Round(Fill(box, "Mark", 7, 7, 7, 7), Leaf, radius: 5);
    toggle.isOn = value;
    return toggle;
  }

  internal static void SimpleForm(Transform form)
  {
    RectTransform Row(string name, int y, int width, string key, string fallback)
    {
      var row = Box(form, name, 0, y, 760, 56);
      Label(Box(row, "Text", 0, 0, width, 56), Loc("createprofile.simple." + key, fallback), 28);
      return row;
    }

    Input(Row("InputEntry (ProfileNameInput)", 0, 285, "name", "Profile name"));
    var id = Row("OptionalInputEntry (ProfileIdInput)", 74, 285, "id", "Profile ID");
    var input = Input(id);
    input.interactable = false;
    Check(id, false).onValueChanged.AddListener(value => input.interactable = value);
    Check(Row("ToggleEntry (Copy)", 148, 710, "copy_base", "Copy base save"), true);
    Check(Row("ToggleEntry (Achievements)", 214, 710, "can_unlock_achievements", "Unlock achievements"), false);
    var errors = Box(form, "TextEntry (Errors)", 0, 275, 760, 104);
    Label(Fill(errors, "Text"), "", 25, TextAlignmentOptions.Center, wrap: true);
  }
}
