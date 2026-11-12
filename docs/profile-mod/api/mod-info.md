# Mod Info System

Describes your mod to ProfileMod for display in the profile selection screen.

## Namespace

```csharp
using ProfileMod.Api.Info;
```

## Interface: `IModInfoHolder`

Implement this interface to describe your mod.

### Methods

#### `BuildModInfo(ModInfoBuilder builder)`

Fills the builder with mod-specific information.

```csharp
void BuildModInfo(ModInfoBuilder builder)
```

**Parameters**:
- `builder`: Builder initialized with technical metadata

**Example**:
```csharp
public class MyMod : BaseUnityPlugin, IModInfoHolder
{
    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder
            .Authors("Your Name", "Co-Author")
            .Description("Adds new relics and status effects")
            .Tag(ModTag.Content | ModTag.QoL)
            .ProgressionImpact(ProgressionImpact.OnUse)
            .DifficultyImpact(DifficultyImpact.Easier);
    }
}
```

## Class: `ModInfoBuilder`

Fluent builder for constructing `ModInfo`.

### Methods

#### `Description(string description)`

Sets the human-readable description.

```csharp
public ModInfoBuilder Description(string description)
```

#### `LocalizedDescription(Func<MiniLangBuilder, string> build)`

Sets a localized description using MiniLang.

```csharp
public ModInfoBuilder LocalizedDescription(Func<MiniLangBuilder, string> build)
```

**Example**:
```csharp
builder.LocalizedDescription(b => b
    .English("Adds new relics")
    .Russian("Добавляет новые реликвии")
    .Build());
```

#### `Authors(params string[] authors)`

Adds author names.

```csharp
public ModInfoBuilder Authors(params string[] authors)
```

#### `Tag(ModTag tags)`

Adds content categories.

```csharp
public ModInfoBuilder Tag(ModTag tags)
```

#### `Tags(params ModTag[] tags)`

Adds multiple categories.

```csharp
public ModInfoBuilder Tags(params ModTag[] tags)
```

#### `ProgressionImpact(ProgressionImpact progression)`

Sets the impact on progression integrity.

```csharp
public ModInfoBuilder ProgressionImpact(ProgressionImpact progression)
```

#### `DifficultyImpact(DifficultyImpact difficulty)`

Sets the impact on game difficulty.

```csharp
public ModInfoBuilder DifficultyImpact(DifficultyImpact difficulty)
```

#### `ContentInterface(IModContentInterface contentInterface)`

Sets the content interface exposed by the mod.

```csharp
public ModInfoBuilder ContentInterface(IModContentInterface contentInterface)
```

#### `Icon(IRefResource<Sprite>? icon)`

Sets a custom mod icon.

```csharp
public ModInfoBuilder Icon(IRefResource<Sprite>? icon)
```

**Note**: If not provided, ProfileMod will automatically try to load `icon.png` from the mod's directory.

#### `Build()`

Constructs the final `ModInfo`.

```csharp
public ModInfo Build()
```

## Enum: `ModTag`

Flags enum describing high-level categories.

| Value | Flag | Description |
|-------|------|-------------|
| `None` | `0` | No category specified |
| `Content` | `1 << 0` | Adds or changes gameplay content |
| `Utility` | `1 << 1` | Utility mod for player or gameplay support |
| `Library` | `1 << 2` | Library or framework used by other mods |
| `Development` | `1 << 3` | Development, debugging, or diagnostics tool |
| `QoL` | `1 << 4` | Quality of Life improvement |

### Combining Tags

```csharp
builder.Tag(ModTag.Content | ModTag.QoL);
// or
builder.Tags(ModTag.Content, ModTag.QoL);
```

## Enum: `ModKind`

Defines the kind of mod info.

| Value | Description |
|-------|-------------|
| `Content` | Regular content mod |
| `Unknown` | Unknown or non-content plugin |

## Enum: `ProgressionImpact`

Describes how a mod impacts the integrity of game progression.

| Value | Description | Safe? |
|-------|-------------|-------|
| `None` (0) | Does not affect progression. Safe for QoL, localization, UI mods. | ✅ Safe |
| `Potential` (10) | Could affect progression only if deliberately used. Examples: Unity Explorer, debug console. | ✅ Safe |
| `OnUse` (20) | Affects progression when triggered by the player. Example: a cheat menu the user opens manually. | ❌ Would block |
| `Passive` (30) | Affects progression automatically, without player action. Examples: auto-farm, always-on modifiers. | ❌ Would block |

### Guidelines

- **QoL mods, translations, UI tweaks** → `None`
- **Debug tools** → `Potential` (safe unless deliberately used)
- **Cheat menus** → `OnUse` (blocks when activated)
- **Auto-farm, god mode** → `Passive` (always blocks)

## Enum: `DifficultyImpact`

Flags enum describing how a mod changes game difficulty.

| Value | Flag | Description |
|-------|------|-------------|
| `None` | `0` | No measurable change to difficulty |
| `Easier` | `1 << 0` | Makes the game easier |
| `Harder` | `1 << 1` | Makes the game harder |
| `Mixed` | `Easier \| Harder` | Both simplifies and complicates |

### Note

Difficulty impact is **independent** from progression impact. A mod may be safe for achievements while still making the game harder or easier.

## Class: `ModContentInfo`

Describes content categories and gameplay impact.

### Constructor

```csharp
public ModContentInfo(
    ModTag tags = ModTag.None,
    ProgressionImpact progression = ProgressionImpact.None,
    DifficultyImpact difficulty = DifficultyImpact.None)
```

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Tags` | `ModTag` | Categories assigned to the mod |
| `Progression` | `ProgressionImpact` | Impact on progression integrity |
| `Difficulty` | `DifficultyImpact` | Impact on game difficulty |

### Methods

#### `Has(ModTag tag)`

Returns true when the specified category is present.

```csharp
public bool Has(ModTag tag)
```

#### `Merge(ModContentInfo other)`

Merges with another mod's content info. Progression takes the stricter value; difficulty combines flags.

```csharp
public ModContentInfo Merge(ModContentInfo other)
```

#### `ToStringArray()`

Returns plain tag names for logs.

```csharp
public string[] ToStringArray()
```

#### `GetLocalizedTags()`

Returns localizable tag names for UI.

```csharp
public string[] GetLocalizedTags()
```

## Class: `ModInfo`

Final information about a loaded mod.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Kind` | `ModKind` | Kind of mod info |
| `Id` | `string` | Unique plugin GUID |
| `Name` | `string` | Human-readable plugin name |
| `Version` | `Version` | Plugin version |
| `ContentInfo` | `ModContentInfo` | Content categories and gameplay impact |
| `Description` | `string` | Human-readable description |
| `Authors` | `IReadOnlyList<string>` | List of mod authors |
| `ContentInterface` | `IModContentInterface?` | Content interface exposed by the mod |
| `Icon` | `IRefResource<Sprite>?` | Mod icon |

### Static Methods

#### `CreateContent()`

Creates content mod info.

```csharp
public static ModInfo CreateContent(
    ModMetadata metadata,
    ModContentInfo contentInfo,
    string description,
    IReadOnlyCollection<string> authors,
    IModContentInterface? contentInterface,
    IRefResource<Sprite>? icon)
```

## Struct: `ModMetadata`

Technical plugin metadata extracted by ProfileMod from BepInEx.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `string` | Unique plugin GUID |
| `Name` | `string` | Human-readable plugin name |
| `Version` | `Version` | Plugin version |
| `Location` | `string?` | Plugin assembly location |
| `Directory` | `string?` | Directory containing the plugin assembly |

## Interface: `IModContentInterface`

Marker interface for mods that expose content to other mods.

```csharp
public interface IModContentInterface
{
    // Reserved for future use
}
```

## Class: `CombinationContentInterface`

Combines multiple content interfaces.

```csharp
public class CombinationContentInterface(params IModContentInterface[] interfaces) : IModContentInterface
```

## Extension Methods

### `ProgressionImpactExtensions`

#### `ToDisplayName()`

Returns plain name for logs.

```csharp
public static string ToDisplayName(this ProgressionImpact progressionImpact)
```

#### `ToDisplayLocalizedName()`

Returns localizable name for UI.

```csharp
public static string ToDisplayLocalizedName(this ProgressionImpact progressionImpact)
```

### `DifficultyImpactExtensions`

#### `ToDisplayName()`

Returns plain name for logs.

```csharp
public static string ToDisplayName(this DifficultyImpact difficultyImpact)
```

#### `ToDisplayLocalizedName()`

Returns localizable name for UI.

```csharp
public static string ToDisplayLocalizedName(this DifficultyImpact difficultyImpact)
```

## Complete Example

```csharp
[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, "1.0.0")]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class MyContentMod : BaseUnityPlugin, IContentPlugin
{
    public const string PLUGIN_GUID = "com.example.mycontentmod";
    public const string PLUGIN_NAME = "My Content Mod";
    
    public Registration Registration { get; private set; }
    
    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder
            .Authors("Your Name", "Co-Author")
            .LocalizedDescription(b => b
                .English("Adds 10 new relics and 5 status effects")
                .Russian("Добавляет 10 новых реликвий и 5 эффектов статуса")
                .Build())
            .Tag(ModTag.Content)
            .ProgressionImpact(ProgressionImpact.OnUse)
            .DifficultyImpact(DifficultyImpact.Easier)
            .Icon(new FileRefResource<Sprite>("icon.png"));
    }
    
    public void Awake()
    {
        // Initialize your mod
        ProfileModApi.RegisterModInfo(PLUGIN_GUID, () => this);
    }
    
    public void ContentRegister()
    {
        // Register content with ContentLib
    }
}
```

## Related

- [Mods API](mods-api.md) - Query information about loaded mods
- [ProfileMod API](profile-mod-api.md) - Main entry point
- [MiniLang](mini-lang.md) - Localization for descriptions
