using System;
using System.Collections.Generic;

namespace ProfileMod.Api.Info;

/// <summary>
/// Describes content categories and gameplay impact of a mod.
/// </summary>
public readonly struct ModContentInfo
{
  /// <summary>
  /// Creates content information for a mod.
  /// </summary>
  /// <param name="tags">Categories assigned to the mod.</param>
  /// <param name="progression">Impact on progression integrity.</param>
  /// <param name="difficulty">Impact on game difficulty.</param>
  public ModContentInfo(
    ModTag tags = ModTag.None,
    ProgressionImpact progression = ProgressionImpact.None,
    DifficultyImpact difficulty = DifficultyImpact.None)
  {
    Tags = tags;
    Progression = progression;
    Difficulty = difficulty;
  }

  /// <summary>
  /// Gets the categories assigned to the mod.
  /// </summary>
  public ModTag Tags { get; }

  /// <summary>
  /// Gets the impact on progression integrity.
  /// </summary>
  public ProgressionImpact Progression { get; }

  /// <summary>
  /// Gets the impact on game difficulty.
  /// </summary>
  public DifficultyImpact Difficulty { get; }

  /// <summary>
  /// Returns true when the specified category is present.
  /// </summary>
  /// <param name="tag">Category to check.</param>
  /// <returns>True when the category is present; otherwise false.</returns>
  public bool Has(ModTag tag)
  {
    return (Tags & tag) == tag;
  }

  /// <summary>
  /// Merges current content info with another mod's content info.
  /// Progression impact is aggregated by taking the stricter value.
  /// Difficulty impact is aggregated by combining flags.
  /// </summary>
  /// <param name="other">Content info to merge with.</param>
  /// <returns>Aggregated content info.</returns>
  public ModContentInfo Merge(ModContentInfo other)
  {
    return new ModContentInfo(
      Tags | other.Tags,
      (ProgressionImpact)Math.Max((int)Progression, (int)other.Progression),
      Difficulty | other.Difficulty
    );
  }

  /// <summary>
  /// Returns plain tag names for logs and contexts without rich text.
  /// </summary>
  /// <returns>Array of plain tag names.</returns>
  public string[] ToStringArray()
  {
    var list = new List<string>();

    if (Has(ModTag.Content))
      list.Add("Content");

    if (Has(ModTag.Utility))
      list.Add("Util");

    if (Has(ModTag.Library))
      list.Add("Lib");

    if (Has(ModTag.Development))
      list.Add("Dev");

    if (Has(ModTag.QoL))
      list.Add("QoL");

    return list.ToArray();
  }

  /// <summary>
  /// Returns localizable tag names for in-game UI.
  /// </summary>
  /// <returns>Array of localizable rich-text tag names.</returns>
  public string[] GetLocalizedTags()
  {
    var list = new List<string>();

    if (Has(ModTag.Content))
      list.Add("<noparse id=profilemod.modinfo.tag.content>Content</noparse>");

    if (Has(ModTag.Utility))
      list.Add("<noparse id=profilemod.modinfo.tag.util>Util</noparse>");

    if (Has(ModTag.Library))
      list.Add("<noparse id=profilemod.modinfo.tag.lib>Lib</noparse>");

    if (Has(ModTag.Development))
      list.Add("<noparse id=profilemod.modinfo.tag.dev>Dev</noparse>");

    if (Has(ModTag.QoL))
      list.Add("<noparse id=profilemod.modinfo.tag.qol>QoL</noparse>");

    return list.ToArray();
  }
}