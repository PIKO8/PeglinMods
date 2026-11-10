namespace ProfileMod.Api.Info;

/// <summary>
/// Defines the kind of mod info.
/// </summary>
public enum ModKind : byte
{
  /// <summary>
  /// Regular content mod.
  /// </summary>
  Content,

  /// <summary>
  /// Unknown or non-content plugin.
  /// </summary>
  Unknown
}