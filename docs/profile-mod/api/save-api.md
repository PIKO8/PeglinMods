# Save API

Store and load custom data per profile using the save system.

## Namespace

```csharp
using ProfileMod.Api;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;
```

## Class: `SaveApi`

Singleton providing access to the save system.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Instance` | `SaveApi` | Singleton instance |
| `CustomFileSystem` | `ICustomFileSystemInterface?` | Custom file system for saves |

### Events

| Event | Type | Description |
|-------|------|-------------|
| `OnInit` | `Action?` | Fired when the save system is initialized |

### Methods

#### `GetSerializer(CustomSaveType type)`

Gets a serializer for the specified save type.

```csharp
public IDataSerializer? GetSerializer(CustomSaveType type)
```

**Parameters**:
- `type`: The save type to get serializer for

**Returns**: The serializer, or `null` if the file system is not initialized.

**Example**:
```csharp
var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);
if (serializer != null)
{
    serializer.SaveModData("myKey", myData);
}
```

## Interface: `IDataSerializer`

Serializer for storing and loading data.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Type` | `CustomSaveType` | The save type this serializer handles |

### Methods

#### `Load<T>(string key)`

Loads data by key.

```csharp
public T? Load<T>(string key)
```

**Returns**: The loaded data, or `default` if not found.

#### `Save<T>(string key, T value)`

Saves data by key.

```csharp
public void Save<T>(string key, T value)
```

#### `TryLoad<T>(string key, out T value)`

Tries to load data by key.

```csharp
public bool TryLoad<T>(string key, out T value)
```

**Returns**: `true` if data was found and loaded.

#### `Has(string key)`

Checks if a key exists.

```csharp
public bool Has(string key)
```

#### `Delete(string key)`

Deletes data by key.

```csharp
public bool Delete(string key)
```

#### `SaveFile()`

Saves all data to disk.

```csharp
public void SaveFile()
```

#### `LoadFile()`

Loads all data from disk.

```csharp
public void LoadFile()
```

#### `DeleteFile()`

Deletes the save file from disk.

```csharp
public void DeleteFile()
```

#### `CreateBackup()`

Creates a backup of the save file.

```csharp
public void CreateBackup()
```

#### `RestoreBackup()`

Restores from backup.

```csharp
public void RestoreBackup()
```

## Extension Methods: `ModDataSerializerExtensions`

Convenience methods for storing mod data.

### `SaveModData<T>()`

Saves mod data with automatic serialization.

```csharp
public static void SaveModData<T>(
    this IDataSerializer serializer,
    string key,
    T value,
    bool saveFile = true)
```

**Parameters**:
- `serializer`: The serializer to use
- `key`: Unique key for the data
- `value`: The data to save
- `saveFile`: Whether to immediately save to disk

**Example**:
```csharp
var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);
serializer.SaveModData("myMod:settings", new MySettings { Value = 42 });
```

### `LoadModData<T>()`

Loads mod data with automatic deserialization.

```csharp
public static T? LoadModData<T>(this IDataSerializer serializer, string key)
```

**Returns**: The loaded data, or `default` if not found.

**Example**:
```csharp
var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);
var settings = serializer.LoadModData<MySettings>("myMod:settings");
if (settings != null)
{
    Console.WriteLine($"Loaded: {settings.Value}");
}
```

### `TryLoadModData<T>()`

Tries to load mod data.

```csharp
public static bool TryLoadModData<T>(this IDataSerializer serializer, string key, out T? value)
```

**Returns**: `true` if data was found and loaded.

**Example**:
```csharp
var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);
if (serializer.TryLoadModData<MySettings>("myMod:settings", out var settings))
{
    Console.WriteLine($"Loaded: {settings!.Value}");
}
```

### `DeleteModData()`

Deletes mod data.

```csharp
public static bool DeleteModData(this IDataSerializer serializer, string key, bool saveFile = true)
```

**Returns**: `true` if data was deleted.

## Class: `ModDataStore`

Helper class for prefix-based key management.

### Constructor

```csharp
public ModDataStore(IDataSerializer serializer, string prefix)
```

**Parameters**:
- `serializer`: The serializer to use
- `prefix`: Prefix for all keys

### Methods

#### `Save<T>(string key, T value, bool saveFile = true)`

Saves data with automatic prefix.

```csharp
public void Save<T>(string key, T value, bool saveFile = true)
```

**Note**: The key will be stored as `{prefix}:{key}`.

#### `Load<T>(string key)`

Loads data with automatic prefix.

```csharp
public T? Load<T>(string key)
```

#### `TryLoad<T>(string key, out T? value)`

Tries to load data.

```csharp
public bool TryLoad<T>(string key, out T? value)
```

#### `Has(string key)`

Checks if a key exists.

```csharp
public bool Has(string key)
```

#### `Delete(string key, bool saveFile = true)`

Deletes data.

```csharp
public bool Delete(string key, bool saveFile = true)
```

### Example

```csharp
var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);
var store = new ModDataStore(serializer, "mymod");

// Save with prefix (stored as "mymod:settings")
store.Save("settings", new MySettings { Value = 42 });

// Load with prefix
var settings = store.Load<MySettings>("settings");

// Check existence
if (store.Has("settings"))
{
    Console.WriteLine("Settings exist");
}

// Delete
store.Delete("settings");
```

## Interface: `ICustomFileSystemInterface`

Implement this to provide custom file system behavior.

### Methods

```csharp
public interface ICustomFileSystemInterface
{
    void SaveFile(CustomSaveType type, byte[] bytes);
    bool LoadFile(CustomSaveType type, ref byte[] bytes);
    void CreateBackupSave(CustomSaveType type);
    void RestoreBackupSave(CustomSaveType type);
    void DeleteFile(CustomSaveType type);
}
```

### Default Implementation: `StandardCustomFileSystemInterface`

Standard implementation that stores files in the profile directory.

```csharp
public class StandardCustomFileSystemInterface(string profileId) : ICustomFileSystemInterface
```

**Example**:
```csharp
var fileSystem = new StandardCustomFileSystemInterface(profile.Id);
SaveApi.Instance.Init(fileSystem);
```

## Complete Example

```csharp
[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, "1.0.0")]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class MyMod : BaseUnityPlugin
{
    public const string PLUGIN_GUID = "com.example.mymod";
    public const string PLUGIN_NAME = "My Mod";
    
    private ModDataStore? _store;
    
    public void Awake()
    {
        ProfileModApi.OnProfileLoaded += OnProfileLoaded;
    }
    
    private void OnProfileLoaded(IReadOnlyProfile profile)
    {
        var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);
        if (serializer != null)
        {
            _store = new ModDataStore(serializer, "mymod");
            
            // Load existing data
            var data = _store.Load<MyData>("data");
            if (data == null)
            {
                // Initialize new data
                data = new MyData { Counter = 0 };
                _store.Save("data", data);
            }
            
            Console.WriteLine($"Loaded data: Counter = {data.Counter}");
        }
    }
    
    public void Update()
    {
        if (_store != null && Input.GetKeyDown(KeyCode.Space))
        {
            var data = _store.Load<MyData>("data");
            if (data != null)
            {
                data.Counter++;
                _store.Save("data", data);
                Console.WriteLine($"Counter incremented: {data.Counter}");
            }
        }
    }
}

[Serializable]
public class MyData
{
    public int Counter;
}
```

## Related

- [Mod Data Container](mod-data-container.md) - Serialization wrapper
- [Custom Save Types](custom-save-types.md) - Define new save file types
- [ProfileMod API](profile-mod-api.md) - Main entry point
