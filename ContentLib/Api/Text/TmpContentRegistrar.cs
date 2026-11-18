using System;
using System.Collections.Generic;
using ContentLib.Internal.Text;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

namespace ContentLib.Api.Text;
#nullable disable // TODO remove

public sealed class TmpContentRegistrar
{
  private readonly object _gate = new();

  private readonly Dictionary<int, TmpSpriteTextureGroup> _pendingSpriteGroups = new();

  private readonly List<TmpStyleDefinition> _pendingStyles = [];
  private readonly List<TMP_SpriteAsset> _registeredSpriteAssets = [];
  private readonly HashSet<string> _spriteNames = new(StringComparer.OrdinalIgnoreCase);
  private readonly HashSet<uint> _spriteUnicodeSet = [];

  private readonly HashSet<string> _styleNames = new(StringComparer.OrdinalIgnoreCase);
  private bool _attachSpritesToAllExistingSpriteAssets;
  private bool _isFrozen;

  private uint _nextAutoUnicode = 0xE000;
  public static TmpContentRegistrar Instance { get; } = new();

  public bool IsFrozen
  {
    get
    {
      lock (_gate)
      {
        return _isFrozen;
      }
    }
  }

  public int PendingStyleCount
  {
    get
    {
      lock (_gate)
      {
        return _pendingStyles.Count;
      }
    }
  }

  public int PendingSpriteCount
  {
    get
    {
      lock (_gate)
      {
        var count = 0;

        foreach (var pair in _pendingSpriteGroups) count += pair.Value.Sprites.Count;

        return count;
      }
    }
  }

  public IReadOnlyList<TMP_SpriteAsset> RegisteredSpriteAssets => _registeredSpriteAssets;

  public bool AttachSpritesToAllExistingSpriteAssets
  {
    get
    {
      lock (_gate)
      {
        return _attachSpritesToAllExistingSpriteAssets;
      }
    }
    set
    {
      lock (_gate)
      {
        EnsureNotFrozen();
        _attachSpritesToAllExistingSpriteAssets = value;
      }
    }
  }

  public void RegisterStyle(string name, string openingTag, string closingTag)
  {
    lock (_gate)
    {
      EnsureNotFrozen();

      ValidateName(name, nameof(name));

      if (openingTag == null)
        throw new ArgumentNullException(nameof(openingTag));

      if (closingTag == null)
        throw new ArgumentNullException(nameof(closingTag));

      var normalizedName = NormalizeName(name);

      if (!_styleNames.Add(normalizedName))
        throw new InvalidOperationException($"Style '{name}' is already registered.");

      _pendingStyles.Add(new TmpStyleDefinition(name, openingTag, closingTag));
    }
  }

  public void RegisterSprite(string name, Sprite sprite, uint? unicode = null, float scale = 1f)
  {
    if (sprite == null)
      throw new ArgumentNullException(nameof(sprite));

    if (sprite.texture == null)
      throw new ArgumentException("Sprite has no texture.", nameof(sprite));

    if (sprite.packed)
      throw new NotSupportedException(
        "Packed sprites are not supported. Provide an unpacked sprite or use raw texture rect registration.");

    RegisterSprite(name, sprite.texture, sprite.rect, sprite.pivot, unicode, scale);
  }

  public void RegisterSprite(
    string name,
    Texture2D texture,
    Rect rect,
    Vector2 pivotPixels,
    uint? unicode = null,
    float scale = 1f)
  {
    lock (_gate)
    {
      EnsureNotFrozen();

      ValidateName(name, nameof(name));
      ValidateSpriteRect(texture, rect, pivotPixels);

      if (scale <= 0f || float.IsNaN(scale) || float.IsInfinity(scale))
        throw new ArgumentOutOfRangeException(nameof(scale));

      var normalizedName = NormalizeName(name);

      if (!_spriteNames.Add(normalizedName))
        throw new InvalidOperationException($"Sprite '{name}' is already registered.");

      uint assignedUnicode;

      try
      {
        assignedUnicode = AllocateUnicode(unicode);
      }
      catch
      {
        _spriteNames.Remove(normalizedName);
        throw;
      }

      var definition = new TmpSpriteDefinition(
        name,
        rect,
        pivotPixels,
        assignedUnicode,
        scale);

      var textureId = texture.GetInstanceID();

      if (!_pendingSpriteGroups.TryGetValue(textureId, out var group))
      {
        group = new TmpSpriteTextureGroup(texture);
        _pendingSpriteGroups.Add(textureId, group);
      }

      group.Sprites.Add(definition);
    }
  }

  public void RegisterAll()
  {
    lock (_gate)
    {
      if (_isFrozen)
        throw new InvalidOperationException("Registrar is already frozen.");

      try
      {
        if (_pendingStyles.Count > 0) TmpStyleSheetRegistrar.Register(_pendingStyles);

        if (_pendingSpriteGroups.Count > 0)
        {
          var createdAssets = TmpSpriteAssetRegistrar.Register(
            _pendingSpriteGroups.Values,
            _attachSpritesToAllExistingSpriteAssets);

          _registeredSpriteAssets.AddRange(createdAssets);
        }
      }
      finally
      {
        _isFrozen = true;
      }
    }
  }

  private void EnsureNotFrozen()
  {
    if (_isFrozen)
      throw new InvalidOperationException("Registrar is frozen. Registration is closed.");
  }

  private uint AllocateUnicode(uint? requestedUnicode)
  {
    if (requestedUnicode.HasValue)
    {
      var unicode = requestedUnicode.Value;

      if (unicode == 0)
        throw new ArgumentException("Sprite unicode cannot be zero.", nameof(requestedUnicode));

      if (unicode >= 0xD800 && unicode <= 0xDFFF)
        throw new ArgumentException("Sprite unicode cannot be a surrogate value.", nameof(requestedUnicode));

      if (!_spriteUnicodeSet.Add(unicode))
        throw new InvalidOperationException($"Sprite unicode 0x{unicode:X} is already registered.");

      return unicode;
    }

    while (_spriteUnicodeSet.Contains(_nextAutoUnicode))
    {
      _nextAutoUnicode++;

      if (_nextAutoUnicode == 0)
        throw new InvalidOperationException("No free unicode values are available for sprites.");
    }

    var autoUnicode = _nextAutoUnicode;
    _spriteUnicodeSet.Add(autoUnicode);
    _nextAutoUnicode++;

    return autoUnicode;
  }

  private static string NormalizeName(string name)
  {
    return name.Trim().ToLowerInvariant();
  }

  private static void ValidateName(string name, string argumentName)
  {
    if (string.IsNullOrWhiteSpace(name))
      throw new ArgumentNullException(argumentName);

    foreach (var c in name)
    {
      if (char.IsWhiteSpace(c) || char.IsControl(c))
        throw new ArgumentException($"{argumentName} cannot contain whitespace or control characters.", argumentName);

      if (c == '<' || c == '>' || c == '"' || c == '\'' || c == '=' || c == '\\')
        throw new ArgumentException($"{argumentName} contains invalid character '{c}'.", argumentName);
    }
  }

  private static void ValidateSpriteRect(Texture2D texture, Rect rect, Vector2 pivotPixels)
  {
    if (texture == null)
      throw new ArgumentNullException(nameof(texture));

    if (texture.width <= 0 || texture.height <= 0)
      throw new ArgumentException("Texture has invalid size.", nameof(texture));

    if (float.IsNaN(rect.x) || float.IsInfinity(rect.x) ||
        float.IsNaN(rect.y) || float.IsInfinity(rect.y) ||
        float.IsNaN(rect.width) || float.IsInfinity(rect.width) ||
        float.IsNaN(rect.height) || float.IsInfinity(rect.height))
      throw new ArgumentException("Sprite rect contains NaN or Infinity.", nameof(rect));

    if (rect.width <= 0f || rect.height <= 0f)
      throw new ArgumentException("Sprite rect must have positive width and height.", nameof(rect));

    if (Mathf.RoundToInt(rect.width) <= 0 || Mathf.RoundToInt(rect.height) <= 0)
      throw new ArgumentException("Sprite rect is too small after rounding.", nameof(rect));

    const float tolerance = 0.001f;

    if (rect.xMin < -tolerance ||
        rect.yMin < -tolerance ||
        rect.xMax > texture.width + tolerance ||
        rect.yMax > texture.height + tolerance)
      throw new ArgumentException("Sprite rect is outside texture bounds.", nameof(rect));

    if (float.IsNaN(pivotPixels.x) || float.IsInfinity(pivotPixels.x) ||
        float.IsNaN(pivotPixels.y) || float.IsInfinity(pivotPixels.y))
      throw new ArgumentException("Sprite pivot contains NaN or Infinity.", nameof(pivotPixels));
  }
}

public sealed class TmpStyleDefinition
{
  public TmpStyleDefinition(string name, string openingTag, string closingTag)
  {
    Name = name;
    OpeningTag = openingTag;
    ClosingTag = closingTag;
  }

  public string Name { get; }
  public string OpeningTag { get; }
  public string ClosingTag { get; }
}

public sealed class TmpSpriteDefinition
{
  public TmpSpriteDefinition(
    string name,
    Rect glyphRect,
    Vector2 pivotPixels,
    uint unicode,
    float scale)
  {
    Name = name;
    GlyphRect = glyphRect;
    PivotPixels = pivotPixels;
    Unicode = unicode;
    Scale = scale;
  }

  public string Name { get; }
  public Rect GlyphRect { get; }
  public Vector2 PivotPixels { get; }
  public uint Unicode { get; }
  public float Scale { get; }
}

internal sealed class TmpSpriteTextureGroup
{
  public TmpSpriteTextureGroup(Texture2D texture)
  {
    Texture = texture;
    Sprites = [];
  }

  public Texture2D Texture { get; }
  public List<TmpSpriteDefinition> Sprites { get; }
}
