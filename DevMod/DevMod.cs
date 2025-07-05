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

  private void Awake()
  {
    Instance = this;
    
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {PLUGIN_GUID} is loaded!");
    
    Mono = new GameObject("DevModMono").AddComponent<DevModMono>();
    GameObject.DontDestroyOnLoad(Mono);
    
    _harmony.PatchAll();
    
  }
}