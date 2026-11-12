# CustomRelicManager

Manages custom relics, countdown drivers, and save/load integration.

## Namespace

```csharp
using ContentLib.Api;
using ContentLib.Custom.Relic;
using ContentLib.Custom.Relic.Countdown;
```

## Class: `CustomRelicManager`

Singleton managing custom relics and their countdown drivers.

### Properties

| Property                | Type                                       | Description              |
|-------------------------|--------------------------------------------|--------------------------|
| `Instance`              | `CustomRelicManager`                       | Singleton instance       |
| `RelicManager`          | `RelicManager`                             | The game's relic manager |
| `RelicCountdownDrivers` | `Dictionary<string, RelicCountdownDriver>` | Active countdown drivers |

### Methods

#### `GetRelicCountdownDriver(string key)`

Gets a countdown driver by key.

```csharp
public RelicCountdownDriver? GetRelicCountdownDriver(string key)
```

**Example**:
```csharp
var driver = ContentApi.CustomRelicManager.GetRelicCountdownDriver("mymod:my_relic");
```

#### `AttemptUseRelic(RelicEffect effect, byte index = 0)`

Attempts to use a relic by effect.

```csharp
public bool AttemptUseRelic(RelicEffect effect, byte index = 0)
```

**Returns**: `true` if the relic was used successfully.

**Example**:
```csharp
if (ContentApi.CustomRelicManager.AttemptUseRelic(MyRelics.MyRelic.Type))
{
    Console.WriteLine("Relic used!");
}
```

#### `AttemptUseRelic(RelicEntry entry, byte index = 0)`

Attempts to use a relic by entry.

```csharp
public bool AttemptUseRelic(RelicEntry entry, byte index = 0)
```

#### `TryAttemptUseRelic(RelicEntry entry, out int count, int useCount = 1, byte index = 0, ModRelic? relic = null)`

Tries to use a relic and returns activation count.

```csharp
public bool TryAttemptUseRelic(RelicEntry entry, out int count, int useCount = 1, byte index = 0, ModRelic? relic = null)
```

**Returns**: `true` if the relic was used.

#### `TryAttemptManyUseRelic(RelicEffect effect, out int activateCount, int useCount = 1, byte index = 0)`

Attempts to use a relic multiple times.

```csharp
public bool TryAttemptManyUseRelic(RelicEffect effect, out int activateCount, int useCount = 1, byte index = 0)
```

**Example**:
```csharp
if (ContentApi.CustomRelicManager.TryAttemptManyUseRelic(
    MyRelics.MyRelic.Type, 
    out int count, 
    useCount: 3))
{
    Console.WriteLine($"Relic activated {count} times");
}
```

#### `RelicEffectActive(RelicEffect effect)`

Checks if a relic is active.

```csharp
public bool RelicEffectActive(RelicEffect effect)
```

**Example**:
```csharp
if (ContentApi.CustomRelicManager.RelicEffectActive(MyRelics.MyRelic.Type))
{
    Console.WriteLine("My relic is active!");
}
```

#### `RelicEffectActive(RelicEntry entry)`

Checks if a relic is active by entry.

```csharp
public bool RelicEffectActive(RelicEntry entry)
```

#### `ResetDrivers(RelicCountdownResetScope scope)`

Resets all countdown drivers for a scope.

```csharp
public void ResetDrivers(RelicCountdownResetScope scope)
```

**Example**:
```csharp
// Reset at end of battle
ContentApi.CustomRelicManager.ResetDrivers(RelicCountdownResetScope.Battle);

// Reset at end of run
ContentApi.CustomRelicManager.ResetDrivers(RelicCountdownResetScope.Run);
```

#### `AddDriver(string key, RelicCountdownDriver driver)`

Manually adds a countdown driver.

```csharp
public void AddDriver(string key, RelicCountdownDriver driver)
```

#### `RemoveDriver(string key)`

Removes a countdown driver.

```csharp
public void RemoveDriver(string key)
```

#### `GetRelicEntry(RelicEffect effect)`

Gets a relic entry by effect.

```csharp
public RelicEntry? GetRelicEntry(RelicEffect effect)
```

#### `GetRelicEntry(string relicKey)`

Gets a relic entry by key.

```csharp
public RelicEntry? GetRelicEntry(string relicKey)
```

#### `GetRelicEntries(string modId)`

Gets all relic entries for a mod.

```csharp
public List<RelicEntry> GetRelicEntries(string modId)
```

**Example**:
```csharp
var myRelics = ContentApi.CustomRelicManager.GetRelicEntries("mymod");
foreach (var entry in myRelics)
{
    Console.WriteLine($"Relic: {entry.RelicId}");
}
```

#### `GetCountdownText(ModRelic modRelic)`

Gets the countdown display text.

```csharp
public string? GetCountdownText(ModRelic modRelic)
```

## Complete Examples

### Using Relics in Battle

```csharp
public class BattleRelicManager : MonoBehaviour
{
    public void OnEnable()
    {
        ContentApi.OnBattleControllerEnable += OnBattleStart;
    }
    
    public void OnDisable()
    {
        ContentApi.OnBattleControllerEnable -= OnBattleStart;
    }
    
    private void OnBattleStart(BattleController controller)
    {
        var customRelicManager = ContentApi.CustomRelicManager;
        
        // Check if relic is active
        if (customRelicManager.RelicEffectActive(MyRelics.BattleStartRelic.Type))
        {
            Console.WriteLine("Battle start relic is active!");
            
            // Attempt to use it
            if (customRelicManager.AttemptUseRelic(MyRelics.BattleStartRelic.Type))
            {
                ApplyBattleStartEffect();
            }
        }
    }
    
    private void ApplyBattleStartEffect()
    {
        // Apply your effect here
        Console.WriteLine("Applied battle start effect!");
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
        // Activates every 5 peg hits
        return RelicCountdownDrivers.Countdown(5);
    }
    
    public override void OnUsed()
    {
        Console.WriteLine("Cooldown relic activated!");
        // Apply effect
    }
}

// In your battle logic
public void OnPegHit(Peg peg)
{
    var customRelicManager = ContentApi.CustomRelicManager;
    
    if (customRelicManager.AttemptUseRelic(MyRelics.CooldownRelic.Type))
    {
        // Relic activated due to countdown
        ApplyCooldownEffect();
    }
}
```

### Multiple Use Relic

```csharp
public void OnEnemyDefeated(Enemy enemy)
{
    var customRelicManager = ContentApi.CustomRelicManager;
    
    // Try to use relic 3 times
    if (customRelicManager.TryAttemptManyUseRelic(
        MyRelics.MultiUseRelic.Type,
        out int activateCount,
        useCount: 3))
    {
        Console.WriteLine($"Relic activated {activateCount} times");
        
        for (int i = 0; i < activateCount; i++)
        {
            ApplyMultiUseEffect();
        }
    }
}
```

## Save/Load Integration

CustomRelicManager automatically saves and loads countdown driver states with ProfileMod integration.

### Save

```csharp
internal void Save()
{
    var saveData = new CustomRelicManagerSaveData
    {
        RelicCountdownDrivers = RelicCountdownDrivers
    };
    var container = ModDataContainer.Create(saveData);
    var saveContainer = new SaveModDataContainer(container, CustomSaveTypes.Run, true);
    saveContainer.Save();
}
```

### Load

```csharp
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

- [ContentApi](content-api.md) - Access to CustomRelicManager
- [CustomRelic](custom-relic.md) - Base relic class
- [RelicCountdown](relic-countdown.md) - Countdown system
- [Save API](../profile-mod/api/save-api.md) - Save system integration
