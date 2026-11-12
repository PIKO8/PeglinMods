# Mod Data Container

Serialization wrapper for storing mod data in save files.

## Namespace

```csharp
using ProfileMod.Api.Files;
```

## Class: `ModDataContainer`

Wraps serialized data with metadata for type safety.

### Fields

| Field | Type | Description |
|-------|------|-------------|
| `TypeName` | `string` | Full type name of the serialized data |
| `Payload` | `byte[]` | Serialized binary data |
| `Timestamp` | `long` | Unix timestamp when the data was saved |

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `HasPayload` | `bool` | True if payload is not empty |

### Static Methods

#### `Create<T>(T value)`

Creates a new container with serialized data.

```csharp
public static ModDataContainer Create<T>(T value)
```

**Parameters**:
- `value`: The data to serialize

**Returns**: A new `ModDataContainer` with the serialized data.

**Example**:
```csharp
var container = ModDataContainer.Create(myData);
// container.Payload now contains the binary data
// container.TypeName contains the full type name
```

#### `Load<T>(ISerializable serializable)`

Deserializes data from a container.

```csharp
public static T? Load<T>(ISerializable serializable)
```

**Parameters**:
- `serializable`: The serializable object (must be `ModDataContainer`)

**Returns**: The deserialized data, or `default` if the object is not a `ModDataContainer`.

**Example**:
```csharp
var container = ModDataContainer.Create(myData);
var loaded = ModDataContainer.Load<MyData>(container);
```

#### `GetKey<T>()`

Gets the serialization key for a type.

```csharp
public static string GetKey<T>()
```

**Returns**: The full type name, or the short name if full name is null.

**Example**:
```csharp
var key = ModDataContainer.GetKey<MyData>();
// Returns: "MyNamespace.MyData"
```

## Class: `SaveModDataContainer`

Integration with the game's save system.

### Constructor

```csharp
public SaveModDataContainer(
    ModDataContainer container,
    CustomSaveType saveType,
    bool deleteOnLose)
```

```csharp
public SaveModDataContainer(
    ModDataContainer container,
    DataSerializer.SaveType saveType,
    bool deleteOnLose)
```

### Fields

| Field | Type | Description |
|-------|------|-------------|
| `Container` | `ModDataContainer` | The wrapped data container |
| `SaveType` | `string` | Name of the save type |
| `SaveTypeCache` | `CustomSaveType?` | Cached save type (not serialized) |

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Name` | `string` | Override of `SaveObjectData.Name`, returns `Container.TypeName` |

### Methods

#### `Save()`

Saves the container to disk.

```csharp
public new void Save()
```

**Example**:
```csharp
var container = ModDataContainer.Create(myData);
var saveContainer = new SaveModDataContainer(container, CustomSaveTypes.Run, true);
saveContainer.Save();
```

#### `Load(IDataSerializer serializer, string name)`

Static method to load a container.

```csharp
public static SaveModDataContainer? Load(IDataSerializer serializer, string name)
```

#### `Load(CustomSaveType saveType, string name)`

Static method to load a container by save type.

```csharp
public static SaveModDataContainer? Load(CustomSaveType saveType, string name)
```

**Example**:
```csharp
var saveContainer = SaveModDataContainer.Load(CustomSaveTypes.Run, "myData");
if (saveContainer != null)
{
    var data = ModDataContainer.Load<MyData>(saveContainer.Container);
}
```

## Complete Example: Saving Custom Data

```csharp
[Serializable]
public class MyModSaveData : ISerializable
{
    [SerializeField]
    public int Counter;
    
    [SerializeField]
    public List<string> Achievements = new();
}

public class MyMod
{
    public void SaveData()
    {
        var data = new MyModSaveData
        {
            Counter = 42,
            Achievements = new List<string> { "FirstWin", "BossSlayer" }
        };
        
        // Create container
        var container = ModDataContainer.Create(data);
        
        // Wrap for save system
        var saveContainer = new SaveModDataContainer(
            container,
            CustomSaveTypes.Run,
            deleteOnLose: false
        );
        
        // Save to disk
        saveContainer.Save();
    }
    
    public MyModSaveData? LoadData()
    {
        // Load from disk
        var saveContainer = SaveModDataContainer.Load(
            CustomSaveTypes.Run,
            ModDataContainer.GetKey<MyModSaveData>()
        );
        
        if (saveContainer == null)
        {
            Console.WriteLine("No save data found");
            return null;
        }
        
        // Deserialize
        var data = ModDataContainer.Load<MyModSaveData>(saveContainer.Container);
        
        if (data == null)
        {
            Console.WriteLine("Failed to deserialize save data");
            return null;
        }
        
        Console.WriteLine($"Loaded: Counter = {data.Counter}");
        return data;
    }
}
```

## Integration with CustomRelicManager

ContentLib's `CustomRelicManager` uses `ModDataContainer` to save countdown driver states:

```csharp
// From CustomRelicManager.cs
internal void Save()
{
    var saveData = new CustomRelicManagerSaveData
    {
        RelicCountdownDrivers = RelicCountdownDrivers
    };
    var container1 = ModDataContainer.Create(saveData);
    var container2 = new SaveModDataContainer(container1, CustomSaveTypes.Run, true);
    container2.Save();
}

internal void Load()
{
    var container = SaveModDataContainer.Load(
        CustomSaveTypes.Run,
        ModDataContainer.GetKey<CustomRelicManagerSaveData>()
    );
    if (container != null)
    {
        var saveData = ModDataContainer.Load<CustomRelicManagerSaveData>(container.Container);
        if (saveData != null)
        {
            RelicCountdownDrivers = saveData.RelicCountdownDrivers;
        }
    }
}
```

## Related

- [Save API](save-api.md) - Higher-level save operations
- [Custom Save Types](custom-save-types.md) - Define new save file types
- [CustomRelicManager](../../content-lib/api/custom-relic-manager.md) - Example usage
