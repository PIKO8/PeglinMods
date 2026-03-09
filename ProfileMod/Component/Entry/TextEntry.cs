using TMPro;

namespace ProfileMod.Component.Entry;

public class TextEntry : AbstractEntry
{
  public TMP_Text Text { get; private set; }
  
  protected override void Load()
  {
    Text = transform.Find("Text")?.GetComponent<TMP_Text>();
  }
  
}