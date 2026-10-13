using System;
using ProfileMod.Api.MiniLang;
using ProfileMod.Utils;
using TMPro;

namespace ProfileMod.Component.Entry;

public class InputEntry : AbstractEntry
{
  public MiniLocalizedText Text { get; private set; }
  public TMP_InputField Input { get; private set; }
  protected override void Load()
  {
    Text = transform.Find("Text")?.gameObject.GetOrAddComponent<MiniLocalizedText>() ?? throw new NullReferenceException($"{nameof(Text)} is null in GameObject {gameObject.name}");
    Input = transform.Find("Input")?.GetComponent<TMP_InputField>() ?? throw new NullReferenceException($"{nameof(Input)} is null in GameObject {gameObject.name}");
  }
}