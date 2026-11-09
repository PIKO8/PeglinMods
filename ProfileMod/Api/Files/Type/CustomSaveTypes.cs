using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using ToolBox.Serialization;

namespace ProfileMod.Api.Files.Type;

public static class CustomSaveTypes
{

  internal static readonly ConcurrentDictionary<string, CustomSaveType> All = new();
  internal static readonly ConcurrentDictionary<DataSerializer.SaveType, CustomSaveType> OriginalToType = new();
  internal static CustomSaveType GetOrCreate(string name, string file, DataSerializer.SaveType? original, CustomSaveType? backup = null)
  {
    return All.GetOrAdd(name, n =>
    {
      var type = new CustomSaveType(n, file, original, backup);
      if (original != null)
        OriginalToType.AddOrUpdate(original.Value, type, (_, _) => type);
      return type;
    });
  }
  
  public static CustomSaveType GetOrCreate(string name, string file, CustomSaveType? backup = null) => GetOrCreate(name, file, null, backup);
  public static CustomSaveType? Get(string name) => All!.GetValueOrDefault(name, null);
  
  public static readonly CustomSaveType Backup = GetOrCreate("backup", "Base.data.bak", DataSerializer.SaveType.BACKUP);
  public static readonly CustomSaveType Base = GetOrCreate("base", "Base.data", DataSerializer.SaveType.BASE, Backup);
  public static readonly CustomSaveType Run = GetOrCreate("run", "Run.data", DataSerializer.SaveType.RUN);
  public static readonly CustomSaveType Stats = GetOrCreate("stats", "Stats.data", DataSerializer.SaveType.STATS);
  
  [Obsolete]
  public static readonly CustomSaveType OldBase = GetOrCreate("old_base", "Base.data.bak.base", DataSerializer.SaveType.OLD_BASE);

  public static readonly CustomSaveType CustomBackup = GetOrCreate("custom_backup", "Custom.data.bak");
  public static readonly CustomSaveType Custom = GetOrCreate("custom", "Custom.data", CustomBackup);


  public static CustomSaveType? FromOriginal(DataSerializer.SaveType original) =>
    OriginalToType!.GetValueOrDefault(original, null);
}