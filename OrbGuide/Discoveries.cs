using System;
using System.Collections.Generic;
using System.Linq;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using ProfileMod.Api;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
using ProfileMod.Api.Profile;

namespace OrbGuide;

[HarmonyPatch]
internal static class Discoveries
{
  private static readonly CustomSaveType File = CustomSaveTypes.GetOrCreate(MyPluginInfo.PLUGIN_GUID, "OrbGuide.data");
  private static readonly HashSet<string> Seen = new(StringComparer.Ordinal);
  private static readonly HashSet<string> Events = new(StringComparer.Ordinal);
  private static IDataSerializer? _store;
  internal static bool ShowAll { get; private set; }

  // This exclusion applies even to previews, old saves and the guide's "show all" setting.
  internal static bool Excluded(StatusEffectType type) =>
    type is StatusEffectType.None or StatusEffectType.Stunned or StatusEffectType.Dexterity;

  private static string Key(StatusEffectType type) => StatusEffectRuntime.TryGet(type, out var mod)
    ? $"{mod.ModId}:{mod.Id}" : $"game:{type}";

  internal static bool Known(StatusEffectType type) => Seen.Contains(Key(type));

  internal static void Load(IReadOnlyProfile profile)
  {
    Events.Clear();
    Seen.Clear();
    ShowAll = false;
    _store = null;
    if (profile.IsVanilla || SaveApi.CustomFileSystem == null) return;
    try
    {
      // Bind directly to the new profile's file system, even when switching profiles in one process.
      var store = new CustomDataSerializer(File, SaveApi.CustomFileSystem);
      store.LoadFile();
      Seen.UnionWith(store.Load<string[]>("statuses") ?? []);
      Events.UnionWith(store.Load<string[]>("scenarios") ?? []);
      ShowAll = store.Load<bool>("showAll");
      _store = store;
    }
    catch (Exception e)
    {
      Plugin.Log.LogWarning($"Could not load guide discoveries. {e}");
    }
  }

  internal static bool Visited(string key) => Events.Contains(key);

  internal static void Visit(string name)
  {
    if (!string.IsNullOrEmpty(name) && Events.Add(name.Replace('/', '.'))) Save();
  }

  internal static void Toggle()
  {
    ShowAll = !ShowAll;
    Save();
  }

  // Both player and enemy status icons pass here after a stack is actually applied.
  [HarmonyPostfix, HarmonyPatch(typeof(StatusEffectIconManager), nameof(StatusEffectIconManager.UpdateStatusEffect))]
  private static void Observe(StatusEffect effect)
  {
    if (Plugin.InRun && effect != null && effect.Intensity > 0 && !Excluded(effect.EffectType) &&
        Seen.Add(Key(effect.EffectType))) Save();
  }

  private static void Save()
  {
    if (_store == null) return;
    try
    {
      _store.Save("scenarios", Events.ToArray());
      _store.Save("statuses", Seen.ToArray());
      _store.Save("showAll", ShowAll);
      _store.SaveFile();
    }
    catch (Exception e)
    {
      Plugin.Log.LogWarning($"Could not save guide discoveries. {e}");
    }
  }
}
