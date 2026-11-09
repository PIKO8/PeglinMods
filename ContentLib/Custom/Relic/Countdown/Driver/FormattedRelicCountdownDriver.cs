using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown.Driver;

public sealed class FormattedRelicCountdownDriver : RelicCountdownDecorator
{
  [OdinSerialize] public IRelicCountdownFormatter? Formatter { get; set; }

  public FormattedRelicCountdownDriver(RelicCountdownDriver inner) : base(inner) { }

  public FormattedRelicCountdownDriver(
    RelicCountdownDriver inner,
    IRelicCountdownFormatter formatter) : base(inner)
  {
    Formatter = formatter;
  }

  public override string? DisplayText(RelicCountdownDisplayInput input)
    => Formatter?.Format(Inner, input) ?? Inner.DisplayText(input);
}