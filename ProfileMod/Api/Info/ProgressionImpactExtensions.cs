namespace ProfileMod.Api.Info;

/// <summary>
/// Provides display helpers for <see cref="ProgressionImpact"/> values.
/// </summary>
public static class ProgressionImpactExtensions
{
  /// <summary>
  /// Returns a plain fallback name for logs and contexts without rich text.
  /// </summary>
  /// <param name="progressionImpact">Progression impact value.</param>
  /// <returns>Plain display name.</returns>
  public static string ToDisplayName(this ProgressionImpact progressionImpact) => progressionImpact switch
  {
    ProgressionImpact.None => "None",
    ProgressionImpact.Unknown => "Unknown",
    ProgressionImpact.Potential => "Potential",
    ProgressionImpact.OnUse => "On use",
    ProgressionImpact.Passive => "Passive",
    _ => $"Unknown ({(int)progressionImpact})"
  };

  /// <summary>
  /// Returns a localizable name for in-game UI.
  /// </summary>
  /// <param name="progressionImpact">Progression impact value.</param>
  /// <returns>Localizable rich-text display name.</returns>
  public static string ToDisplayLocalizedName(this ProgressionImpact progressionImpact) => progressionImpact switch
  {
    ProgressionImpact.None => "<noparse id=profilemod.modinfo.progression.none>None</noparse>",
    ProgressionImpact.Unknown => "<noparse id=profilemod.modinfo.progression.unknown>Unknown</noparse>",
    ProgressionImpact.Potential => "<noparse id=profilemod.modinfo.progression.potential>Potential</noparse>",
    ProgressionImpact.OnUse => "<noparse id=profilemod.modinfo.progression.onuse>On use</noparse>",
    ProgressionImpact.Passive => "<noparse id=profilemod.modinfo.progression.passive>Passive</noparse>",
    _ => $"<noparse id=profilemod.modinfo.progression.unknown>Unknown</noparse> ({(int)progressionImpact})"
  };
}
