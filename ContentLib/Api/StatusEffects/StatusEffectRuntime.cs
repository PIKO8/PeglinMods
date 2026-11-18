using System.Collections.Generic;
using System.Linq;
using Battle.StatusEffects;
using ContentLib.Patches.StatusEffects;

namespace ContentLib.Api.StatusEffects;

public static class StatusEffectRuntime
{
  private static readonly Dictionary<StatusEffectType, CustomStatusEffect> ByType =
    new Dictionary<StatusEffectType, CustomStatusEffect>();

  public static IReadOnlyCollection<CustomStatusEffect> All => ByType.Values;

  internal static void Register(StatusEffectType type, CustomStatusEffect effect)
  {
    effect.Type = type;
    ByType[type] = effect;

    PlayerStatusEffectArrayPatcher.ApplyToExistingControllers(effect);
  }

  public static bool TryGet(StatusEffectType type, out CustomStatusEffect effect)
  {
    return ByType.TryGetValue(type, out effect);
  }

  public static bool TryGet(string id, out CustomStatusEffect effect)
  {
    foreach (var existing in ByType.Values.Where(existing => existing.Id == id))
    {
      effect = existing;
      return true;
    }

    effect = null!;
    return false;
  }
}