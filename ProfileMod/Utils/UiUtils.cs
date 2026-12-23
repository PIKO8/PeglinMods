using System;
using System.IO;
using BepInEx;
using TMPro;
using UnityEngine;

namespace ProfileMod.Utils;

public static class UiUtils
{
  public static TMP_FontAsset? GetFont() => TMP_Settings.defaultFontAsset;

  private static readonly Lazy<TMP_FontAsset?> ListFont = new(LoadListFont);
  internal static TMP_FontAsset? ModListFont => ListFont.Value;

  private static TMP_FontAsset? LoadListFont()
  {
    try
    {
      // Unity's Font constructor requires a file path for a custom TTF.
      var directory = Directory.CreateDirectory(Path.Combine(Paths.CachePath, "ProfileMod"));
      string Extract(string name)
      {
        var path = Path.Combine(directory.FullName, name);
        using var resource = typeof(UiUtils).Assembly.GetManifestResourceStream("ProfileMod.Resources." + name)
          ?? throw new FileNotFoundException(name);
        if (!File.Exists(path) || new FileInfo(path).Length != resource.Length)
        {
          using var file = File.Create(path);
          resource.CopyTo(file);
        }
        return path;
      }

      Extract("LiberationSans - OFL.txt");
      var source = new Font(Extract("LiberationSans.ttf"));
      return TMP_FontAsset.CreateFontAsset(source);
    }
    catch (Exception ex)
    {
      ProfileModPlugin.Logger.LogWarning($"Using the game font for the mod list. {ex.Message}");
      return null;
    }
  }
}
