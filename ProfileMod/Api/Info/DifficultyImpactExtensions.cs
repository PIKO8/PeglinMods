namespace ProfileMod.Api.Info;

/// <summary>
/// Provides display helpers for <see cref="DifficultyImpact"/> values.
/// </summary>
public static class DifficultyImpactExtensions
{
  /// <summary>
  /// Returns a plain fallback name for logs and contexts without rich text.
  /// </summary>
  /// <param name="difficultyImpact">Difficulty impact value.</param>
  /// <returns>Plain display name.</returns>
  public static string ToDisplayName(this DifficultyImpact difficultyImpact) => difficultyImpact switch
  {
    DifficultyImpact.None => "None",
    var impact when (impact & DifficultyImpact.Unknown) != 0 => "Unknown",
    DifficultyImpact.Easier => "Easier",
    DifficultyImpact.Harder => "Harder",
    DifficultyImpact.Mixed => "Mixed",
    _ => $"Unknown ({(int)difficultyImpact})"
  };

  /// <summary>
  /// Returns a localizable name for in-game UI.
  /// </summary>
  /// <param name="difficultyImpact">Difficulty impact value.</param>
  /// <returns>Localizable rich-text display name.</returns>
  public static string ToDisplayLocalizedName(this DifficultyImpact difficultyImpact) => difficultyImpact switch
  {
    DifficultyImpact.None => "<noparse id=profilemod.modinfo.difficulty.none>None</noparse>",
    var impact when (impact & DifficultyImpact.Unknown) != 0 => "<noparse id=profilemod.modinfo.difficulty.unknown>Unknown</noparse>",
    DifficultyImpact.Easier => "<noparse id=profilemod.modinfo.difficulty.easier>Easier</noparse>",
    DifficultyImpact.Harder => "<noparse id=profilemod.modinfo.difficulty.harder>Harder</noparse>",
    DifficultyImpact.Mixed => "<noparse id=profilemod.modinfo.difficulty.mixed>Mixed</noparse>",
    _ => $"<noparse id=profilemod.modinfo.difficulty.unknown>Unknown</noparse> ({(int)difficultyImpact})"
  };
}
