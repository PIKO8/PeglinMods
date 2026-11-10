using System;
using Peglin.OdinSerializer;
using ToolBox.Serialization;
using UnityEngine;

namespace ProfileMod.Api.Files;

[Serializable]
public class ModDataContainer : ISerializable
{
  // ReSharper disable once InconsistentNaming
  [SerializeField] public string TypeName = string.Empty;
  // ReSharper disable once InconsistentNaming
  [SerializeField] public byte[] Payload = [];
  // ReSharper disable once InconsistentNaming
  [SerializeField] public long Timestamp;

  public bool HasPayload => Payload is { Length: > 0 };

  public static ModDataContainer Create<T>(T value)
  {
    var payload = SerializationUtility.SerializeValue(value, DataFormat.Binary);

    return new ModDataContainer
    {
      TypeName = GetKey<T>(),
      Payload = payload,
      Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
    };
  }
  
  public static T? Load<T>(ISerializable serializable) =>
    serializable is ModDataContainer container 
      ? SerializationUtility.DeserializeValue<T>(container.Payload, DataFormat.Binary) 
      : default;
  
  public static string GetKey<T>() => typeof(T).FullName ?? typeof(T).Name;
}

public static class ModDataSerializerExtensions
{
  public static void SaveModData<T>(
    this IDataSerializer serializer,
    string key,
    T value,
    bool saveFile = true)
  {
    var container = ModDataContainer.Create(value);

    serializer.Save(key, container);

    if (saveFile)
    {
      serializer.SaveFile();
    }
  }

  public static T? LoadModData<T>(this IDataSerializer serializer, string key)
  {
    if (!serializer.TryLoad<ModDataContainer>(key, out var container))
    {
      return default;
    }

    if (!container.HasPayload)
    {
      return default;
    }

    try
    {
      return SerializationUtility.DeserializeValue<T>(container.Payload, DataFormat.Binary);
    }
    catch (Exception ex)
    {
      ProfileModPlugin.Logger.LogWarning(
        $"Failed to load mod data '{key}' ({container.TypeName} as {ModDataContainer.GetKey<T>()}): {ex.Message}");

      return default;
    }
  }

  public static bool TryAsLoadModData<T>(this IDataSerializer serializer, string key, out T? value)
  {
    if (!serializer.TryLoad<ModDataContainer>(key, out var container))
    {
      value = default;
      return false;
    }

    if (!container.HasPayload)
    {
      value = default;
      return false;
    }
    
    var currentType = ModDataContainer.GetKey<T>();
    if (container.TypeName != currentType)
    {
      value = default;
      return false;
    }

    try
    {
      value = SerializationUtility.DeserializeValue<T>(container.Payload, DataFormat.Binary); 
      return true;
    }
    catch (Exception ex)
    {
      ProfileModPlugin.Logger.LogWarning(
        $"Failed to load mod data '{key}' ({container.TypeName}): {ex.Message}");

      value = default;
      return false;
    }
  }
  
  public static bool TryLoadModData<T>(this IDataSerializer serializer, string key, out T? value)
  {
    value = serializer.LoadModData<T>(key);
    return value != null;
  }

  public static bool DeleteModData(this IDataSerializer serializer, string key, bool saveFile = true)
  {
    if (!serializer.Delete(key))
    {
      return false;
    }

    if (saveFile)
    {
      serializer.SaveFile();
    }

    return true;
  }
}