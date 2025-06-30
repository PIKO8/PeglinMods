using System;
using BepInEx;
using BepInEx.Logging;
using ContentLib.Api;

namespace ContentLib;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
  internal static new ManualLogSource Logger { get; private set; }
  internal static Plugin Instance { get; private set; }
  
  private void Awake()
  {
    Instance = this;
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
  }
}