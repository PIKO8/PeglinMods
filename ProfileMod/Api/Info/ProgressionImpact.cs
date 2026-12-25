namespace ProfileMod.Api.Info;

/// <summary>
/// Describes how a mod impacts the integrity of game progression.
/// Aggregated across all loaded mods to compute the session's current
/// progression safety level, which is shown to the player.
///
/// This type is descriptive only. It does not force a decision.
/// The player makes the final call on whether achievements or progression
/// stay enabled. Recommended policy: <see cref="OnUse"/> and
/// <see cref="Passive"/> imply "would block", while <see cref="None"/>
/// and <see cref="Potential"/> imply "safe".
///
/// QoL mods, translations, and UI tweaks must report <see cref="None"/>.
/// </summary>
public enum ProgressionImpact
{
  /// <summary>
  /// Does not affect progression. Safe for QoL, localization, and UI mods.
  /// </summary>
  None = 0,

  /// <summary>
  /// Could affect progression only if deliberately used.
  /// Examples: Unity Explorer, debug console.
  /// Safe by itself.
  /// </summary>
  Potential = 10,

  /// <summary>
  /// Not assessed yet. Known OnUse and Passive effects still take precedence when merged.
  /// </summary>
  Unknown = 15,

  /// <summary>
  /// Affects progression when triggered by the player.
  /// Example: a cheat menu the user opens and activates manually.
  /// Implies "would block".
  /// </summary>
  OnUse = 20,

  /// <summary>
  /// Affects progression automatically, without player action.
  /// Examples: auto-farm, always-on modifiers.
  /// Implies "would block".
  /// </summary>
  Passive = 30
}
