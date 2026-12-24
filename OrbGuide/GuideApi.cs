using System;
using System.Collections.Generic;
using UnityEngine;

namespace OrbGuide;

/// <summary>Register chapters once. Providers run on the Unity thread when the reader opens a chapter.</summary>
public static class GuideApi
{
  internal static readonly Dictionary<string, Chapter> Chapters = new();

  public static void RegisterChapter(string id, Func<string> title, Func<IEnumerable<GuideEntry>> entries)
  {
    if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("A chapter needs an ID.", nameof(id));
    if (title == null) throw new ArgumentNullException(nameof(title));
    if (entries == null) throw new ArgumentNullException(nameof(entries));
    Chapters.Add(id, new Chapter(title, entries));
  }

  /// <summary>Append a provider to an existing chapter. Register once after the chapter owner.</summary>
  public static void RegisterEntries(string chapterId, Func<IEnumerable<GuideEntry>> entries)
  {
    if (entries == null) throw new ArgumentNullException(nameof(entries));
    if (!Chapters.TryGetValue(chapterId, out var chapter))
      throw new ArgumentException($"Unknown guide chapter '{chapterId}'.", nameof(chapterId));
    chapter.Providers.Add(entries);
  }

  /// <summary>Returns a snapshot of registered chapter IDs in navigation order.</summary>
  public static string[] ChapterIds => new List<string>(Chapters.Keys).ToArray();

  internal sealed class Chapter(Func<string> title, Func<IEnumerable<GuideEntry>> entries)
  {
    internal readonly List<Func<IEnumerable<GuideEntry>>> Providers = [entries];

    internal string Title(string fallback)
    {
      try { return title() ?? fallback; }
      catch (Exception e)
      {
        Plugin.Log.LogError($"Failed to label {fallback}. {e}");
        return fallback;
      }
    }
  }
}

/// <summary>Entries are grouped by category in provider order, or by source name.</summary>
public sealed class GuideEntry(string name, string category, string source, Sprite? icon, Func<string> description)
{
  public string Name { get; } = name;
  public string Category { get; } = category;
  public string Source { get; } = source;
  public Sprite? Icon { get; } = icon;
  public Func<string> Description { get; } = description;
  public bool Discovered { get; set; } = true;
  internal Func<string>? PartialDescription { get; set; }
  internal string? IconKey { get; set; }
  internal bool Visible => Discovered || Discoveries.ShowAll;
  internal bool Skipped { get; set; }
  internal bool Owned { get; set; }
}
