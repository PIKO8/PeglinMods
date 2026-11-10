using System;
using System.Collections.Generic;
using Peglin.OdinSerializer;
using ProfileMod.Api.Files.Type;
using ToolBox.Serialization;

namespace ProfileMod.Api.Files;

public interface IDataSerializer
{
  public CustomSaveType Type { get; }

  public T? Load<T>(string key);
  public void Save<T>(string key, T value);
  
  public bool TryLoad<T>(string key, out T value);
  
  public bool Has(string key);
  public bool Delete(string key);


  public void SaveFile();
  public void LoadFile();
  public void DeleteFile();
  public void CreateBackup();
  public void RestoreBackup();
}

public interface IUnsafeDataSerializer : IDataSerializer
{
  public Dictionary<string, ISerializable> Data { get; set; }
}

public class CustomDataSerializer(
  CustomSaveType type,
  ICustomFileSystemInterface fileInterface
) : IUnsafeDataSerializer
{

  private const int InitialSize = 64;
  public CustomSaveType Type { get; } = type;

  public ICustomFileSystemInterface FileInterface { get; } = fileInterface;

  public Dictionary<string, ISerializable> Data { get; set; }

  public T? Load<T>(string key)
  {
    Data.TryGetValue(key, out var serializable);
    return serializable is Item<T> obj ? obj.Value : default;
  }
  
  public bool TryLoad<T>(string key, out T value)
  {
    Data.TryGetValue(key, out var serializable);
    var obj = serializable as Item<T>;
    value = obj != null ? obj.Value : default!;
    return obj != null;
  }

  public void Save<T>(string key, T value)
  {
    if (Data.TryGetValue(key, out var serializable))
    {
      ((Item<T>)serializable).Value = value;
    }
    else
    {
      Data.Add(key, new Item<T> { Value = value });
    }
  }

  public bool Has(string key)
  {
    return !string.IsNullOrEmpty(key) && Data.ContainsKey(key);
  }

  public bool Delete(string key)
  {
    return Has(key) && Data.Remove(key);
  }

  public void SaveFile()
  {
    byte[] bytes = SerializationUtility.SerializeValue(Data, DataFormat.Binary);
    FileInterface.SaveFile(Type, bytes);
  }

  public void LoadFile()
  {
    LoadFile1(0);
  }
  private void LoadFile1(byte depth) // TODO New Backup System
  {
    if (depth > 2)
    {
      ProfileModPlugin.Logger.LogError($"LoadFile 4 called recursively. Break! Not load '{Type.File}'.");
      return;
    }
    byte[] bytes1 = [];
    FileInterface.LoadFile(Type, ref bytes1);
    try
    {
      ProfileModPlugin.Logger.LogInfo($"DataSerializer: Loading file of type {Type}");
      ProfileModPlugin.Logger.LogInfo($"DataSerializer: Loading bytes of size {bytes1.Length}");
      Data = SerializationUtility.DeserializeValue<Dictionary<string, ISerializable>>(bytes1, DataFormat.Binary) ?? new Dictionary<string, ISerializable>(InitialSize);
    }
    catch (Exception ex1)
    {
      ProfileModPlugin.Logger.LogWarning(ex1.Message);
      switch (Type.Original)
      {
        case DataSerializer.SaveType.BASE:
          SaveManager.SaveFileCorruptionDetector.Instance.SaveFileHasBeenCorrupted = true;
          break;
        case DataSerializer.SaveType.RUN:
          SaveManager.SaveFileCorruptionDetector.Instance.RunFileHasBeenCorrupted = true;
          break;
      }
      if (Type.Backup != null)
      {
        ProfileModPlugin.Logger.LogWarning($"File {Type.File} corrupted. Trying to restore from backup file {Type.Backup.File}");
        try
        {
          byte[] bytes2 = [];
          FileInterface.LoadFile(Type.Backup, ref bytes2);
          var data2 = SerializationUtility.DeserializeValue<Dictionary<string, ISerializable>>(bytes2, DataFormat.Binary);
          FileInterface.RestoreBackupSave(Type);
          Data = data2;
        }
        catch (Exception ex2)
        {
          ProfileModPlugin.Logger.LogWarning(ex2.Message);
          ProfileModPlugin.Logger.LogWarning($"Backup '{Type.Backup.File}' also corrupted!");
        }
      }
      else
      {
        ProfileModPlugin.Logger.LogError($"File '{Type.File}' corrupted!");
        ProfileModPlugin.Logger.LogWarning($"No backup file found for '{Type.File}'. We're forced to delete the base file.");
        FileInterface.DeleteFile(Type);
        LoadFile1(++depth);
      }
    }
  }

  public void DeleteFile()
  {
    FileInterface.DeleteFile(Type);
  }
  
  public void CreateBackup()
  {
    FileInterface.CreateBackupSave(Type);
  }
  
  public void RestoreBackup()
  {
    FileInterface.RestoreBackupSave(Type);
  }
}

public class OriginalDataSerializer : IUnsafeDataSerializer
{
  public OriginalDataSerializer(CustomSaveType type)
  {
    if (!type.Original.HasValue)
      throw new ArgumentException($"{type.Name} does not have an original save type");
    Type = type;
    Original = type.Original.Value;
  }

  public CustomSaveType Type { get; }

  public DataSerializer.SaveType Original { get; }


  public Dictionary<string, ISerializable> Data
  {
    get => DataSerializer.GetData(Original);
    set => DataSerializer.SetData(Original, value);
  }

  public T? Load<T>(string key)
  {
    return DataSerializer.Load<T>(key, Original);
  }

  public void Save<T>(string key, T value)
  {
    DataSerializer.Save(key, value, Original);
  }

  public bool TryLoad<T>(string key, out T value)
  {
    if (Data.TryGetValue(key, out var serializable))
    { 
      value = ((Item<T>)serializable).Value;
      return true;
    }
    value = default!;
    return false;
  }

  public bool Has(string key)
  {
    return DataSerializer.HasKey(key, Original);
  }

  public bool Delete(string key)
  {
    // DataSerializer.DeleteKey(key, Original); // Not return bool
    return Has(key) && Data.Remove(key);
  }

  public void SaveFile()
  {
    DataSerializer.SaveFile(Original);
  }

  public void LoadFile()
  {
    DataSerializer.LoadFile(Original);
  }

  public void DeleteFile()
  {
    DataSerializer.DeleteFile(Original);
  }

  public void CreateBackup()
  {
    if (Original == DataSerializer.SaveType.BASE)
    {
      DataSerializer.BackupBaseFile();
    }
    else
    {
      throw new NotImplementedException();
    }
  }

  public void RestoreBackup()
  {
    if (Original == DataSerializer.SaveType.BASE)
    {
      DataSerializer.RestoreBaseFile();
    }
    else
    {
      throw new NotImplementedException();
    }
  }
}