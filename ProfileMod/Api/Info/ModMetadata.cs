using System;

namespace ProfileMod.Api.Info;

/// <summary>
/// Technical plugin metadata extracted by ProfileMod from BepInEx plugin info.
/// </summary>
public readonly struct ModMetadata
{
  /// <summary>
  /// Creates technical mod metadata.
  /// </summary>
  /// <param name="id">Unique plugin GUID.</param>
  /// <param name="name">Human-readable plugin name.</param>
  /// <param name="version">Plugin version.</param>
  /// <param name="location">Plugin assembly location.</param>
  /// <param name="directory">Directory containing the plugin assembly.</param>
  public ModMetadata(
    string id,
    string name,
    Version version,
    string? location,
    string? directory)
  {
    Id = id;
    Name = name;
    Version = version;
    Location = location;
    Directory = directory;
  }

  /// <summary>
  /// Gets the unique plugin GUID.
  /// </summary>
  public string Id { get; }

  /// <summary>
  /// Gets the human-readable plugin name.
  /// </summary>
  public string Name { get; }

  /// <summary>
  /// Gets the plugin version.
  /// </summary>
  public Version Version { get; }

  /// <summary>
  /// Gets the plugin assembly location.
  /// </summary>
  public string? Location { get; }

  /// <summary>
  /// Gets the directory containing the plugin assembly.
  /// </summary>
  public string? Directory { get; }
}