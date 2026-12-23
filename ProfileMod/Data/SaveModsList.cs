using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace ProfileMod.Data;

public enum ModChangeType { Added, Removed, Updated }

public sealed record ModChange(
  string Name,
  ModChangeType Type,
  Version? OldVersion,
  Version? NewVersion);

public class SaveModsList(IReadOnlyDictionary<string, Version> mods)
{
  public IReadOnlyDictionary<string, Version> Mods { get; } = mods;

  public string? GameVersion { get; init; }

  public JObject ToJson()
  {
    var mods = new JObject();

    foreach (var (key, value) in Mods)
    {
      mods[key] = value.ToString();
    }
    
    var json = new JObject
    {
      ["mods"] = mods
    };
    if (!string.IsNullOrEmpty(GameVersion)) json["gameVersion"] = GameVersion;
    return json;
  }

  public static SaveModsList FromJson(JObject json)
  {
    var dict = new Dictionary<string, Version>();
    
    if (json.TryGetValue("mods", out var m) && m is JObject mods)
    {
      foreach (var (key, value) in mods)
      {
        if (value is not JValue { Value: string str }) continue;
        dict[key] = Version.Parse(str);
      }
    }
    
    return new SaveModsList(dict) { GameVersion = json["gameVersion"]?.ToString() };
  }
  
  /// <summary>
  /// Возвращает изменения от <paramref name="previous"/> к текущему списку.
  /// Возвращает пустой список, если изменений нет.
  /// </summary>
  public IReadOnlyList<ModChange> DiffFrom(SaveModsList previous)
  {
    var changes = new List<ModChange>();

    var allNames = new HashSet<string>(previous.Mods.Keys, StringComparer.Ordinal);
    allNames.UnionWith(Mods.Keys);

    foreach (var name in allNames)
    {
      var hasCurrent = Mods.TryGetValue(name, out var cur);
      var hasPrevious = previous.Mods.TryGetValue(name, out var prev);

      switch (hasCurrent, hasPrevious)
      {
        case (true, true):
          if (cur != prev)
            changes.Add(new ModChange(name, ModChangeType.Updated, prev, cur));
          break;
        case (true, false):
          changes.Add(new ModChange(name, ModChangeType.Added, null, cur));
          break;
        case (false, true):
          changes.Add(new ModChange(name, ModChangeType.Removed, prev, null));
          break;
      }
    }

    // Стабильный порядок — иначе при большом списке строки будут прыгать
    changes.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
    return changes;
  }
  
}