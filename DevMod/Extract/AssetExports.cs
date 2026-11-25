using System;
using System.IO;
using System.Linq;
using Battle.Attacks;
using Battle.StatusEffects;
using ClassSystem;
using ContentLib.Utils;
using DevMod.Utils;
using I2.Loc;
using Relics;
using TMPro;
using UnityEngine;

namespace DevMod.Extract;

internal static class AssetExports
{
  internal static void OrbComponents(DeckManager deckManager) =>
    ComponentExporter.ExportComponentsToFiles(deckManager.OrbPool.AvailableOrbs,
      Path.Combine(DevMod.ExtractFolder, "OrbComponents"));

  internal static void TmpStyles()
  {
    var styles = ScriptableObjectFinder.FindAllScriptableObjects<TMP_StyleSheet>();
    if (styles.Count != 1)
      throw new InvalidOperationException($"Expected one loaded TMP style sheet, found {styles.Count}.");

    Directory.CreateDirectory(DevMod.ExtractFolder);
    var style = styles[0];
    var path = Path.Combine(DevMod.ExtractFolder, "TMP_Styles.txt");
    using var writer = new StreamWriter(path);
    writer.WriteLine($"Style Sheet: {style.name}");
    writer.WriteLine($"Generated at: {DateTime.Now}");
    foreach (var entry in StyleSheetReflector.GetStyles(style))
    {
      writer.WriteLine();
      writer.WriteLine($"Style Name: {entry.name}");
      writer.WriteLine($"Hash Code: {entry.hashCode}");
      writer.WriteLine($"Opening Definition: {entry.styleOpeningDefinition}");
      writer.WriteLine($"Closing Definition: {entry.styleClosingDefinition}");
    }

    DevMod.Logger.LogInfo($"Styles information saved to: {path}");
  }

  internal static void TmpSpriteSheets()
  {
    foreach (var asset in ScriptableObjectFinder.FindAllScriptableObjects<TMP_SpriteAsset>())
      ExportSpriteSheetInfo(asset, Path.Combine(DevMod.ExtractFolder, "SpriteSheets", asset.name));
  }

  internal static void StatusEffects(bool log = false)
  {
    var saveDir = Path.Combine(DevMod.ExtractFolder, "StatusEffects");
    var spritesDir = Path.Combine(saveDir, "Sprites");
    FileUtils.RecreateDirectory(spritesDir);
    Directory.CreateDirectory(spritesDir);
    var list = ScriptableObjectFinder.FindAllScriptableObjects<StatusEffectData>();
    foreach (var data in list)
    {
      var strings = FieldUtils.GetFieldsOfTypeAsDictionary<string>(data);
      if (strings.Count > 0)
      {
        var filePath = Path.Combine(saveDir, $"{data.name} - {LocalizationManager.CurrentLanguage}.txt");
        FileUtils.DeleteFile(filePath);
        using var writer = new StreamWriter(filePath);
        writer.WriteLine($"Current Language: {LocalizationManager.CurrentLanguage}");
        foreach (var pair in strings)
        {
          var locKey = pair.Value;
          var translationName = LocalizationManager.GetTranslation($"Statuses/{locKey}_name");
          var translationDesc = LocalizationManager.GetTranslation($"Statuses/{locKey}_desc");
          if (!string.IsNullOrEmpty(translationName))
          {
            writer.WriteLine($"{pair.Key} = {locKey}. Translate Name: {translationName}. Desc: {translationDesc}");
            continue;
          }

          writer.WriteLine($"{pair.Key} = {locKey}");
        }
      }

      var sprites = FieldUtils.GetFieldsOfTypeAsDictionary<Sprite>(data);
      if (sprites.Count > 0)
      {
        foreach (var pair in sprites)
        {
          SpriteUtils.SaveSpriteAsPng(pair.Value, spritesDir, pair.Key, log, DevMod.Logger);
        }
      }
    }
  }

  private static void ExportSpriteSheetInfo(TMP_SpriteAsset spriteAsset, string exportDir)
  {
    if (spriteAsset == null || spriteAsset.spriteSheet == null)
    {
      DevMod.Logger.LogError("The sprite asset or its sprite sheet is missing.");
      return;
    }

    string spritesDir = Path.Combine(exportDir, "Sprites");
    FileUtils.RecreateDirectory(exportDir);
    FileUtils.RecreateDirectory(spritesDir);

    string infoFilePath = Path.Combine(exportDir,
      $"SpriteSheet_Info_{spriteAsset.name}.txt");
    FileUtils.DeleteFile(infoFilePath);

    try
    {
      using (StreamWriter writer = new StreamWriter(infoFilePath))
      {
        writer.WriteLine($"Sprite Asset: {spriteAsset.name}");
        writer.WriteLine($"Texture Size: {spriteAsset.spriteSheet.width}x{spriteAsset.spriteSheet.height}");
        writer.WriteLine($"Generated at: {DateTime.Now}");
        writer.WriteLine(new string('=', 50));
        writer.WriteLine();

        if (spriteAsset.spriteCharacterTable.Count <= 0)
        {
          DevMod.Logger.LogWarning($"Sprite Asset '{spriteAsset.name}' is empty");
        }
        else
        {
          for (int i = 0; i < spriteAsset.spriteCharacterTable.Count; i++)
          {
            TMP_SpriteCharacter character = spriteAsset.spriteCharacterTable[i];
            if (character == null) continue;

            writer.WriteLine($"Sprite Index: {i}");
            writer.WriteLine($"Name: {character.name}");
            writer.WriteLine($"Unicode: U+{character.unicode:X4}");
            writer.WriteLine(new string('-', 30));

            try
            {
              TMP_SpriteGlyph glyph = (TMP_SpriteGlyph)character.glyph;
              SpriteUtils.SaveSpriteAsPng(glyph.sprite, spritesDir, character.name, false, DevMod.Logger);
            }
            catch (Exception ex)
            {
              DevMod.Logger.LogError($"Error saving sprite {character.name}: {ex.Message}");
            }
          }
        }
      }

      DevMod.Logger.LogInfo($"Sprite information saved to {infoFilePath}");
    }
    catch (Exception ex)
    {
      DevMod.Logger.LogError($"Could not write sprite information: {ex.Message}");
    }
  }

  internal static void OrbSprites(DeckManager deckManager)
  {
    string saveDir = Path.Combine(DevMod.ExtractFolder, "Orbs");
    FileUtils.RecreateDirectory(saveDir);
    foreach (var orbPrefab in deckManager.OrbPool.AvailableOrbs)
    {
      PachinkoBall pachinkoBall = orbPrefab.GetComponent<PachinkoBall>();
      Attack attack = orbPrefab.GetComponent<Attack>();
      if (pachinkoBall == null)
      {
        DevMod.Logger.LogWarning($"Orb {orbPrefab} has no PachinkoBall.");
      }

      if (attack == null)
      {
        DevMod.Logger.LogWarning($"Orb {orbPrefab} has no Attack.");
      }

      if (pachinkoBall != null && attack != null)
      {
        SpriteUtils.SaveSpriteAsPng(pachinkoBall.sprite, saveDir, orbPrefab.name, false,
          DevMod.Logger);
      }
    }
  }

  internal static void RelicSprites(RelicSet relics, bool log = false)
  {
    if (relics == null)
    {
      DevMod.Logger.LogError("relics is null");
      return;
    }

    string saveDir = Path.Combine(DevMod.ExtractFolder, "Images", "Relics");
    string saveEffectDir = Path.Combine(DevMod.ExtractFolder, "Images", "RelicEffects");
    FileUtils.RecreateDirectory(saveDir);
    FileUtils.RecreateDirectory(saveEffectDir);

    foreach (Relic relic in relics.relics)
    {
      SpriteUtils.SaveSpriteAsPng(relic.sprite, saveDir, relic.name, log, DevMod.Logger);
      SpriteUtils.SaveSpriteAsPng(relic.sprite, saveEffectDir, relic.effect.ToString().ToLower(), log, DevMod.Logger);
    }
  }

  internal static void LogFirstRelicSprite(RelicSet relics)
  {
    if (relics == null || relics.relics.Count == 0)
    {
      DevMod.Logger.LogWarning("No relics to get sprite info.");
      return;
    }

    Relic first = relics.relics.First();
    string info = SpriteUtils.GetSpriteInfo(first.sprite);
    DevMod.Logger.LogInfo(info);
  }

  internal static void Classes()
  {
    var classes = ScriptableObjectFinder.FindAllScriptableObjects<ClassInfo>();
    if (classes == null || classes.Count == 0)
    {
      DevMod.Logger.LogWarning("No classes are loaded.");
      return;
    }

    string baseDir = Path.Combine(DevMod.ExtractFolder, "Images", "Classes");
    FileUtils.RecreateDirectory(baseDir);

    foreach (var classInfo in classes)
    {
      DevMod.Logger.LogInfo($"Class: {classInfo.characterClass}");
      DevMod.Logger.LogInfo($"  - Starts unlocked: {classInfo.startsUnlocked}");
      DevMod.Logger.LogInfo($"  - Unlock achievement ID: {classInfo.unlockAchievementId}");
      DevMod.Logger.LogInfo($"  - Unlocked: {classInfo.ClassUnlocked()}");
      DevMod.Logger.LogInfo($"  - Name localization key: {classInfo.classNameLocKey}");
      DevMod.Logger.LogInfo($"  - Description localization key: {classInfo.classDescriptionLocKey}");

      string classDir = Path.Combine(baseDir, classInfo.characterClass.ToString());
      Directory.CreateDirectory(classDir);

      SaveSpriteIfNotNull(classInfo.classSprite, classDir, "classSprite");
      SaveSpriteIfNotNull(classInfo.classRelicIcon, classDir, "classRelicIcon");
      SaveSpriteIfNotNull(classInfo.nameScrollImage, classDir, "nameScrollImage");
      SaveSpriteIfNotNull(classInfo.lockedSprite, classDir, "lockedSprite");
      SaveSpriteIfNotNull(classInfo.tabSprite, classDir, "tabSprite");

      DevMod.Logger.LogInfo($"Sprites for '{classInfo.characterClass}' saved to {classDir}");
    }
  }

  private static void SaveSpriteIfNotNull(Sprite sprite, string dir, string name)
  {
    if (sprite != null)
    {
      SpriteUtils.SaveSpriteAsPng(sprite, dir, name, false, DevMod.Logger);
    }
    else
    {
      DevMod.Logger.LogInfo($"  - Sprite '{name}' is missing.");
    }
  }
}
