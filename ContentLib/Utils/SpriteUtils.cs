using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using BepInEx.Logging;
using UnityEngine;

namespace ContentLib.Api;

[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public static class SpriteUtils
{
  public static Texture2D LoadTexture(string filePath)
  {
    if (!File.Exists(filePath))
    {
      Debug.LogError($"Файл не найден: {filePath}");
      return null;
    }

    // Загружаем байты и создаем текстуру без мипмапов
    byte[] fileData = File.ReadAllBytes(filePath);
    Texture2D texture = new Texture2D(2, 2, TextureFormat.ARGB32, false);

    if (!texture.LoadImage(fileData))
    {
      Debug.LogError("Не удалось загрузить текстуру!");
      return null;
    }

    // Применяем пиксельные настройки
    texture.filterMode = FilterMode.Point;
    texture.wrapMode = TextureWrapMode.Clamp;
    texture.anisoLevel = 0;

    // Автоматическая проверка размера
    Debug.Log($"Загружена текстура: '{filePath}', {texture.width}x{texture.height} | Формат: {texture.format}");
    return texture;
  }

  public static Sprite CreateSprite(Texture2D texture, float pixelsPerUnit = 16f, Vector2? customPivot = null)
  {
    if (texture == null) return null;

    // Автоматический расчет пивота
    Vector2 pivot;
    if (customPivot.HasValue)
    {
      // Пользовательский пивот
      pivot = customPivot.Value;
    }
    else
    {
      // Авто-пивот по центру (подходит для большинства случаев)
      pivot = new Vector2(0.5f, 0.5f);
    }

    // Создание спрайта с универсальными параметрами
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

  public static Sprite LoadSpriteFromFile(string filePath, float pixelsPerUnit = 16f, Vector2? pivot = null)
  {
    Texture2D texture = LoadTexture(filePath);
    return texture != null ? CreateSprite(texture, pixelsPerUnit, pivot) : null;
  }

  // Перегрузка для удобства (если нужно указать пивот в пикселях)
  public static Sprite LoadSpriteFromFile(string filePath, float pixelsPerUnit, Vector2 pixelPivot)
  {
    Texture2D texture = LoadTexture(filePath);
    if (texture == null) return null;

    // Конвертация пиксельного пивота в относительные координаты
    Vector2 relativePivot = new Vector2(
      pixelPivot.x / texture.width,
      pixelPivot.y / texture.height
    );

    return CreateSprite(texture, pixelsPerUnit, relativePivot);
  }

  public static string SaveSpriteAsPng(Sprite sprite, string saveDirectory, string fileName, bool log = true,
    ManualLogSource logger = null)
  {
    logger ??= ContentLib.Logger;
    if (sprite == null)
    {
      Debug.LogError("Sprite is null!");
      return null;
    }

    try
    {
      // Создаём временную текстуру с Readable = true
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

      // Обрезаем по спрайту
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

      // Сохраняем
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
    // Приводим координаты к целочисленным
    int startX = Mathf.FloorToInt(x);
    int startY = Mathf.FloorToInt(y);
    int spriteWidth = Mathf.CeilToInt(width);
    int spriteHeight = Mathf.CeilToInt(height);

    // Убеждаемся, что координаты не выходят за границы
    startX = Mathf.Clamp(startX, 0, source.width - 1);
    startY = Mathf.Clamp(startY, 0, source.height - 1);
    spriteWidth = Mathf.Clamp(spriteWidth, 1, source.width - startX);
    spriteHeight = Mathf.Clamp(spriteHeight, 1, source.height - startY);

    // Создаем новую текстуру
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

    // Основные параметры спрайта
    sb.AppendLine($"=== SPRITE SETTINGS ===");
    sb.AppendLine($"Name: {sprite.name}");
    sb.AppendLine($"Pixels Per Unit: {sprite.pixelsPerUnit}");
    sb.AppendLine($"Pivot: {sprite.pivot}");
    sb.AppendLine($"Rect: {sprite.rect}");
    sb.AppendLine($"Border: {sprite.border}");
    sb.AppendLine($"TextureRect: {sprite.textureRect}");
    sb.AppendLine($"UV: {GetArrayString(sprite.uv)}");

    // Параметры текстуры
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

  private static string GetArrayString(Vector2[] array)
  {
    return array == null 
      ? "null" 
      : string.Join(", ", System.Array.ConvertAll(array, v => $"({v.x:F3},{v.y:F3})"));
  }
}