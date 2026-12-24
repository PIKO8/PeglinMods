using System;
using ProfileMod.Component;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OrbGuide;

internal static class Widgets
{
  internal static readonly Color Ink = new Color32(16, 22, 38, 255);
  internal static readonly Color Panel = new Color32(25, 34, 55, 255);
  internal static readonly Color Tile = new Color32(39, 53, 78, 255);
  internal static readonly Color Accent = new Color32(60, 79, 103, 255);
  internal static readonly Color Gold = new Color32(255, 210, 117, 255);
  internal static readonly Color Muted = new Color32(171, 188, 214, 255);
  internal static readonly Color Line = new Color32(66, 83, 110, 255);

  internal static RectTransform CanvasRoot()
  {
    var root = new GameObject("OrbGuide", typeof(RectTransform), typeof(Canvas));
    var canvas = root.GetComponent<Canvas>();
    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
    canvas.sortingOrder = 32000;
    var scaler = root.AddComponent<CanvasScaler>();
    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
    scaler.referenceResolution = new Vector2(1920, 1080);
    scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    root.AddComponent<GraphicRaycaster>();
    return (RectTransform)root.transform;
  }

  internal static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
  {
    var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
    rect.SetParent(parent, false);
    rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
    rect.anchoredPosition = new Vector2(x, -y);
    rect.sizeDelta = new Vector2(w, h);
    return rect;
  }

  internal static RectTransform Fill(Transform parent, string name, float inset = 0)
  {
    var rect = Box(parent, name, 0, 0, 0, 0);
    rect.anchorMin = Vector2.zero;
    rect.anchorMax = Vector2.one;
    rect.offsetMin = Vector2.one * inset;
    rect.offsetMax = -rect.offsetMin;
    return rect;
  }

  internal static ProceduralImage Paint(RectTransform rect, Color color, bool hit = true)
  {
    var image = rect.gameObject.AddComponent<ProceduralImage>();
    image.borderRadius = 4;
    image.cornerSegments = 1;
    image.raycastTarget = hit;
    image.color = color;
    return image;
  }

  internal static void Frame(ProceduralImage image, Color edge, float width = 3)
  {
    image.borderWidth = width;
    image.borderColor = edge;
    image.SetVerticesDirty();
  }

  internal static void Rule(Transform parent, float x, float y, float width, Color color, float height = 3)
  {
    Paint(Box(parent, "Rule", x, y, width, height), color, false).borderRadius = 0;
  }

  internal static void Padlock(RectTransform rect, Color tint)
  {
    var graphic = rect.gameObject.AddComponent<LockIcon>();
    graphic.raycastTarget = false;
    graphic.color = tint;
  }

  internal static TextMeshProUGUI Label(RectTransform rect, string value, float size, Color? color = null,
    TextAlignmentOptions align = TextAlignmentOptions.Midline)
  {
    var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
    label.raycastTarget = false;
    label.alignment = align;
    label.fontSize = size;
    label.enableAutoSizing = true;
    label.fontSizeMin = size * .72f;
    label.fontSizeMax = size;
    label.overflowMode = TextOverflowModes.Ellipsis;
    label.color = color ?? Color.white;
    label.text = value;
    return label;
  }

  internal static void Icon(RectTransform rect, Sprite? sprite)
  {
    if (!sprite) return;
    var image = rect.gameObject.AddComponent<Image>();
    image.sprite = sprite;
    image.preserveAspect = true;
    image.raycastTarget = false;
  }

  internal static Button Action(RectTransform rect, string caption, Action clicked, Color? color = null)
  {
    var image = Paint(rect, color ?? Tile);
    var button = rect.gameObject.AddComponent<Button>();
    button.targetGraphic = image;
    button.navigation = new Navigation { mode = Navigation.Mode.None };
    var colors = button.colors;
    colors.colorMultiplier = 1.35f;
    colors.normalColor = colors.selectedColor = Color.white / colors.colorMultiplier;
    colors.highlightedColor = Color.white;
    colors.fadeDuration = .07f;
    button.colors = colors;
    if (caption.Length > 0) Label(Fill(rect, "Caption", 6), caption, 32, color == Accent ? Gold : Color.white);
    button.onClick.AddListener(() => clicked());
    return button;
  }

  internal static RectTransform Scroll(RectTransform viewport, float contentHeight)
  {
    Paint(viewport, Ink);
    viewport.gameObject.AddComponent<RectMask2D>();
    var scroll = viewport.gameObject.AddComponent<ScrollRect>();
    scroll.horizontal = false;
    scroll.movementType = ScrollRect.MovementType.Clamped;
    scroll.scrollSensitivity = 55;
    scroll.viewport = viewport;
    return scroll.content = Box(viewport, "Content", 0, 0, viewport.rect.width, contentHeight);
  }

  internal static void AddScrollbar(RectTransform parent, ScrollRect scroll, int x = 533, int y = 342)
  {
    var bar = Box(parent, "Scrollbar", x, y, 10, scroll.viewport.rect.height);
    Paint(bar, Tile);
    var slider = bar.gameObject.AddComponent<Scrollbar>();
    slider.handleRect = Fill(bar, "Handle");
    slider.targetGraphic = Paint(slider.handleRect, Muted);
    slider.direction = Scrollbar.Direction.BottomToTop;
    scroll.verticalScrollbar = slider;
  }

  internal static void Search(RectTransform rect, string hint, Action<string> change)
  {
    var image = Paint(rect, Ink);
    Frame(image, Line, 2);
    var viewport = Fill(rect, "Viewport", 9);
    viewport.gameObject.AddComponent<RectMask2D>();
    var placeholder = Label(Fill(viewport, "Hint"), hint, 29, Muted, TextAlignmentOptions.Left);
    var text = Label(Fill(viewport, "Value"), "", 29, align: TextAlignmentOptions.Left);
    text.enableAutoSizing = text.richText = false;
    text.overflowMode = TextOverflowModes.Overflow;
    var field = rect.gameObject.AddComponent<TMP_InputField>();
    field.targetGraphic = image;
    field.textViewport = viewport;
    field.textComponent = text;
    field.placeholder = placeholder;
    field.richText = false;
    field.characterLimit = 64;
    field.onValueChanged.AddListener(value => change(value));
  }
}
