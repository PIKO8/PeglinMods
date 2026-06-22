using System.Collections.Generic;
using ProfileMod.Api.Info;
using ProfileMod.Internal;

namespace ProfileMod.Api;

public class ModsApi
{
  public static ModsApi Instance { get; } = new();

  public IReadOnlyCollection<ModInfo> Mods => InternalModsApi.Instance.Mods;
  public IReadOnlyDictionary<string, ModInfo> ModsById => InternalModsApi.Instance.ModsById;
  public ModInfo? Find(string id) => InternalModsApi.Instance.ModsById.GetValueOrDefault(id);
}