using System;
using ProfileMod.Api.MiniLang;
using ProfileMod.Utils;
using TMPro;
using UnityEngine.UI;

namespace ProfileMod.Component.Entry;

public class ToggleEntry : AbstractEntry
{
  public MiniLocalizedText Text { get; private set; }
  public Toggle Toggle { get; private set; }
  
  public bool State
  {
    get => Toggle.isOn;
    set => Toggle.isOn = value;
  }
  protected override void Load()
  {
    Text = transform.Find("Text")?.gameObject.GetOrAddComponent<MiniLocalizedText>() ?? throw new NullReferenceException($"{nameof(Text)} is null in GameObject {gameObject.name}");
    Toggle = transform.Find("Toggle")?.GetComponent<Toggle>() ?? throw new NullReferenceException($"{nameof(Toggle)} is null in GameObject {gameObject.name}");
  }
}