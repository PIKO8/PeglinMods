using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace ProfileMod.Component.Entry;

public abstract class AbstractEntry : MonoBehaviour
{
  public string EntryName { get; private set; }

  public static bool TryProcessEntry(GameObject input, [NotNullWhen(true)] out AbstractEntry? entry)
  {
#pragma warning disable CS8762 // Parameter must have a non-null value when exiting in some condition.
    if (input.TryGetComponent(out entry)) { return true; }
#pragma warning restore CS8762 // Parameter must have a non-null value when exiting in some condition.
    var name = input.name;
    var (entryType, entryName) = GetEntryType(name);
    if (entryType == null) return false;
    entry = input.TryGetComponent(entryType, out var unknown)
      ? unknown as AbstractEntry
      : input.AddComponent(entryType) as AbstractEntry;
    if (entry == null)
    {
      return false;
    }

    entry.Load();
    entry.EntryName = entryName;
    return true;
  }

  protected abstract void Load();

  public static readonly Dictionary<string, Type> EntryTypes = new();

  public static void Bootstrap()
  {
    EntryTypes["InputEntry"] = typeof(InputEntry);
    EntryTypes["OptionalInputEntry"] = typeof(OptionalInputEntry);
    EntryTypes["ToggleEntry"] = typeof(ToggleEntry);
    EntryTypes["TextEntry"] = typeof(TextEntry);
  }
  private static (Type?, string?) GetEntryType(string name)
  {
    // Format "Type (EntryName)"
    int openBracket = name.IndexOf('(');
    int closeBracket = name.IndexOf(')');

    if (openBracket == -1 || closeBracket == -1) return (null, null);

    string typeKey = name[..openBracket].Trim();
    string entryName = name.Substring(openBracket + 1, closeBracket - openBracket - 1).Trim();

    if (EntryTypes.TryGetValue(typeKey, out var type))
    {
      return (type, entryName);
    }

    return (null, null);
  }
  
}