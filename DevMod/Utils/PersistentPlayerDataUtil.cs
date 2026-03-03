using Relics;
using Saving;

namespace DevMod.Utils;

public static class PersistentPlayerDataUtil
{
  public static void SetRelicLocked(this PersistentPlayerData data, RelicEffect effect)
  {
    if (data.UnlockedRelics.Contains(effect))
    {
      data.UnlockedRelics.Remove(effect);
    }

    if (data.QueuedRelicUnlocks.Contains(effect))
    {
      data.QueuedRelicUnlocks.Remove(effect);
    }
  }

  public static void SetOrbLocked(this PersistentPlayerData data, string orbName)
  {
    if (data.UnlockedOrbs.Contains(orbName))
    {
      data.UnlockedOrbs.Remove(orbName);
    }

    if (data.QueuedOrbUnlocks.Contains(orbName))
    {
      data.QueuedOrbUnlocks.Remove(orbName);
    }
  }

  public static void SetRelicState(this PersistentPlayerData data, RelicEffect effect, bool unlocked)
  {
    if (unlocked)
    {
      data.SetRelicUnlocked(effect);
    }
    else
    {
      data.SetRelicLocked(effect);
    }
  }

  public static void SetOrbState(this PersistentPlayerData data, string orbName, bool unlocked)
  {
    if (unlocked)
    {
      data.SetOrbUnlocked(orbName);
    }
    else
    {
      data.SetOrbLocked(orbName);
    }
  }

  public static bool IsRelicUnlocked(this PersistentPlayerData data, RelicEffect effect)
  {
    return data.UnlockedRelics.Contains(effect);
  }

  public static bool IsOrbUnlocked(this PersistentPlayerData data, string orbName)
  {
    return data.UnlockedOrbs.Contains(orbName);
  }
}