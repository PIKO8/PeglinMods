using System.Linq;
using Battle.Attacks;
using Relics;
using Saving;

namespace DevMod.Helpers;

internal static class ProgressionTools
{
  internal static void UnlockAllRelics(PersistentPlayerData playerData, RelicSet relics)
  {
    foreach (var relic in relics.relics)
    {
      if (!playerData.UnlockedRelics.Contains(relic.effect))
        playerData.UnlockedRelics.Add(relic.effect);
    }
  }

  internal static void UnlockAllOrbs(PersistentPlayerData playerData, DeckManager deckManager)
  {
    var orbIds = deckManager.OrbPool.AvailableOrbs
      .Select(orb => orb.GetComponent<Attack>())
      .Where(attack => attack != null)
      .Select(attack => attack.locNameString);
    foreach (string id in orbIds)
    {
      if (!string.IsNullOrEmpty(id) && !playerData.UnlockedOrbs.Contains(id))
        playerData.UnlockedOrbs.Add(id);
    }
  }
}
