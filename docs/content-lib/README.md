# ContentLib

ContentLib integrates custom relics and status effects with Peglin. This reference follows the repository's game snapshot, Peglin 2.0.12.

## Create a content plugin

Declare ContentLib as a BepInEx dependency. Create one `Registration` in `Awake`, implement `BuildModInfo`, and register the actual content in `ContentRegister`.

```csharp
using BepInEx;
using ContentLib.Api;
using ProfileMod.Api.Info;
using Relics;

[BepInPlugin(Guid, "Example Content", "1.0.0")]
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
public sealed class ExampleContent : BaseUnityPlugin, IContentPlugin
{
    private const string Guid = "example.peglin.content";

    public Registration Registration { get; private set; } = null!;

    private void Awake()
    {
        Registration = new Registration("example", Guid, assets: null);
    }

    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder.Authors("Example Author")
            .Description("Adds a reference relic.")
            .Tag(ModTag.Content);
    }

    public void ContentRegister()
    {
        Registration.Relic("example_relic")
            .WithGlobalRarity(RelicRarity.UNAVAILABLE)
            .LocalizeName(Lang.English, "Example Relic")
            .LocalizeDescription(Lang.English, "A reference relic with no effect.")
            .Register();
    }
}
```

This registers a relic definition. Use the [relic manager and game hooks](api/custom-relic-manager.md) to implement a gameplay effect. Use an [AssetsLoader](api/assets-loader.md) to load a sprite.

## Reference

- [Plugin contract and initialization](api/ic-content-plugin.md)
- [Registration, identifiers and localization](api/registration.md)
- [Scene transitions and game objects](api/content-api.md)
- [Relic builder](api/relic-builder.md), [relic model](api/custom-relic.md), [relic manager](api/custom-relic-manager.md) and [countdown drivers](api/relic-countdown.md)
- [Status builder](api/status-effect-builder.md), [status hooks](api/custom-status-effect.md) and [Roundreloquence pool](api/random-enemy-status-pool.md)
- [PNG assets](api/assets-loader.md) and [TextMeshPro styles](api/style-api.md)
- [Working examples in TestLibMod](../test-lib-mod/README.md)
- [Roadmap](api/plans.md)
