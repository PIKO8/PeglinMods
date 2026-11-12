# Custom Data Serializer

Low-level serializer implementation for custom save types.

## Namespace

```csharp
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
```

## Interface: `IDataSerializer`

Interface for data serializers.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Type` | `CustomSaveType` | The save type this serializer handles |

### Methods

| Method | Description |
|--------|-------------|
| `Load<T>(string key)` | Loads data by key |
| `Save<T>(string key, T value)` | Saves data by key |
| `TryLoad<T>(string key, out T value)` | Tries to load data |
| `Has(string key)` | Checks if key exists |
| `Delete(string key)` | Deletes data by key |
| `SaveFile()` | Saves all data to disk |
| `LoadFile()` | Loads all data from disk |
| `DeleteFile()` | Deletes the save file |
| `CreateBackup()` | Creates a backup |
| `RestoreBackup()` | Restores from backup |

## Interface: `IUnsafeDataSerializer`

Extended interface with direct data access.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Data` | `Dictionary<string, ISerializable>` | Raw data dictionary |

## Class: `CustomDataSerializer`

Custom serializer for profile-specific saves.

### Constructor

```csharp
public CustomDataSerializer(CustomSaveType type, ICustomFileSystemInterface fileInterface)
```

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Type` | `CustomSaveType` | Save type |
| `FileInterface` | `ICustomFileSystemInterface` | File system interface |
| `Data` | `Dictionary<string, ISerializable>` | Raw data |

### Methods

All methods from `IDataSerializer` and `IUnsafeDataSerializer`.

## Class: `OriginalDataSerializer`

Serializer for original game save types.

### Constructor

```csharp
public OriginalDataSerializer(CustomSaveType type)
```

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Type` | `CustomSaveType` | Custom save type |
| `Original` | `DataSerializer.SaveType` | Original game save type |

### Methods

All methods from `IDataSerializer` and `IUnsafeDataSerializer`.

## Usage Examples

### Creating a Custom Serializer

```csharp
var fileSystem = new StandardCustomFileSystemInterface(profileId);
var serializer = new CustomDataSerializer(CustomSaveTypes.Custom, fileSystem);

// Use the serializer
serializer.SaveModData("key", myData);
var data = serializer.LoadModData<MyData>("key");
```

### Direct Data Access

```csharp
if (serializer is IUnsafeDataSerializer unsafeSerializer)
{
    var data = unsafeSerializer.Data;
    Console.WriteLine($"Loaded {data.Count} items");
    
    // Direct manipulation
    data["myKey"] = new Item<MyData> { Value = myData };
    
    // Save to disk
    unsafeSerializer.SaveFile();
}
```

## Related

- [Save API](save-api.md) - Higher-level save operations
- [Custom Save Types](custom-save-types.md) - Define save types
- [Mod Data Container](mod-data-container.md) - Serialization wrapper
