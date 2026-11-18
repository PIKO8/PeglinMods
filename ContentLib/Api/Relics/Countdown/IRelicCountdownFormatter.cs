using ToolBox.Serialization;

namespace ContentLib.Api.Relics.Countdown;

public interface IRelicCountdownFormatter : ISerializable
{
  string? Format(RelicCountdownDriver driver, RelicCountdownDisplayInput input);
}