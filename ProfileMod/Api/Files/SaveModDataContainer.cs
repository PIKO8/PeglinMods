using System;
using Newtonsoft.Json;
using Peglin.OdinSerializer;
using ProfileMod.Api.Files.Type;
using ToolBox.Serialization;
using UnityEngine;

namespace ProfileMod.Api.Files;

public class SaveModDataContainer : SaveObjectData
{
  [OdinSerialize] public readonly ModDataContainer Container;
  [OdinSerialize] public readonly string SaveType;
  [JsonIgnore]
  public CustomSaveType? SaveTypeCache;

  public SaveModDataContainer(ModDataContainer container, CustomSaveType saveType, bool deleteOnLose)
    : base(deleteOnLose, (DataSerializer.SaveType)(-1))
  {
    Container = container;
    SaveTypeCache = saveType;
    SaveType = saveType.Name;
  }

  public SaveModDataContainer(
    ModDataContainer container,
    DataSerializer.SaveType saveType,
    bool deleteOnLose
  ) : base(deleteOnLose, (DataSerializer.SaveType)(-1))
  {
    Container = container;
    SaveTypeCache = CustomSaveTypes.FromOriginal(saveType) ?? throw new Exception($"Invalid save type: '{saveType}'");
    SaveType = SaveTypeCache.Name;
  }


  public override string Name => Container.TypeName;

  public new void Save()
  {
    if (SaveTypeCache == null)
    {
      SaveTypeCache = CustomSaveTypes.Get(SaveType);
      if (SaveTypeCache == null)
      {
        ProfileModPlugin.Logger.LogError($"No save type for '{SaveType}'.");
        return;
      }
    }
    var serializer = SaveApi.Instance.GetSerializer(SaveTypeCache);
    if (serializer == null)
    {
      ProfileModPlugin.Logger.LogError($"No serializer for '{SaveTypeCache}'.");
      return;
    }

    serializer.Save<SaveObjectData>(Name, this);
  }
  
  public static SaveModDataContainer? Load(IDataSerializer serializer, string name) => serializer.Load<SaveModDataContainer>(name);

  public static SaveModDataContainer? Load(CustomSaveType saveType, string name) =>
    SaveApi.Instance.GetSerializer(saveType)?.Load<SaveObjectData>(name) as SaveModDataContainer;
}