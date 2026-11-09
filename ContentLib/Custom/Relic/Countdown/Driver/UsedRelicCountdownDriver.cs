using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown.Driver;

public sealed class UsedRelicCountdownDriver(int countdown) : RelicCountdownDriver
{
  [OdinSerialize] public int Countdown { get; private set; } = countdown;
  [OdinSerialize] public int Remaining { get; private set; } = countdown;

  public override RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
  {
    if (Countdown <= 0)
    {
      return RelicCountdownUsedOutput.Empty;
    }

    var useCount = input.UseCount;
    var activateCount = 0;
    var remaining = Remaining;

    if (useCount >= remaining)
    {
      var deficit = useCount - remaining;
      activateCount = deficit / Countdown + 1;
      remaining = Countdown - deficit % Countdown;
    }
    else
    {
      remaining -= useCount;
    }

    Remaining = remaining;

    return new RelicCountdownUsedOutput(activateCount);
  }

  
  public override string? DisplayText(RelicCountdownDisplayInput input)
  {
    var mode = input.Mode;

    if (ReferenceEquals(mode, RelicCountdownDisplayMode.Default) ||
      ReferenceEquals(mode, RelicCountdownDisplayMode.Remaining))
    {
      return Remaining.ToString();
    }

    if (ReferenceEquals(mode, RelicCountdownDisplayMode.Used))
    {
      return (Countdown - Remaining).ToString();
    }

    if (ReferenceEquals(mode, RelicCountdownDisplayMode.Limit))
    {
      return Countdown.ToString();
    }

    if (ReferenceEquals(mode, RelicCountdownDisplayMode.Fraction))
    {
      return $"{Remaining}/{Countdown}";
    }

    return null;
  }
}