# CustomRelicManager

`ContentApi.CustomRelicManager` provides access to `ContentLib.Api.Relics.CustomRelicManager`. Wait until Peglin's `RelicManager` has initialized before checking ownership or trying an activation.

| Method | Behavior |
| --- | --- |
| `RelicEffectActive(entry)` | Uses Peglin's owned-and-enabled check |
| `AttemptUseRelic(entry)` | Checks availability and attempts one use, advancing a countdown driver if present |
| `TryAttemptManyUseRelic(entry, out count, useCount)` | Reports the number of activations for a batch of uses |
| `GetRelicEntry(effect)` or `GetRelicEntry(relicKey)` | Looks up a registered definition |
| `GetRelicCountdownDriver(relicKey)` | Looks up the current driver by the `mod:item` key |

Run your effect when the attempt succeeds. When a driver activates, the manager raises Peglin's relic-used event. Otherwise it requests a countdown display update. A relic without a driver passes the availability check without advancing a counter.

`ContentLib.Api.Relics.RelicManagerExtensions` includes `IsOwned`, `TryGetOwnedRelic` and `GetOwnedRelicsSnapshot` for inspecting the game's ownership dictionary. The snapshot copies the dictionary and retains the original relic references.
