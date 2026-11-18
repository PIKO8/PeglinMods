using Peglin.OdinSerializer;

namespace ContentLib.Api.Relics.Countdown.Driver;

public sealed class DisplayTextReplaceIndexDriver(
  RelicCountdownDriver inner, byte? newIndex)
  : RelicCountdownDecorator(inner)
{
  [OdinSerialize] public byte? NewIndex { get; set; } = newIndex;

  public override string? DisplayText(RelicCountdownDisplayInput input)
    => base.DisplayText(input with { Index = NewIndex });
}