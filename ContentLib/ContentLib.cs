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
        .English("Registers relics and status effects from other mods when you load a profile. Handles relic rarity and countdowns, status stacking and targeting, icons and localized tooltips.")
        .Russian("При загрузке профиля регистрирует реликвии и статусные эффекты из других модов. Позволяет задавать редкость и счётчики реликвий, выбирать цели и правила накопления эффектов, добавлять иконки и переводить подсказки.")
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
