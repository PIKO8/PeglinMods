using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

namespace ContentLib.Custom.Style;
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

internal static class TmpStyleSheetRegistrar
{
  public static void Register(IReadOnlyList<TmpStyleDefinition> styles)
  {
    if (styles == null || styles.Count == 0)
      return;

    var sheet = GetOrCreateStyleSheet();
    var styleList = GetStyleList(sheet);

    foreach (var definition in styles)
    {
      var style = TmpStyleFactory.CreateStyle(
        definition.Name,
        definition.OpeningTag,
        definition.ClosingTag);

      var hashCode = TmpStyleFactory.GetStyleHashCode(style);

      if (ContainsStyle(styleList, hashCode))
        throw new InvalidOperationException($"TMP style '{definition.Name}' already exists in the active style sheet.");

      styleList.Add(style);
    }

    RefreshOrRebuildStyleSheet(sheet, styleList);
  }

  private static TMP_StyleSheet GetOrCreateStyleSheet()
  {
    TmpSettingsUtility.EnsureInstance();

    var sheet = TMP_Settings.defaultStyleSheet;

    if (sheet != null)
      return sheet;

    sheet = ScriptableObject.CreateInstance<TMP_StyleSheet>();
    sheet.name = "Modded TMP StyleSheet";
    sheet.hideFlags = HideFlags.DontSave;

    TmpSettingsUtility.SetField("m_defaultStyleSheet", typeof(TMP_StyleSheet), sheet);

    return sheet;
  }

  private static List<TMP_Style> GetStyleList(TMP_StyleSheet sheet)
  {
    var property = TmpReflectionUtility.FindProperty(
      typeof(TMP_StyleSheet),
      "styleList",
      "m_StyleList");

    if (property != null && property.CanRead)
    {
      if (property.GetValue(sheet) is List<TMP_Style> list)
        return list;

      if (property.CanWrite)
      {
        list = [];
        property.SetValue(sheet, list);
        return list;
      }
    }

    var field = TmpReflectionUtility.FindField(
      typeof(TMP_StyleSheet),
      "m_StyleList",
      "styleList",
      "m_StyleTable");

    if (field == null)
      field = TmpReflectionUtility.FindField(typeof(TMP_StyleSheet), typeof(List<TMP_Style>));

    if (field != null)
    {
      if (field.GetValue(sheet) is not List<TMP_Style> list)
      {
        list = [];
        field.SetValue(sheet, list);
      }

      return list;
    }

    throw new InvalidOperationException("Could not find TMP_StyleSheet style list.");
  }

  private static bool ContainsStyle(List<TMP_Style> styles, int hashCode)
  {
    foreach (var style in styles)
    {
      if (style == null)
        continue;

      if (TmpStyleFactory.GetStyleHashCode(style) == hashCode)
        return true;
    }

    return false;
  }

  private static void RefreshOrRebuildStyleSheet(TMP_StyleSheet sheet, List<TMP_Style> styleList)
  {
    sheet.RefreshStyles();

    RebuildStyleDictionary(sheet, styleList);
  }

  private static void RebuildStyleDictionary(TMP_StyleSheet sheet, List<TMP_Style> styleList)
  {
    var dictionaryField = TmpReflectionUtility.FindField(
      typeof(TMP_StyleSheet),
      "m_StyleDictionary",
      "m_StyleLookup",
      "m_Dictionary");

    if (dictionaryField == null)
      dictionaryField = TmpReflectionUtility.FindField(typeof(TMP_StyleSheet), typeof(Dictionary<int, TMP_Style>));

    if (dictionaryField == null)
      return;

    if (dictionaryField.GetValue(sheet) is not Dictionary<int, TMP_Style> dictionary)
    {
      dictionary = new Dictionary<int, TMP_Style>();
      dictionaryField.SetValue(sheet, dictionary);
    }

    dictionary.Clear();

    foreach (var style in styleList)
    {
      if (style == null)
        continue;

      var hashCode = TmpStyleFactory.GetStyleHashCode(style);
      dictionary[hashCode] = style;
    }
  }
}

internal static class TmpStyleFactory
{
  private static ConstructorInfo _styleConstructor;
  private static bool _styleConstructorInitialized;

  private static MethodInfo _hashCodeMethod;
  private static bool _hashCodeMethodInitialized;

  public static TMP_Style CreateStyle(string name, string opening, string closing)
  {
    var constructor = GetStyleConstructor();

    if (constructor != null) return (TMP_Style)constructor.Invoke([name, opening, closing]);

    var style = (TMP_Style)RuntimeHelpers.GetUninitializedObject(typeof(TMP_Style));

    SetStringField(style, ["m_Name", "m_StyleName", "name"], name);
    SetStringField(style, ["m_OpeningDefinition", "m_OpeningTag", "m_StyleOpeningDefinition"], opening);
    SetStringField(style, ["m_ClosingDefinition", "m_ClosingTag", "m_StyleClosingDefinition"], closing);

    var hashCode = ComputeStyleHashCode(name);
    SetHashCodeField(style, hashCode);

    return style;
  }

  public static int GetStyleHashCode(TMP_Style style)
  {
    var hashProperty = TmpReflectionUtility.FindProperty(
      typeof(TMP_Style),
      "hashCode",
      "m_HashCode");

    if (hashProperty != null && hashProperty.CanRead)
    {
      var value = hashProperty.GetValue(style);

      if (value is int intValue)
        return intValue;
    }

    var hashField = TmpReflectionUtility.FindField(
      typeof(TMP_Style),
      "m_HashCode",
      "m_StyleHashCode");

    if (hashField == null)
      hashField = TmpReflectionUtility.FindField(typeof(TMP_Style), typeof(int));

    if (hashField != null)
    {
      var value = hashField.GetValue(style);

      if (value is int intValue)
        return intValue;
    }

    var name = GetStyleName(style);
    return ComputeStyleHashCode(name);
  }

  private static ConstructorInfo GetStyleConstructor()
  {
    if (_styleConstructorInitialized)
      return _styleConstructor;

    _styleConstructor = typeof(TMP_Style).GetConstructor(
      BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
      null,
      [typeof(string), typeof(string), typeof(string)],
      null);

    _styleConstructorInitialized = true;

    return _styleConstructor;
  }

  private static void SetStringField(object target, string[] fieldNames, string value)
  {
    var field = TmpReflectionUtility.FindField(target.GetType(), fieldNames);

    if (field != null)
    {
      field.SetValue(target, value);
      return;
    }

    var property = TmpReflectionUtility.FindProperty(target.GetType(), fieldNames);

    if (property != null && property.CanWrite)
    {
      property.SetValue(target, value);
      return;
    }

    throw new InvalidOperationException(
      $"Could not find settable member for TMP_Style values: {string.Join(", ", fieldNames)}");
  }

  private static void SetHashCodeField(object target, int hashCode)
  {
    var field = TmpReflectionUtility.FindField(
      target.GetType(),
      "m_HashCode",
      "m_StyleHashCode");

    if (field == null)
      field = TmpReflectionUtility.FindField(target.GetType(), typeof(int));

    if (field != null)
    {
      field.SetValue(target, hashCode);
      return;
    }

    var property = TmpReflectionUtility.FindProperty(
      target.GetType(),
      "hashCode",
      "m_HashCode");

    if (property != null && property.CanWrite)
    {
      property.SetValue(target, hashCode);
      return;
    }

    throw new InvalidOperationException("Could not find settable TMP_Style hash code member.");
  }

  private static string GetStyleName(TMP_Style style)
  {
    var property = TmpReflectionUtility.FindProperty(
      typeof(TMP_Style),
      "name",
      "styleName",
      "m_Name");

    if (property != null && property.CanRead) return property.GetValue(style) as string ?? string.Empty;

    var field = TmpReflectionUtility.FindField(
      typeof(TMP_Style),
      "m_Name",
      "m_StyleName",
      "name");

    if (field != null) return field.GetValue(style) as string ?? string.Empty;

    return string.Empty;
  }

  private static int ComputeStyleHashCode(string value)
  {
    var hashMethod = GetHashMethod();

    if (hashMethod != null)
    {
      var result = hashMethod.Invoke(null, [value]);

      if (result is int hashCode)
        return hashCode;
    }

    unchecked
    {
      var hash = 0;

      if (string.IsNullOrEmpty(value))
        return hash;

      foreach (var c in value)
      {
        var lower = char.ToLowerInvariant(c);
        hash = ((hash << 5) + hash) ^ lower;
      }

      return hash;
    }
  }

  private static MethodInfo GetHashMethod()
  {
    if (_hashCodeMethodInitialized)
      return _hashCodeMethod;

    _hashCodeMethodInitialized = true;

    var assembly = typeof(TMP_Settings).Assembly;

    string[] typeNames =
    [
      "TMPro.TMP_TextParsingUtilities",
      "TMPro.TMP_TextUtilities"
    ];

    string[] methodNames =
    [
      "GetHashCode",
      "GetSimpleHashCode"
    ];

    foreach (var typeName in typeNames)
    {
      var type = Type.GetType(typeName) ?? assembly.GetType(typeName);

      if (type == null)
        continue;

      foreach (var methodName in methodNames)
      {
        var method = TmpReflectionUtility.FindStaticMethod(
          type,
          methodName,
          typeof(string));

        if (method != null && method.ReturnType == typeof(int))
        {
          _hashCodeMethod = method;
          return _hashCodeMethod;
        }
      }
    }

    return null;
  }
}

internal static class TmpSpriteAssetRegistrar
{
  private static readonly string[] SpriteShaderNames =
  [
    "TextMeshPro/Sprite",
    "TextMeshPro/Mobile/Sprite",
    "Sprites/Default"
  ];

  public static List<TMP_SpriteAsset> Register(
    IEnumerable<TmpSpriteTextureGroup> groups,
    bool attachToAllExistingSpriteAssets)
  {
    TmpSettingsUtility.EnsureInstance();

    var assets = new List<TMP_SpriteAsset>();

    foreach (var group in groups) assets.Add(BuildAsset(group));

    AttachAssets(assets, attachToAllExistingSpriteAssets);

    return assets;
  }

  private static TMP_SpriteAsset BuildAsset(TmpSpriteTextureGroup group)
  {
    if (group.Texture == null)
      throw new InvalidOperationException("A sprite texture has been destroyed before registration.");

    var asset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();

    TmpSpriteTableAccessor.PrepareAsset(asset);

    asset.name = $"Modded TMP Sprites {Guid.NewGuid():N}";
    asset.hideFlags = HideFlags.DontSave;
    asset.spriteSheet = group.Texture;
    asset.material = CreateMaterial(group.Texture);

    var glyphTable = TmpSpriteTableAccessor.GetGlyphTable(asset);
    var characterTable = TmpSpriteTableAccessor.GetCharacterTable(asset);

    glyphTable.Clear();
    characterTable.Clear();

    uint glyphIndex = 0;

    foreach (var sprite in group.Sprites)
    {
      var glyphRect = new GlyphRect(
        Mathf.RoundToInt(sprite.GlyphRect.x),
        Mathf.RoundToInt(sprite.GlyphRect.y),
        Mathf.RoundToInt(sprite.GlyphRect.width),
        Mathf.RoundToInt(sprite.GlyphRect.height));

      var metrics = new GlyphMetrics(
        sprite.GlyphRect.width,
        sprite.GlyphRect.height,
        0f,
        sprite.GlyphRect.height,
        sprite.GlyphRect.width);

      var glyph = new TMP_SpriteGlyph
      {
        index = glyphIndex,
        glyphRect = glyphRect,
        metrics = metrics,
        scale = sprite.Scale,
        atlasIndex = 0
      };

      glyphTable.Add(glyph);

      var character = new TMP_SpriteCharacter(sprite.Unicode, glyph)
      {
        name = sprite.Name,
        scale = sprite.Scale,
        glyphIndex = glyphIndex
      };

      characterTable.Add(character);

      glyphIndex++;
    }

    TmpSpriteTableAccessor.MarkLookupTablesDirty(asset, true);
    asset.UpdateLookupTables();
    TmpSpriteTableAccessor.MarkLookupTablesDirty(asset, false);

    return asset;
  }

  private static Material CreateMaterial(Texture texture)
  {
    Shader shader = null;

    foreach (var shaderName in SpriteShaderNames)
    {
      shader = Shader.Find(shaderName);

      if (shader != null)
        break;
    }

    if (shader == null)
    {
      var defaultAsset = TMP_Settings.defaultSpriteAsset;

      if (defaultAsset != null && defaultAsset.material != null)
        shader = defaultAsset.material.shader;
    }

    if (shader == null)
      throw new InvalidOperationException("No suitable TMP sprite shader was found.");

    var material = new Material(shader)
    {
      name = $"Modded TMP Sprite Material {Guid.NewGuid():N}",
      hideFlags = HideFlags.DontSave,
      mainTexture = texture
    };

    return material;
  }

  private static void AttachAssets(IReadOnlyList<TMP_SpriteAsset> assets, bool attachToAllExistingSpriteAssets)
  {
    if (assets.Count == 0)
      return;

    TmpSettingsUtility.EnsureInstance();

    var defaultAsset = TMP_Settings.defaultSpriteAsset;

    if (defaultAsset == null)
    {
      var root = assets[0];

      for (var i = 1; i < assets.Count; i++) AddFallback(root, assets[i]);

      TmpSettingsUtility.SetField("m_defaultSpriteAsset", typeof(TMP_SpriteAsset), root);
    }
    else
    {
      foreach (var asset in assets) AddFallback(defaultAsset, asset);
    }

    if (attachToAllExistingSpriteAssets) AttachToExistingAssets(assets);
  }

  private static void AttachToExistingAssets(IReadOnlyList<TMP_SpriteAsset> assets)
  {
    var existingAssets = Resources.FindObjectsOfTypeAll<TMP_SpriteAsset>();

    foreach (var existing in existingAssets)
    {
      if (existing == null)
        continue;

      var isCreatedAsset = false;

      foreach (var created in assets)
        if (ReferenceEquals(existing, created))
        {
          isCreatedAsset = true;
          break;
        }

      if (isCreatedAsset)
        continue;

      foreach (var created in assets) AddFallback(existing, created);
    }
  }

  private static void AddFallback(TMP_SpriteAsset target, TMP_SpriteAsset fallback)
  {
    if (target == null || fallback == null || target == fallback)
      return;

    if (target.fallbackSpriteAssets == null)
      target.fallbackSpriteAssets = [];

    if (!target.fallbackSpriteAssets.Contains(fallback))
      target.fallbackSpriteAssets.Add(fallback);
  }
}

internal static class TmpSpriteTableAccessor
{
  private static readonly string[] VersionMemberNames =
  {
    "m_Version",
    "_version",
    "version",
    "m_AssetVersion",
    "m_SpriteAssetVersion"
  };

  private static readonly string[] DirtyFieldNames =
  {
    "m_IsSpriteAssetLookupTablesDirty",
    "m_IsLookupDirty",
    "m_IsSpriteAssetLookupDirty"
  };

  public static void PrepareAsset(TMP_SpriteAsset asset)
  {
    SetVersion(asset);

    EnsureListField<TMP_SpriteGlyph>(
      asset,
      new[] { "m_SpriteGlyphTable", "spriteGlyphTable" },
      new[] { "spriteGlyphTable" });

    EnsureListField<TMP_SpriteCharacter>(
      asset,
      new[] { "m_SpriteCharacterTable", "spriteCharacterTable" },
      new[] { "spriteCharacterTable" });

    MarkLookupTablesDirty(asset, false);
  }

  public static List<TMP_SpriteGlyph> GetGlyphTable(TMP_SpriteAsset asset)
  {
    return EnsureListField<TMP_SpriteGlyph>(
      asset,
      new[] { "m_SpriteGlyphTable", "spriteGlyphTable" },
      new[] { "spriteGlyphTable" });
  }

  public static List<TMP_SpriteCharacter> GetCharacterTable(TMP_SpriteAsset asset)
  {
    return EnsureListField<TMP_SpriteCharacter>(
      asset,
      new[] { "m_SpriteCharacterTable", "spriteCharacterTable" },
      new[] { "spriteCharacterTable" });
  }

  public static void MarkLookupTablesDirty(TMP_SpriteAsset asset, bool dirty)
  {
    var field = TmpReflectionUtility.FindField(typeof(TMP_SpriteAsset), DirtyFieldNames);

    if (field != null && field.FieldType == typeof(bool)) field.SetValue(asset, dirty);
  }

  private static List<T> EnsureListField<T>(
    TMP_SpriteAsset asset,
    string[] fieldNames,
    string[] propertyNames)
  {
    var field = TmpReflectionUtility.FindField(typeof(TMP_SpriteAsset), fieldNames);

    if (field == null)
      field = TmpReflectionUtility.FindField(typeof(TMP_SpriteAsset), typeof(List<T>));

    if (field != null)
    {
      var list = field.GetValue(asset) as List<T>;

      if (list == null)
      {
        list = new List<T>();
        field.SetValue(asset, list);
      }

      return list;
    }

    var property = TmpReflectionUtility.FindProperty(typeof(TMP_SpriteAsset), propertyNames);

    if (property != null)
    {
      if (property.CanRead)
      {
        var list = property.GetValue(asset) as List<T>;

        if (list != null)
          return list;
      }

      if (property.CanWrite)
      {
        var list = new List<T>();
        property.SetValue(asset, list);
        return list;
      }
    }

    throw new InvalidOperationException(
      $"Could not find TMP_SpriteAsset list member: {string.Join(", ", propertyNames)}");
  }

  private static void SetVersion(TMP_SpriteAsset asset)
  {
    var field = TmpReflectionUtility.FindField(typeof(TMP_SpriteAsset), VersionMemberNames);

    if (field != null && TryCreateVersionValue(field.FieldType, out var fieldValue))
    {
      field.SetValue(asset, fieldValue);
      return;
    }

    var property = TmpReflectionUtility.FindProperty(typeof(TMP_SpriteAsset), VersionMemberNames);

    if (property != null &&
        property.CanWrite &&
        TryCreateVersionValue(property.PropertyType, out var propertyValue))
      property.SetValue(asset, propertyValue);
  }

  private static bool TryCreateVersionValue(Type type, out object value)
  {
    value = null;

    if (type == null)
      return false;

    if (type == typeof(string))
    {
      value = "1.1.0";
      return true;
    }

    if (type == typeof(float))
    {
      value = 1.1f;
      return true;
    }

    if (type == typeof(double))
    {
      value = 1.1d;
      return true;
    }

    if (type == typeof(int))
    {
      value = 110;
      return true;
    }

    if (type == typeof(Version))
    {
      value = new Version(1, 1, 0);
      return true;
    }

    if (type.IsEnum)
    {
      value = CreateEnumVersionValue(type);
      return value != null;
    }

    return false;
  }

  private static object CreateEnumVersionValue(Type enumType)
  {
    string[] preferredNames =
    {
      "Version_1_1_0",
      "V1_1_0",
      "Version110",
      "Version_1_1",
      "Latest",
      "Current"
    };

    foreach (var preferredName in preferredNames)
      try
      {
        return Enum.Parse(enumType, preferredName, true);
      }
      catch
      {
        // Пробуем следующее имя значения перечисления.
      }

    foreach (var name in Enum.GetNames(enumType))
      if (name.IndexOf("1_1_0", StringComparison.OrdinalIgnoreCase) >= 0 ||
          name.IndexOf("110", StringComparison.OrdinalIgnoreCase) >= 0)
        try
        {
          return Enum.Parse(enumType, name, true);
        }
        catch
        {
          // Пробуем следующее подходящее имя значения перечисления.
        }

    var values = Enum.GetValues(enumType);

    if (values.Length == 0)
      return Enum.ToObject(enumType, 0);

    return values.GetValue(values.Length - 1);
  }
}

internal static class TmpSettingsUtility
{
  public static TMP_Settings EnsureInstance()
  {
    var settings = TMP_Settings.instance;

    if (settings == null)
      throw new InvalidOperationException(
        "TMP_Settings.instance is null. TextMeshPro settings must be loaded before registration.");

    return settings;
  }

  public static void SetField(string preferredFieldName, Type fieldType, object value)
  {
    var settings = EnsureInstance();

    var field = TmpReflectionUtility.FindField(typeof(TMP_Settings), preferredFieldName);

    if (field == null)
      field = TmpReflectionUtility.FindField(typeof(TMP_Settings), fieldType);

    if (field == null)
      throw new InvalidOperationException($"Field '{preferredFieldName}' was not found on TMP_Settings.");

    field.SetValue(settings, value);
  }
}

internal static class TmpReflectionUtility
{
  public static FieldInfo FindField(Type type, params string[] names)
  {
    var current = type;

    while (current != null)
    {
      foreach (var name in names)
      {
        if (string.IsNullOrEmpty(name))
          continue;

        var field = current.GetField(
          name,
          BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (field != null)
          return field;
      }

      current = current.BaseType;
    }

    return null;
  }

  public static FieldInfo FindField(Type type, Type fieldType)
  {
    var current = type;

    while (current != null)
    {
      var fields = current.GetFields(
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

      foreach (var field in fields)
        if (field.FieldType == fieldType)
          return field;

      current = current.BaseType;
    }

    return null;
  }

  public static PropertyInfo FindProperty(Type type, params string[] names)
  {
    var current = type;

    while (current != null)
    {
      foreach (var name in names)
      {
        if (string.IsNullOrEmpty(name))
          continue;

        var property = current.GetProperty(
          name,
          BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (property != null)
          return property;
      }

      current = current.BaseType;
    }

    return null;
  }

  public static MethodInfo FindInstanceMethod(Type type, string name, params Type[] parameterTypes)
  {
    var current = type;

    while (current != null)
    {
      var method = current.GetMethod(
        name,
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
        null,
        parameterTypes ?? Type.EmptyTypes,
        null);

      if (method != null)
        return method;

      current = current.BaseType;
    }

    return null;
  }

  public static MethodInfo FindStaticMethod(Type type, string name, params Type[] parameterTypes)
  {
    var current = type;

    while (current != null)
    {
      var method = current.GetMethod(
        name,
        BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
        null,
        parameterTypes ?? Type.EmptyTypes,
        null);

      if (method != null)
        return method;

      current = current.BaseType;
    }

    return null;
  }
}