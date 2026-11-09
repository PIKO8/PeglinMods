using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ContentLib.Utils;
using UnityEngine;

namespace ContentLib.Api;

public class AssetsLoader
{
  private readonly string _basePath;
  private readonly string _modName;
  private readonly Dictionary<string, Sprite> _sprites = new();

  public AssetsLoader(string path, string modName)
  {
    this._modName = modName;
    this._basePath = Path.GetFullPath(path); // Получаем абсолютный путь
    // Загружаем все спрайты из папки и подпапок
    LoadAllSpritesFromDirectory(_basePath);

    // ContentLib.Logger.LogInfo($"Sprites:");
    // Array.ForEach(_sprites.Keys.ToArray(), x => ContentLib.Logger.LogInfo($"- {x}"));
  }

  public Sprite GetSprite(string key)
  {
    if (_sprites.TryGetValue(key, out var sprite)) return sprite;
    Debug.LogError($"[{_modName}] Sprite not found: {key}");
    return null;
  }

  public void LoadAllSpritesFromDirectory(string directoryPath)
  {
    // Обрабатываем все PNG файлы в текущей директории и поддиректориях
    foreach (string filePath in Directory.GetFiles(directoryPath, "*.png", SearchOption.AllDirectories))
    {
      LoadSpriteFromFile(filePath);
    }
  }

  public void LoadSpriteFromFile(string filePath)
  {
    // Создаем относительный путь вручную
    string relativePath = filePath.Substring(_basePath.Length)
      .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    // Убираем расширение файла
    string key = relativePath.Substring(0, relativePath.Length - Path.GetExtension(relativePath).Length);

    // Заменяем обратные слеши на прямые (для единообразия)
    key = key.Replace('\\', '/');

    Sprite sprite = SpriteUtils.LoadSpriteFromFile(filePath);
    _sprites.Add(key, sprite);
  }

  public void LoadSprite(string relativePath)
  {
    // Заменяем прямые слеши на системные разделители
    string systemPath = relativePath.Replace('/', Path.DirectorySeparatorChar);
    string fullPath = Path.Combine(_basePath, systemPath + ".png");

    if (!File.Exists(fullPath))
    {
      throw new FileNotFoundException($"[{_modName}] Sprite file not found: {fullPath}");
    }

    Sprite sprite = SpriteUtils.LoadSpriteFromFile(fullPath);
    _sprites.Add(relativePath, sprite);
  }
}