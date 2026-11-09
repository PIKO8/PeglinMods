using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown;

public abstract class RelicCountdownDecorator(RelicCountdownDriver inner) : RelicCountdownDriver
{
  [OdinSerialize] protected RelicCountdownDriver Inner { get; } = inner;

  public override bool IsActive => Inner.IsActive;

  public override RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
    => Inner.Used(in input);

  public override string? DisplayText(RelicCountdownDisplayInput input)
    => Inner.DisplayText(input);

  public override void Reset(RelicCountdownResetScope scope)
    => Inner.Reset(scope);

  public override RelicCountdownDriver? Get(int level)
    => level == 0 ? this : Inner.Get(level - 1);
}