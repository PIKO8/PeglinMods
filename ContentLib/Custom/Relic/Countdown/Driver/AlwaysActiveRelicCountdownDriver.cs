using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown.Driver;

public sealed class AlwaysActiveRelicCountdownDriver : RelicCountdownDriver
{
  public static readonly AlwaysActiveRelicCountdownDriver Instance = new();
  public override bool IsActive => true;

  public override RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
    => new RelicCountdownUsedOutput(input.UseCount);

  public override string? DisplayText(RelicCountdownDisplayInput input) => null;
}

public sealed class AlwaysActiveRelicCountdownDriverFormatter
  : MinimalBaseFormatter<AlwaysActiveRelicCountdownDriver>
{
  protected override void Read(
    ref AlwaysActiveRelicCountdownDriver value, IDataReader reader)
    => value = AlwaysActiveRelicCountdownDriver.Instance;

  protected override void Write(
    ref AlwaysActiveRelicCountdownDriver value, IDataWriter writer) { }
}