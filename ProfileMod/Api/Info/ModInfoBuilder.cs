using System;
using System.Collections.Generic;
using System.Linq;
using ProfileMod.Api.MiniLang;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Api.Info;

/// <summary>
/// Builder used by mods to describe their content without filling technical plugin metadata manually.
/// </summary>
public sealed class ModInfoBuilder
{
  private readonly ModMetadata _metadata;
  private string _description = string.Empty;
  private readonly List<string> _authors = new();
  private ModTag _tags = ModTag.None;
  private ProgressionImpact _progression = Info.ProgressionImpact.None;
  private DifficultyImpact _difficulty = Info.DifficultyImpact.None;
  private IModContentInterface? _contentInterface;
  private IRefResource<Sprite>? _icon;

  private ModInfoBuilder(ModMetadata metadata)
  {
    _metadata = metadata;
  }

  /// <summary>
  /// Creates a builder for the specified technical metadata.
  /// </summary>
  /// <param name="metadata">Technical metadata supplied by ProfileMod.</param>
  /// <returns>New builder instance.</returns>
  public static ModInfoBuilder For(ModMetadata metadata)
  {
    return new ModInfoBuilder(metadata);
  }

  /// <summary>
  /// Sets the human-readable description shown in the ProfileMod UI.
  /// </summary>
  /// <param name="description">Mod description.</param>
  /// <returns>Current builder instance.</returns>
  public ModInfoBuilder Description(string description)
  {
    _description = description;
    return this;
  }

  /// <summary>
  /// Sets a localized human-readable description shown in the ProfileMod UI.
  /// </summary>
  /// <param name="build">A function that receives a <see cref="MiniLangBuilder"/> and returns the formatted localizable description string.</param>
  /// <returns>Current builder instance.</returns>
  /// <remarks>
  /// The builder is initialized with a placeholder key derived from the mod's technical identifier.
  /// </remarks>
  public ModInfoBuilder LocalizedDescription(Func<MiniLangBuilder, string> build)
  {
    var builder = new MiniLangBuilder($"{_metadata.Id}.description");
    _description = build(builder);
    return this;
  }

  /// <summary>
  /// Adds author names.
  /// </summary>
  /// <param name="authors">Author names.</param>
  /// <returns>Current builder instance.</returns>
  public ModInfoBuilder Authors(params string[] authors)
  {
    _authors.AddRange(authors);
    return this;
  }

  /// <summary>
  /// Adds content categories.
  /// </summary>
  /// <param name="tags">Categories to add.</param>
  /// <returns>Current builder instance.</returns>
  public ModInfoBuilder Tag(ModTag tags)
  {
    _tags |= tags;
    return this;
  }

  /// <summary>
  /// Adds multiple content categories at once.
  /// </summary>
  /// <param name="tags">Categories to add.</param>
  /// <returns>Current builder instance.</returns>
  public ModInfoBuilder Tags(params ModTag[] tags)
  {
    _tags = tags.Aggregate(_tags, (current, tag) => current | tag);
    return this;
  }

  /// <summary>
  /// Sets the impact on progression integrity.
  /// </summary>
  /// <param name="progression">Progression impact value.</param>
  /// <returns>Current builder instance.</returns>
  public ModInfoBuilder ProgressionImpact(ProgressionImpact progression)
  {
    _progression = progression;
    return this;
  }

  /// <summary>
  /// Sets the impact on game difficulty.
  /// </summary>
  /// <param name="difficulty">Difficulty impact value.</param>
  /// <returns>Current builder instance.</returns>
  public ModInfoBuilder DifficultyImpact(DifficultyImpact difficulty)
  {
    _difficulty = difficulty;
    return this;
  }

  /// <summary>
  /// Sets the content interface exposed by the mod.
  /// </summary>
  /// <param name="contentInterface">Content interface instance.</param>
  /// <returns>Current builder instance.</returns>
  public ModInfoBuilder ContentInterface(IModContentInterface contentInterface)
  {
    _contentInterface = contentInterface;
    return this;
  }

  /// <summary>
  /// Sets a custom mod icon.
  /// </summary>
  /// <param name="icon">Icon resource.</param>
  /// <returns>Current builder instance.</returns>
  /// <remarks>
  /// When <paramref name="icon"/> is <c>null</c> or not provided, ProfileMod will
  /// automatically attempt to load an <c>icon.png</c> file located in the root directory of the mod's plugin assembly.
  /// </remarks>
  public ModInfoBuilder Icon(IRefResource<Sprite>? icon)
  {
    _icon = icon;
    return this;
  }

  /// <summary>
  /// Builds the final mod info object.
  /// </summary>
  /// <returns>Constructed mod info.</returns>
  public ModInfo Build()
  {
    var contentInfo = new ModContentInfo(_tags, _progression, _difficulty);

    return ModInfo.CreateContent(
      _metadata,
      contentInfo,
      _description,
      _authors,
      _contentInterface,
      _icon
    );
  }
}