# CustomRelic

Base class for custom relics with full control over behavior.

## Namespace

```csharp
using ContentLib.Custom.Relic;
using Relics;
using UnityEngine;
```

## Class: `CustomRelic`

Base class for custom relics. Inherit from this for full control.

### Constructor

```csharp
public CustomRelic(Properties properties)
```

### Properties

| Property    | Type          | Description                    |
|-------------|---------------|--------------------------------|
| `Type`      | `RelicEffect` | The relic effect enum value    |
| `ModRelic`  | `ModRelic`    | Unity ScriptableObject wrapper |
| `Id`        | `string`      | Relic ID                       |
| `ModId`     | `string`      | Mod ID                         |
| `ModName`   | `string`      | Mod display name               |
| `Key`       | `string`      | Unique key (ModId:Id)          |
| `LocKeyRaw` | `string`      | Raw localization key           |

### Methods

#### `GetAdditionalData(string key)`

Gets additional data attached to the relic.

```csharp
public object? GetAdditionalData(string key)
```

**Example**:
```csharp
var damage = (int?)GetAdditionalData("damage") ?? 0;
```

#### `GetIcon()`

Gets the relic icon sprite.

```csharp
public virtual Sprite? GetIcon()
```

**Override** to provide custom icon logic.

#### `GetNameKey()`

Gets the localization key for the name.

```csharp
public virtual string? GetNameKey()
```

#### `GetDescriptionKey()`

Gets the localization key for the description.

```csharp
public virtual string? GetDescriptionKey()
```

#### `GetLockedInfoKey()`

Gets the localization key for locked info.

```csharp
public virtual string? GetLockedInfoKey()
```

#### `GetEnglishName()`

Gets the English name (fallback).

```csharp
public virtual string? GetEnglishName()
```

#### `GetEnglishDescription()`

Gets the English description (fallback).

```csharp
public virtual string? GetEnglishDescription()
```

#### `GetEnglishLockedInfo()`

Gets the English locked info (fallback).

```csharp
public virtual string? GetEnglishLockedInfo()
```

#### `GetGlobalRarity()`

Gets the global rarity.

```csharp
public virtual RelicRarity GetGlobalRarity()
```

#### `GetClassRarities()`

Gets class-specific rarities.

```csharp
public virtual Dictionary<Class, RelicRarity> GetClassRarities()
```

#### `CreateCountdownDriver()`

Creates a countdown driver for this relic.

```csharp
public virtual RelicCountdownDriver? CreateCountdownDriver()
```

**Override** to provide custom countdown logic.

**Example**:
```csharp
public override RelicCountdownDriver? CreateCountdownDriver()
{
    return RelicCountdownDrivers.Countdown(5);
}
```

### Lifecycle Methods

#### `OnReset()`

Called when the relic is reset.

```csharp
public virtual void OnReset()
```

#### `OnAdded()`

Called when the relic is added to the player.

```csharp
public virtual void OnAdded()
```

**Example**:
```csharp
public override void OnAdded()
{
    Console.WriteLine($"Relic {Id} added to player");
}
```

#### `OnRemoved()`

Called when the relic is removed from the player.

```csharp
public virtual void OnRemoved()
```

#### `OnUsed()`

Called when the relic is used/activated.

```csharp
public virtual void OnUsed()
```

**Example**:
```csharp
public override void OnUsed()
{
    Console.WriteLine($"Relic {Id} activated!");
}
```

#### `OnFlash()`

Called when the relic flashes (visual feedback).

```csharp
public virtual void OnFlash()
```

#### `OnEnabled()`

Called when the relic is enabled.

```csharp
public virtual void OnEnabled()
```

#### `OnDisabled()`

Called when the relic is disabled.

```csharp
public virtual void OnDisabled()
```

#### `OnPaused()`

Called when the game is paused.

```csharp
public virtual void OnPaused()
```

#### `OnUnpaused()`

Called when the game is unpaused.

```csharp
public virtual void OnUnpaused()
```

#### `GetCooldownText()`

Gets the cooldown text to display.

```csharp
public virtual string? GetCooldownText()
```

**Returns**: Cooldown text, or empty string for no text.

### Static Methods

#### `New(Properties properties)`

Factory method for creating instances.

```csharp
public static CustomRelic New(Properties properties)
```

## Class: `CustomRelic<TData>`

Generic relic with attached data.

### Constructor

```csharp
public CustomRelic(Properties properties, TData data)
```

### Properties

| Property | Type    | Description       |
|----------|---------|-------------------|
| `Data`   | `TData` | The attached data |

### Static Methods

#### `New(TData data)`

Factory method for creating instances with data.

```csharp
public static Func<Properties, CustomRelic<TData>> New(TData data)
```

## Class: `Properties`

Configuration properties for a relic.

### Constructor

```csharp
public Properties(string modId)
```

### Properties

| Property                     | Type                             | Description                  |
|------------------------------|----------------------------------|------------------------------|
| `Id`                         | `string`                         | Relic ID                     |
| `ModId`                      | `string`                         | Mod ID                       |
| `Icon`                       | `Func<Sprite?>?`                 | Icon factory                 |
| `GlobalRarity`               | `RelicRarity`                    | Global rarity                |
| `ClassRarities`              | `Dictionary<Class, RelicRarity>` | Class-specific rarities      |
| `Modifier`                   | `RelicModifier`                  | Relic modifier               |
| `NameLocalizationKey`        | `string?`                        | Name localization key        |
| `DescriptionLocalizationKey` | `string?`                        | Description localization key |
| `LockedInfoLocalizationKey`  | `string?`                        | Locked info localization key |
| `EnglishName`                | `string?`                        | English name fallback        |
| `EnglishDescription`         | `string?`                        | English description fallback |
| `EnglishLockedInfo`          | `string?`                        | English locked info fallback |
| `CountdownDriverFactory`     | `Func<RelicCountdownDriver>?`    | Countdown driver factory     |
| `AdditionalData`             | `Dictionary<string, object>`     | Additional data storage      |

## Class: `ModRelic`

Unity ScriptableObject wrapper for `CustomRelic`.

### Properties

| Property | Type          | Description              |
|----------|---------------|--------------------------|
| `Custom` | `CustomRelic` | The wrapped custom relic |

### Static Methods

#### `Create(CustomRelic custom)`

Creates a ModRelic instance.

```csharp
internal static ModRelic Create(CustomRelic custom)
```

**Note**: This is called automatically by the registration system.

## Complete Examples

### Simple Custom Relic

```csharp
public class SimpleRelic : CustomRelic
{
    public SimpleRelic(Properties properties) : base(properties) { }
    
    public override void OnAdded()
    {
        Console.WriteLine($"{Id} was added!");
    }
    
    public override void OnRemoved()
    {
        Console.WriteLine($"{Id} was removed!");
    }
}

// Registration
Registration.Relic("simple", props => new SimpleRelic(props))
    .LocalizeName(Lang.English, "Simple Relic")
    .LocalizeDescription(Lang.English, "Logs when added/removed")
    .WithIcon("simple")
    .Register();
```

### Relic with Custom Logic

```csharp
public class DamageRelic : CustomRelic
{
    private int _activationCount = 0;
    
    public DamageRelic(Properties properties) : base(properties) { }
    
    public override void OnUsed()
    {
        _activationCount++;
        Console.WriteLine($"{Id} activated {_activationCount} times");
        
        // Apply damage to all enemies
        var battleController = ContentApi.BattleController;
        if (battleController != null)
        {
            foreach (var enemy in battleController.Enemies)
            {
                enemy.TakeDamage(10);
            }
        }
    }
    
    public override void OnReset()
    {
        _activationCount = 0;
    }
    
    public override string? GetCooldownText()
    {
        return $"Activations: {_activationCount}";
    }
}
```

### Relic with Countdown

```csharp
public class CooldownRelic : CustomRelic
{
    public CooldownRelic(Properties properties) : base(properties) { }
    
    public override RelicCountdownDriver? CreateCountdownDriver()
    {
        // Activates every 5 hits
        return RelicCountdownDrivers.Countdown(5);
    }
    
    public override void OnUsed()
    {
        Console.WriteLine($"{Id} activated on cooldown!");
    }
}

// Registration
Registration.Relic("cooldown", props => new CooldownRelic(props))
    .LocalizeName(Lang.English, "Cooldown Relic")
    .LocalizeDescription(Lang.English, "Activates every 5 hits")
    .WithIcon("cooldown")
    .Register();
```

### Relic with Data

```csharp
public class DamageData
{
    public int BaseDamage { get; set; }
    public float Multiplier { get; set; }
}

public class DataRelic : CustomRelic<DamageData>
{
    public DataRelic(Properties properties, DamageData data) : base(properties, data) { }
    
    public override void OnUsed()
    {
        var damage = (int)(Data.BaseDamage * Data.Multiplier);
        Console.WriteLine($"{Id} deals {damage} damage!");
    }
}

// Registration
var data = new DamageData { BaseDamage = 10, Multiplier = 1.5f };

Registration.Relic("data_relic", data)
    .LocalizeName(Lang.English, "Data Relic")
    .LocalizeDescription(Lang.English, $"Deals {(int)(data.BaseDamage * data.Multiplier)} damage")
    .WithIcon("data_relic")
    .Register();
```

## Integration with Game Systems

### Using ContentApi

```csharp
public override void OnUsed()
{
    var relicManager = ContentApi.RelicManager;
    var battleController = ContentApi.BattleController;
    var customRelicManager = ContentApi.CustomRelicManager;
    
    // Use these to interact with game systems
}
```

### Checking Relic State

```csharp
public override void OnAdded()
{
    var customRelicManager = ContentApi.CustomRelicManager;
    if (customRelicManager.RelicEffectActive(this.Type))
    {
        Console.WriteLine($"{Id} is active!");
    }
}
```

### Attempting to Use Relic

```csharp
public void TryActivate()
{
    var customRelicManager = ContentApi.CustomRelicManager;
    if (customRelicManager.AttemptUseRelic(this.Type))
    {
        OnUsed();
    }
}
```

## Related

- [RelicBuilder](relic-builder.md) - Fluent builder
- [RelicCountdown](relic-countdown.md) - Countdown system
- [CustomRelicManager](custom-relic-manager.md) - Relic management
- [ContentApi](content-api.md) - Game system access
