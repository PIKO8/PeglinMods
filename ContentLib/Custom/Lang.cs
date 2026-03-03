namespace ContentLib.Custom;

public class Lang(string name, string code)
{
  public string Name = name;
  public string Code = code;

  // English
  public static readonly Lang English = new("English", "English");

  // Русский
  public static readonly Lang Russian = new("Russian", "Русский");

  // Français
  public static readonly Lang French = new("French", "Français");

  // Español
  public static readonly Lang Spanish = new("Spanish", "Español");

  // Deutsch
  public static readonly Lang German = new("German", "Deutsch");

  // Nederlands
  public static readonly Lang Dutch = new("Dutch", "Nederlands");

  // Italiano
  public static readonly Lang Italian = new("Italian", "Italiano");

  // PortuguêsDoBrasil
  public static readonly Lang Portuguese = new("Portuguese", "PortuguêsDoBrasil");

  // 简体中文
  public static readonly Lang Chinese = new("Chinese", "简体中文");

  // 繁体中文
  public static readonly Lang TraditionalChinese = new("TraditionalChinese", "繁体中文");

  // 日本語
  public static readonly Lang Japanese = new("Japanese", "日本語");

  // 한국어
  public static readonly Lang Korean = new("Korean", "한국어");

  // Svenska
  public static readonly Lang Swedish = new("Swedish", "Svenska");

  // Polski
  public static readonly Lang Polish = new("Polish", "Polski");

  // Türkçe
  public static readonly Lang Turkish = new("Turkish", "Türkçe");
}