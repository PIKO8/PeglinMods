using TMPro;
using UnityEngine.UI;

namespace ProfileMod.Component.Entry;

public class ToggleEntry : AbstractEntry
{
  public TextMeshProUGUI Text { get; private set; }
  public Toggle Toggle { get; private set; }
  
  public bool State
  {
    get => Toggle.isOn;
    set => Toggle.isOn = value;
  }
  protected override void Load()
  {
    Text = transform.Find("Text")?.GetComponent<TextMeshProUGUI>();
    Toggle = transform.Find("Toggle")?.GetComponent<Toggle>();
  }
}