using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Battle.StatusEffects;
using ContentLib.Api.StatusEffects;
using Map;
using ProfileMod.Api;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
using Stats;
using ToolBox.Serialization;
using UnityEngine;

namespace ContentLib.Patches.StatusEffects;

internal static class StatusEffectStatsStorage
{
  private static readonly HashSet<StatusEffectType> VanillaTypes = new(
    (StatusEffectType[])Enum.GetValues(typeof(StatusEffectType)));
  private static readonly ConditionalWeakTable<RunStats.RunStatsSaveData, Dictionary<int, int>> Captured = new();

  internal static bool IsVanilla(StatusEffectType type) =>
    VanillaTypes.Contains(type) && !StatusEffectRuntime.TryGet(type, out _);

  internal static void Capture(RunStats.RunStatsSaveData save, RunStats stats)
  {
    var effects = new Dictionary<int, int>();
    foreach (var effect in stats.stacksPerStatusEffect)
    {
      if (effect.Value != 0 && !IsVanilla(effect.Key))
        effects.Add((int)effect.Key, effect.Value);
    }

    Captured.Add(save, effects);
  }

  internal static void Restore(RunStats.RunStatsSaveData save, RunStats stats)
  {
    if (string.IsNullOrEmpty(save.runId))
      return;

    var history = Read<History>(CustomSaveTypes.Stats);
    var snapshot = history?.Runs.GetValueOrDefault(save.runId);
    if (snapshot == null || !snapshot.Matches(save))
      snapshot = Read<Snapshot>(CustomSaveTypes.Run);
    if (snapshot == null || !snapshot.Matches(save))
      return;

    foreach (var effect in snapshot.Effects)
      stats.stacksPerStatusEffect[(StatusEffectType)effect.Key] = effect.Value;
  }

  internal static void StageSave(DataSerializer.SaveType type)
  {
    if (type is not (DataSerializer.SaveType.RUN or DataSerializer.SaveType.STATS) ||
        SaveApi.CustomFileSystem == null || DataSerializer.GetData(type) == null)
      return;

    switch (type)
    {
      case DataSerializer.SaveType.RUN:
        var current = DataSerializer.Load<SaveObjectData>(CurrentRunStatsSaveData.KEY, type) as CurrentRunStatsSaveData;
        StageCurrent(current?.runStatsSaveData);
        break;
      case DataSerializer.SaveType.STATS:
        var history = DataSerializer.Load<SaveObjectData>(RunStats.RunStatsHistory.KEY, type) as RunStats.RunStatsHistory;
        StageHistory(history?.runsHistory ?? Array.Empty<RunStats.RunStatsSaveData>());
        break;
    }
  }

  private static void StageCurrent(RunStats.RunStatsSaveData? save)
  {
    if (save == null || string.IsNullOrEmpty(save.runId))
    {
      Write<Snapshot>(CustomSaveTypes.Run, null);
      return;
    }

    if (Captured.TryGetValue(save, out var effects))
      Write(CustomSaveTypes.Run, effects.Count == 0 ? null : new Snapshot(save, effects));
  }

  private static void StageHistory(IEnumerable<RunStats.RunStatsSaveData> saves)
  {
    var previous = Read<History>(CustomSaveTypes.Stats);
    var history = new History();
    foreach (var save in saves)
    {
      if (string.IsNullOrEmpty(save.runId))
        continue;

      if (Captured.TryGetValue(save, out var effects))
      {
        if (effects.Count > 0)
          history.Runs[save.runId] = new Snapshot(save, effects);
      }
      else if (previous?.Runs.GetValueOrDefault(save.runId) is { } snapshot && snapshot.Matches(save))
      {
        history.Runs[save.runId] = snapshot;
      }
    }

    Write(CustomSaveTypes.Stats, history.Runs.Count == 0 ? null : history);
  }

  private static T? Read<T>(CustomSaveType type) where T : class, ISerializable
  {
    if (type.Original is { } original && DataSerializer.GetData(original) == null)
      return null;

    var container = SaveModDataContainer.Load(type, ModDataContainer.GetKey<T>());
    return container == null ? null : ModDataContainer.Load<T>(container.Container);
  }

  private static void Write<T>(CustomSaveType type, T? value) where T : class, ISerializable
  {
    if (value == null)
    {
      SaveApi.GetSerializer(type)?.Delete(ModDataContainer.GetKey<T>());
      return;
    }

    // The run entry follows CurrentRunStats, including when it is deleted before the next flush.
    new SaveModDataContainer(ModDataContainer.Create(value), type, deleteOnLose: false).Save();
  }

  [Serializable]
  private sealed class History : ISerializable
  {
    [SerializeField] public Dictionary<string, Snapshot> Runs = new();
  }

  [Serializable]
  private sealed class Snapshot : ISerializable
  {
    [SerializeField] public string RunId;
    [SerializeField] public long ElapsedMilliseconds;
    [SerializeField] public Dictionary<int, int> Effects;

    public Snapshot(RunStats.RunStatsSaveData save, Dictionary<int, int> effects)
    {
      RunId = save.runId;
      ElapsedMilliseconds = save.runTimerElapsedMilliseconds;
      Effects = effects;
    }

    public bool Matches(RunStats.RunStatsSaveData save) =>
      RunId == save.runId && ElapsedMilliseconds == save.runTimerElapsedMilliseconds;
  }
}
