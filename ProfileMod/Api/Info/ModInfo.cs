using System;
using System.Collections.Generic;
using System.Linq;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Api.Info;

/// <summary>
/// Represents final information about a loaded mod.
/// </summary>
public sealed class ModInfo
{
  public static readonly ModContentInfo UnknownContentInfo = new(
    ModTag.Content | ModTag.Utility | ModTag.Library | ModTag.Development | ModTag.QoL,
    ProgressionImpact.Passive,
    DifficultyImpact.None
  );

  internal ModInfo(
    ModKind kind,
    ModMetadata metadata,
    ModContentInfo contentInfo,
    string description,
    IReadOnlyList<string> authors,
    IModContentInterface? contentInterface,
    IRefResource<Sprite>? icon)
  {
    Kind = kind;
    Id = metadata.Id;
    Name = metadata.Name;
    Version = metadata.Version;
    ContentInfo = contentInfo;
    Description = description;
    Authors = authors;
    ContentInterface = contentInterface;
    Icon = icon;
  }

  /// <summary>
  /// Gets the kind of mod info.
  /// </summary>
  public ModKind Kind { get; }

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
  /// Gets content categories and gameplay impact information.
  /// </summary>
  public ModContentInfo ContentInfo { get; }

  /// <summary>
  /// Gets the human-readable description shown in the ProfileMod UI.
  /// </summary>
  public string Description { get; }

  /// <summary>
  /// Gets the list of mod authors.
  /// </summary>
  public IReadOnlyList<string> Authors { get; }

  /// <summary>
  /// Gets the content interface exposed by the mod.
  /// </summary>
  public IModContentInterface? ContentInterface { get; }

  /// <summary>
  /// Gets the mod icon.
  /// </summary>
  public IRefResource<Sprite>? Icon { get; internal set; }


  public static ModInfo CreateContent(
    ModMetadata metadata,
    ModContentInfo contentInfo,
    string description,
    IReadOnlyCollection<string> authors,
    IModContentInterface? contentInterface,
    IRefResource<Sprite>? icon)
  {
    return new ModInfo(
      ModKind.Content,
      metadata,
      contentInfo,
      description,
      authors.ToArray(),
      contentInterface ?? EmptyContentInterface.Instance,
      icon
    );
  }

  internal static ModInfo CreateUnknown(
    ModMetadata metadata,
    string description,
    IRefResource<Sprite>? icon)
  {
    return new ModInfo(
      ModKind.Unknown,
      metadata,
      UnknownContentInfo,
      description,
      Array.Empty<string>(),
      EmptyContentInterface.Instance,
      icon
    );
  }
}