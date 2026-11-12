# RandomEnemyStatusPool

Pool for randomly applying debuffs to enemies.

## Namespace

```csharp
using ContentLib.Custom.Status;
using Battle.Enemies;
using Battle.StatusEffects;
```

## Class: `RandomEnemyStatusPool`

Manages a pool of status effects that can be randomly applied to enemies.

### Methods

#### `Add(StatusEffectType type, int intensity, int weight = 100)`

Adds an effect to the pool with fixed intensity.

```csharp
public static void Add(StatusEffectType type, int intensity, int weight = 100)
```

**Parameters**:
- `type`: The status effect type
- `intensity`: Intensity when applied
- `weight`: Weight in the random pool (higher = more likely)

**Example**:
```csharp
RandomEnemyStatusPool.Add(MyEffects.Poison.Type, intensity: 2, weight: 100);
```

#### `Add(StatusEffectType type, Func<Enemy, int> intensity, int weight = 100)`

Adds an effect to the pool with dynamic intensity.

```csharp
public static void Add(StatusEffectType type, Func<Enemy, int> intensity, int weight = 100)
```

**Example**:
```csharp
// Intensity scales with enemy max health
RandomEnemyStatusPool.Add(
    MyEffects.Poison.Type,
    enemy => enemy.MaxHealth / 10,
    weight: 100
);
```

#### `TryChoose(Enemy enemy, out StatusEffectType type, out int intensity)`

Randomly chooses an effect from the pool.

```csharp
public static bool TryChoose(Enemy enemy, out StatusEffectType type, out int intensity)
```

**Returns**: `true` if an effect was chosen.

**Example**:
```csharp
if (RandomEnemyStatusPool.TryChoose(enemy, out var type, out var intensity))
{
    Console.WriteLine($"Chosen: {type} with intensity {intensity}");
    ApplyStatusEffect(enemy, type, intensity);
}
```

## Class: `Entry`

Internal entry in the pool.

### Properties

| Property    | Type               | Description        |
|-------------|--------------------|--------------------|
| `Type`      | `StatusEffectType` | The effect type    |
| `Weight`    | `int`              | Weight in the pool |
| `Intensity` | `Func<Enemy, int>` | Intensity function |

## Usage Examples

### Basic Pool Registration

```csharp
public void ContentRegister()
{
    // Register effects
    var poison = Registration.StatusEffect("poison")
        .WithIsDebuff(true)
        .WithCanApplyToEnemy(true)
        .LocalizeName(Lang.English, "Poison")
        .Register();
    
    var burn = Registration.StatusEffect("burn")
        .WithIsDebuff(true)
        .WithCanApplyToEnemy(true)
        .LocalizeName(Lang.English, "Burn")
        .Register();
    
    // Add to random pool
    RandomEnemyStatusPool.Add(poison.Type, intensity: 2, weight: 100);
    RandomEnemyStatusPool.Add(burn.Type, intensity: 1, weight: 50);  // Half as likely
}
```

### Using in Relic Logic

```csharp
public class RandomDebuffRelic : CustomRelic
{
    public RandomDebuffRelic(Properties properties) : base(properties) { }
    
    public override void OnUsed()
    {
        var battleController = ContentApi.BattleController;
        if (battleController == null) return;
        
        // Apply random debuff to a random enemy
        var enemies = battleController.Enemies;
        if (enemies.Count == 0) return;
        
        var randomEnemy = enemies[UnityEngine.Random.Range(0, enemies.Count)];
        
        if (RandomEnemyStatusPool.TryChoose(randomEnemy, out var type, out var intensity))
        {
            ApplyStatusEffect(randomEnemy, type, intensity);
        }
    }
    
    private void ApplyStatusEffect(Enemy enemy, StatusEffectType type, int intensity)
    {
        // Apply the status effect
        Console.WriteLine($"Applied {type} with intensity {intensity} to {enemy.name}");
    }
}
```

### Dynamic Intensity

```csharp
public void RegisterDynamicEffects()
{
    var scalingEffect = Registration.StatusEffect("scaling_debuff")
        .WithIsDebuff(true)
        .WithCanApplyToEnemy(true)
        .LocalizeName(Lang.English, "Scaling Debuff")
        .Register();
    
    // Intensity scales with enemy max health
    RandomEnemyStatusPool.Add(
        scalingEffect.Type,
        enemy => Mathf.CeilToInt(enemy.MaxHealth / 20f),
        weight: 100
    );
}
```

### Weighted Pool

```csharp
public void RegisterWeightedEffects()
{
    var common = Registration.StatusEffect("common_debuff").Register();
    var rare = Registration.StatusEffect("rare_debuff").Register();
    var epic = Registration.StatusEffect("epic_debuff").Register();
    
    // Common: 70% chance
    RandomEnemyStatusPool.Add(common.Type, intensity: 1, weight: 70);
    
    // Rare: 25% chance
    RandomEnemyStatusPool.Add(rare.Type, intensity: 2, weight: 25);
    
    // Epic: 5% chance
    RandomEnemyStatusPool.Add(epic.Type, intensity: 3, weight: 5);
}
```

## Integration with StatusEffectBuilder

You can use `WithRandomEnemyDebuff` in the builder:

```csharp
Registration.StatusEffect("auto_debuff")
    .WithIsDebuff(true)
    .WithCanApplyToEnemy(true)
    .WithRandomEnemyDebuff(intensity: 2, weight: 100)  // Automatically adds to pool
    .LocalizeName(Lang.English, "Auto Debuff")
    .Register();
```

## Complete Example: Random Debuff Relic

```csharp
public class RandomDebuffRelic : CustomRelic
{
    public RandomDebuffRelic(Properties properties) : base(properties) { }
    
    public override RelicCountdownDriver? CreateCountdownDriver()
    {
        return RelicCountdownDrivers.Countdown(3);  // Every 3 hits
    }
    
    public override void OnUsed()
    {
        var battleController = ContentApi.BattleController;
        if (battleController == null) return;
        
        var enemies = battleController.Enemies;
        if (enemies.Count == 0) return;
        
        // Apply to all enemies
        foreach (var enemy in enemies)
        {
            if (RandomEnemyStatusPool.TryChoose(enemy, out var type, out var intensity))
            {
                ApplyDebuff(enemy, type, intensity);
            }
        }
    }
    
    private void ApplyDebuff(Enemy enemy, StatusEffectType type, int intensity)
    {
        // Implementation depends on game's status effect system
        Console.WriteLine($"Applied {type} (intensity {intensity}) to {enemy.name}");
    }
}

// Registration
Registration.Relic("random_debuff_relic", props => new RandomDebuffRelic(props))
    .LocalizeName(Lang.English, "Random Debuff Relic")
    .LocalizeDescription(Lang.English, "Every 3 hits, applies a random debuff to all enemies")
    .WithIcon("random_debuff_relic")
    .Register();
```

## Related

- [StatusEffectBuilder](status-effect-builder.md) - Register effects
- [CustomStatusEffect](custom-status-effect.md) - Base effect class
- [CustomRelicManager](custom-relic-manager.md) - Use in relic logic
