using ToolBox.Serialization;

namespace ContentLib.Custom.Relic.Countdown;

public interface IRelicCountdownFormatter : ISerializable
{
  string? Format(RelicCountdownDriver driver, RelicCountdownDisplayInput input);
}