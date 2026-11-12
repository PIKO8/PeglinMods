# ContentApi

Static access to game systems and events.

## Namespace

```csharp
using ContentLib.Api;
using Battle;
using Relics;
```

## Class: `ContentApi`

Provides static access to game systems and lifecycle events.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `RelicManager` | `RelicManager` | The game's relic manager |
| `CustomRelicManager` | `CustomRelicManager` | Custom relic manager instance |
| `BattleController` | `BattleController` | Current battle controller |
| `DeckManager` | `DeckManager` | The game's deck manager |

### Events

| Event | Type | Description |
|-------|------|-------------|
| `OnMainEnable` | `Action` | Fired when main scene enables |
| `OnGameEnable` | `Action` | Fired when game enables |
| `OnRelicManagerInit` | `Action<RelicManager>` | Fired when relic manager initializes |
| `OnBattleControllerEnable` | `Action<BattleController>` | Fired when battle controller enables |
| `OnBattleControllerDisable` | `Action<BattleController>` | Fired when battle controller disables |
| `OnDeckManagerInit` | `Action<DeckManager>` | Fired when deck manager initializes |

## Usage Examples

### Accessing Game Systems

```csharp
public class MyMod : MonoBehaviour
{
    public void Start()
    {
        var relicManager = ContentApi.RelicManager;
        var battleController = ContentApi.BattleController;
        var customRelicManager = ContentApi.CustomRelicManager;
        
        // Use these to interact with game systems
    }
}
```

### Subscribing to Events

```csharp
public class MyMod : MonoBehaviour
{
    public void OnEnable()
    {
        ContentApi.OnGameEnable += OnGameStart;
        ContentApi.OnBattleControllerEnable += OnBattleStart;
        ContentApi.OnBattleControllerDisable += OnBattleEnd;
    }
    
    public void OnDisable()
    {
        ContentApi.OnGameEnable -= OnGameStart;
        ContentApi.OnBattleControllerEnable -= OnBattleStart;
        ContentApi.OnBattleControllerDisable -= OnBattleEnd;
    }
    
    private void OnGameStart()
    {
        Console.WriteLine("Game started!");
    }
    
    private void OnBattleStart(BattleController controller)
    {
        Console.WriteLine("Battle started!");
    }
    
    private void OnBattleEnd(BattleController controller)
    {
        Console.WriteLine("Battle ended!");
    }
}
```

### Checking Relic State

```csharp
public void CheckRelic()
{
    var customRelicManager = ContentApi.CustomRelicManager;
    
    if (customRelicManager.RelicEffectActive(MyRelics.MyRelic.Type))
    {
        Console.WriteLine("My relic is active!");
    }
}
```

### Using Relic Manager

```csharp
public void UseRelicManager()
{
    var relicManager = ContentApi.RelicManager;
    
    // Check if player has a relic
    if (relicManager.RelicEffectActive(RelicEffect.SomeRelic))
    {
        Console.WriteLine("Player has SomeRelic");
    }
    
    // Get owned relics
    var ownedRelics = relicManager.GetOwnedRelicsSnapshot();
    foreach (var (effect, relic) in ownedRelics)
    {
        Console.WriteLine($"Owned: {effect}");
    }
}
```

## Complete Example: Battle-Aware Mod

```csharp
public class BattleAwareMod : MonoBehaviour
{
    private BattleController? _currentBattle;
    
    public void OnEnable()
    {
        ContentApi.OnGameEnable += OnGameStart;
        ContentApi.OnBattleControllerEnable += OnBattleStart;
        ContentApi.OnBattleControllerDisable += OnBattleEnd;
        ContentApi.OnRelicManagerInit += OnRelicManagerInit;
    }
    
    public void OnDisable()
    {
        ContentApi.OnGameEnable -= OnGameStart;
        ContentApi.OnBattleControllerEnable -= OnBattleStart;
        ContentApi.OnBattleControllerDisable -= OnBattleEnd;
        ContentApi.OnRelicManagerInit -= OnRelicManagerInit;
    }
    
    private void OnGameStart()
    {
        Console.WriteLine("Game started - setting up mod");
    }
    
    private void OnRelicManagerInit(RelicManager manager)
    {
        Console.WriteLine("Relic manager initialized");
        // Subscribe to relic events
    }
    
    private void OnBattleStart(BattleController controller)
    {
        _currentBattle = controller;
        Console.WriteLine($"Battle started with {controller.Enemies.Count} enemies");
        
        // Apply battle-start effects
        ApplyBattleStartEffects();
    }
    
    private void OnBattleEnd(BattleController controller)
    {
        Console.WriteLine("Battle ended");
        _currentBattle = null;
        
        // Clean up battle effects
        CleanupBattleEffects();
    }
    
    private void ApplyBattleStartEffects()
    {
        if (_currentBattle == null) return;
        
        var customRelicManager = ContentApi.CustomRelicManager;
        if (customRelicManager.RelicEffectActive(MyRelics.BattleStartRelic.Type))
        {
            Console.WriteLine("Applying battle start relic effect");
        }
    }
    
    private void CleanupBattleEffects()
    {
        // Clean up any temporary effects
    }
}
```

## Related

- [Events](events.md) - Game events (deprecated)
- [CustomRelicManager](custom-relic-manager.md) - Relic management
- [IContentPlugin](ic-content-plugin.md) - Plugin interface
