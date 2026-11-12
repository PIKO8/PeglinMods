# Relic Countdown System

Countdown system for relics with various reset scopes.

## Namespace

```csharp
using ContentLib.Custom.Relic.Countdown;
```

## Overview

The countdown system allows relics to activate after a certain number of events (hits, battles, etc.).

### Key Concepts

- **Driver**: Manages the countdown state
- **Scope**: When the countdown resets (Battle, Shot, Run)
- **Input/Output**: How the driver is used and what it returns

## Class: `RelicCountdownDriver`

Abstract base class for countdown drivers.

### Methods

#### `Used(in RelicCountdownUsedInput input)`

Called when attempting to use the relic.

```csharp
public abstract RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
```

**Returns**: Output indicating how many times the relic activated.

#### `DisplayText(RelicCountdownDisplayInput input)`

Gets the display text for the countdown.

```csharp
public abstract string? DisplayText(RelicCountdownDisplayInput input)
```

#### `IsActive`

Whether the driver is currently active.

```csharp
public virtual bool IsActive => true
```

#### `Reset(RelicCountdownResetScope scope)`

Resets the driver for a scope.

```csharp
public virtual void Reset(RelicCountdownResetScope scope)
```

#### `Get(int level)`

Gets a nested driver at the specified level.

```csharp
public virtual RelicCountdownDriver? Get(int level)
```

**Parameters**:
- `level`: Nesting depth (0 = this instance)

## Static Class: `RelicCountdownDrivers`

Factory methods for creating countdown drivers.

### Methods

#### `Countdown(int count)`

Creates a countdown driver that activates every N uses.

```csharp
public static RelicCountdownDriver Countdown(int count)
```

**Example**:
```csharp
// Activates every 5 uses
var driver = RelicCountdownDrivers.Countdown(5);
```

#### `PerBattle(int usesPerBattle)`

Creates a driver with limited uses per battle.

```csharp
public static RelicCountdownDriver PerBattle(int usesPerBattle)
```

**Example**:
```csharp
// 3 uses per battle
var driver = RelicCountdownDrivers.PerBattle(3);
```

#### `PerRun(int usesPerRun)`

Creates a driver with limited uses per run.

```csharp
public static RelicCountdownDriver PerRun(int usesPerRun)
```

**Example**:
```csharp
// 1 use per run
var driver = RelicCountdownDrivers.PerRun(1);
```

## Class: `RelicCountdownResetScope`

Defines when a countdown resets.

### Static Fields

| Field    | Description             |
|----------|-------------------------|
| `Battle` | Resets at end of battle |
| `Shot`   | Resets after each shot  |
| `Run`    | Resets at end of run    |

### Methods

#### `GetOrRegister(string name)`

Gets or creates a custom reset scope.

```csharp
public static RelicCountdownResetScope GetOrRegister(string name)
```

**Note**: Use the predefined scopes unless you have a specific need.

## Struct: `RelicCountdownUsedInput`

Input for the `Used` method.

### Properties

| Property   | Type   | Description                       |
|------------|--------|-----------------------------------|
| `Index`    | `byte` | Index (for multi-instance relics) |
| `UseCount` | `int`  | Number of uses to attempt         |

## Struct: `RelicCountdownUsedOutput`

Output from the `Used` method.

### Properties

| Property        | Type  | Description                         |
|-----------------|-------|-------------------------------------|
| `ActivateCount` | `int` | Number of times the relic activated |

### Static Fields

| Field   | Description               |
|---------|---------------------------|
| `Empty` | Output with 0 activations |

## Usage Examples

### Simple Countdown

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
        Console.WriteLine("Cooldown relic activated!");
    }
}
```

### Per-Battle Uses

```csharp
public class BattleLimitRelic : CustomRelic
{
    public BattleLimitRelic(Properties properties) : base(properties) { }
    
    public override RelicCountdownDriver? CreateCountdownDriver()
    {
        // 3 uses per battle
        return RelicCountdownDrivers.PerBattle(3);
    }
    
    public override void OnUsed()
    {
        Console.WriteLine("Battle limit relic activated!");
    }
}
```

### Per-Run Uses

```csharp
public class RunLimitRelic : CustomRelic
{
    public RunLimitRelic(Properties properties) : base(properties) { }
    
    public override RelicCountdownDriver? CreateCountdownDriver()
    {
        // 1 use per run
        return RelicCountdownDrivers.PerRun(1);
    }
    
    public override void OnUsed()
    {
        Console.WriteLine("Run limit relic activated!");
    }
}
```

### Using with RelicBuilder

```csharp
Registration.Relic("countdown_relic")
    .LocalizeName(Lang.English, "Countdown Relic")
    .LocalizeDescription(Lang.English, "Activates every 5 hits")
    .WithIcon("countdown_relic")
    .WithCountdownDriver(() => RelicCountdownDrivers.Countdown(5))
    .Register();
```

### Using with Modifiers (Deprecated)

```csharp
Registration.Relic("cooldown_relic")
    .LocalizeName(Lang.English, "Cooldown Relic")
    .WithIcon("cooldown_relic")
    .WithModifier(new RelicModifier.Cooldown(5))
    .Register();
```

## Manual Countdown Management

### Checking and Using

```csharp
public void TryUseRelic()
{
    var customRelicManager = ContentApi.CustomRelicManager;
    
    if (customRelicManager.AttemptUseRelic(MyRelics.MyRelic.Type))
    {
        Console.WriteLine("Relic activated!");
    }
}
```

### Multiple Uses

```csharp
public void TryUseMultiple()
{
    var customRelicManager = ContentApi.CustomRelicManager;
    
    if (customRelicManager.TryAttemptManyUseRelic(
        MyRelics.MyRelic.Type,
        out int activateCount,
        useCount: 5))
    {
        Console.WriteLine($"Relic activated {activateCount} times");
    }
}
```

### Getting Countdown Text

```csharp
public string? GetCountdownDisplay(ModRelic modRelic)
{
    var customRelicManager = ContentApi.CustomRelicManager;
    return customRelicManager.GetCountdownText(modRelic);
}
```

## Related

- [CustomRelic](custom-relic.md) - Base relic class
- [RelicBuilder](relic-builder.md) - Use countdown in builder
- [CustomRelicManager](custom-relic-manager.md) - Relic management
