using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Peglin.OdinSerializer;
using ProfileMod;
using ProfileMod.Api.Files;
using ToolBox.Serialization;
using UnityEngine;

namespace DevMod.Helpers;

public static class SaveHelper
{
  public static void DecodeSaveFiles()
  {
    try
    {
      string saveDir = Path.Combine(DevMod.ExtractFolder, "SaveDecodes", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
      Directory.CreateDirectory(saveDir);

      DevMod.Logger.LogInfo($"Decoding saves to: {saveDir}");

      // Пути к файлам (копируем логику )
      string persistentPath = Application.persistentDataPath;

      var saveTypes = new (string Label, DataSerializer.SaveType Type)[]
      {
        ("BASE", DataSerializer.SaveType.BASE),
        ("RUN", DataSerializer.SaveType.RUN),
        ("BACKUP", DataSerializer.SaveType.BACKUP),
        ("STATS", DataSerializer.SaveType.STATS),
      };

      foreach (var (label, saveType) in saveTypes)
      {
        try
        {
          string filePath = DataSerializer.GetFilePath(
            DataSerializer.CurrentProfileIndex, saveType);

          if (!File.Exists(filePath))
          {
            DevMod.Logger.LogInfo($"[{label}] Not found: {filePath}");
            continue;
          }

          var fi = new FileInfo(filePath);
          DevMod.Logger.LogInfo(
            $"[{label}] reading: {filePath} size={fi.Length} lastWrite={fi.LastWriteTimeUtc:o}");

          byte[] bytes = File.ReadAllBytes(filePath);
          DevMod.Logger.LogInfo($"[{label}] Read {bytes.Length} bytes");

          // Десериализуем через OdinSerializer
          var data = SerializationUtility.DeserializeValue<
            Dictionary<string, ISerializable>
          >(bytes, DataFormat.Binary, null);

          if (data == null)
          {
            DevMod.Logger.LogWarning($"[{label}] Deserialized data is null");
            continue;
          }

          // Выводим ключи в лог
          DevMod.Logger.LogInfo($"[{label}] Keys ({data.Count}):");
          foreach (var key in data.Keys)
          {
            var value = data[key];
            DevMod.Logger.LogInfo($"  - {key}: {value?.GetType().FullName ?? "null"}");
          }

          // Конвертируем в JSON
          byte[] json = SerializationUtility.SerializeValue(data, DataFormat.JSON);

          // Сохраняем JSON
          string jsonPath = Path.Combine(saveDir, $"{label}.json");
          File.WriteAllBytes(jsonPath, json);
          DevMod.Logger.LogInfo($"[{label}] Saved to: {jsonPath}");

          TryDecodeModContainers(data, saveDir, label);
        }
        catch (Exception ex)
        {
          DevMod.Logger.LogError($"[{label}] Error decoding {saveType}: {ex.Message}\n{ex.StackTrace}");
        }
      }

      DevMod.Logger.LogInfo($"Decode complete. Folder: {saveDir}");
    }
    catch (Exception ex)
    {
      DevMod.Logger.LogError($"DecodeSaveFiles fatal error: {ex}");
    }
  }

  public static void TryDecodeModContainers(
    Dictionary<string, ISerializable> data,
    string saveDir,
    string saveKind)
  {
    if (!ProfileModHelper.IsLoaded)
    {
      DevMod.Logger.LogInfo($"[{saveKind}] ProfileMod not loaded, skipping mod payloads");
      return;
    }

    TryDecodeModContainersImpl(data, saveDir, saveKind);
  }

  private static void TryDecodeModContainersImpl(
    Dictionary<string, ISerializable> data,
    string saveDir,
    string saveKind)
  {
    int found = 0, decoded = 0, failed = 0;
    var index = new List<object>();

    foreach (var (key, value) in data)
    {
      ModDataContainer? container = ResolveContainer(value);
      if (container == null) continue;
      found++;

      string? typeName = container.TypeName;
      byte[]? payload = container.Payload;
      long timestamp = container.Timestamp;

      if (payload is not { Length: > 0 })
      {
        DevMod.Logger.LogWarning($"[{saveKind}] '{key}': empty payload (TypeName={typeName})");
        index.Add(new { Key = key, TypeName = typeName, Status = "empty-payload" });
        continue;
      }

      string safeKey = SanitizeFileName(key);
      string baseName = $"{saveKind}.mod.{safeKey}";

      try
      {
        object? obj = SerializationUtility.DeserializeValueWeak(payload, DataFormat.Binary);
        if (obj == null)
        {
          failed++;
          index.Add(new { Key = key, TypeName = typeName, Status = "decode-null" });
          continue;
        }

        byte[] jsonBytes = SerializationUtility.SerializeValue(obj, DataFormat.JSON);
        string jsonPath = Path.Combine(saveDir, baseName + ".json");
        File.WriteAllBytes(jsonPath, jsonBytes);

        decoded++;
        DevMod.Logger.LogInfo(
          $"[{saveKind}] '{key}': decoded {typeName} -> {Path.GetFileName(jsonPath)}");

        index.Add(new
        {
          Key = key, TypeName = typeName, Timestamp = timestamp,
          PayloadLength = payload.Length, DecodedType = obj.GetType().FullName,
          Status = "ok", JsonFile = Path.GetFileName(jsonPath)
        });
      }
      catch (Exception ex)
      {
        failed++;
        DevMod.Logger.LogWarning(
          $"[{saveKind}] '{key}': decode failed (TypeName={typeName}): {ex.Message}");
        string rawPath = Path.Combine(saveDir, baseName + ".payload.bin");
        File.WriteAllBytes(rawPath, payload);
        index.Add(new
        {
          Key = key, TypeName = typeName, Timestamp = timestamp,
          PayloadLength = payload.Length, Status = "decode-failed",
          Error = ex.Message, RawPayload = Path.GetFileName(rawPath)
        });
      }
    }

    if (found > 0)
    {
      string indexPath = Path.Combine(saveDir, $"{saveKind}.mods.index.json");
      File.WriteAllText(indexPath,
        Newtonsoft.Json.JsonConvert.SerializeObject(index, Newtonsoft.Json.Formatting.Indented));
      DevMod.Logger.LogInfo(
        $"[{saveKind}] mod containers: found={found}, decoded={decoded}, failed={failed} -> {Path.GetFileName(indexPath)}");
    }
    else
    {
      DevMod.Logger.LogInfo($"[{saveKind}] no mod containers in this save");
    }
  }

  private static ModDataContainer? ResolveContainer(object? value)
  {
    return value switch
    {
      Item<SaveObjectData> { Value: SaveModDataContainer smdc } => smdc.Container,
      Item<ModDataContainer> item2 => item2.Value,
      _ => null
    };
  }
  
  private static string SanitizeFileName(string name)
  {
    var invalid = Path.GetInvalidFileNameChars();
    var sb = new System.Text.StringBuilder(name.Length);
    foreach (var c in name)
      sb.Append(Array.IndexOf(invalid, c) >= 0 ? '_' : c);
    return sb.ToString();
  }
}