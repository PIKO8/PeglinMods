using System;

namespace ProfileMod.Api.Info;

/// <summary>
/// Describes how a mod changes the game's difficulty.
/// This is independent from progression integrity.
/// A mod may be safe for achievements while still making the game harder or easier.
/// </summary>
[Flags]
public enum DifficultyImpact
{
  /// <summary>
  /// No measurable change to game difficulty.
  /// </summary>
  None = 0,

  /// <summary>
  /// The mod makes the game easier.
  /// </summary>
  Easier = 1 << 0,

  /// <summary>
  /// The mod makes the game harder.
  /// </summary>
  Harder = 1 << 1,

  /// <summary>
  /// The mod contains features that both simplify and complicate the game.
  /// </summary>
  Mixed = Easier | Harder,

  /// <summary>
  /// The effect on difficulty has not been assessed yet.
  /// </summary>
  Unknown = 1 << 2
}
