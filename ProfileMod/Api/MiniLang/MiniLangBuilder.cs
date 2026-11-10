namespace ProfileMod.Api.MiniLang;

public class MiniLangBuilder(string id)
{
  public string Id { get; } = id;
  
  public string FallbackText { get; set; } = "";

  public MiniLangBuilder Fallback(string text)
  {
    FallbackText = text;
    return this;
  }
  public MiniLangBuilder WithLanguage(string language, string text)
  {
    MiniLocalization.AddTranslation(language, Id, text);
    return this;
  }

  public MiniLangBuilder English(string text, bool fallback = true)
  {
    if (fallback) FallbackText = text;
    return WithLanguage("en", text);
  }

  public MiniLangBuilder Russian(string text)
  {
    return WithLanguage("ru", text);
  }

  public string Build() => MiniLocalizedText.BuildPlaceholder(Id, FallbackText);

}