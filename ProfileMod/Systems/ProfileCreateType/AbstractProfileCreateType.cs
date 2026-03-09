using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using ProfileMod.Api.Profile;
using ProfileMod.Component.Entry;
using UnityEngine;

namespace ProfileMod.Systems.ProfileCreateType;

public abstract class AbstractProfileCreateType : MonoBehaviour
{
  public abstract void Init();
  public abstract void ClearState();
  [CanBeNull] public abstract ProfileCreateHolder CreateProfile();
}

public abstract class EntriesProfileCreateType : AbstractProfileCreateType
{
  protected Dictionary<string, AbstractEntry> Entries { get; set; }
  protected Transform Transform { get; private set; }

  public override void Init()
  {
    var entries = new Dictionary<string, AbstractEntry>();
    foreach (Transform obj in transform)
    {
      if (AbstractEntry.TryProcessEntry(obj.gameObject, out var entry))
      {
        entries[entry.EntryName] = entry;
      }
    }
    Transform = transform;
    Entries = entries;
    EntriesInit(entries);
  }

  protected abstract void EntriesInit(Dictionary<string, AbstractEntry> entries);
}

public static class EntriesExtensions
{
  [CanBeNull] 
  public static T Get<T>(this Dictionary<string, AbstractEntry> entries, string name) where T : class
  {
    if (!entries.TryGetValue(name, out var entry))
    {
      return null;
    }
    return entry as T;
  }
}