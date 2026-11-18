using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

using ContentLib.Api.Text;

namespace ContentLib.Internal.Text;
#nullable disable // TODO remove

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
