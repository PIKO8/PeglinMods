using ToolBox.Serialization;

namespace ContentLib.Custom.Relic.Countdown;

public readonly record struct RelicCountdownUsedInput(
  byte Index,
  int UseCount
);

public readonly record struct RelicCountdownUsedOutput(
  int ActivateCount
)
{
  public static readonly RelicCountdownUsedOutput Empty = new(0);
}

public abstract class RelicCountdownDriver : ISerializable
{
  public abstract RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input);
  public abstract string? DisplayText(RelicCountdownDisplayInput input);
  
  public virtual bool IsActive => true;
  
  public virtual void Reset(RelicCountdownResetScope scope) { }

  /// <summary>
  /// Retrieves the driver at the specified nesting level.
  /// Index 0 is always this instance, index 1 is the immediate inner driver, 
  /// index 2 is the next level of nesting, and so on.
  /// </summary>
  /// <param name="level">The nesting depth (0-based).</param>
  /// <returns>The driver at the given level, or null if it doesn't exist.</returns>
  public virtual RelicCountdownDriver? Get(int level)
  {
    return level == 0 ? this : null;
  }
}