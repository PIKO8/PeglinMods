using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace DevMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class DevMod : BaseUnityPlugin
{

  internal static new ManualLogSource Logger;

  public static DevMod Instance { get; private set; }
  public static DevModMono Mono { get; private set; }
  private static Harmony _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);


  public string FolderPath { get; private set; }
  public static string ExtractFolder { get; private set; }

  private void Awake()
  {
    Instance = this;

    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

    FolderPath = Path.GetDirectoryName(base.Info.Location)!;
    ExtractFolder = Path.Combine(FolderPath, "Extract");

    var obj = new GameObject("DevModMono");
    Mono = obj.AddComponent<DevModMono>();
    GameObject.DontDestroyOnLoad(obj);
    obj.hideFlags = HideFlags.HideAndDontSave;

    _harmony.PatchAll();
  }
}