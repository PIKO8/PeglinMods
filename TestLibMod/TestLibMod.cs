using System.IO;
using BepInEx;
using BepInEx.Logging;
using ContentLib.Api;

namespace TestLibMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class TestLibMod : BaseUnityPlugin, IContentPlugin
{
  internal static new ManualLogSource Logger;

  public TestContentObj content = new TestContentObj();
  
  public string FolderPath { get; private set; }
  public string AssetsFolder { get; private set; }
  public AssetsLoader AssetsLoader { get; private set; }
  
  internal static TestLibMod Inst { get; private set; }
  
  private void Awake()
  {
    Inst = this;

    FolderPath = Path.GetDirectoryName(base.Info.Location);
    AssetsFolder = Path.Combine(FolderPath, "Assets");
    AssetsLoader = new AssetsLoader(AssetsFolder);
    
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