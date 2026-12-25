using System.IO;
using BepInEx;
using ContentLib.Api;
using ProfileMod.Api.Info;

namespace MoreStatusEffects;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin, IContentPlugin
{
  public Registration Registration { get; private set; } = null!;
  public AssetsLoader AssetsLoader { get; private set; } = null!;
  
  public void Awake()
  {
    var folder = Path.GetDirectoryName(Info.Location);
    AssetsLoader = new AssetsLoader(Path.Combine(folder!, "Assets"), MyPluginInfo.PLUGIN_NAME);
    Registration = new Registration("morestatuseffects", MyPluginInfo.PLUGIN_GUID, AssetsLoader);
    BountiballEffect.Subscribe();
    
    var harmony = new HarmonyLib.Harmony(MyPluginInfo.PLUGIN_GUID);
    harmony.PatchAll();
  }

  private void LateUpdate() => BountiballEffect.FlushCoinsAfterCollection();

  public void BuildModInfo(ModInfoBuilder builder)
  {
    builder
      .Authors("PIKO8")
      .LocalizedDescription(b => 
        b.English("Adds seven stackable status effects for players and enemies.")
          .Russian("Добавляет семь суммируемых статусных эффектов для игрока и врагов.")
          .Build()
        )
      .Tags(ModTag.Content, ModTag.Library)
      .ProgressionImpact(ProgressionImpact.Unknown)
      .DifficultyImpact(DifficultyImpact.Unknown);
  }

  public void ContentRegister()
  {
    MoreStatusEffects.Register(Registration);
  }
}
