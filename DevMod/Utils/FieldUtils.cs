namespace DevMod.Utils;

using System;
using System.Collections.Generic;
using System.Reflection;

public static class FieldUtils
{
  /// <summary>
  /// Получает все поля указанного типа в виде словаря {имя поля -> значение}
  /// </summary>
  public static Dictionary<string, T> GetFieldsOfTypeAsDictionary<T>(object source, bool includePrivate = false)
  {
    if (source == null)
      throw new ArgumentNullException(nameof(source));

    var result = new Dictionary<string, T>();
    var type = source.GetType();
    var bindingFlags = BindingFlags.Instance | BindingFlags.Public;
        
    if (includePrivate)
      bindingFlags |= BindingFlags.NonPublic;

    foreach (var field in type.GetFields(bindingFlags))
    {
      if (field.FieldType != typeof(T)) continue;
      var value = (T)field.GetValue(source);
      result.Add(field.Name, value);
    }

    return result;
  }
}