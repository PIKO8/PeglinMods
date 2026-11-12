# TestLibMod Documentation

Example and test mod demonstrating ContentLib capabilities.

## Overview

TestLibMod serves as:
- **Reference**: Examples of how to use ContentLib features
- **Testing**: Testing new features before they're stable
- **Development**: Experimenting with modding capabilities

**⚠️ Notice**: This is a development/test mod. All content will eventually be moved to proper content mods.

## Current Content

### Test Relics
- Sharp Coin
- Feather Lightning Bird
- Euphoria
- The King of Slimes
- Boss Rush
- Amplifier
- The Mirror Shield
- Weakening Greed
- Weakening Gold

### Test Status Effects
- Debuff Strength (Cubiceps)

## Code Examples

### Basic Plugin Structure

```csharp
[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, "1.0.0")]
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class TestLibMod : BaseUnityPlugin, IContentPlugin
{
    public const string PLUGIN_GUID = "ru.piko.peglin.testlibmod";
    public const string PLUGIN_NAME = "TestLibMod";
    
    public Registration Registration { get; private set; }
    public AssetsLoader AssetsLoader { get; private set; }
    
    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder
            .Authors("PIKO8")
            .LocalizedDescription(b => b
                .English("A Test Mod that adds relics to test ContentLib")
                .Russian("Тестовая модификация для тестирования ContentLib")
                .Build())
            .Tag(ModTag.Content)
            .ProgressionImpact(ProgressionImpact.OnUse)
            .DifficultyImpact(DifficultyImpact.Easier);
    }
    
    public void Awake()
    {
        var folder = Path.GetDirectoryName(Info.Location);
        AssetsLoader = new AssetsLoader(Path.Combine(folder, "Assets"), "TestLibMod");
        Registration = new Registration("testlibmod", PLUGIN_GUID, AssetsLoader);
    }
    
    public void ContentRegister()
    {
        ModStatusEffects.Register();
        ModRelics.Register();
    }
}
```

### Relic Registration

```csharp
public static class ModRelics
{
    public static readonly RelicEntry<CustomRelic<int>> SharpCoin = Reg
        .Relic("sharp_coin", 2)  // With data
        .LocalizeName(Lang.English, "Sharp Coin")
        .LocalizeDescription(Lang.English,
            $"{StyleApi.Damage("Deals 2 damage")} to each {StyleApi.CoinOnly} collected")
        .LocalizeName(Lang.Russian, "Острая монетка")
        .LocalizeDescription(Lang.Russian,
            $"{StyleApi.Damage("Наносит 2 урона")} за каждое собранное {StyleApi.CoinOnly}")
        .WithIcon("sharp_coin")
        .Register();
    
    public static readonly RelicEntry<CustomRelic> BossRush = Reg
        .Relic("boss_rush")  // Without data
        .LocalizeName(Lang.English, "Boss Rush")
        .LocalizeDescription(Lang.English, "All rooms are replaced with boss rooms")
        .WithIcon("boss_rush")
        .WithGlobalRarity(RelicRarity.UNAVAILABLE)
        .Register();
}
```

### Status Effect Registration

```csharp
public static class ModStatusEffects
{
    public static readonly StatusEffectEntry<CustomStatusEffect> DebuffStrength = 
        Reg.StatusEffect("debuff_strength")
            .WithIsDebuff(true)
            .WithIsNegative(true)
            .WithCanApplyToPlayer(false)
            .WithCanApplyToEnemy(true)
            .WithMaxStack(999)
            .WithRandomEnemyDebuff(1, 20)
            .WithIcon("DebuffStrength")
            .WithStyle("#8743b7")  // Purple
            .LocalizeName(Lang.English, "Cubiceps X")
            .LocalizePlayerDesc(Lang.English, s =>
                $"{s.Style("Cubiceps X")} grants all orbs {StyleApi.DamageNegative("-X/-0")}.")
            .LocalizeEnemyDesc(Lang.English, s =>
                $"{s.Style("Cubiceps X")} reduce damage by {StyleApi.DamageNegative("X")}")
            .Register();
}
```

### Relic with Countdown

```csharp
public static readonly RelicEntry<CustomRelic<LightningData>> FeatherLightningBird = Reg
    .Relic("feather_lightning_bird", lightningData)
    .LocalizeName(Lang.English, "Feather Lightning Bird")
    .LocalizeDescription(Lang.English,
        $"Every {lightningData.Cooldown} {StyleApi.Peg} {StyleApi.Hit("hits")} " +
        $"{lightningData.CountZip} nearest {StyleApi.Peg}")
    .WithIcon("feather_thunder_bird")
    .WithCountdownDriver(() => RelicCountdownDrivers.Countdown(lightningData.Cooldown))
    .WithGlobalRarity(RelicRarity.RARE)
    .Register();
```

### Relic Manager Integration

```csharp
public class TestRelicManager : MonoBehaviour
{
    public void OnEnable()
    {
        ContentApi.OnBattleControllerEnable += OnBattleStart;
    }
    
    private void OnBattleStart(BattleController controller)
    {
        var customRelicManager = ContentApi.CustomRelicManager;
        
        if (customRelicManager.RelicEffectActive(ModRelics.FeatherLightningBird.Type))
        {
            Console.WriteLine("Lightning relic is active!");
        }
    }
    
    private void OnPegHit(Peg peg)
    {
        var customRelicManager = ContentApi.CustomRelicManager;
        
        if (customRelicManager.AttemptUseRelic(ModRelics.FeatherLightningBird.Type))
        {
            LightningOnHit(peg);
        }
    }
}
```

## Project Structure

```
TestLibMod/
├── TestLibMod.cs           # Main plugin
├── Index/
│   ├── ModRelics.cs        # Relic registration
│   └── ModStatusEffects.cs # Status effect registration
├── Relic/
│   ├── TestRelicManager.cs # Relic logic
│   └── TestEffectData.cs   # Data classes
├── Patches/
│   ├── AttackPatchStatusEffect.cs
│   ├── BattleControllerPatch.cs
│   ├── CurrencyManagerPatch.cs
│   ├── EnemyPatch.cs
│   ├── MapControllerPatch.cs
│   └── PachinkoBallPatch.cs
└── Assets/
    ├── Relics/
    │   ├── sharp_coin.png
    │   ├── feather_thunder_bird.png
    │   └── ... (more relics)
    └── StatusEffect/
        └── DebuffStrength.png
```

## Learning Resources

### Reading the Code
1. Start with `TestLibMod.cs` - see the plugin structure
2. Look at `ModRelics.cs` - see relic registration examples
3. Check `ModStatusEffects.cs` - see status effect examples
4. Examine `TestRelicManager.cs` - see how to use relics in gameplay

### Key Patterns
- **Data Attachment**: Use `Relic<TData>` for relics with configuration
- **Countdown System**: Use `RelicCountdownDrivers` for timed activation
- **Style System**: Use `StyleApi` for rich text in descriptions
- **Multi-Language**: Add `.LocalizeName(Lang.X, "text")` for each language
- **Event Integration**: Use `ContentApi` events for game integration

## Related

- [ContentLib Documentation](../content-lib/README.md) - Full API reference
- [ProfileMod Documentation](../profile-mod/README.md) - Profile system
- [Registration](../content-lib/api/registration.md) - Content registration
- [RelicBuilder](../content-lib/api/relic-builder.md) - Relic builder
- [StatusEffectBuilder](../content-lib/api/status-effect-builder.md) - Status effect builder
