# Mod Data Store

Helper class for prefix-based key management in save system.

## Namespace

```csharp
using ProfileMod.Api.Files;
```

## Class: `ModDataStore`

Provides prefix-based key management for mod data.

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

## Usage Examples

### Basic Usage

```csharp
var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);
var store = new ModDataStore(serializer, "mymod");

// Save (stored as "mymod:settings")
store.Save("settings", new MySettings { Value = 42 });

// Load
var settings = store.Load<MySettings>("settings");

// Check
if (store.Has("settings"))
{
    Console.WriteLine("Settings exist");
}

// Delete
store.Delete("settings");
```

### Multiple Data Types

```csharp
var store = new ModDataStore(serializer, "mymod");

// Save different types
store.Save("player_stats", new PlayerStats { Level = 10 });
store.Save("inventory", new List<Item> { item1, item2 });
store.Save("settings", new GameSettings { Volume = 0.8f });

// Load
var stats = store.Load<PlayerStats>("player_stats");
var inventory = store.Load<List<Item>>("inventory");
var settings = store.Load<GameSettings>("settings");
```

### With Profile System

```csharp
public class ProfileDataManager : MonoBehaviour
{
    private ModDataStore? _store;
    
    public void OnEnable()
    {
        ProfileModApi.OnProfileLoaded += OnProfileLoaded;
    }
    
    public void OnDisable()
    {
        ProfileModApi.OnProfileLoaded -= OnProfileLoaded;
    }
    
    private void OnProfileLoaded(IReadOnlyProfile profile)
    {
        var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);
        if (serializer != null)
        {
            _store = new ModDataStore(serializer, "mymod");
            LoadProfileData();
        }
    }
    
    private void LoadProfileData()
    {
        if (_store == null) return;
        
        var data = _store.Load<MyModData>("data");
        if (data == null)
        {
            data = new MyModData();
            _store.Save("data", data);
        }
        
        Console.WriteLine($"Loaded profile data: {data}");
    }
    
    public void SaveProfileData(MyModData data)
    {
        _store?.Save("data", data);
    }
}
```

## Related

- [Save API](save-api.md) - Save system
- [Mod Data Container](mod-data-container.md) - Serialization wrapper
