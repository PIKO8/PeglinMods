using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Battle.Enemies;
using Battle.StatusEffects;

namespace ContentLib.Patches.StatusEffects;

internal static class EnemyImmunityHelper
{
  private static readonly FieldInfo? ImmunitiesField =
    typeof(Enemy).GetField("_statusEffectImmunities", BindingFlags.NonPublic | BindingFlags.Instance);

  public static bool IsImmune(Enemy enemy, StatusEffectType type)
  {
    if (ImmunitiesField == null)
    {
      return false;
    }

    object? immunitiesObject = ImmunitiesField.GetValue(enemy);

    if (immunitiesObject == null)
    {
      return false;
    }

    PropertyInfo? property = immunitiesObject.GetType().GetProperty("Immunities");

    object? collection = property?.GetValue(immunitiesObject);

    if (collection == null)
    {
      FieldInfo? field = immunitiesObject.GetType().GetField("Immunities");
      collection = field?.GetValue(immunitiesObject);
    }

    if (collection is IEnumerable<StatusEffectType> types)
    {
      return types.Any(immuneType => immuneType == type);
    }

    return false;
  }
}