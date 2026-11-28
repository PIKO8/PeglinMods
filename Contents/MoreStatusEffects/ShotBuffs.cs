namespace MoreStatusEffects;

public static class ShotBuffs
{
  public delegate void ConsumptionModifier(bool critical, ref int ballrenalineToRemove, ref int spinrushToRemove);

  /// <summary>Adjusts how many existing stacks are removed after the orb attack and before enemy turns.</summary>
  public static event ConsumptionModifier? ModifyConsumption;

  internal static void Modify(bool critical, ref int ballrenalineToRemove, ref int spinrushToRemove)
  {
    ModifyConsumption?.Invoke(critical, ref ballrenalineToRemove, ref spinrushToRemove);
  }
}
