# ContentLib Documentation

Complete API documentation for ContentLib - the content creation library for Peglin.

## Overview

ContentLib provides tools for creating custom content in Peglin:
- **Custom Relics**: Create relics with builders or full control
- **Custom Status Effects**: Create buff/debuff effects with lifecycle hooks
- **Localization**: Built-in multi-language support
- **Style API**: Rich text formatting with sprites and colors
- **Asset Loading**: Automatic sprite loading
- **Save Integration**: Proper save/load with ProfileMod

## Quick Links

### Core Concepts
- [IContentPlugin](api/ic-content-plugin.md) - Plugin interface
- [Registration](api/registration.md) - Content registration system
- [AssetsLoader](api/assets-loader.md) - Sprite and asset loading

### Relics
- [RelicBuilder](api/relic-builder.md) - Fluent relic builder
- [CustomRelic](api/custom-relic.md) - Base class for custom relics
- [RelicCountdown](api/relic-countdown.md) - Countdown system for relics
- [CustomRelicManager](api/custom-relic-manager.md) - Relic management and save/load

### Status Effects
- [StatusEffectBuilder](api/status-effect-builder.md) - Fluent status effect builder
- [CustomStatusEffect](api/custom-status-effect.md) - Base class for custom effects
- [RandomEnemyStatusPool](api/random-enemy-status-pool.md) - Pool for random enemy debuffs

### Utilities
- [ContentApi](api/content-api.md) - Static access to game systems
- [StyleApi](api/style-api.md) - Rich text formatting

## Getting Started

### 1. Create Your Plugin

```csharp
[BepInPlugin("your.guid", "YourMod", "1.0.0")]
[BepInDependency("ru.piko.peglin.contentlib")]
public class YourMod : BaseUnityPlugin, IContentPlugin
{
    public Registration Registration { get; private set; }
    public AssetsLoader AssetsLoader { get; private set; }

    public void Awake()
    {
        var folder = Path.GetDirectoryName(Info.Location);
        AssetsLoader = new AssetsLoader(Path.Combine(folder, "Assets"), "YourMod");
        Registration = new Registration("yourmod", "your.guid", AssetsLoader);
    }

    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder
            .Authors("Your Name")
            .Description("Adds custom content")
            .Tag(ModTag.Content);
    }

    public void ContentRegister()
    {
        // Register your content here
    }
}
```

### 2. Register Content

```csharp
public void ContentRegister()
{
    // Register a relic
    Registration.Relic("my_relic")
        .LocalizeName(Lang.English, "My Relic")
        .LocalizeDescription(Lang.English, "Does something cool")
        .WithIcon("my_relic")
        .Register();
    
    // Register a status effect
    Registration.StatusEffect("my_effect")
        .WithIsBuff(true)
        .LocalizeName(Lang.English, "My Effect")
        .LocalizePlayerDesc(Lang.English, "Gives you power")
        .Register();
}
```

### 3. Add Assets

Place sprites in your mod's `Assets/` folder:
```
YourMod/
├── Assets/
│   ├── Relics/
│   │   └── my_relic.png
│   └── StatusEffect/
│       └── my_effect.png
```

## Architecture

```
ContentLib/
├── Api/
│   ├── IContentPlugin.cs       # Plugin interface
│   ├── ContentApi.cs           # Static game system access
│   ├── Events.cs               # Game events (deprecated)
│   ├── StyleApi.cs             # Rich text formatting
│   ├── AssetsLoader.cs         # Asset loading
│   └── CustomRelicManager.cs   # Relic management
├── Custom/
│   ├── Registration.cs         # Content registration
│   ├── Lang.cs                 # Language definitions
│   ├── Relic/
│   │   ├── RelicBuilder.cs     # Relic builder
│   │   ├── CustomRelic.cs      # Base relic class
│   │   ├── ModRelic.cs         # Unity ScriptableObject wrapper
│   │   └── Countdown/
│   │       ├── RelicCountdownDriver.cs
│   │       └── RelicCountdownDrivers.cs
│   └── Status/
│       ├── StatusEffectBuilder.cs
│       ├── CustomStatusEffect.cs
│       └── RandomEnemyStatusPool.cs
└── Utils/
    └── FileUtils.cs, SpriteUtils.cs, etc.
```

## API Reference

### Interfaces

| Interface | Description |
|-----------|-------------|
| [IContentPlugin](api/ic-content-plugin.md) | Implement to create content |
| [IModInfoHolder](../profile-mod/api/mod-info.md) | Describe your mod (from ProfileMod) |

### Classes

| Class | Description |
|-------|-------------|
| [Registration](api/registration.md) | Content registration system |
| [AssetsLoader](api/assets-loader.md) | Load sprites and assets |
| [RelicBuilder\<T\>](api/relic-builder.md) | Fluent relic builder |
| [CustomRelic](api/custom-relic.md) | Base class for relics |
| [ModRelic](api/custom-relic.md#modrelic) | Unity wrapper |
| [StatusEffectBuilder\<T\>](api/status-effect-builder.md) | Fluent status effect builder |
| [CustomStatusEffect](api/custom-status-effect.md) | Base class for effects |
| [CustomRelicManager](api/custom-relic-manager.md) | Relic management |
| [ContentApi](api/content-api.md) | Static game access |
| [StyleApi](api/style-api.md) | Rich text formatting |

### Enums

| Enum | Description |
|------|-------------|
| [Lang](api/registration.md#lang) | Available languages |
| [StatusEffectTarget](api/status-effect-builder.md#statuseffecttarget) | Effect target flags |
| [RelicCountdownResetScope](api/relic-countdown.md#reliccountdownresetscope) | Countdown reset scopes |

## Examples

See [TestLibMod](../test-lib-mod/README.md) for complete working examples.

## Plans & Ideas

These are ideas for future development - not guarantees:

### Potential Additions
- [ ] **Orb System**: Custom orb types with unique mechanics
- [ ] **Class System**: Custom classes with unique abilities
- [ ] **Map Nodes**: Custom node types and encounters
- [ ] **Boss System**: Custom bosses with unique mechanics
- [ ] **Cruciball System**: Custom cruciballs
- [ ] **Board System**: Custom boards/arena layouts
- [ ] **Challenge Relics**: Special relics that modify game rules
- [ ] **Enemy System**: Custom enemies with AI
- [ ] **Floor System**: Custom floors with unique themes

### What's Currently Possible
The library already supports:
- Complex relics with countdown systems
- Custom status effects with full lifecycle hooks
- Integration with the game's save system
- Multi-language localization
- Rich text formatting with sprites

### What Could Be Expanded
- **Relic Interactions**: More hooks for relic-to-relic interactions
- **Event System**: More game events for content mods to react to
- **UI Components**: More UI building blocks for mod menus
- **Data Persistence**: Extended save data support beyond relics

## Related

- [ProfileMod Documentation](../profile-mod/README.md) - Profile management
- [DevMod Documentation](../dev-mod/README.md) - Developer tools
