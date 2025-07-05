using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace ContentLib;

public static class ContentLibInfo
{
  public const string PLUGIN_GUID = "ru.piko.peglin.contentlib";
  public const string PLUGIN_NAME = "ContentLib";
}

[BepInPlugin(ContentLibInfo.PLUGIN_GUID, ContentLibInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ContentLib : BaseUnityPlugin
{
  internal static ManualLogSource Logger { get; private set; }
  internal static ContentLib Instance { get; private set; }

  private Harmony Harmony { get; set; }
  private void Awake()
  {
    Instance = this;
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {ContentLibInfo.PLUGIN_GUID} is loaded!");
    
    Harmony = new Harmony(ContentLibInfo.PLUGIN_GUID);
    Harmony.PatchAll();
  }
}