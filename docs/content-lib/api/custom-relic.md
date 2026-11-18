# CustomRelic

`ContentLib.Api.Relics.CustomRelic` holds the ID, display data and optional countdown factory. Subclass it for custom lifecycle handlers such as `OnAdded`, `OnRemoved`, `OnUsed`, `OnReset` and `OnFlash`. The library forwards Peglin's corresponding `RelicManager` events to the custom relic.

## ModRelic

`ModRelic` is the `Relics.Relic` ScriptableObject created from a custom relic during registration. `RelicEntry<T>.Relic` returns the custom definition and `RelicEntry<T>.Type` returns the in-game `RelicEffect`. Once ContentLib has registered the relics, its loadout patch appends their ScriptableObjects to the global relic set.

For condition-specific actions, such as damaging enemies when the player collects a coin, listen to the relevant game event and check whether the relic can activate.
