namespace ProfileMod.Api.Info;

/// <summary>
/// Provides mod information to ProfileMod.
/// </summary>
/// <remarks>
/// Implementers normally implement only <see cref="BuildModInfo(ModInfoBuilder)"/>.
/// The overload that accepts <see cref="ModMetadata"/> is the entry point used by ProfileMod.
/// It combines automatically collected technical metadata with author-provided details.
/// </remarks>
public interface IModInfoHolder
{
  /// <summary>
  /// Builds mod info using technical metadata supplied by ProfileMod.
  /// </summary>
  /// <param name="metadata">Technical metadata extracted from BepInEx plugin info.</param>
  /// <returns>Constructed mod info.</returns>
  /// <remarks>
  /// The default implementation creates a builder from <paramref name="metadata"/>,
  /// passes it to <see cref="BuildModInfo(ModInfoBuilder)"/>, and returns the built instance.
  /// This method can be implemented explicitly when a mod needs complete control
  /// over construction of <see cref="ModInfo"/>.
  /// </remarks>
  ModInfo BuildModInfo(ModMetadata metadata)
  {
    var builder = ModInfoBuilder.For(metadata);
    BuildModInfo(builder);
    return builder.Build();
  }

  /// <summary>
  /// Fills the supplied builder with mod-specific information.
  /// </summary>
  /// <param name="builder">Builder initialized with technical metadata supplied by ProfileMod.</param>
  /// <remarks>
  /// This is the primary implementation point for mod authors.
  /// The builder is used to set description, authors, tags, progression impact,
  /// difficulty impact, content interface, icon and other author-provided data.
  /// Technical identity fields are supplied by ProfileMod and should not be duplicated.
  /// </remarks>
  void BuildModInfo(ModInfoBuilder builder);
}