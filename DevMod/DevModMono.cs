using System;
using System.IO;
using Battle.Attacks;
using Battle.StatusEffects;
using ContentLib.Api;
using ContentLib.Utils;
using DevMod.Patches;
using DevMod.Utils;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace DevMod;

public class DevModMono : MonoBehaviour
{
  public static DevModMono Instance => DevMod.Mono;

  public static bool IsTooltipDebug { get; private set; } = false;

  public void Update()
  {
    if (Input.GetKeyDown(KeyCode.H))
    {
      LoadoutIconPatch.UnlockSelected();
    }

    if (Input.GetKeyDown(KeyCode.J))
    {
      LoadoutIconPatch.LockSelected();
    }

    if (Input.GetKeyDown(KeyCode.K))
    {
      IsTooltipDebug = !IsTooltipDebug;
      DevMod.Logger.LogInfo("IsDebug: " + IsTooltipDebug);
    }

    if (Input.GetKeyDown(KeyCode.L))
    {
      var deckManager = ContentApi.DeckManager;
      if (deckManager != null)
      {
        ComponentExporter.ExportComponentsToFiles(deckManager.OrbPool.AvailableOrbs,
          Path.Combine(DevMod.ExtractFolder, "OrbComponents"));
      }
      else
      {
        DevMod.Logger.LogError("DeckManager is null");
      }
    }

    if (Input.GetKeyDown(KeyCode.O))
    {
      OrbsSaves(false);
    }

    if (Input.GetKeyDown(KeyCode.P))
    {
      StatusEffectSaves();
    }

    // if (Input.GetKeyDown(KeyCode.N))
    // {
    //   var stunnedName = LocalizationManager.GetTranslation("stunned_name");
    //   var stunnedDesc = LocalizationManager.GetTranslation("stunned_desc");
    //   DevMod.Logger.LogInfo($"Stunned: {stunnedName}. {stunnedDesc}");
    //   var finesseName = LocalizationManager.GetTranslation("finesse_name");
    //   var finesseDesc = LocalizationManager.GetTranslation("finesse_desc");
    //   DevMod.Logger.LogInfo($"Finesse: {finesseName}. {finesseDesc}");
    // }


    if (Input.GetKeyDown(KeyCode.N))
    {
      var styles = ScriptableObjectFinder.FindAllScriptableObjects<TMP_StyleSheet>();
      if (styles.Count == 1)
      {
        string filePath = Path.Combine(DevMod.ExtractFolder, "TMP_Styles.txt");
        FileUtils.DeleteFile(filePath);
        TMP_StyleSheet style = styles[0];
        using (StreamWriter writer = new StreamWriter(filePath))
        {
          writer.WriteLine($"Style Sheet: {style.name}");
          writer.WriteLine($"Generated at: {DateTime.Now}");
          writer.WriteLine("==================================");
          writer.WriteLine();

          var inners = StyleSheetReflector.GetStyles(style);
          foreach (var inner in inners)
          {
            writer.WriteLine($"Style Name: {inner.name}");
            writer.WriteLine($"Hash Code: {inner.hashCode}");
            writer.WriteLine($"Opening Definition: {inner.styleOpeningDefinition}");
            writer.WriteLine($"Closing Definition: {inner.styleClosingDefinition}");

            // writer.WriteLine("Opening Tag Array:");
            // writer.WriteLine(string.Join(" ", inner.styleOpeningTagArray));
            //
            // writer.WriteLine("Closing Tag Array:");
            // writer.WriteLine(string.Join(" ", inner.styleClosingTagArray));

            writer.WriteLine();
            writer.WriteLine("-------------------------------");
            writer.WriteLine();
          }
        }

        DevMod.Logger.LogInfo($"Styles information saved to: {filePath}");
      }
      else
      {
        throw new Exception("styles.Count != 1");
      }
    }

    if (Input.GetKeyDown(KeyCode.Keypad0))
    {
      var spriteAssets = ScriptableObjectFinder.FindAllScriptableObjects<TMP_SpriteAsset>();
      foreach (var asset in spriteAssets)
      {
        ExportSpriteSheetInfo(asset, Path.Combine(DevMod.ExtractFolder, "SpriteSheets", asset.name));
      }
    }
  }


  private void StatusEffectSaves(bool log = false)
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

  private void ExportSpriteSheetInfo(TMP_SpriteAsset spriteAsset, string exportDir)
  {
    if (spriteAsset == null || spriteAsset.spriteSheet == null)
    {
      DevMod.Logger.LogError("SpriteAsset или spriteSheet не найден!");
      return;
    }

    // Создаем директории
    string spritesDir = Path.Combine(exportDir, "Sprites");
    FileUtils.RecreateDirectory(exportDir);
    FileUtils.RecreateDirectory(spritesDir);

    // Путь для текстового файла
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
            
            // Сохраняем изображение спрайта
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

      DevMod.Logger.LogInfo($"Информация о спрайтах сохранена в: {infoFilePath}");
    }
    catch (Exception ex)
    {
      DevMod.Logger.LogError($"Ошибка при создании файла информации: {ex.Message}");
    }
  }

  private void OrbsSaves(bool log = false)
  {
    string saveDir = Path.Combine(DevMod.ExtractFolder, "Orbs");
    FileUtils.RecreateDirectory(saveDir);
    foreach (var orbPrefab in ContentApi.DeckManager.OrbPool.AvailableOrbs)
    {
      PachinkoBall pachinkoBall = orbPrefab.GetComponent<PachinkoBall>();
      Attack attack = orbPrefab.GetComponent<Attack>();
      if (pachinkoBall == null)
      {
        DevMod.Logger.LogWarning($"Объект {orbPrefab} не имеет PachinkoBall");
      }

      if (attack == null)
      {
        DevMod.Logger.LogWarning($"Объект {orbPrefab} не имеет Attack");
      }

      if (pachinkoBall != null && attack != null)
      {
        SpriteUtils.SaveSpriteAsPng(pachinkoBall.sprite, saveDir, /*attack.locNameString*/orbPrefab.name, log,
          DevMod.Logger);
      }
    }
  }
}