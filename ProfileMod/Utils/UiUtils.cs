using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace ProfileMod.Utils;

public static class UiUtils
{
  private static TMP_FontAsset _font;
  private static bool _isFontLoaded;

  [CanBeNull]
  public static TMP_FontAsset GetFont()
  {
    if (_isFontLoaded) return _font;
    _font = Resources.Load<TMP_FontAsset>("Silver SDF-lfs");
    _isFontLoaded = true;
    return _font;
  }
}