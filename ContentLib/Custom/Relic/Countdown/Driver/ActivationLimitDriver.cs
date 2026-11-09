using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown.Driver;

public sealed class ActivationLimitDriver(
  RelicCountdownDriver inner,
  int limit,
  params RelicCountdownResetScope[] resetScopes)
  : RelicCountdownDecorator(inner)
{
  [OdinSerialize] public int ActivateCount { get; private set; }
  [OdinSerialize] public int Limit { get; private set; } = limit;
  [OdinSerialize] public RelicCountdownResetScope[] ResetScopes { get; private set; } =
    resetScopes.Length > 0 ? resetScopes : [RelicCountdownResetScope.Battle];
  [OdinSerialize] public bool IsDisabled { get; private set; }

  public override bool IsActive => !IsDisabled && base.IsActive;

  public override RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
  {
    if (IsDisabled)
    {
      return RelicCountdownUsedOutput.Empty;
    }

    var output = base.Used(in input);
    var count = output.ActivateCount;
    var newActivateCount = ActivateCount + count;

    if (newActivateCount >= Limit)
    {
      var actualActivations = Limit - ActivateCount;
      IsDisabled = true;
      ActivateCount = 0;

      // ReSharper disable once WithExpressionModifiesAllMembers
      return output with { ActivateCount = actualActivations };
    }

    ActivateCount = newActivateCount;
    return output;
  }
  
  
  public override string? DisplayText(RelicCountdownDisplayInput input)
  {
    var mode = input.Mode;

    if (ReferenceEquals(mode, RelicCountdownDisplayMode.Default) ||
        ReferenceEquals(mode, RelicCountdownDisplayMode.Remaining))
    {
      return (Limit - ActivateCount).ToString();
    }

    if (ReferenceEquals(mode, RelicCountdownDisplayMode.Used))
    {
      return ActivateCount.ToString();
    }

    if (ReferenceEquals(mode, RelicCountdownDisplayMode.Limit))
    {
      return Limit.ToString();
    }

    if (ReferenceEquals(mode, RelicCountdownDisplayMode.Fraction))
    {
      return $"{ActivateCount}/{Limit}";
    }

    return null;
  }

  public override void Reset(RelicCountdownResetScope scope)
  {
    for (var i = 0; i < ResetScopes.Length; i++)
    {
      if (ReferenceEquals(scope, ResetScopes[i]))
      {
        IsDisabled = false;
        ActivateCount = 0;
        break;
      }
    }

    base.Reset(scope);
  }
}