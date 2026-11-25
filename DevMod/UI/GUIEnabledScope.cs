using System;
using UnityEngine;

namespace DevMod.UI;

internal readonly struct GUIEnabledScope : IDisposable
{
  private readonly bool _previous;

  internal GUIEnabledScope(bool enabled)
  {
    _previous = GUI.enabled;
    GUI.enabled = _previous && enabled;
  }

  public void Dispose() => GUI.enabled = _previous;
}
