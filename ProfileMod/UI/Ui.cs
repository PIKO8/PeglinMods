using System;
using System.IO;
using ProfileMod.Api.MiniLang;
using ProfileMod.Component;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.UI;

internal static class Ui
{
  internal static readonly Color Ink = new Color32(11, 34, 52, 255);
  internal static readonly Color Panel = new Color32(24, 55, 78, 255);
  internal static readonly Color Tile = new Color32(38, 79, 103, 255);
  internal static readonly Color Hover = new Color32(50, 100, 120, 255);
  internal static readonly Color Active = new Color32(32, 113, 95, 255);
  internal static readonly Color Leaf = new Color32(153, 226, 121, 255);
  internal static readonly Color Muted = new Color32(167, 202, 219, 255);
  internal static readonly Color Warning = new Color32(255, 168, 137, 255);

  internal static IRefResource<Sprite> SpriteResource(string name) =>
    RefCountedResource.LoadSprite(RefCountedResource.Load(() =>
    {
      using var stream = typeof(Ui).Assembly.GetManifestResourceStream($"ProfileMod.Resources.{name}.png")
        ?? throw new FileNotFoundException(name);
      using var bytes = new MemoryStream();
      stream.CopyTo(bytes);
      var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
      if (texture.LoadImage(bytes.ToArray()))
      {
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        return texture;
      }
      UnityEngine.Object.Destroy(texture);
      throw new InvalidDataException(name);
    }));

  internal static void Icon(RectTransform rect, IRefResource<Sprite> sprite)
  {
    Paint(rect, Color.white).preserveAspect = true;
    rect.gameObject.AddComponent<RefImage>().SetResource(sprite);
  }

  internal static RectTransform CreateCanvas()
  {
    var root = new GameObject("ProfileSceneCanvas", typeof(RectTransform), typeof(Canvas));
    root.GetComponent<Canvas>().pixelPerfect = true;
    root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
    var scaler = root.AddComponent<CanvasScaler>();
    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
    scaler.referenceResolution = new Vector2(1920, 1080);
    scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    root.AddComponent<GraphicRaycaster>();
    return (RectTransform)root.transform;
  }

  internal static RectTransform Node(Transform parent, string name)
  {
    var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
    rect.SetParent(parent, false);
    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
    return rect;
  }

  // Fixed geometry uses the upper left of the containing panel as its origin.
  internal static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
  {
    var rect = Node(parent, name);
    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
    rect.sizeDelta = new Vector2(w, h);
    rect.anchoredPosition = new Vector2(x, -y);
    return rect;
  }

  internal static RectTransform Center(Transform parent, string name, float w, float h, float y = 0)
  {
    var rect = Node(parent, name);
    rect.sizeDelta = new Vector2(w, h);
    rect.anchoredPosition = new Vector2(0, y);
    return rect;
  }

  internal static RectTransform Fill(Transform parent, string name, float left = 0, float top = 0,
    float right = 0, float bottom = 0)
  {
    var rect = Node(parent, name);
    rect.anchorMin = Vector2.zero;
    rect.anchorMax = Vector2.one;
    rect.offsetMin = new Vector2(left, bottom);
    rect.offsetMax = new Vector2(-right, -top);
    return rect;
  }

  internal static ProceduralImage Round(RectTransform rect, Color color, bool hit = false, float radius = 14)
  {
    var shape = rect.gameObject.AddComponent<ProceduralImage>();
    shape.color = color;
    shape.borderRadius = radius;
    shape.raycastTarget = hit;
    return shape;
  }

  internal static void Card(RectTransform rect)
  {
    var panel = Round(rect, Panel, true, 26);
    panel.borderColor = Tile;
    panel.borderWidth = 3;
  }

  internal static Image Paint(RectTransform rect, Color color, bool hit = false)
  {
    var image = rect.gameObject.AddComponent<Image>();
    image.color = color;
    image.raycastTarget = hit;
    return image;
  }

  internal static TextMeshProUGUI Label(RectTransform rect, string value, float size,
    TextAlignmentOptions align = TextAlignmentOptions.Left, Color? color = null, bool wrap = false)
  {
    var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
    var font = UiUtils.GetFont();
    if (font != null) text.font = font;
    text.fontSize = size;
    text.alignment = align;
    text.raycastTarget = false;
    text.color = color ?? Color.white;
    text.enableWordWrapping = wrap;
    text.overflowMode = TextOverflowModes.Ellipsis;
    text.text = value;
    return text;
  }

  internal static string Loc(string key, string fallback) =>
    MiniLocalizedText.BuildPlaceholder("profilemod." + key, fallback);

  internal static MiniLocalizedText Local(TMP_Text text) =>
    text.gameObject.AddComponent<MiniLocalizedText>();

  internal static Button Click(RectTransform rect, Color color)
  {
    var image = Round(rect, color, true);
    var button = rect.gameObject.AddComponent<Button>();
    button.targetGraphic = image;
    var colors = button.colors;
    colors.colorMultiplier = 1.2f;
    colors.normalColor = colors.selectedColor = Color.white * (1f / 1.2f);
    colors.highlightedColor = Color.white;
    colors.pressedColor = new Color(.65f, .65f, .65f);
    colors.fadeDuration = .1f;
    button.colors = colors;
    return button;
  }

  internal static Button ActionButton(RectTransform rect, string caption, bool primary = false, float size = 30)
  {
    var button = Click(rect, primary ? Leaf : Tile);
    // Center the visible glyphs independently of the font's ascender and descender metrics.
    Local(Label(Fill(rect, "Label", 8, 0, 8), caption, size, TextAlignmentOptions.Midline,
      primary ? Ink : Color.white));
    return button;
  }

  internal static Button CloseButton(RectTransform rect)
  {
    var button = Click(rect, Color.clear);
    Icon(Fill(rect, "Cross"), SpriteResource("cross"));
    return button;
  }

  internal static ScrollRect List(RectTransform root, float gap, Color track, Color handle)
  {
    var scroll = root.gameObject.AddComponent<ScrollRect>();
    scroll.horizontal = false;
    scroll.movementType = ScrollRect.MovementType.Clamped;
    scroll.scrollSensitivity = 30;
    var viewport = scroll.viewport = Fill(root, "Viewport", 0, 0, 10);
    Paint(viewport, Color.clear, true);
    viewport.gameObject.AddComponent<RectMask2D>();
    var content = scroll.content = Fill(viewport, "Content", 1, 0, 1);
    content.anchorMin = new Vector2(0, 1);
    content.pivot = new Vector2(.5f, 1);
    var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
    layout.childControlWidth = true;
    layout.childControlHeight = false;
    layout.childForceExpandHeight = false;
    layout.spacing = gap;
    content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    var bar = Fill(root, "Scrollbar");
    bar.anchorMin = new Vector2(1, 0);
    bar.offsetMin = new Vector2(-10, 0);
    Round(bar, track, true, 5);
    var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
    scrollbar.handleRect = Fill(bar, "Handle", 1, 0, 1);
    scrollbar.targetGraphic = Round(scrollbar.handleRect, handle, true, 4);
    scrollbar.direction = Scrollbar.Direction.BottomToTop;
    scroll.verticalScrollbar = scrollbar;
    return scroll;
  }
}
