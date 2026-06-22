using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using ContentLib.Api;
using HarmonyLib;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using TestLibMod.Relic;
using UnityEngine;

namespace TestLibMod;

[BepInPlugin(TestLibMod.PLUGIN_GUID, TestLibMod.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class TestLibMod : BaseUnityPlugin, IContentPlugin, IModInfoHolder
{
  public const string PLUGIN_GUID = "ru.piko.peglin.testlibmod";
  public const string PLUGIN_NAME = "TestLibMod";

  internal new static ManualLogSource Logger;
  
  public ModInfo ModInfo { get; } = new ModInfo.Content(
    new ModContentInfo(content: true, cheat: CheatType.Active),
    description: "A Test Mod that adds relics to test the capabilities of ContentLib",
    authors: ["PIKO8"]
  );

  public TestContentObj Content;

  public string FolderPath { get; private set; }
  public string AssetsFolder { get; private set; }
  public AssetsLoader AssetsLoader { get; private set; }

  internal static TestLibMod Instance { get; private set; }

  private Harmony _harmony = new Harmony(TestLibMod.PLUGIN_GUID);

  private void Awake()
  {
    Instance = this;
    FolderPath = Path.GetDirectoryName(base.Info.Location);
    AssetsFolder = Path.Combine(FolderPath, "Assets");
    AssetsLoader = new AssetsLoader(AssetsFolder);

    Logger = base.Logger;
    Logger.LogInfo($"Plugin {TestLibMod.PLUGIN_GUID} is loaded!");


    Content = new TestContentObj();
    this.RegisterContent();

    _harmony.PatchAll(Assembly.GetExecutingAssembly());

    var obj = new GameObject("TestModMono");
    // obj.transform.SetParent(this.transform);
    obj.AddComponent<TestRelicManager>();
    DontDestroyOnLoad(obj);
  }

  public ACustomContentObj GetObj()
  {
    if (Content == null) throw new NullReferenceException("TestLibMod content is null!");
    return Content;
  }

  public string GetPluginId()
  {
    return TestLibMod.PLUGIN_NAME;
  }
}