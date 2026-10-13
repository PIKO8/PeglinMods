using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

// ReSharper disable UnusedMember.Global
// ReSharper disable EventNeverSubscribedTo.Global
namespace ProfileMod.Api.MiniLang;
public static class MiniLocalization
{
  public const string DefaultLanguage = "en";

  private static readonly Dictionary<string, Dictionary<string, string>> Tables = new(StringComparer.OrdinalIgnoreCase);

  private static readonly Regex ArgumentPattern = new(
    @"{(?<token>[^{}]+)}",
    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

  private static string _currentLanguage = DefaultLanguage;

  public static string CurrentLanguage
  {
    get => _currentLanguage;
    set => SetLanguage(value);
  }

  public static event Action<string> OnLanguageChanged = _ => { };
  public static event Action OnTranslationsChanged = () => { };

  public static List<string> Languages => [..Tables.Keys];
  
  public static void SetLanguage(string language)
  {
    language = string.IsNullOrWhiteSpace(language) ? DefaultLanguage : language.Trim();

    if (string.Equals(_currentLanguage, language, StringComparison.OrdinalIgnoreCase))
      return;

    _currentLanguage = language;
    OnLanguageChanged.Invoke(_currentLanguage);
  }

  public static void AddTranslation(string language, string id, string value)
  {
    if (string.IsNullOrWhiteSpace(language) || string.IsNullOrEmpty(id))
      return;

    language = language.Trim();

    if (!Tables.TryGetValue(language, out var table))
    {
      table = new Dictionary<string, string>(StringComparer.Ordinal);
      Tables.Add(language, table);
    }

    table[id] = value ?? string.Empty;
    OnTranslationsChanged.Invoke();
  }

  public static void AddTranslations(string language, IDictionary<string, string> entries)
  {
    if (string.IsNullOrWhiteSpace(language))
      return;

    language = language.Trim();

    if (!Tables.TryGetValue(language, out var table))
    {
      table = new Dictionary<string, string>(StringComparer.Ordinal);
      Tables.Add(language, table);
    }

    foreach (var entry in entries)
    {
      if (string.IsNullOrEmpty(entry.Key))
        continue;

      table[entry.Key] = entry.Value ?? string.Empty;
    }

    OnTranslationsChanged.Invoke();
  }

  /// <summary>
  /// Add translations from a translation id
  /// </summary>
  /// <param name="id"> id of the translation </param>
  /// <param name="entries"> key = language, value = translation</param>
  public static void AddTranslationsFromId(string id, Dictionary<string, string> entries)
  {
    foreach (var entry in entries)
    {
      AddTranslation(entry.Key, id, entry.Value);
    }
  }

  public static bool TryGetTranslation(string language, string id, [NotNullWhen(true)] out string? value)
  {
    value = null;

    if (string.IsNullOrWhiteSpace(language) || string.IsNullOrEmpty(id))
      return false;

    return Tables.TryGetValue(language.Trim(), out var table) &&
           table.TryGetValue(id, out value);
  }

  public static string Resolve(string? id, string? fallback)
  {
    return Resolve(id, fallback, []);
  }

  public static string Resolve(string? id, string? fallback, params object?[] args)
  {
    if (string.IsNullOrEmpty(id))
    {
      if (fallback != null)
        return ApplyArguments(fallback, args);

      return id ?? string.Empty;
    }

    // ReSharper disable once DuplicatedSequentialIfBodies
    if (TryGetTranslation(_currentLanguage, id, out var value))
      return ApplyArguments(value, args);

    if (!string.Equals(_currentLanguage, DefaultLanguage, StringComparison.OrdinalIgnoreCase) &&
        TryGetTranslation(DefaultLanguage, id, out value))
    {
      return ApplyArguments(value, args);
    }

    if (fallback != null)
      return ApplyArguments(fallback, args);

    return id;
  }

  private static string ApplyArguments(string? template, object?[]? args)
  {
    if (string.IsNullOrEmpty(template) || args == null || args.Length == 0)
      return template ?? string.Empty;

    var escaped = template
      .Replace("{{", "\u0001")
      .Replace("}}", "\u0002");

    var result = ArgumentPattern.Replace(escaped, match =>
    {
      var token = match.Groups["token"].Value;

      if (TryFormatToken(token, args, out var formatted))
        return formatted;

      return match.Value;
    });

    return result
      .Replace("\u0001", "{")
      .Replace("\u0002", "}");
  }

  private static bool TryFormatToken(string token, object?[] args, out string formatted)
  {
    formatted = string.Empty;

    if (string.IsNullOrWhiteSpace(token))
      return false;

    var keyPart = token;
    var format = string.Empty;

    var formatIndex = token.IndexOf(':');
    if (formatIndex >= 0)
    {
      keyPart = token.Substring(0, formatIndex);
      format = token.Substring(formatIndex + 1);
    }

    var alignmentIndex = keyPart.IndexOf(',');
    if (alignmentIndex >= 0)
      keyPart = keyPart.Substring(0, alignmentIndex);

    keyPart = keyPart.Trim();

    if (int.TryParse(keyPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
    {
      foreach (var arg in args)
      {
        if (arg is IArgumentByIndexProvider byIndexProvider)
        {
          try
          {
            if (byIndexProvider.TryGetArgument(index, out var indexedValue) &&
                TryFormatValue(indexedValue, format, out formatted))
            {
              return true;
            }
          }
          catch
          {
            // ignored
          }
        }
      }

      if (index >= 0 && index < args.Length)
      {
        var arg = args[index];

        if (!IsArgumentContainer(arg) && TryFormatValue(arg, format, out formatted))
          return true;
      }

      if (TryFormatNamedArgument(keyPart, args, format, out formatted))
        return true;

      return false;
    }

    return TryFormatNamedArgument(keyPart, args, format, out formatted);
  }

  private static bool TryFormatNamedArgument(string key, object?[] args, string format, out string formatted)
  {
    formatted = string.Empty;

    foreach (var arg in args)
    {
      if (arg == null)
        continue;

      if (arg is IArgumentByKeyProvider byKeyProvider)
      {
        try
        {
          if (byKeyProvider.TryGetArgument(key, out var providerValue) &&
              TryFormatValue(providerValue, format, out formatted))
          {
            return true;
          }
        }
        catch
        {
          // ignored
        }
      }

      if (arg is IDictionary)
      {
        if (TryGetFromDictionary(arg, key, out var dictionaryValue) &&
            TryFormatValue(dictionaryValue, format, out formatted))
        {
          return true;
        }
      }
    }

    return false;
  }

  private static bool TryGetFromDictionary(object arg, string key, out object? value)
  {
    value = null;

    try
    {
      if (arg is IDictionary dictionary && dictionary.Contains(key))
      {
        value = dictionary[key];
        return true;
      }
    }
    catch
    {
      // ignored
    }

    return false;
  }

  private static bool IsArgumentContainer(object? arg)
  {
    return arg is IArgumentByKeyProvider or IArgumentByIndexProvider or IDictionary;
  }

  private static bool TryFormatValue(object? rawValue, string format, out string formatted)
  {
    formatted = string.Empty;

    if (!TryUnwrapValue(rawValue, out var value))
      return false;

    formatted = ConvertToString(value, format);
    return true;
  }

  private static bool TryUnwrapValue(object? value, out object? result)
  {
    result = value;
    var current = value;

    for (var depth = 0; depth < 8; depth++)
    {
      switch (current)
      {
        case null:
          result = null;
          return true;

        case IArgumentValueGetter getter:
          try
          {
            current = getter.GetValue();
          }
          catch
          {
            return false;
          }

          continue;

        case Func<object?> getObject:
          try
          {
            current = getObject();
          }
          catch
          {
            return false;
          }

          continue;
      }

      break;
    }

    if (current is IArgumentValueGetter or Delegate)
      return false;

    result = current;
    return true;
  }

  private static string ConvertToString(object? value, string format)
  {
    if (value == null)
      return string.Empty;

    if (!string.IsNullOrEmpty(format) && value is IFormattable formattable)
    {
      try
      {
        return formattable.ToString(format, CultureInfo.InvariantCulture);
      }
      catch
      {
        // ignored
      }
    }

    return value.ToString() ?? string.Empty;
  }
}