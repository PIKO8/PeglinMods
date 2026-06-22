using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace ProfileMod.Utils;

public static class UiUtils
{
  private static TMP_FontAsset? _font;
  private static bool _isFontLoaded;

  public static TMP_FontAsset? GetFont()
  {
    if (_isFontLoaded) return _font;
    // ReSharper disable once Unity.UnknownResource
    _font = Resources.Load<TMP_FontAsset>("Silver SDF-lfs");
    _isFontLoaded = true;
    return _font;
  }
}