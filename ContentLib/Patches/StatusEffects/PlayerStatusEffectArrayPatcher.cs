using System.Collections.Generic;
using System.Reflection;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using UnityEngine;

namespace ContentLib.Patches.StatusEffects;

internal static class PlayerStatusEffectArrayPatcher
{
  private static readonly BindingFlags FieldFlags =
    BindingFlags.NonPublic | BindingFlags.Instance;

  public static void ApplyToExistingControllers(CustomStatusEffect effect)
  {
    if (!Application.isPlaying)
    {
      return;
    }

    PlayerStatusEffectController[] controllers =
      Resources.FindObjectsOfTypeAll<PlayerStatusEffectController>();

    foreach (PlayerStatusEffectController controller in controllers)
    {
      Apply(controller, effect);
    }
  }

  public static void Sync(PlayerStatusEffectController controller)
  {
    foreach (CustomStatusEffect effect in StatusEffectRuntime.All)
    {
      Apply(controller, effect);
    }
  }

  private static void Apply(PlayerStatusEffectController controller, CustomStatusEffect effect)
  {
    if (controller == null)
    {
      return;
    }

    if (effect.IsPositiveEffect())
    {
      ExtendArray(controller, "_positiveStatusEffects", effect.Type);
    }

    if (effect.IsNegativeEffect())
    {
      ExtendArray(controller, "_negativeStatusEffects", effect.Type);
    }
  }

  private static void ExtendArray(
    PlayerStatusEffectController controller,
    string fieldName,
    StatusEffectType type)
  {
    FieldInfo? field = typeof(PlayerStatusEffectController)
      .GetField(fieldName, FieldFlags);

    if (field == null)
    {
      return;
    }

    StatusEffectType[]? source = field.GetValue(controller) as StatusEffectType[];

    if (source == null)
    {
      field.SetValue(controller, new StatusEffectType[] { type });
      return;
    }

    List<StatusEffectType> values = new List<StatusEffectType>(source);

    if (values.Contains(type))
    {
      return;
    }

    values.Add(type);

    field.SetValue(controller, values.ToArray());
  }
}