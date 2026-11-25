using DevMod.Patches;
using DevMod.UI;
using ProfileMod.Utils;
using Relics;
using UnityEngine;

namespace DevMod;

[DefaultExecutionOrder(-100)]
public class DevModMono : MonoBehaviour
{
  private readonly DevPanel _panel = new();
  private int _closedFrame = -1;

  public static DevModMono Instance => DevMod.Mono;
  public RelicSet? globalRelics;
  public static bool IsTooltipDebug => TooltipPatch.IsEnabled;
  internal static bool BlocksGameInput => Instance != null && Instance.isActiveAndEnabled &&
    (Instance._panel.IsOpen || Instance._closedFrame == Time.frameCount);

  private void Update()
  {
    _panel.RunPendingAction();
    if (!Input.GetKeyDown(DevMod.Instance.PanelKey.Value))
      return;

    if (_panel.IsOpen)
      Close();
    else if (!UIInputGuard.IsTypingInUI && !Input.GetMouseButton(0))
      _panel.Open(LoadoutIconPatch.Capture());
  }

  private void OnGUI()
  {
    if (_panel.IsOpen && _panel.Draw(globalRelics))
      Close();
  }

  private void Close()
  {
    _panel.Close();
    _closedFrame = Time.frameCount;
  }
}
