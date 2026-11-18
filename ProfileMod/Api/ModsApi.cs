using System.Collections.Generic;
using ProfileMod.Api.Info;
using ProfileMod.Internal;

namespace ProfileMod.Api;

public static class ModsApi
{
  public static IReadOnlyCollection<ModInfo> Mods => ModCatalog.Mods;
  public static IReadOnlyDictionary<string, ModInfo> ModsById => ModCatalog.ModsById;
  public static ModInfo? Get(string id) => ModCatalog.ModsById.GetValueOrDefault(id);
}