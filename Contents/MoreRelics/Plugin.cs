using System.IO;
using BepInEx;
using ContentLib.Api;
using HarmonyLib;
using ProfileMod.Api.Info;

namespace MoreRelics;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
[BepInDependency("ru.piko.peglin.morestatuseffects", "0.1.0")]
public class Plugin : BaseUnityPlugin, IContentPlugin
{
  public Registration Registration { get; private set; } = null!;

  public void Awake()
  {
    var folder = Path.GetDirectoryName(Info.Location);
    var assetsLoader = new AssetsLoader(Path.Combine(folder!, "Assets"), MyPluginInfo.PLUGIN_NAME);
    Registration = new Registration("morerelics", MyPluginInfo.PLUGIN_GUID, assetsLoader);
    RelicEffects.Subscribe();
    BountyRelics.Subscribe();
    new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
  }

  private void LateUpdate() => RelicEffects.ResolveEnemyDeaths();

  public void BuildModInfo(ModInfoBuilder builder)
  {
    builder
      .Authors("PIKO8")
      .LocalizedDescription(b => b
        .English("Adds 25 common and rare relics. Power up shots after a reload or discard, carry buffs between shots, make enemies vulnerable to bombs or mark them for coins. Lemon rewards you for triggering both crits and board refreshes.")
        .Russian("Добавляет 25 обычных и редких реликвий. Усиливайте выстрелы после перезарядки или сброса шара, сохраняйте усиления между выстрелами, повышайте уязвимость врагов к бомбам и собирайте монеты за победу над отмеченными врагами. Лимон даёт Шаравновесие за активации критов и обновления доски.")
        .Build())
      .Tags(ModTag.Content, ModTag.Library)
      .ProgressionImpact(ProgressionImpact.Unknown)
      .DifficultyImpact(DifficultyImpact.Unknown);
  }

  public void ContentRegister()
  {
    ModRelics.Register(Registration);
    BountyRelics.Register(Registration);
  }
}
