# Custom Save Types

Define custom save file types for profile-specific data.

## Namespace

```csharp
using ProfileMod.Api.Files.Type;
```

## Class: `CustomSaveType`

Represents a custom save file type.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Name` | `string` | Unique name identifier |
| `File` | `string` | File name on disk |
| `Backup` | `CustomSaveType?` | Backup type for this save type |
| `Original` | `DataSerializer.SaveType?` | Original game save type (if wrapping) |

### Constructor

```csharp
internal CustomSaveType(
    string name,
    string file,
    DataSerializer.SaveType? original = null,
    CustomSaveType? backup = null)
```

## Static Class: `CustomSaveTypes`

Registry of predefined save types.

### Static Fields

#### Game Save Types

| Field | File | Original | Backup | Description |
|-------|------|----------|--------|-------------|
| `Base` | `Base.data` | `BASE` | `Backup` | Main save file |
| `Backup` | `Base.data.bak` | `BACKUP` | - | Backup of main save |
| `Run` | `Run.data` | `RUN` | - | Current run data |
| `Stats` | `Stats.data` | `STATS` | - | Statistics data |

#### Custom Save Types

| Field | File | Description |
|-------|------|-------------|
| `Custom` | `Custom.data` | General custom data |
| `CustomBackup` | `Custom.data.bak` | Backup for custom data |

#### Deprecated

| Field | File | Original | Description |
|-------|------|----------|-------------|
| `OldBase` | `Base.data.bak.base` | `OLD_BASE` | Old backup format (deprecated) |

### Methods

#### `GetOrCreate(string name, string file, DataSerializer.SaveType? original, CustomSaveType? backup)`

Gets or creates a custom save type.

```csharp
public static CustomSaveType GetOrCreate(
    string name,
    string file,
    DataSerializer.SaveType? original,
    CustomSaveType? backup = null)
```

**Parameters**:
- `name`: Unique name identifier
- `file`: File name on disk
- `original`: Original game save type (optional)
- `backup`: Backup type (optional)

**Returns**: The existing or newly created save type.

**Example**:
```csharp
var myType = CustomSaveTypes.GetOrCreate(
    "mymod_custom",
    "MyModCustom.data",
    null,
    CustomSaveTypes.CustomBackup
);
```

#### `GetOrCreate(string name, string file, CustomSaveType? backup)`

Simplified overload for custom types without original mapping.

```csharp
public static CustomSaveType GetOrCreate(
    string name,
    string file,
    CustomSaveType? backup = null)
```

#### `Get(string name)`

Gets a save type by name.

```csharp
public static CustomSaveType? Get(string name)
```

**Returns**: The save type, or `null` if not found.

#### `FromOriginal(DataSerializer.SaveType original)`

Gets a custom type from its original game type.

```csharp
public static CustomSaveType? FromOriginal(DataSerializer.SaveType original)
```

**Returns**: The custom type, or `null` if not found.

## Creating Custom Save Types

### Example 1: Simple Custom Type

```csharp
public static class MySaveTypes
{
    public static readonly CustomSaveType PlayerStats = CustomSaveTypes.GetOrCreate(
        "mymod_player_stats",
        "PlayerStats.data",
        null,
        CustomSaveTypes.CustomBackup
    );
}

// Usage
var serializer = SaveApi.Instance.GetSerializer(MySaveTypes.PlayerStats);
serializer.SaveModData("stats", playerStats);
```

### Example 2: Type with Game Save Mapping

```csharp
public static class MySaveTypes
{
    public static readonly CustomSaveType ExtendedBase = CustomSaveTypes.GetOrCreate(
        "mymod_extended_base",
        "ExtendedBase.data",
        DataSerializer.SaveType.BASE,
        CustomSaveTypes.CustomBackup
    );
}
```

## Class: `CustomSaveTypeFormatter`

Odin serializer formatter for `CustomSaveType`.

```csharp
public class CustomSaveTypeFormatter : MinimalBaseFormatter<CustomSaveType>
```

This formatter automatically serializes and deserializes `CustomSaveType` by name, ensuring type safety across save/load cycles.

## Architecture

```
CustomSaveTypes (Registry)
├── Base (Base.data)
│   └── Backup (Base.data.bak)
├── Run (Run.data)
├── Stats (Stats.data)
├── Custom (Custom.data)
│   └── CustomBackup (Custom.data.bak)
└── [Your Custom Types]
```

## Save File Locations

When using profiles, save files are stored in:

```
Application.persistentDataPath/Profiles/{profileId}/{fileName}
```

For the vanilla profile, files are stored in:

```
Application.persistentDataPath/{fileName}
```

## Related

- [Save API](save-api.md) - Store and load custom data
- [Mod Data Container](mod-data-container.md) - Serialization wrapper
- [CustomDataSerializer](custom-data-serializer.md) - Serializer implementation
