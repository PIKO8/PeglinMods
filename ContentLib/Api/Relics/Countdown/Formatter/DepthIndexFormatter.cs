using Peglin.OdinSerializer;

namespace ContentLib.Api.Relics.Countdown.Formatter;

public sealed class DepthIndexFormatter(
  byte depth, string prefix = "", string suffix = "") : IRelicCountdownFormatter
{
  [OdinSerialize] public byte Depth { get; } = depth;
  [OdinSerialize] public string Prefix { get; } = prefix;
  [OdinSerialize] public string Suffix { get; } = suffix;

  public string? Format(RelicCountdownDriver driver, RelicCountdownDisplayInput input)
  {
    var target = driver.Get(Depth);
    var text = target?.DisplayText(input);
    return text == null ? null : string.Concat(Prefix, text, Suffix);
  }
}