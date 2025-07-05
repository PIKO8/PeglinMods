using BepInEx;
using BepInEx.Logging;

namespace DevMod;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
  public const string PLUGIN_GUID = "ru.piko.peglin.devmod";
  public const string PLUGIN_NAME = "DevMod";
  public const string PLUGIN_VERSION = MyPluginInfo.PLUGIN_VERSION;
  
  internal static new ManualLogSource Logger;

  private void Awake()
  {
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {PLUGIN_GUID} is loaded!");
  }
}