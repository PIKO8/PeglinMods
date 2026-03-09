using TMPro;
using UnityEngine;

namespace ProfileMod.Component.Entry;

public class InputEntry : AbstractEntry
{
  public TextMeshProUGUI Text { get; private set; }
  public TMP_InputField Input { get; private set; }
  protected override void Load()
  {
    Text = transform.Find("Text")?.GetComponent<TextMeshProUGUI>();
    Input = transform.Find("Input")?.GetComponent<TMP_InputField>();
  }
}