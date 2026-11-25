using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using UnityEngine;

namespace DevMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class DevMod : BaseUnityPlugin, IModInfoHolder
{

  internal new static ManualLogSource Logger = null!;
  
  public void BuildModInfo(ModInfoBuilder builder)
  {
    builder
      .Authors("PIKO8")
      .LocalizedDescription(b => b
        .English("Dev Mod allows you to unlock balls/relics, get some textures and information from the game.")
        .Russian("Dev Mod позволяет разблокировать шары/реликвии, получать текстуры и информацию из игры.")
        .Build())
      .Tag(ModTag.Development)
      .ProgressionImpact(ProgressionImpact.OnUse)
      ;
  }
  
  public static DevMod Instance { get; private set; } = null!;
  public static DevModMono Mono { get; private set; } = null!;
  private static Harmony _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);


  public string FolderPath { get; private set; } = null!;
  public static string ExtractFolder { get; private set; } = null!;
  internal ConfigEntry<KeyCode> PanelKey { get; private set; } = null!;

  private void Awake()
  {
    Instance = this;

    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

    FolderPath = Path.GetDirectoryName(base.Info.Location)!;
    ExtractFolder = Path.Combine(FolderPath, "Extract");
    PanelKey = Config.Bind("Interface", "ToggleKey", KeyCode.F8, "Opens or closes the DevMod panel.");

    var obj = new GameObject("DevModMono");
    Mono = obj.AddComponent<DevModMono>();
    GameObject.DontDestroyOnLoad(obj);
    obj.hideFlags = HideFlags.HideAndDontSave;

    _harmony.PatchAll();
  }
}
