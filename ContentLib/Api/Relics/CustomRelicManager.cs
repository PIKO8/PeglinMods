using System;
using System.Collections.Generic;
using ContentLib.Api.Relics.Countdown;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
using global::Relics;
using ToolBox.Serialization;
using UnityEngine;
using SerializationException = System.Runtime.Serialization.SerializationException;

namespace ContentLib.Api.Relics;

public sealed class CustomRelicManager
{
  public static readonly CustomRelicManager Instance = new();
  public RelicManager RelicManager { get; private set; } = null!;
  private CustomRelicManager()
  {
    ContentApi.OnRelicManagerInit += OnRelicManagerInit;
  }

  private void OnRelicManagerInit(RelicManager relicManager)
  {
    ContentApi.OnRelicManagerInit -= OnRelicManagerInit;
    RelicManager = relicManager;
  }
  
  public Dictionary<string, RelicCountdownDriver> RelicCountdownDrivers = new();

  public RelicCountdownDriver? GetRelicCountdownDriver(string key) => RelicCountdownDrivers.GetValueOrDefault(key);

  public bool AttemptUseRelic(RelicEffect effect, byte index = 0)
  {
    if (!RelicManager.RelicEffectActive(effect)) return false;
    var entry = GetRelicEntry(effect);
    return entry != null && TryAttemptUseRelic(entry, out _, 1, index);
  }

  public bool AttemptUseRelic(RelicEntry entry, byte index = 0)
  {
    if (!RelicManager.RelicEffectActive(entry.Type)) return false;
    return TryAttemptUseRelic(entry, out _, 1, index);
  }

  public bool TryAttemptUseRelic(RelicEntry entry, out int count, int useCount = 1, byte index = 0, ModRelic? relic = null)
  {
    if (RelicCountdownDrivers.ContainsKey(entry.RelicKey))
      return TryAttemptUseDriver(entry.RelicKey, out count, useCount, index, relic ?? entry.CustomRelic.ModRelic);
    
    // If driver is null, it means the relic is not countdown-based it's an always active relic
    count = useCount;
    return true;
  }
  
  public bool TryAttemptUseDriver(string key, out int count, int useCount = 1, byte index = 0, ModRelic? relic = null)
  {
    var driver = GetRelicCountdownDriver(key);

    if (driver == null || !driver.IsActive)
    {
      count = 0; 
      return false;
    }

    var input = new RelicCountdownUsedInput(index, useCount);
    var output = driver.Used(in input);

    count = output.ActivateCount;
    var used = output.ActivateCount > 0;
    if (relic is not null)
    {
      if (used)
      {
        RelicManager.OnRelicUsed(relic);
      }
      else
      {
        RelicManager.OnCountdownDecremented(relic, -1); // See RelIcUIPatch.UpdateRelicCountdownPatch
      }
    }
    
    return used;
  }

  public bool TryAttemptManyUseRelic(RelicEffect effect, out int activateCount, int useCount = 1, byte index = 0)
  {
    activateCount = 0;
    if (useCount <= 0) return false;
    if (!RelicManager.RelicEffectActive(effect)) return false;
    var entry = GetRelicEntry(effect);
    return entry != null && TryAttemptUseRelic(entry, out activateCount, useCount, index);
  }

  public bool TryAttemptManyUseRelic(RelicEntry entry, out int activateCount, int useCount = 1, byte index = 0)
  {
    activateCount = 0;
    if (useCount <= 0) return false;
    if (!RelicManager.RelicEffectActive(entry.Type)) return false;
    return TryAttemptUseRelic(entry, out activateCount, useCount, index);
  }
  
  public bool RelicEffectActive(RelicEffect effect) => RelicManager.RelicEffectActive(effect);
  public bool RelicEffectActive(RelicEntry entry) => RelicManager.RelicEffectActive(entry.Type);

  public void ResetDrivers(RelicCountdownResetScope scope)
  {
    foreach (var driver in RelicCountdownDrivers.Values)
    {
      driver.Reset(scope);
    }
  }

  public void AddDriver(string key, RelicCountdownDriver driver) => RelicCountdownDrivers[key] = driver;
  public void RemoveDriver(string key) => RelicCountdownDrivers.Remove(key);
  
  internal void OnAddRelic(ModRelic relic)
  {
    var driver = relic.Custom.CreateCountdownDriver();
    if (driver != null)
    {
      RelicCountdownDrivers[relic.Custom.Key] = driver;
      RelicManager.OnCountdownDecremented(relic, -1);
    }
  }

  internal void OnRemoveRelic(ModRelic relic)
  {
    RelicCountdownDrivers.Remove(relic.Custom.Key);
  }
  
  public RelicEntry? GetRelicEntry(RelicEffect effect) => _effectToEntry.GetValueOrDefault(effect);
  public RelicEntry? GetRelicEntry(string relicKey) => _idToEntry.GetValueOrDefault(relicKey);
  public List<RelicEntry> GetRelicEntries(string modId) => _modToEntries.GetValueOrDefault(modId);

  
  private readonly Dictionary<RelicEffect, RelicEntry> _effectToEntry = new();
  private readonly Dictionary<string /* ModId */, List<RelicEntry>> _modToEntries = new();
  private readonly Dictionary<string /* RelicKey */, RelicEntry> _idToEntry = new();
  
  internal void RegisterRelic(RelicEntry entry)
  {
    _effectToEntry[entry.Type] = entry;
    (_modToEntries.TryGetValue(entry.ModId, out var list) ? list : _modToEntries[entry.ModId] = []).Add(entry);
    _idToEntry[entry.RelicKey] = entry;
  }
  
  internal void Save()
  {
    ContentLib.Logger.LogInfo("[CustomRelicManager] Saving...");
    var saveData = new CustomRelicManagerSaveData
    {
      RelicCountdownDrivers = RelicCountdownDrivers
    };
    var container1 = ModDataContainer.Create(saveData);
    var container2 = new SaveModDataContainer(container1, CustomSaveTypes.Run, true);
    container2.Save();
    ContentLib.Logger.LogInfo("[CustomRelicManager] Saved.");
  }

  internal void Load()
  {
    var container = SaveModDataContainer.Load(
      CustomSaveTypes.Run, ModDataContainer.GetKey<CustomRelicManagerSaveData>());
    if (container == null)
    {
      ContentLib.Logger.LogError(
        "[CustomRelicManager] Failed to load save container for CustomRelicManagerSaveData. " +
        "Countdown drivers will start with default state.");
      ResetOnLoadFailed();
      return;
    }
    var saveData = ModDataContainer.Load<CustomRelicManagerSaveData>(container.Container);
    if (saveData?.RelicCountdownDrivers == null)
    {
      ContentLib.Logger.LogError(
        "[CustomRelicManager] Failed to deserialize CustomRelicManagerSaveData from loaded container. " +
        "Countdown drivers will start with default state.");
      ResetOnLoadFailed();
      return;
    }
    RelicCountdownDrivers = RestoreDrivers(saveData.RelicCountdownDrivers);
    foreach (var (_, relic) in RelicManager.GetOwnedRelicsSnapshot())
    {
      if (relic is not ModRelic modRelic)
        continue;

      if (RelicCountdownDrivers.ContainsKey(modRelic.Custom.Key))
        RelicManager.OnCountdownDecremented(relic, -1);
      else
        OnAddRelic(modRelic);
    }
  }

  private static Dictionary<string, RelicCountdownDriver> RestoreDrivers(
    Dictionary<string, RelicCountdownDriver> savedDrivers)
  {
    var restoredDrivers = new Dictionary<string, RelicCountdownDriver>(savedDrivers.Count, savedDrivers.Comparer);
    foreach (var (key, driver) in savedDrivers)
    {
      if (driver == null)
        continue;

      try
      {
        driver.Reset(RelicCountdownResetScope.Battle);
        driver.Reset(RelicCountdownResetScope.Shot);
        restoredDrivers.Add(key, driver);
      }
      catch (SerializationException e)
      {
        ContentLib.Logger.LogWarning($"[CustomRelicManager] Could not restore countdown driver for '{key}': {e.Message}");
      }
    }

    return restoredDrivers;
  }

  private void ResetOnLoadFailed()
  {
    RelicCountdownDrivers = [];
    foreach (var (_, relic) in RelicManager.GetOwnedRelicsSnapshot())
    {
      if (relic is ModRelic modRelic)
        OnAddRelic(modRelic);
    }
  }

  [Serializable]
  public sealed class CustomRelicManagerSaveData : ISerializable
  {
    [SerializeField]
    public Dictionary<string, RelicCountdownDriver> RelicCountdownDrivers = new();
  }

  public string? GetCountdownText(ModRelic modRelic)
  {
    var driver = RelicCountdownDrivers.GetValueOrDefault(modRelic.Custom.Key);
    return driver?.DisplayText(new RelicCountdownDisplayInput(null, RelicCountdownDisplayMode.Default));
  }

  public void OnReset()
  {
    RelicCountdownDrivers.Clear();
  }
}
