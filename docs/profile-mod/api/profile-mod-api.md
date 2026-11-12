# ProfileMod API

Main entry point for interacting with ProfileMod.

## Namespace

```csharp
using ProfileMod;
```

## Static Class: `ProfileModApi`

Provides static access to profile operations.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Instance` | `ProfileModApiImpl` | Gets the singleton instance |
| `IsLoadingProfile` | `bool` | True when a profile is being loaded |
| `Profiles` | `IReadOnlyDictionary<string, IReadOnlyProfile>?` | All loaded profiles, keyed by ID |
| `IsBeta` | `bool` | Always returns `true` (beta flag) |

### Methods

#### `GetCurrentProfile()`

Gets the currently active profile.

```csharp
public static IReadOnlyProfile? GetCurrentProfile()
```

**Returns**: The current profile, or `null` if no profile is loaded.

**Example**:
```csharp
var profile = ProfileModApi.GetCurrentProfile();
if (profile != null)
{
    Console.WriteLine($"Playing on profile: {profile.Name}");
}
```

#### `RegisterModInfo()`

Registers mod information for display in the profile screen.

```csharp
public static void RegisterModInfo(string pluginGuid, Func<object> infoProviderFactory)
```

**Parameters**:
- `pluginGuid`: The BepInEx plugin GUID
- `infoProviderFactory`: Factory that returns either `IModInfoHolder` or `ModInfo`

**Example**:
```csharp
ProfileModApi.RegisterModInfo(PLUGIN_GUID, () => this);
```

### Events

#### `OnProfileLoaded`

Fired when a profile is loaded.

```csharp
public static event Action<IReadOnlyProfile>? OnProfileLoaded
```

**Example**:
```csharp
ProfileModApi.OnProfileLoaded += profile =>
{
    Console.WriteLine($"Profile loaded: {profile.Name}");
    // Load your mod's data for this profile
};
```

## Class: `ProfileModApiImpl`

Instance-based access to profile operations.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `IsLoadingProfile` | `bool` | True when a profile is being loaded |
| `CurrentProfile` | `IReadOnlyProfile?` | The currently active profile |
| `Profiles` | `IReadOnlyDictionary<string, IReadOnlyProfile>?` | All loaded profiles |

### Events

| Event | Type | Description |
|-------|------|-------------|
| `OnProfileLoaded` | `Action<IReadOnlyProfile>?` | Fired when a profile is loaded |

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

### Example

```csharp
var profile = ProfileModApi.GetCurrentProfile();
if (profile != null)
{
    Console.WriteLine($"Profile ID: {profile.Id}");
    Console.WriteLine($"Profile Name: {profile.Name}");
    Console.WriteLine($"Is Vanilla: {profile.IsVanilla}");
    Console.WriteLine($"Achievements: {profile.CanUnlockAchievements}");
    Console.WriteLine($"Path: {profile.DirectoryPath}");
}
```

## Class: `Profile`

Full profile implementation with write access.

### Static Methods

#### `Create()`

Creates a new profile instance.

```csharp
public static Profile Create(string id, string name, string? type)
```

#### `GetOrCreateVanilla()`

Gets or creates the vanilla profile.

```csharp
public static Profile GetOrCreateVanilla(IRefResource<Sprite>? icon = null)
```

### Methods

#### `WriteTo()`

Serializes profile to JSON.

```csharp
public void WriteTo(JObject jo)
```

#### `ReadFrom()`

Deserializes profile from JSON.

```csharp
public static Profile? ReadFrom(JObject jo)
```

## Related

- [Profile System](profile-system.md) - Profile types and management
- [Save API](save-api.md) - Store and load custom data
- [Mod Info System](mod-info.md) - Describe your mod
