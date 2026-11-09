using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown.Driver;

public sealed class EmptyRelicCountdownDriver : RelicCountdownDriver
{
  public static readonly EmptyRelicCountdownDriver Instance = new();
  public override bool IsActive => false;

  public override RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
    => RelicCountdownUsedOutput.Empty;

  public override string? DisplayText(RelicCountdownDisplayInput input) => null;
}

public sealed class EmptyRelicCountdownDriverFormatter
  : MinimalBaseFormatter<EmptyRelicCountdownDriver>
{
  protected override void Read(
    ref EmptyRelicCountdownDriver value, IDataReader reader)
    => value = EmptyRelicCountdownDriver.Instance;

  protected override void Write(
    ref EmptyRelicCountdownDriver value, IDataWriter writer) { }
}