# IContentPlugin

Interface for mods that create content using ContentLib.

## Namespace

```csharp
using ContentLib.Api;
using ProfileMod.Api.Info;
```

## Interface: `IContentPlugin`

Implement this interface to create a content mod.

### Properties

| Property       | Type           | Description                            |
|----------------|----------------|----------------------------------------|
| `Registration` | `Registration` | Gets the content registration instance |

### Methods

#### `ContentRegister()`

Called when content should be registered.

```csharp
void ContentRegister()
```

**Example**:
```csharp
public void ContentRegister()
{
    Registration.Relic("my_relic")
        .LocalizeName(Lang.English, "My Relic")
        .LocalizeDescription(Lang.English, "Does something")
        .WithIcon("my_relic")
        .Register();
}
```

### Inherited from `IModInfoHolder`

#### `BuildModInfo(ModInfoBuilder builder)`

Describes your mod to ProfileMod.

```csharp
void BuildModInfo(ModInfoBuilder builder)
```

**Example**:
```csharp
public void BuildModInfo(ModInfoBuilder builder)
{
    builder
        .Authors("Your Name")
        .Description("Adds custom relics")
        .Tag(ModTag.Content)
        .ProgressionImpact(ProgressionImpact.OnUse)
        .DifficultyImpact(DifficultyImpact.Easier);
}
```

## Complete Example

```csharp
[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, "1.0.0")]
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class MyContentMod : BaseUnityPlugin, IContentPlugin
{
    public const string PLUGIN_GUID = "com.example.mycontentmod";
    public const string PLUGIN_NAME = "My Content Mod";
    
    public Registration Registration { get; private set; }
    public AssetsLoader AssetsLoader { get; private set; }
    
    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder
            .Authors("Your Name")
            .LocalizedDescription(b => b
                .English("Adds 10 new relics to the game")
                .Russian("Добавляет 10 новых реликвий в игру")
                .Build())
            .Tag(ModTag.Content)
            .ProgressionImpact(ProgressionImpact.OnUse)
            .DifficultyImpact(DifficultyImpact.Easier);
    }
    
    public void Awake()
    {
        // Initialize assets
        var folder = Path.GetDirectoryName(Info.Location);
        AssetsLoader = new AssetsLoader(Path.Combine(folder, "Assets"), "MyContentMod");
        
        // Initialize registration
        Registration = new Registration("mycontentmod", PLUGIN_GUID, AssetsLoader);
        
        // Register with ProfileMod
        ProfileModApi.RegisterModInfo(PLUGIN_GUID, () => this);
    }
    
    public void ContentRegister()
    {
        // Register relics
        Registration.Relic("my_relic_1")
            .LocalizeName(Lang.English, "My Relic 1")
            .LocalizeDescription(Lang.English, "First custom relic")
            .WithIcon("my_relic_1")
            .Register();
        
        Registration.Relic("my_relic_2")
            .LocalizeName(Lang.English, "My Relic 2")
            .LocalizeDescription(Lang.English, "Second custom relic")
            .WithIcon("my_relic_2")
            .WithGlobalRarity(RelicRarity.RARE)
            .Register();
        
        // Register status effects
        Registration.StatusEffect("my_effect")
            .WithIsBuff(true)
            .WithCanApplyToPlayer(true)
            .LocalizeName(Lang.English, "My Effect")
            .LocalizePlayerDesc(Lang.English, "Gives you power")
            .Register();
    }
}
```

## Plugin Structure

```
MyContentMod/
├── MyContentMod.dll
├── icon.png                    # Optional mod icon
└── Assets/
    ├── Relics/
    │   ├── my_relic_1.png
    │   └── my_relic_2.png
    └── StatusEffect/
        └── my_effect.png
```

## Dependencies

Your plugin must depend on:
- `ru.piko.peglin.contentlib` - ContentLib
- `ru.piko.peglin.gameprofile` - ProfileMod

```csharp
[BepInDependency("ru.piko.peglin.contentlib")]
[BepInDependency("ru.piko.peglin.gameprofile")]
```

## Related

- [Registration](registration.md) - Content registration system
- [AssetsLoader](assets-loader.md) - Load sprites and assets
- [Mod Info System](../profile-mod/api/mod-info.md) - Describe your mod
