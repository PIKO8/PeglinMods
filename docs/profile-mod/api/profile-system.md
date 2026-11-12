# Profile System

Profile types, management, and lifecycle.

## Namespace

```csharp
using ProfileMod.Systems;
using ProfileMod.Api.Profile;
using ProfileMod.Systems.SaveProfile;
```

## Class: `ProfileSystem`

Static class managing profiles.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `ProfileTypes` | `AbstractProfileType[]` | All registered profile types |

### Methods

#### `RegisterProfileType(AbstractProfileType profileType)`

Registers a new profile type.

```csharp
public static void RegisterProfileType(AbstractProfileType profileType)
```

#### `GetProfileType(string id)`

Gets a profile type by ID.

```csharp
public static AbstractProfileType? GetProfileType(string id)
```

#### `Bootstrap()`

Initializes the profile system.

```csharp
public static void Bootstrap()
```

**Note**: Called automatically by ProfileMod.

## Interface: `IReadOnlyProfile`

Read-only view of a profile.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `string` | Unique profile identifier |
| `Name` | `string` | Display name |
| `Type` | `string?` | Profile type identifier |
| `DirectoryPath` | `string?` | File system path for profile data |
| `IsVanilla` | `bool` | True for the default vanilla profile |
| `CanUnlockAchievements` | `bool` | Whether achievements are enabled |
| `RefIcon` | `IRefResource<Sprite>?` | Profile icon sprite |

## Class: `Profile`

Full profile implementation.

### Static Methods

#### `Create(string id, string name, string? type)`

Creates a new profile.

```csharp
public static Profile Create(string id, string name, string? type)
```

**Example**:
```csharp
var profile = Profile.Create("my_profile", "My Profile", "simple");
```

#### `GetOrCreateVanilla(IRefResource<Sprite>? icon = null)`

Gets or creates the vanilla profile.

```csharp
public static Profile GetOrCreateVanilla(IRefResource<Sprite>? icon = null)
```

### Methods

#### `WriteTo(JObject jo)`

Serializes to JSON.

```csharp
public void WriteTo(JObject jo)
```

#### `ReadFrom(JObject jo)`

Deserializes from JSON.

```csharp
public static Profile? ReadFrom(JObject jo)
```

## Abstract Class: `AbstractProfileType`

Base class for profile types.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `string` | Unique type identifier |

## Class: `SimpleProfileType`

Default profile type.

### Static Properties

| Property | Type | Description |
|----------|------|-------------|
| `Instance` | `SimpleProfileType` | Singleton instance |

## Abstract Class: `AbstractSaveProfile`

Base class for save profile metadata.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `TypeKey` | `Key` | Profile type key |

### Methods

#### `LoadProfile()`

Loads the profile.

```csharp
public abstract Profile LoadProfile()
```

#### `WriteTo(JObject jo)`

Serializes to JSON.

```csharp
public virtual void WriteTo(JObject jo)
```

### Static Methods

#### `ReadFrom(JObject jo)`

Deserializes from JSON.

```csharp
public static AbstractSaveProfile? ReadFrom(JObject jo)
```

### Static Events

#### `OnBootstrap`

Fired during bootstrap to register custom profile types.

```csharp
public static event Action<Action<Key, Func<JObject, AbstractSaveProfile>>>? OnBootstrap
```

**Example**:
```csharp
AbstractSaveProfile.OnBootstrap += set =>
{
    set(MyCustomSaveProfile.Key, MyCustomSaveProfile.Create);
};
```

## Class: `SimpleSaveProfile`

Default save profile implementation.

### Static Properties

| Property | Type | Description |
|----------|------|-------------|
| `Key` | `Key` | Profile type key |

### Static Methods

#### `Create(JObject jo)`

Creates from JSON.

```csharp
public static SimpleSaveProfile Create(JObject jo)
```

## Complete Examples

### Accessing Current Profile

```csharp
public class MyMod : MonoBehaviour
{
    public void Start()
    {
        var profile = ProfileModApi.GetCurrentProfile();
        if (profile != null)
        {
            Console.WriteLine($"Current profile: {profile.Name}");
            Console.WriteLine($"Is vanilla: {profile.IsVanilla}");
            Console.WriteLine($"Can unlock achievements: {profile.CanUnlockAchievements}");
        }
    }
}
```

### Listening to Profile Changes

```csharp
public class ProfileAwareMod : MonoBehaviour
{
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
        Console.WriteLine($"Switched to profile: {profile.Name}");
        
        // Load profile-specific data
        LoadProfileData(profile);
    }
    
    private void LoadProfileData(IReadOnlyProfile profile)
    {
        // Load data for this profile
    }
}
```

### Custom Profile Type

```csharp
public class MyCustomProfile : Profile
{
    public string CustomData { get; set; } = "";
    
    public static MyCustomProfile Create(string id, string name)
    {
        return new MyCustomProfile
        {
            Id = id,
            Name = name,
            DirectoryPath = id,
            Type = "custom"
        };
    }
}

public class MyCustomSaveProfile : AbstractSaveProfile
{
    public string CustomData { get; set; } = "";
    
    public MyCustomSaveProfile() : base(Key) { }
    
    public static readonly Key Key = new Key("custom", "my_custom_profile");
    
    public override Profile LoadProfile()
    {
        var profile = MyCustomProfile.Create("custom_" + Guid.NewGuid(), "Custom Profile");
        profile.CustomData = CustomData;
        return profile;
    }
    
    public override void WriteTo(JObject jo)
    {
        base.WriteTo(jo);
        jo["CustomData"] = CustomData;
    }
    
    public static MyCustomSaveProfile Create(JObject jo)
    {
        var profile = new MyCustomSaveProfile();
        profile.CustomData = jo["CustomData"]?.Value<string>() ?? "";
        return profile;
    }
}

// Register in bootstrap
public class MyMod : BaseUnityPlugin
{
    public void Awake()
    {
        AbstractSaveProfile.OnBootstrap += set =>
        {
            set(MyCustomSaveProfile.Key, MyCustomSaveProfile.Create);
        };
    }
}
```

## Profile File Structure

```
Application.persistentDataPath/
├── Profiles/
│   ├── profile_1/
│   │   ├── profile.json
│   │   ├── Base.data
│   │   ├── Base.data.bak
│   │   ├── Run.data
│   │   ├── Stats.data
│   │   └── Custom.data
│   └── profile_2/
│       ├── profile.json
│       └── ... (save files)
├── Save_0.data  (vanilla)
└── Stats_0.data (vanilla)
```

## Related

- [ProfileMod API](profile-mod-api.md) - Main entry point
- [Save API](save-api.md) - Store and load data
- [Custom Save Types](custom-save-types.md) - Define save file types
