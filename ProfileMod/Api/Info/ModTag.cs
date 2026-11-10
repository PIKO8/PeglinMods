using System;

namespace ProfileMod.Api.Info;

/// <summary>
/// Describes high-level categories of a mod.
/// </summary>
[Flags]
public enum ModTag
{
  /// <summary>
  /// No category specified.
  /// </summary>
  None = 0,

  /// <summary>
  /// Adds or changes gameplay content.
  /// </summary>
  Content = 1 << 0,

  /// <summary>
  /// Utility mod for player or gameplay support.
  /// </summary>
  Utility = 1 << 1,

  /// <summary>
  /// Library or framework used by other mods.
  /// </summary>
  Library = 1 << 2,

  /// <summary>
  /// Development, debugging, or diagnostics tool.
  /// </summary>
  Development = 1 << 3,

  /// <summary>
  /// Quality of Life improvement.
  /// </summary>
  QoL = 1 << 4
}