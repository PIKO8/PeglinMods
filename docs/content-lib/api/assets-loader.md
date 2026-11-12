# AssetsLoader

Automatic sprite loading from mod folders.

## Namespace

```csharp
using ContentLib.Api;
```

## Class: `AssetsLoader`

Loads sprites from a directory structure.

### Constructor

```csharp
public AssetsLoader(string path, string modName)
```

**Parameters**:
- `path`: Base directory path for assets
- `modName`: Mod name for logging

**Example**:
```csharp
var folder = Path.GetDirectoryName(Info.Location);
AssetsLoader = new AssetsLoader(Path.Combine(folder, "Assets"), "MyMod");
```

### Methods

#### `GetSprite(string key)`

Gets a sprite by key.

```csharp
public Sprite GetSprite(string key)
```

**Parameters**:
- `key`: Sprite key (path relative to base directory, without extension)

**Returns**: The sprite, or `null` if not found.

**Example**:
```csharp
var sprite = AssetsLoader.GetSprite("Relics/my_relic");
```

#### `LoadAllSpritesFromDirectory(string directoryPath)`

Loads all sprites from a directory and subdirectories.

```csharp
public void LoadAllSpritesFromDirectory(string directoryPath)
```

**Note**: Called automatically in constructor.

#### `LoadSpriteFromFile(string filePath)`

Loads a sprite from a specific file.

```csharp
public void LoadSpriteFromFile(string filePath)
```

#### `LoadSprite(string relativePath)`

Loads a sprite by relative path.

```csharp
public void LoadSprite(string relativePath)
```

**Parameters**:
- `relativePath`: Path relative to base directory (without extension)

## Directory Structure

```
MyMod/
├── MyMod.dll
└── Assets/
    ├── Relics/
    │   ├── fire_relic.png
    │   └── ice_relic.png
    ├── StatusEffect/
    │   ├── burn.png
    │   └── poison.png
    └── Icons/
        └── my_icon.png
```

### Key Format

Keys use forward slashes and omit the `.png` extension:

- `Relics/fire_relic` → `Assets/Relics/fire_relic.png`
- `StatusEffect/burn` → `Assets/StatusEffect/burn.png`
- `Icons/my_icon` → `Assets/Icons/my_icon.png`

## Usage Examples

### Basic Usage

```csharp
public class MyMod : BaseUnityPlugin, IContentPlugin
{
    public Registration Registration { get; private set; }
    public AssetsLoader AssetsLoader { get; private set; }
    
    public void Awake()
    {
        var folder = Path.GetDirectoryName(Info.Location);
        AssetsLoader = new AssetsLoader(Path.Combine(folder, "Assets"), "MyMod");
        Registration = new Registration("mymod", "com.example.mymod", AssetsLoader);
    }
    
    public void ContentRegister()
    {
        // Sprites are automatically loaded and accessible
        Registration.Relic("fire_relic")
            .WithIcon("fire_relic")  // Loads from Assets/Relics/fire_relic.png
            .Register();
    }
}
```

### Manual Sprite Access

```csharp
public Sprite? GetCustomSprite(string name)
{
    return AssetsLoader.GetSprite($"Custom/{name}");
}
```

### In RelicBuilder

```csharp
Registration.Relic("my_relic")
    .WithIcon("my_relic")  // Automatically loads from Assets/Relics/my_relic.png
    .Register();
```

### In StatusEffectBuilder

```csharp
Registration.StatusEffect("my_effect")
    .WithIcon("my_effect")  // Automatically loads from Assets/StatusEffect/my_effect.png
    .Register();
```

## Image Requirements

- **Format**: PNG
- **Color Mode**: RGB or RGBA (with transparency)
- **Size**: Any size (will be loaded as-is)
- **Naming**: Use snake_case or camelCase for consistency

## Related

- [IContentPlugin](ic-content-plugin.md) - Plugin interface
- [Registration](registration.md) - Content registration
- [RelicBuilder](relic-builder.md) - Use sprites in relics
- [StatusEffectBuilder](status-effect-builder.md) - Use sprites in effects
