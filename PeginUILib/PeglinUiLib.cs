using BepInEx;
using BepInEx.Logging;

namespace PeginUILib;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class PeglinUiLib : BaseUnityPlugin
{
  internal static new ManualLogSource Logger;

  private void Awake()
  {
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
  }
}