using System.Text;
using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown.Formatter;

public sealed class MultiRouteFormatter(string separator, params byte[] routes) : IRelicCountdownFormatter
{
  [OdinSerialize] public byte[] Routes { get; } = routes;
  [OdinSerialize] public string Separator { get; } = separator;

  public string? Format(RelicCountdownDriver driver, RelicCountdownDisplayInput input)
  {
    if (driver is not IRelicCountdownRouter router)
    {
      return null;
    }

    var builder = new StringBuilder();

    for (var i = 0; i < Routes.Length; i++)
    {
      var text = router.GetRoute(Routes[i])?.DisplayText(input);

      if (text == null)
      {
        continue;
      }

      if (builder.Length > 0)
      {
        builder.Append(Separator);
      }

      builder.Append(text);
    }

    return builder.Length > 0 ? builder.ToString() : null;
  }
}