using BepInEx;
using BepInEx.Logging;
using ContentLib.Api;

namespace TestLibMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class TestLibMod : BaseUnityPlugin, IContentPlugin
{
  internal static new ManualLogSource Logger;

  internal TestContentObj content = new TestContentObj();
  
  private void Awake()
  {
    
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
  }

  public ACustomContentObj GetObj()
  {
    return content;
  }

  public string GetPluginId()
  {
    return MyPluginInfo.PLUGIN_GUID;
  }
}