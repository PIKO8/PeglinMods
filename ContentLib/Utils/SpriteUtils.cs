using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using BepInEx.Logging;
using UnityEngine;

namespace ContentLib.Utils;

[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public static class SpriteUtils
{
  public static Texture2D? LoadTexture(string filePath)
  {
    if (!File.Exists(filePath))
    {
      Debug.LogError($"File not found: {filePath}");
      return null;
    }

    // Load bytes and create texture without mipmaps
    byte[] fileData = File.ReadAllBytes(filePath);
    Texture2D texture = new Texture2D(2, 2, TextureFormat.ARGB32, false);

    if (!texture.LoadImage(fileData))
    {
      Debug.LogError($"Failed to load texture: {filePath}");
      return null;
    }

    // Apply pixel settings
    texture.filterMode = FilterMode.Point;
    texture.wrapMode = TextureWrapMode.Clamp;
    texture.anisoLevel = 0;

    // Auto check size
    Debug.Log($"Load texture: '{filePath}', {texture.width}x{texture.height} | Format: {texture.format}");
    return texture;
  }

  public static Sprite? CreateSprite(Texture2D texture, float pixelsPerUnit = 16f, Vector2? customPivot = null)
  {
    if (texture == null) return null;

    // Auto calculate pivot
    Vector2 pivot;
    if (customPivot.HasValue)
    { 
      // Custom pivot
      pivot = customPivot.Value;
    }
    else
    {
      // Auto pivot by center
      pivot = new Vector2(0.5f, 0.5f);
    }

    // Create sprite with universal parameters
    return Sprite.Create(
      texture,
      new Rect(0, 0, texture.width, texture.height),
      pivot,
      pixelsPerUnit,
      0,
      SpriteMeshType.Tight,
      Vector4.zero
    );
  }

  public static Sprite? LoadSpriteFromFile(string filePath, float pixelsPerUnit = 16f, Vector2? pivot = null)
  {
    Texture2D? texture = LoadTexture(filePath);
    return texture != null ? CreateSprite(texture, pixelsPerUnit, pivot) : null;
  }

  // Overload for convenience (if you need to specify the pivot in pixels)
  public static Sprite? LoadSpriteFromFile(string filePath, float pixelsPerUnit, Vector2 pixelPivot)
  {
    Texture2D? texture = LoadTexture(filePath);
    if (texture == null) return null;

    // Convert pixel pivot to relative coordinates
    Vector2 relativePivot = new Vector2(
      pixelPivot.x / texture.width,
      pixelPivot.y / texture.height
    );

    return CreateSprite(texture, pixelsPerUnit, relativePivot);
  }

  public static string? SaveSpriteAsPng(Sprite sprite, string saveDirectory, string fileName, bool log = true,
    ManualLogSource? logger = null)
  {
    logger ??= ContentLib.Logger;
    if (sprite == null)
    {
      logger.LogError($"Sprite is null! For {saveDirectory}/{fileName}");
      return null;
    }

    try
    {
      // Create a temporary texture with Readable = true
      Texture2D originalTexture = sprite.texture;
      RenderTexture renderTex = RenderTexture.GetTemporary(
        originalTexture.width,
        originalTexture.height,
        0,
        RenderTextureFormat.Default,
        RenderTextureReadWrite.Linear
      );

      Graphics.Blit(originalTexture, renderTex);
      RenderTexture previous = RenderTexture.active;
      RenderTexture.active = renderTex;

      Texture2D readableTexture = new Texture2D(originalTexture.width, originalTexture.height);
      readableTexture.ReadPixels(new Rect(0, 0, renderTex.width, renderTex.height), 0, 0);
      readableTexture.Apply();

      RenderTexture.active = previous;
      RenderTexture.ReleaseTemporary(renderTex);

      // Crop by sprite
      Rect rect = sprite.rect;
      Texture2D croppedTexture = new Texture2D((int)rect.width, (int)rect.height);
      Color[] pixels = readableTexture.GetPixels(
        (int)rect.x,
        (int)rect.y,
        (int)rect.width,
        (int)rect.height
      );
      croppedTexture.SetPixels(pixels);
      croppedTexture.Apply();

      // Save
      byte[] pngBytes = croppedTexture.EncodeToPNG();
      Object.Destroy(readableTexture);
      Object.Destroy(croppedTexture);

      if (!Directory.Exists(saveDirectory))
        Directory.CreateDirectory(saveDirectory);

      string fullPath = Path.Combine(saveDirectory, fileName + ".png");
      File.WriteAllBytes(fullPath, pngBytes);

      if (log) logger.LogInfo($"Saved to: {fullPath}");
      return fullPath;
    }
    catch (System.Exception ex)
    {
      logger.LogError($"Failed to save sprite: {ex.Message}");
      return null;
    }
  }

  public static Texture2D ExtractSpriteTexture(Texture2D source, float x, float y, float width, float height)
  {
    // Rounding to the nearest integer
    int startX = Mathf.FloorToInt(x);
    int startY = Mathf.FloorToInt(y);
    int spriteWidth = Mathf.CeilToInt(width);
    int spriteHeight = Mathf.CeilToInt(height);

    // Ensure coordinates are within bounds
    startX = Mathf.Clamp(startX, 0, source.width - 1);
    startY = Mathf.Clamp(startY, 0, source.height - 1);
    spriteWidth = Mathf.Clamp(spriteWidth, 1, source.width - startX);
    spriteHeight = Mathf.Clamp(spriteHeight, 1, source.height - startY);
    
    // Create new texture
    Color[] pixels = source.GetPixels(startX, startY, spriteWidth, spriteHeight);
    Texture2D result = new Texture2D(spriteWidth, spriteHeight, TextureFormat.ARGB32, false);
    result.SetPixels(pixels);
    result.Apply();
    return result;
  }
  public static string GetSpriteInfo(Sprite sprite)
  {
    if (sprite == null) return "Sprite is null!";

    var sb = new StringBuilder();
    
    // Basic sprite parameters
    sb.AppendLine($"=== SPRITE SETTINGS ===");
    sb.AppendLine($"Name: {sprite.name}");
    sb.AppendLine($"Pixels Per Unit: {sprite.pixelsPerUnit}");
    sb.AppendLine($"Pivot: {sprite.pivot}");
    sb.AppendLine($"Rect: {sprite.rect}");
    sb.AppendLine($"Border: {sprite.border}");
    sb.AppendLine($"TextureRect: {sprite.textureRect}");
    sb.AppendLine($"UV: {GetArrayString(sprite.uv)}");

    // Texture settings
    if (sprite.texture != null)
    {
      sb.AppendLine("\n=== TEXTURE SETTINGS ===");
      sb.AppendLine($"Name: {sprite.texture.name}");
      sb.AppendLine($"Size: {sprite.texture.width}x{sprite.texture.height}");
      sb.AppendLine($"Format: {sprite.texture.format}");
      sb.AppendLine($"Filter Mode: {sprite.texture.filterMode}");
      sb.AppendLine($"Wrap Mode: {sprite.texture.wrapMode}");
      sb.AppendLine($"Mipmap Count: {sprite.texture.mipmapCount}");
      sb.AppendLine($"Aniso Level: {sprite.texture.anisoLevel}");
    }
    else
    {
      sb.AppendLine("\nTexture is missing!");
    }

    return sb.ToString();
  }

  private static string GetArrayString(Vector2[]? array)
  {
    return array == null 
      ? "null" 
      : string.Join(", ", System.Array.ConvertAll(array, v => $"({v.x:F3},{v.y:F3})"));
  }
}