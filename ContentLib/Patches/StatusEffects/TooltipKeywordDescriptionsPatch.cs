using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using I2.Loc;
using MoreMountains.Tools;
using PeglinUI.OrbDisplay;
using UnityEngine;

namespace ContentLib.Patches.StatusEffects;

[HarmonyPatch(typeof(TooltipKeywordDescriptions))]
public static class TooltipKeywordDescriptionsPatch
{
  private static readonly object Locker = new();

  private static readonly Dictionary<string, string> CustomKeywordMapping = new();
  private static readonly Dictionary<string, string> MergedKeywordMapping = new();

  private static bool _needsRebuild = true;

  private static readonly FieldInfo? MappingField;
  private static readonly FieldInfo? ScreenSpacePrefabField;
  private static readonly FieldInfo? WorldSpacePrefabField;

  private static readonly string KeywordRegexPattern = @"\<style=([\w:]+)";
  private static readonly string SpriteRegexPattern = @"\<sprite name=""([\w:]+)""";

  static TooltipKeywordDescriptionsPatch()
  {
    MappingField = typeof(TooltipKeywordDescriptions).GetField(
      "_keywordDescriptionMapping",
      BindingFlags.NonPublic | BindingFlags.Instance);

    ScreenSpacePrefabField = typeof(TooltipKeywordDescriptions).GetField(
      "_keywordDescriptionPrefabScreenSpace",
      BindingFlags.NonPublic | BindingFlags.Instance);

    WorldSpacePrefabField = typeof(TooltipKeywordDescriptions).GetField(
      "_keywordDescriptionPrefab",
      BindingFlags.NonPublic | BindingFlags.Instance);

    if (MappingField == null)
      ContentLib.Logger.LogError(
        "[TooltipKeywordDescriptionsPatch] Не удалось найти поле _keywordDescriptionMapping.");
  }

  public static void RegisterKeywordDescriptions(string keyword, string description)
  {
    lock (Locker)
    {
      CustomKeywordMapping[keyword] = description;
      _needsRebuild = true;
    }
  }

  public static void RegisterKeywordDescriptions(Dictionary<string, string> mapping)
  {
    lock (Locker)
    {
      foreach (var kvp in mapping) CustomKeywordMapping[kvp.Key] = kvp.Value;
      _needsRebuild = true;
    }
  }

  private static void RebuildMergedMapping(TooltipKeywordDescriptions instance)
  {
    MergedKeywordMapping.Clear();

    var originalArray = MappingField?.GetValue(instance) as KeywordDescriptionPair[];
    if (originalArray != null)
      foreach (var pair in originalArray)
        if (!string.IsNullOrEmpty(pair.Keyword))
          MergedKeywordMapping[pair.Keyword] = "Statuses/" + pair.DescriptionLoc;

    foreach (var kvp in CustomKeywordMapping) MergedKeywordMapping[kvp.Key] = kvp.Value;

    _needsRebuild = false;
  }

  [HarmonyPatch(typeof(TooltipKeywordDescriptions), nameof(TooltipKeywordDescriptions.UpdateString))]
  [HarmonyPrefix]
  private static bool UpdateStringPrefix(TooltipKeywordDescriptions __instance, string englishDesc, ref int __result)
  {
    lock (Locker)
    {
      if (_needsRebuild) RebuildMergedMapping(__instance);

      __instance.transform.MMDestroyAllChildren();

      var stringList = new List<string>();
      var input = englishDesc;

      var keywordRegex = new Regex(KeywordRegexPattern, RegexOptions.IgnoreCase);
      for (var match = keywordRegex.Match(input); match.Success; match = match.NextMatch())
      {
        var keyword = match.Groups[1].Captures[0].ToString();
        if (MergedKeywordMapping.TryGetValue(keyword, out var descriptionLoc))
          if (!stringList.Contains(descriptionLoc))
            stringList.Add(descriptionLoc);
      }

      var spriteRegex = new Regex(SpriteRegexPattern, RegexOptions.IgnoreCase);
      for (var match = spriteRegex.Match(englishDesc); match.Success; match = match.NextMatch())
      {
        var keyword = match.Groups[1].Captures[0].ToString();
        if (MergedKeywordMapping.TryGetValue(keyword, out var descriptionLoc))
          if (!stringList.Contains(descriptionLoc))
            stringList.Add(descriptionLoc);
      }

      var canvas = __instance.GetComponentInParent<Canvas>();
      var isScreenSpace = canvas != null && canvas.renderMode != RenderMode.WorldSpace;

      var screenSpacePrefab = ScreenSpacePrefabField?.GetValue(__instance) as GameObject;
      var worldSpacePrefab = WorldSpacePrefabField?.GetValue(__instance) as GameObject;

      foreach (var str in stringList)
      {
        var prefab = isScreenSpace ? screenSpacePrefab : worldSpacePrefab;
        if (prefab == null) continue;

        var instance = Object.Instantiate(prefab, __instance.transform);
        var localize = instance.GetComponentInChildren<Localize>();
        if (localize != null) localize.Term = str;
      }

      __result = stringList.Count;
    }

    return false;
  }
}