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

internal static class TmpSettingsUtility
{
  public static TMP_Settings EnsureInstance()
  {
    var settings = TMP_Settings.instance;

    if (settings == null)
      throw new InvalidOperationException(
        "TMP_Settings.instance is null. TextMeshPro settings must be loaded before registration.");

    return settings;
  }

  public static void SetField(string preferredFieldName, Type fieldType, object value)
  {
    var settings = EnsureInstance();

    var field = TmpReflectionUtility.FindField(typeof(TMP_Settings), preferredFieldName);

    if (field == null)
      field = TmpReflectionUtility.FindField(typeof(TMP_Settings), fieldType);

    if (field == null)
      throw new InvalidOperationException($"Field '{preferredFieldName}' was not found on TMP_Settings.");

    field.SetValue(settings, value);
  }
}

internal static class TmpReflectionUtility
{
  public static FieldInfo FindField(Type type, params string[] names)
  {
    var current = type;

    while (current != null)
    {
      foreach (var name in names)
      {
        if (string.IsNullOrEmpty(name))
          continue;

        var field = current.GetField(
          name,
          BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (field != null)
          return field;
      }

      current = current.BaseType;
    }

    return null;
  }

  public static FieldInfo FindField(Type type, Type fieldType)
  {
    var current = type;

    while (current != null)
    {
      var fields = current.GetFields(
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

      foreach (var field in fields)
        if (field.FieldType == fieldType)
          return field;

      current = current.BaseType;
    }

    return null;
  }

  public static PropertyInfo FindProperty(Type type, params string[] names)
  {
    var current = type;

    while (current != null)
    {
      foreach (var name in names)
      {
        if (string.IsNullOrEmpty(name))
          continue;

        var property = current.GetProperty(
          name,
          BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (property != null)
          return property;
      }

      current = current.BaseType;
    }

    return null;
  }

  public static MethodInfo FindInstanceMethod(Type type, string name, params Type[] parameterTypes)
  {
    var current = type;

    while (current != null)
    {
      var method = current.GetMethod(
        name,
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
        null,
        parameterTypes ?? Type.EmptyTypes,
        null);

      if (method != null)
        return method;

      current = current.BaseType;
    }

    return null;
  }

  public static MethodInfo FindStaticMethod(Type type, string name, params Type[] parameterTypes)
  {
    var current = type;

    while (current != null)
    {
      var method = current.GetMethod(
        name,
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
        null,
        parameterTypes ?? Type.EmptyTypes,
        null);

      if (method != null)
        return method;

      current = current.BaseType;
    }

    return null;
  }
}
