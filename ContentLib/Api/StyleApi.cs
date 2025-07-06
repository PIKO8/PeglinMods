namespace ContentLib.Api;

public static class StyleApi
{

  public const string Peg = "<sprite name=\"PEG\">";
  public const string CoinOnly = "<sprite name=\"COIN_ONLY\">";

  
  public static string Style(string style, string text) => $"<style={style}>{text}</style>";
  
  public static string Damage(string text) => Style("damage", text);
  public static string Hit(string text) => Style("hit", text);
}