using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using ProfileMod.Api.Files.Type;
using ProfileMod.Systems;
using ToolBox.Serialization;

namespace ProfileMod.Patches;

[HarmonyPatch(typeof(DataSerializer))]
public static class DataSerializerPatch
{
  public static readonly Dictionary<DataSerializer.SaveType, string> CustomSavePaths = new();
  public static readonly Dictionary<string, CustomSaveType> CustomSaveTypesFromPath = new();
  
  [HarmonyPatch(nameof(DataSerializer.GetFilePath))]
  [HarmonyPrefix]
  public static bool GetFilePathPrefix(int profileIndex, DataSerializer.SaveType saveType, ref string __result)
  {
    if (ProfileModApi.Instance.CurrentProfile != null && !ProfileModApi.Instance.CurrentProfile.IsVanilla)
    {
      if (CustomSavePaths.TryGetValue(saveType, out __result))
      {
        ProfileModPlugin.Logger.LogDebug($"[DataSerializerPatch] GetFilePathPrefix({profileIndex}, {saveType}) -> [{__result}] from cache");
        return false;
      }
      var customType = CustomSaveTypes.FromOriginal(saveType);
      if (customType != null)
      {
        __result = ProfileFileSystem.GetProfileSavePath(customType, ProfileModApi.Instance.CurrentProfile.Id);
        CustomSavePaths[saveType] = __result;
        CustomSaveTypesFromPath[__result] = customType;
        ProfileModPlugin.Logger.LogDebug($"[DataSerializerPatch] GetFilePathPrefix({profileIndex}, {saveType}) -> [{__result}] from custom type");
        return false;
      }
    }
    ProfileModPlugin.Logger.LogDebug($"[DataSerializerPatch] GetFilePathPrefix({profileIndex}, {saveType}) -> vanilla");
    return true;
  }
  
  public static CustomSaveType? GetTypeFromPath(string path) => 
    CustomSaveTypesFromPath.GetValueOrDefault(path);
  
}