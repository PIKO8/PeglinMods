# ContentLib

A BepInEx library for creating custom content in Peglin. Provides builders and utilities for adding custom relics, status effects, and localization.

## Features

- **Custom Relics**: Create relics with builders or inherit from `CustomRelic` for full control
- **Custom Status Effects**: Create buff/debuff effects with full lifecycle support
- **Localization**: Built-in localization system supporting all game languages
- **Style API**: Rich text formatting with sprites and colors
- **Asset Loading**: Automatic sprite loading from mod folders
- **Custom Relic Manager**: Proper save/load integration with ProfileMod

## Installation
**With a mod manager (recommended):**
1. Install r2modman or the Thunderstore Mod Manager.
2. Search for ContentLib and install it. BepInEx is installed for you.
3. Launch Peglin.

**Manually:**
1. Install [BepInExPack_Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/).
2. Extract the downloaded archive into `Peglin/BepInEx/plugins/` as its own folder (with the same name as the archive).
3. Start the game once to create the config file.

## Quick Start

### 1. Create your plugin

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

    public void ContentRegister()
    {
        // Register your content here
    }
}
```

### 2. Register a relic

```csharp
public void ContentRegister()
{
    Registration.Relic("my_relic")
        .LocalizeName(Lang.English, "My Relic")
        .LocalizeDescription(Lang.English, "Does something cool")
        .WithIcon("my_relic")
        .Register();
}
```

### 3. Add assets

Place sprites in `YourMod/Assets/Relics/my_relic.png` and reference them by path.

## Documentation

Full API documentation is available at [docs/content-lib/README.md](../docs/content-lib/README.md).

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
The library already supports complex relics with countdown systems, custom status effects with full lifecycle hooks, and integration with the game's save system.

### What Could Be Expanded
- **Relic Interactions**: More hooks for relic-to-relic interactions
- **Event System**: More game events for content mods to react to
- **UI Components**: More UI building blocks for mod menus
- **Data Persistence**: Extended save data support beyond relics

## Credits

- **PIKO8** - Author

## Links

- [Thunderstore](https://thunderstore.io/)
- [GitHub](https://github.com/)
