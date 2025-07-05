using System;
using System.Collections.Generic;
using ContentLib.Custom;
using HarmonyLib;
using I2.Loc;

namespace ContentLib.Patches;

[HarmonyPatch(typeof(LocalizationManager))]
public static class LocalizationManagerPatch
{
  private static LanguageSourceData LanguageSource { get; }
  
  private static bool _isInitialized = false;
  
  static LocalizationManagerPatch()
  {
    LanguageSource = new LanguageSourceData();
    LanguageSource.AddLanguage("English","en");
    LanguageSource.AddLanguage("Dev Notes", "");
    LanguageSource.AddLanguage("Français", "fr");
    LanguageSource.AddLanguage("Español", "es");
    LanguageSource.AddLanguage("Deutsch", "de");
    LanguageSource.AddLanguage("Nederlands", "nl");
    LanguageSource.AddLanguage("Italiano", "it");
    LanguageSource.AddLanguage("Português do Brasil", "pt-BR");
    LanguageSource.AddLanguage("Русский","ru");
    LanguageSource.AddLanguage("简体中文","zh-CN");
    LanguageSource.AddLanguage("繁體中文","zh-TW");
    LanguageSource.AddLanguage("日本語","ja");
    LanguageSource.AddLanguage("한국어","ko");
    LanguageSource.AddLanguage("Svenska","sv");
    LanguageSource.AddLanguage("Polski","pl");
    LanguageSource.AddLanguage("Türkçe","tr");
    LanguageSource.AddLanguage("Slovenčina","sk");
    LanguageSource.AddLanguage("Українська","ua");
  }

  internal static void AddCustomRelics(CustomRelic[] relics)
  {
    foreach (var relic in relics)
    {
      if (relic.LocalizedDescriptions.Count > 0)
      {
        AddTerm(relic.DescKey, relic.LocalizedDescriptions);
      }
      if (relic.LocalizedNames.Count > 0)
      {
        AddTerm(relic.NameKey, relic.LocalizedNames);
      }
    }
  }

  internal static void AddTerm(string key, Dictionary<Lang, string> terms)
  {
    var term = LanguageSource.AddTerm(key, eTermType.Text);
    foreach (var entry in terms)
    {
      SetTermTranslation(LanguageSource, term, entry.Key, entry.Value);
    } 
  }

  private static void SetTermTranslation(LanguageSourceData source, TermData term, Lang language, string text)
  {
    int languageIndex = source.GetLanguageIndex(language.Code, true, false);
    if (languageIndex != -1)
    {
      term.Languages[languageIndex] = text;
    }
    else
    {
      ContentLib.Logger.LogWarning($"[LocalizationManagerPatch] Language '{language.Code}'({language.Name}) not found in source!");
    }
  }
  
  private static void LocalizationManagerAddSource(LanguageSourceData source)
  {
    Type type = typeof(LocalizationManager);
    var method = type.GetMethod("AddSource", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
    if (method != null) method.Invoke(null, [source]);
    else throw new ("Failed find AddSource method in LocalizationManager");
  }
  
  [HarmonyPostfix]
  [HarmonyPatch("InitializeIfNeeded")]
  static void InitializeIfNeededPostfix(string ___mCurrentLanguage)
  {
    if (!string.IsNullOrEmpty(___mCurrentLanguage) && LocalizationManager.Sources.Count != 0 && _isInitialized)
      return;
    _isInitialized = true;
    
    LocalizationManagerAddSource(LanguageSource);
    ContentLib.Logger.LogInfo("LocalizationManager initialized");
  }
}

// Name: 'English', Code: 'en'
// Name: 'Dev Notes', Code: ''
// Name: 'Français', Code: 'fr'
// Name: 'Español', Code: 'es'
// Name: 'Deutsch', Code: 'de'
// Name: 'Nederlands', Code: 'nl'
// Name: 'Italiano', Code: 'it'
// Name: 'Português do Brasil', Code: 'pt-BR'
// Name: 'Русский', Code: 'ru'
// Name: '简体中文', Code: 'zh-CN'
// Name: '繁體中文', Code: 'zh-TW'
// Name: '日本語', Code: 'ja'
// Name: '한국어', Code: 'ko'
// Name: 'Svenska', Code: 'sv'
// Name: 'Polski', Code: 'pl'
// Name: 'Türkçe', Code: 'tr'
// Name: 'Slovenčina', Code: 'sk'
// Name: 'Українська', Code: 'ua'