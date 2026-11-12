# CustomStatusEffect

Base class for custom status effects with lifecycle hooks.

## Namespace

```csharp
using ContentLib.Custom.Status;
using Battle.StatusEffects;
using Battle.Enemies;
using UnityEngine;
```

## Class: `CustomStatusEffect`

Base class for custom status effects. Inherit for full control.

### Constructor

```csharp
public CustomStatusEffect(Properties properties)
```

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Type` | `StatusEffectType` | The effect type enum value |
| `Id` | `string` | Effect ID |
| `ModId` | `string` | Mod ID |
| `ModName` | `string` | Mod display name |
| `CanApplyToPlayer` | `bool` | Whether can apply to player |
| `CanApplyToEnemy` | `bool` | Whether can apply to enemies |

### Methods

#### `IsBuffEffect()`

Returns true if the effect is a buff.

```csharp
public virtual bool IsBuffEffect()
```

#### `IsDebuffEffect()`

Returns true if the effect is a debuff.

```csharp
public virtual bool IsDebuffEffect()
```

#### `IsPositiveEffect()`

Returns true if the effect is positive.

```csharp
public virtual bool IsPositiveEffect()
```

#### `IsNegativeEffect()`

Returns true if the effect is negative.

```csharp
public virtual bool IsNegativeEffect()
```

#### `IsPerishableEffect()`

Returns true if the effect is perishable.

```csharp
public virtual bool IsPerishableEffect()
```

#### `IsEphemeralEffect()`

Returns true if the effect is ephemeral.

```csharp
public virtual bool IsEphemeralEffect()
```

#### `GetIcon()`

Gets the effect icon sprite.

```csharp
public virtual Sprite? GetIcon()
```

#### `GetNameKey()`

Gets the localization key for the name.

```csharp
public virtual string? GetNameKey()
```

#### `GetPlayerDescriptionKey()`

Gets the localization key for player description.

```csharp
public virtual string? GetPlayerDescriptionKey()
```

#### `GetEnemyDescriptionKey()`

Gets the localization key for enemy description.

```csharp
public virtual string? GetEnemyDescriptionKey()
```

#### `GetMaxIntensity(RelicManager? relicManager = null)`

Gets the maximum intensity.

```csharp
public virtual int GetMaxIntensity(RelicManager? relicManager = null)
```

**Override** to provide dynamic max intensity.

**Example**:
```csharp
public override int GetMaxIntensity(RelicManager? relicManager = null)
{
    return 10 + (relicManager?.GetRelicCount("some_relic") ?? 0);
}
```

### Lifecycle Methods

#### `OnApplied(StatusEffectContext context)`

Called when the effect is applied.

```csharp
public virtual void OnApplied(StatusEffectContext context)
```

**Example**:
```csharp
public override void OnApplied(StatusEffectContext context)
{
    Console.WriteLine($"Effect {Id} applied with intensity {context.Intensity}");
}
```

#### `OnRemoved(StatusEffectContext context)`

Called when the effect is removed.

```csharp
public virtual void OnRemoved(StatusEffectContext context)
```

**Example**:
```csharp
public override void OnRemoved(StatusEffectContext context)
{
    Console.WriteLine($"Effect {Id} removed");
}
```

#### `OnIntensityChanged(StatusEffectContext context)`

Called when the effect intensity changes.

```csharp
public virtual void OnIntensityChanged(StatusEffectContext context)
```

**Example**:
```csharp
public override void OnIntensityChanged(StatusEffectContext context)
{
    Console.WriteLine($"Effect {Id} intensity changed to {context.Intensity}");
}
```

#### `OnTurnResolved(StatusEffectContext context)`

Called at the end of each turn.

```csharp
public virtual void OnTurnResolved(StatusEffectContext context)
```

**Example**:
```csharp
public override void OnTurnResolved(StatusEffectContext context)
{
    // Apply damage over time
    if (context.Target is Enemy enemy)
    {
        enemy.TakeDamage(context.Intensity);
    }
}
```

#### `OnEphemeralApplied(StatusEffectContext context)`

Called when an ephemeral effect is applied.

```csharp
public virtual void OnEphemeralApplied(StatusEffectContext context)
```

### Static Methods

#### `New(Properties properties)`

Factory method for creating instances.

```csharp
public static CustomStatusEffect New(Properties properties)
```

## Class: `Properties`

Configuration properties for a status effect.

### Constructor

```csharp
public Properties(string modid)
```

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Id` | `string` | Effect ID |
| `ModId` | `string` | Mod ID |
| `MaxStack` | `int` | Maximum stack count |
| `IsBuff` | `bool` | Is a buff |
| `IsDebuff` | `bool` | Is a debuff |
| `IsPerishable` | `bool` | Is perishable |
| `IsEphemeral` | `bool` | Is ephemeral |
| `IsPositive` | `bool` | Is positive |
| `IsNegative` | `bool` | Is negative |
| `Icon` | `Func<Sprite?>?` | Icon factory |
| `AllowedTargets` | `StatusEffectTarget` | Allowed targets |
| `RandomEnemyDebuffWeight` | `int` | Weight in random pool |
| `RandomEnemyDebuffIntensity` | `int` | Default intensity |
| `RandomEnemyDebuffIntensityGetter` | `Func<Enemy, int>?` | Dynamic intensity |
| `NameLocalizationKey` | `string?` | Name localization key |
| `PlayerDescriptionLocalizationKey` | `string?` | Player description key |
| `EnemyDescriptionLocalizationKey` | `string?` | Enemy description key |

## Complete Examples

### Simple Buff Effect

```csharp
public class StrengthBuff : CustomStatusEffect
{
    public StrengthBuff(Properties properties) : base(properties) { }
    
    public override void OnApplied(StatusEffectContext context)
    {
        Console.WriteLine($"Strength buff applied with intensity {context.Intensity}");
    }
    
    public override void OnRemoved(StatusEffectContext context)
    {
        Console.WriteLine($"Strength buff removed");
    }
}

// Registration
Registration.StatusEffect("strength_buff", props => new StrengthBuff(props))
    .WithIsBuff(true)
    .WithIsPositive(true)
    .WithCanApplyToPlayer(true)
    .WithMaxStack(10)
    .LocalizeName(Lang.English, "Strength")
    .LocalizePlayerDesc(Lang.English, "Increases damage")
    .Register();
```

### Damage Over Time Effect

```csharp
public class PoisonEffect : CustomStatusEffect
{
    public PoisonEffect(Properties properties) : base(properties) { }
    
    public override void OnTurnResolved(StatusEffectContext context)
    {
        if (context.Target is Enemy enemy)
        {
            var damage = context.Intensity * 2;
            enemy.TakeDamage(damage);
            Console.WriteLine($"Poison deals {damage} damage");
        }
    }
    
    public override void OnApplied(StatusEffectContext context)
    {
        Console.WriteLine($"Poison applied with intensity {context.Intensity}");
    }
}

// Registration
Registration.StatusEffect("poison", props => new PoisonEffect(props))
    .WithIsDebuff(true)
    .WithIsNegative(true)
    .WithCanApplyToEnemy(true)
    .WithMaxStack(999)
    .LocalizeName(Lang.English, "Poison")
    .LocalizeEnemyDesc(Lang.English, "Takes damage each turn")
    .Register();
```

### Dynamic Max Intensity

```csharp
public class ScalingEffect : CustomStatusEffect
{
    public ScalingEffect(Properties properties) : base(properties) { }
    
    public override int GetMaxIntensity(RelicManager? relicManager = null)
    {
        // Max intensity scales with player level
        var playerLevel = 1; // Get from game state
        return 10 + playerLevel;
    }
    
    public override void OnIntensityChanged(StatusEffectContext context)
    {
        Console.WriteLine($"Intensity changed to {context.Intensity}");
    }
}
```

### Complex Effect with State

```csharp
public class ComplexEffect : CustomStatusEffect
{
    private int _turnsActive = 0;
    
    public ComplexEffect(Properties properties) : base(properties) { }
    
    public override void OnApplied(StatusEffectContext context)
    {
        _turnsActive = 0;
        Console.WriteLine($"Complex effect applied");
    }
    
    public override void OnTurnResolved(StatusEffectContext context)
    {
        _turnsActive++;
        Console.WriteLine($"Complex effect active for {_turnsActive} turns");
        
        // Apply different effects based on duration
        if (_turnsActive % 3 == 0)
        {
            Console.WriteLine("Bonus effect every 3 turns!");
        }
    }
    
    public override void OnRemoved(StatusEffectContext context)
    {
        Console.WriteLine($"Complex effect removed after {_turnsActive} turns");
        _turnsActive = 0;
    }
}
```

## StatusEffectContext

Context provided to lifecycle methods.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Intensity` | `int` | Current intensity |
| `Target` | `object` | Target (Player or Enemy) |

## Related

- [StatusEffectBuilder](status-effect-builder.md) - Fluent builder
- [RandomEnemyStatusPool](random-enemy-status-pool.md) - Random debuff pool
- [ContentApi](content-api.md) - Game system access
