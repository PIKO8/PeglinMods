using System;
using System.Collections.Generic;
using Battle.Attacks.AttackBehaviours;
using Battle.Enemies;
using Battle.StatusEffects;
using UnityEngine;

namespace ContentLib.Api.StatusEffects;

public static class RandomEnemyStatusPool
{
  public sealed class Entry
  {
    public StatusEffectType Type;

    public int Weight;

    public Func<Enemy, int> Intensity = null!;
  }

  private static readonly List<Entry> Entries = new List<Entry>();

  static RandomEnemyStatusPool()
  {
    StatusEffectType[] types = AddRandomStatusEffectOnHit.RoundreloquencePotentialEffects;
    int[] intensities = AddRandomStatusEffectOnHit.RoundreloquenceEffectIntensity;

    int count = Mathf.Min(types.Length, intensities.Length);

    for (int i = 0; i < count; i++)
    {
      int intensity = intensities[i];

      Entries.Add(new Entry
      {
        Type = types[i],
        Weight = 100,
        Intensity = _ => intensity
      });
    }
  }

  public static void Add(StatusEffectType type, int intensity, int weight = 100)
  {
    Add(type, _ => intensity, weight);
  }

  public static void Add(StatusEffectType type, Func<Enemy, int> intensity, int weight = 100)
  {
    if (weight <= 0)
    {
      return;
    }

    Entries.Add(new Entry
    {
      Type = type,
      Weight = weight,
      Intensity = intensity
    });
  }

  public static bool TryChoose(Enemy enemy, out StatusEffectType type, out int intensity)
  {
    int totalWeight = 0;

    foreach (Entry entry in Entries)
    {
      totalWeight += Mathf.Max(0, entry.Weight);
    }

    if (totalWeight <= 0)
    {
      type = StatusEffectType.None;
      intensity = 0;
      return false;
    }

    int roll = UnityEngine.Random.Range(0, totalWeight);

    foreach (Entry entry in Entries)
    {
      int weight = Mathf.Max(0, entry.Weight);

      if (roll < weight)
      {
        type = entry.Type;
        intensity = Mathf.Max(1, entry.Intensity?.Invoke(enemy) ?? 1);
        return true;
      }

      roll -= weight;
    }

    type = StatusEffectType.None;
    intensity = 0;
    return false;
  }
}