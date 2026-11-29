using System.Runtime.Serialization;
using Peglin.OdinSerializer;

namespace ContentLib.Api.Relics.Countdown;

public abstract class RelicCountdownDecorator(RelicCountdownDriver inner) : RelicCountdownDriver
{
  // Odin's Unity serialization policy requires a setter.
  [OdinSerialize] protected RelicCountdownDriver Inner { get; private set; } = inner;

  public override bool IsActive => Inner.IsActive;

  public override RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
    => Inner.Used(in input);

  public override string? DisplayText(RelicCountdownDisplayInput input)
    => Inner.DisplayText(input);

  public override void Reset(RelicCountdownResetScope scope)
  {
    if (Inner == null)
      throw new SerializationException("The countdown decorator is missing its inner driver.");

    Inner.Reset(scope);
  }

  public override RelicCountdownDriver? Get(int level)
    => level == 0 ? this : Inner.Get(level - 1);
}
