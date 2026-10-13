using System;
using ProfileMod.Api.MiniLang;
using ProfileMod.Utils;
using TMPro;

namespace ProfileMod.Component.Entry;

public class TextEntry : AbstractEntry
{
  public MiniLocalizedText Text { get; private set; }
  
  protected override void Load()
  {
    Text = transform.Find("Text")?.gameObject.GetOrAddComponent<MiniLocalizedText>() ?? throw new NullReferenceException($"{nameof(Text)} is null in GameObject {gameObject.name}");
  }
  
}