using System;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProfileMod.Component.Entry;

public class OptionalInputEntry : InputEntry
{
  public Toggle Toggle { get; private set; }

  public bool IsWrite
  {
    get => Toggle.isOn;
    set => Toggle.isOn = value;
  }
  protected override void Load()
  {
    base.Load();
    Toggle = transform.Find("Toggle")?.GetComponent<Toggle>()?? throw new NullReferenceException($"{nameof(Toggle)} is null in GameObject {gameObject.name}");
  }
}