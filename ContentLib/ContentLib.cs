using System;
using BepInEx;
using BepInEx.Logging;
using ContentLib.Api;
using ContentLib.Custom;

namespace ContentLib;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ContentLib : BaseUnityPlugin
{
  internal static new ManualLogSource Logger { get; private set; }
  internal static ContentLib Instance { get; private set; }
  
  private void Awake()
  {
    Instance = this;
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
  }
}