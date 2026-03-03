using System;
using System.IO;

namespace ContentLib.Utils;

public static class FileUtils
{
  /// <summary>
  /// Очищает директорию, удаляя все файлы
  /// </summary>
  /// <param name="directoryPath">Путь к директории</param>
  /// <param name="deleteSubdirectories">Удалять ли поддиректории (true/false)</param>
  public static void ClearDirectory(string directoryPath, bool deleteSubdirectories = false)
  {
    if (!Directory.Exists(directoryPath))
      return;

    // Удаляем все файлы
    Array.ForEach(Directory.GetFiles(directoryPath), File.Delete);

    // Если нужно - удаляем поддиректории
    if (deleteSubdirectories)
    {
      Array.ForEach(Directory.GetDirectories(directoryPath), dir =>
        Directory.Delete(dir, recursive: true));
    }
  }

  /// <summary>
  /// Полностью удаляет директорию и создает заново
  /// </summary>
  public static void RecreateDirectory(string directoryPath)
  {
    if (Directory.Exists(directoryPath))
      Directory.Delete(directoryPath, recursive: true);

    Directory.CreateDirectory(directoryPath);
  }

  public static void DeleteFile(string path)
  {
    if (File.Exists(path)) File.Delete(path);
  }
}