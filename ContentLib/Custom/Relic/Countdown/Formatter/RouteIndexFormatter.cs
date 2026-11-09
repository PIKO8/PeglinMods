using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown.Formatter;

public sealed class RouteIndexFormatter(byte route, string prefix = "", string suffix = "") : IRelicCountdownFormatter
{
  [OdinSerialize] public byte Route { get; } = route;
  [OdinSerialize] public string Prefix { get; } = prefix;
  [OdinSerialize] public string Suffix { get; } = suffix;

  public string? Format(RelicCountdownDriver driver, RelicCountdownDisplayInput input)
  {
    if (driver is not IRelicCountdownRouter router)
    {
      return null;
    }

    var text = router.GetRoute(Route)?.DisplayText(input);
    if (text == null) return null;
    return string.Concat(Prefix, text, Suffix);
  }
}