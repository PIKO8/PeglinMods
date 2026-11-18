using BepInEx;
using BepInEx.Logging;
using ContentLib.Internal;
using HarmonyLib;
using ProfileMod.Api;
using ProfileMod.Api.Info;

namespace ContentLib;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class ContentLib : BaseUnityPlugin, IModInfoHolder
{
  internal new static ManualLogSource Logger { get; private set; } = null!;

  public void BuildModInfo(ModInfoBuilder builder)
  {
    builder
      .Authors("PIKO8")
      .LocalizedDescription(b => b
        .English("Content Lib provides convenient addition of content.")
        .Russian("Content Lib обеспечивает удобное добавление контента.")
        .Build())
      .Tags(ModTag.Library, ModTag.Content, ModTag.Utility);
  }

  private void Awake()
  {
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

    new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
  }

  private void OnEnable()
  {
    ProfileModApi.OnProfileLoaded += ContentRegistration.RegisterAll;
    RelicEvents.RegisterEvents();
  }

  private void OnDisable()
  {
    ProfileModApi.OnProfileLoaded -= ContentRegistration.RegisterAll;
    RelicEvents.UnregisterEvents();
  }
}
