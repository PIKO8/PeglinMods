using System.IO;
using System.Linq;
using System.Text;
using ContentLib.Api;
using ContentLib.Utils;
using Data;
using Data.Scenarios;
using DevMod.Utils;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DevMod.Extract;

public static class MapDataExtract
{
  public static void Extract()
  {
    var mapDatas = ScriptableObjectFinder.FindAllScriptableObjects<MapData>();

    var scenarios = mapDatas.OfType<MapDataScenario>().ToList();
    var battles = mapDatas.OfType<MapDataBattle>().ToList();
    var others = mapDatas.Except(scenarios).Except(battles).ToList();

    string outDir = Path.Combine(DevMod.ExtractFolder, "MapData");
    Directory.CreateDirectory(outDir);

    // Папка для спрайтов MapDataBattle
    string spriteDir = Path.Combine(outDir, "Sprites");
    Directory.CreateDirectory(spriteDir);

    // 1. MapDataScenario (без изменений)
    using (var sw = new StreamWriter(Path.Combine(outDir, "MapDataScenario.txt")))
    {
      sw.WriteLine($"Total: {scenarios.Count}");
      foreach (var data in scenarios)
      {
        sw.WriteLine($"--- {data.name} ({data.GetType().Name}) ---");
        sw.WriteLine($"  scenarioName: {data.scenarioName}");
        sw.WriteLine($"  scenarioPreReqs: [{string.Join(", ", data.scenarioPreReqs)}]");
        sw.WriteLine(
          $"  scenarioDoodads: [{string.Join("\n    ", data.scenarioDoodads.Select(x => $"{x.name} ({x.GetType().Name})"))}]");
        sw.WriteLine();
      }
    }

    // 2. MapDataBattle (подробно)
    using (var sw = new StreamWriter(Path.Combine(outDir, "MapDataBattle.txt")))
    {
      sw.WriteLine($"Total: {battles.Count}");
      foreach (var data in battles)
      {
        sw.WriteLine($"--- {data.name} ({data.GetType().Name}) ---");
        sw.WriteLine(FormatBattleData(data, spriteDir));
        sw.WriteLine();
      }
    }

    // 3. Остальные (MapDataTreasure и т.д.)
    using (var sw = new StreamWriter(Path.Combine(outDir, "MapDataOther.txt")))
    {
      sw.WriteLine($"Total: {others.Count}");
      foreach (var data in others)
      {
        sw.WriteLine($"--- {data.name} ({data.GetType().Name}) ---");
        if (data is MapDataTreasure treasure)
        {
          sw.WriteLine($"  rareChance: {treasure.rareChance}");
          sw.WriteLine(
            $"  scenarioDoodads: [{string.Join("\n    ", treasure.scenarioDoodads.Select(x => $"{x.name} ({x.GetType().Name})"))}]");
        }

        // Можно добавить другие известные типы
        sw.WriteLine();
      }
    }

    DevMod.Logger.LogInfo($"MapData extracted to {outDir}");
  }

  private static string FormatBattleData(MapDataBattle data, string spriteDir)
  {
    var sb = new StringBuilder();

    // Простые поля
    sb.AppendLine($"  grantedRelicRarity: {data.grantedRelicRarity}");
    sb.AppendLine($"  availableGoldModifier: {data.availableGoldModifier}");
    sb.AppendLine($"  grantChallenge: {data.grantChallenge}");

    // Спрайт mapIconOverride
    if (data.mapIconOverride != null)
    {
      string spritePath = SpriteUtils.SaveSpriteAsPng(data.mapIconOverride, spriteDir, $"{data.name}_mapIcon", false,
        DevMod.Logger);
      sb.AppendLine($"  mapIconOverride: {data.mapIconOverride.name} (saved to {spritePath})");
    }
    else
    {
      sb.AppendLine($"  mapIconOverride: null");
    }

    // pegLayout – пропускаем (Нет)
    // sb.AppendLine($"  pegLayout: {data.pegLayout?.name ?? "null"}"); // закомментировано по требованию

    // waveGroups
    sb.AppendLine($"  waveGroups: {(data.waveGroups == null ? "null" : $"[{data.waveGroups.Length}]")}");
    if (data.waveGroups != null)
    {
      for (int i = 0; i < data.waveGroups.Length; i++)
      {
        var wg = data.waveGroups[i];
        sb.AppendLine($"    [{i}] waveType: {wg.waveType}");
        sb.AppendLine($"        spawnPoint: {(wg.spawnPoint == null ? "null" : wg.spawnPoint.name)}");
        sb.AppendLine($"        waveData: {(wg.waveData == null ? "null" : $"[{wg.waveData.Length}]")}");
        if (wg.waveData != null)
        {
          for (int j = 0; j < wg.waveData.Length; j++)
          {
            var wd = wg.waveData[j];
            sb.AppendLine($"          [{j}] turnNumber: {wd.turnNumber}");
            sb.AppendLine($"              spawnData: {FormatSpawnData(wd.spawnData)}");
          }
        }
      }
    }

    // starterSpawns
    sb.AppendLine($"  starterSpawns: {(data.starterSpawns == null ? "null" : $"[{data.starterSpawns.Count}]")}");
    if (data.starterSpawns != null)
    {
      for (int i = 0; i < data.starterSpawns.Count; i++)
      {
        var ss = data.starterSpawns[i];
        sb.AppendLine($"    [{i}] spawnerType: {ss.spawnerType}");
        sb.AppendLine($"        slot: {ss.slot}");
        sb.AppendLine($"        spawnData: {FormatSpawnData(ss.spawnData)}");
      }
    }

    // battleDoodads
    sb.AppendLine($"  battleDoodads: {(data.battleDoodads == null ? "null" : $"[{data.battleDoodads.Length}]")}");
    if (data.battleDoodads != null)
    {
      foreach (var doodad in data.battleDoodads)
      {
        sb.AppendLine($"    - {doodad?.name ?? "null"} ({doodad?.GetType().Name})");
      }
    }

    sb.AppendLine($"  NumberOfSlots: {data.NumberOfSlots}");
    sb.AppendLine($"  bossType: {data.bossType}");

    // C19BattleData
    if (data.c19BattleData != null)
    {
      sb.AppendLine($"  c19BattleData:");
      sb.AppendLine($"    canAddEnemiesFromOutsideBattle: {data.c19BattleData.canAddEnemiesFromOutsideBattle}");
      sb.AppendLine($"    maxExtraEnemies: {data.c19BattleData.maxExtraEnemies}");
      sb.AppendLine($"    maxDifficulty: {data.c19BattleData.maxDifficulty}");
    }
    else
    {
      sb.AppendLine($"  c19BattleData: null");
    }

    return sb.ToString();
  }

  private static string FormatSpawnData(SpawnData spawnData)
  {
    if (spawnData == null) return "null";

    var sb = new StringBuilder();
    sb.Append($"SpawnData '{spawnData.name}'");

    // enemyAssetReference – пытаемся получить имя (в редакторе через editorAsset)
    // string enemyRef = "null";
    // if (spawnData.enemyAssetReference != null)
    // {
    //   enemyRef = spawnData.enemyAssetReference.AssetGUID;
    // }
    //
    // sb.Append($", enemyAssetReference: {enemyRef}");

    // randomizedAssets – закомментировано, как просили
    /*
    if (spawnData.randomizedAssets != null && spawnData.randomizedAssets.Length > 0)
    {
        var assets = spawnData.randomizedAssets.Select(ra =>
        {
            #if UNITY_EDITOR
            var ed = ra.editorAsset;
            return ed != null ? ed.name : ra.AssetGUID;
            #else
            return ra.AssetGUID;
            #endif
        });
        sb.Append($", randomizedAssets: [{string.Join(", ", assets)}]");
    }
    */

    sb.Append($", spawnSlot: {spawnData.spawnSlot}");

    // Триггеры – только если не дефолтные
    if (!string.IsNullOrEmpty(spawnData.SpawnPointInitialAnimationTrigger) &&
        spawnData.SpawnPointInitialAnimationTrigger != "spawn")
      sb.Append($", SpawnPointInitialAnimationTrigger: \"{spawnData.SpawnPointInitialAnimationTrigger}\"");
    if (!string.IsNullOrEmpty(spawnData.SpawnPointFinalAnimationTrigger) &&
        spawnData.SpawnPointFinalAnimationTrigger != "endSpawn")
      sb.Append($", SpawnPointFinalAnimationTrigger: \"{spawnData.SpawnPointFinalAnimationTrigger}\"");

    return sb.ToString();
  }
}