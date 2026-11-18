using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

using ContentLib.Api.Text;

namespace ContentLib.Internal.Text;
#nullable disable // TODO remove

internal static class TmpStyleSheetRegistrar
{
  public static void Register(IReadOnlyList<TmpStyleDefinition> styles)
  {
    if (styles == null || styles.Count == 0)
      return;

    var sheet = GetOrCreateStyleSheet();
    var styleList = GetStyleList(sheet);

    foreach (var definition in styles)
    {
      var style = TmpStyleFactory.CreateStyle(
        definition.Name,
        definition.OpeningTag,
        definition.ClosingTag);

      var hashCode = TmpStyleFactory.GetStyleHashCode(style);

      if (ContainsStyle(styleList, hashCode))
        throw new InvalidOperationException($"TMP style '{definition.Name}' already exists in the active style sheet.");

      styleList.Add(style);
    }

    RefreshOrRebuildStyleSheet(sheet, styleList);
  }

  private static TMP_StyleSheet GetOrCreateStyleSheet()
  {
    TmpSettingsUtility.EnsureInstance();

    var sheet = TMP_Settings.defaultStyleSheet;

    if (sheet != null)
      return sheet;

    sheet = ScriptableObject.CreateInstance<TMP_StyleSheet>();
    sheet.name = "Modded TMP StyleSheet";
    sheet.hideFlags = HideFlags.DontSave;

    TmpSettingsUtility.SetField("m_defaultStyleSheet", typeof(TMP_StyleSheet), sheet);

    return sheet;
  }

  private static List<TMP_Style> GetStyleList(TMP_StyleSheet sheet)
  {
    var property = TmpReflectionUtility.FindProperty(
      typeof(TMP_StyleSheet),
      "styleList",
      "m_StyleList");

    if (property != null && property.CanRead)
    {
      if (property.GetValue(sheet) is List<TMP_Style> list)
        return list;

      if (property.CanWrite)
      {
        list = [];
        property.SetValue(sheet, list);
        return list;
      }
    }

    var field = TmpReflectionUtility.FindField(
      typeof(TMP_StyleSheet),
      "m_StyleList",
      "styleList",
      "m_StyleTable");

    if (field == null)
      field = TmpReflectionUtility.FindField(typeof(TMP_StyleSheet), typeof(List<TMP_Style>));

    if (field != null)
    {
      if (field.GetValue(sheet) is not List<TMP_Style> list)
      {
        list = [];
        field.SetValue(sheet, list);
      }

      return list;
    }

    throw new InvalidOperationException("Could not find TMP_StyleSheet style list.");
  }

  private static bool ContainsStyle(List<TMP_Style> styles, int hashCode)
  {
    foreach (var style in styles)
    {
      if (style == null)
        continue;

      if (TmpStyleFactory.GetStyleHashCode(style) == hashCode)
        return true;
    }

    return false;
  }

  private static void RefreshOrRebuildStyleSheet(TMP_StyleSheet sheet, List<TMP_Style> styleList)
  {
    sheet.RefreshStyles();

    RebuildStyleDictionary(sheet, styleList);
  }

  private static void RebuildStyleDictionary(TMP_StyleSheet sheet, List<TMP_Style> styleList)
  {
    var dictionaryField = TmpReflectionUtility.FindField(
      typeof(TMP_StyleSheet),
      "m_StyleDictionary",
      "m_StyleLookup",
      "m_Dictionary");

    if (dictionaryField == null)
      dictionaryField = TmpReflectionUtility.FindField(typeof(TMP_StyleSheet), typeof(Dictionary<int, TMP_Style>));

    if (dictionaryField == null)
      return;

    if (dictionaryField.GetValue(sheet) is not Dictionary<int, TMP_Style> dictionary)
    {
      dictionary = new Dictionary<int, TMP_Style>();
      dictionaryField.SetValue(sheet, dictionary);
    }

    dictionary.Clear();

    foreach (var style in styleList)
    {
      if (style == null)
        continue;

      var hashCode = TmpStyleFactory.GetStyleHashCode(style);
      dictionary[hashCode] = style;
    }
  }
}

internal static class TmpStyleFactory
{
  private static ConstructorInfo _styleConstructor;
  private static bool _styleConstructorInitialized;

  private static MethodInfo _hashCodeMethod;
  private static bool _hashCodeMethodInitialized;

  public static TMP_Style CreateStyle(string name, string opening, string closing)
  {
    var constructor = GetStyleConstructor();

    if (constructor != null) return (TMP_Style)constructor.Invoke([name, opening, closing]);

    var style = (TMP_Style)RuntimeHelpers.GetUninitializedObject(typeof(TMP_Style));

    SetStringField(style, ["m_Name", "m_StyleName", "name"], name);
    SetStringField(style, ["m_OpeningDefinition", "m_OpeningTag", "m_StyleOpeningDefinition"], opening);
    SetStringField(style, ["m_ClosingDefinition", "m_ClosingTag", "m_StyleClosingDefinition"], closing);

    var hashCode = ComputeStyleHashCode(name);
    SetHashCodeField(style, hashCode);

    return style;
  }

  public static int GetStyleHashCode(TMP_Style style)
  {
    var hashProperty = TmpReflectionUtility.FindProperty(
      typeof(TMP_Style),
      "hashCode",
      "m_HashCode");

    if (hashProperty != null && hashProperty.CanRead)
    {
      var value = hashProperty.GetValue(style);

      if (value is int intValue)
        return intValue;
    }

    var hashField = TmpReflectionUtility.FindField(
      typeof(TMP_Style),
      "m_HashCode",
      "m_StyleHashCode");

    if (hashField == null)
      hashField = TmpReflectionUtility.FindField(typeof(TMP_Style), typeof(int));

    if (hashField != null)
    {
      var value = hashField.GetValue(style);

      if (value is int intValue)
        return intValue;
    }

    var name = GetStyleName(style);
    return ComputeStyleHashCode(name);
  }

  private static ConstructorInfo GetStyleConstructor()
  {
    if (_styleConstructorInitialized)
      return _styleConstructor;

    _styleConstructor = typeof(TMP_Style).GetConstructor(
      BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
      null,
      [typeof(string), typeof(string), typeof(string)],
      null);

    _styleConstructorInitialized = true;

    return _styleConstructor;
  }

  private static void SetStringField(object target, string[] fieldNames, string value)
  {
    var field = TmpReflectionUtility.FindField(target.GetType(), fieldNames);

    if (field != null)
    {
      field.SetValue(target, value);
      return;
    }

    var property = TmpReflectionUtility.FindProperty(target.GetType(), fieldNames);

    if (property != null && property.CanWrite)
    {
      property.SetValue(target, value);
      return;
    }

    throw new InvalidOperationException(
      $"Could not find settable member for TMP_Style values: {string.Join(", ", fieldNames)}");
  }

  private static void SetHashCodeField(object target, int hashCode)
  {
    var field = TmpReflectionUtility.FindField(
      target.GetType(),
      "m_HashCode",
      "m_StyleHashCode");

    if (field == null)
      field = TmpReflectionUtility.FindField(target.GetType(), typeof(int));

    if (field != null)
    {
      field.SetValue(target, hashCode);
      return;
    }

    var property = TmpReflectionUtility.FindProperty(
      target.GetType(),
      "hashCode",
      "m_HashCode");

    if (property != null && property.CanWrite)
    {
      property.SetValue(target, hashCode);
      return;
    }

    throw new InvalidOperationException("Could not find settable TMP_Style hash code member.");
  }

  private static string GetStyleName(TMP_Style style)
  {
    var property = TmpReflectionUtility.FindProperty(
      typeof(TMP_Style),
      "name",
      "styleName",
      "m_Name");

    if (property != null && property.CanRead) return property.GetValue(style) as string ?? string.Empty;

    var field = TmpReflectionUtility.FindField(
      typeof(TMP_Style),
      "m_Name",
      "m_StyleName",
      "name");

    if (field != null) return field.GetValue(style) as string ?? string.Empty;

    return string.Empty;
  }

  private static int ComputeStyleHashCode(string value)
  {
    var hashMethod = GetHashMethod();

    if (hashMethod != null)
    {
      var result = hashMethod.Invoke(null, [value]);

      if (result is int hashCode)
        return hashCode;
    }

    unchecked
    {
      var hash = 0;

      if (string.IsNullOrEmpty(value))
        return hash;

      foreach (var c in value)
      {
        var lower = char.ToLowerInvariant(c);
        hash = ((hash << 5) + hash) ^ lower;
      }

      return hash;
    }
  }

  private static MethodInfo GetHashMethod()
  {
    if (_hashCodeMethodInitialized)
      return _hashCodeMethod;

    _hashCodeMethodInitialized = true;

    var assembly = typeof(TMP_Settings).Assembly;

    string[] typeNames =
    [
      "TMPro.TMP_TextParsingUtilities",
      "TMPro.TMP_TextUtilities"
    ];

    string[] methodNames =
    [
      "GetHashCode",
      "GetSimpleHashCode"
    ];

    foreach (var typeName in typeNames)
    {
      var type = Type.GetType(typeName) ?? assembly.GetType(typeName);

      if (type == null)
        continue;

      foreach (var methodName in methodNames)
      {
        var method = TmpReflectionUtility.FindStaticMethod(
          type,
          methodName,
          typeof(string));

        if (method != null && method.ReturnType == typeof(int))
        {
          _hashCodeMethod = method;
          return _hashCodeMethod;
        }
      }
    }

    return null;
  }
}
