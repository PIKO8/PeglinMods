using ContentLib.Custom.Relic.Countdown.Formatter;

namespace ContentLib.Custom.Relic.Countdown;

public static class RelicCountdownFormatters
{
  public static IRelicCountdownFormatter Depth(byte depth, string prefix = "", string suffix = "")
  {
    return new DepthIndexFormatter(depth, prefix, suffix);
  }
  
  public static IRelicCountdownFormatter DepthColor(string color, byte depth = 0, string prefix = "", string suffix = "")
  {
    return new DepthIndexFormatter(depth, $"<color={color}>{prefix}", $"{suffix}</color>");
  }

  public static IRelicCountdownFormatter Route(byte index, string prefix = "", string suffix = "")
  {
    return new RouteIndexFormatter(index, prefix, suffix);
  }

  public static IRelicCountdownFormatter RouteColor(string color, byte index = 0, string prefix = "",
    string suffix = "")
  {
    return new RouteIndexFormatter(index, $"<color={color}>{prefix}", $"{suffix}</color>");
  }
  
  public static IRelicCountdownFormatter MultiRoute(string separator, params byte[] indices)
  {
    return new MultiRouteFormatter(separator, indices);
  }
}