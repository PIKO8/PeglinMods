using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using ContentLib.Api;
using ContentLib.Custom;
using HarmonyLib;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using TestLibMod.Index;
using TestLibMod.Relic;
using UnityEngine;

namespace TestLibMod;

[BepInPlugin(TestLibMod.PLUGIN_GUID, TestLibMod.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
[BepInDependency("ru.piko.peglin.morestatuseffects", BepInDependency.DependencyFlags.SoftDependency)]
public class TestLibMod : BaseUnityPlugin, IContentPlugin
{
  public const string PLUGIN_GUID = "ru.piko.peglin.testlibmod";
  public const string PLUGIN_NAME = "TestLibMod";

  internal new static ManualLogSource Logger;
  internal static Registration Reg => Instance.Registration;
  public Registration Registration { get; private set; }

  public void BuildModInfo(ModInfoBuilder builder)
  {
    builder
      .Authors("PIKO8")
      .LocalizedDescription(b => b
        .English("A Test Mod that adds relics to test the capabilities of ContentLib")
        .Russian("Тестовая модификация, добавляющая реликвии для тестирования возможностей ContentLib")
        .Build())
      .Tag(ModTag.Content)
      .ProgressionImpact(ProgressionImpact.OnUse)
      .DifficultyImpact(DifficultyImpact.Easier)
      ;
  }

  public string FolderPath { get; private set; }
  public string AssetsFolder { get; private set; }
  public AssetsLoader AssetsLoader { get; private set; }

  internal static TestLibMod Instance { get; private set; }

  private readonly Harmony _harmony = new Harmony(TestLibMod.PLUGIN_GUID);

  private void Awake()
  {
    Instance = this;
    FolderPath = Path.GetDirectoryName(base.Info.Location);
    AssetsFolder = Path.Combine(FolderPath, "Assets");
    AssetsLoader = new AssetsLoader(AssetsFolder, "TestLibMod");
    
    Registration = new Registration("testlibmod", PLUGIN_GUID, AssetsLoader);
    
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {TestLibMod.PLUGIN_GUID} is loaded!");

    _harmony.PatchAll(Assembly.GetExecutingAssembly());

    var obj = new GameObject("TestModMono");
    obj.transform.SetParent(this.transform);
    obj.AddComponent<TestRelicManager>();
    // DontDestroyOnLoad(obj);
  }

  public void ContentRegister()
  {
    ModStatusEffects.Register();
    ModRelics.Register();
  }
}