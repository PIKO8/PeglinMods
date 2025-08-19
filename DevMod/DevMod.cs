using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace DevMod;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class DevMod : BaseUnityPlugin
{
  public const string PLUGIN_GUID = "ru.piko.peglin.devmod";
  public const string PLUGIN_NAME = "DevMod";
  public const string PLUGIN_VERSION = MyPluginInfo.PLUGIN_VERSION;
  
  internal static new ManualLogSource Logger;
  
  public static DevMod Instance { get; private set; }
  public static DevModMono Mono { get; private set; }
  private static Harmony _harmony = new Harmony(PLUGIN_GUID);

  
  public string FolderPath { get; private set; }
  public static string ExtractFolder { get; private set; }
  
  private void Awake()
  {
    Instance = this;
    
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {PLUGIN_GUID} is loaded!");

    FolderPath = Path.GetDirectoryName(base.Info.Location)!;
    ExtractFolder = Path.Combine(FolderPath, "Extract");
    
    var obj = new GameObject("DevModMono");
    obj.transform.SetParent(this.transform);
    Mono = obj.AddComponent<DevModMono>();
    GameObject.DontDestroyOnLoad(obj);
    
    _harmony.PatchAll();
    
    
  }
}