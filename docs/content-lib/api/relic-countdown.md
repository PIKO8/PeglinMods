# Relic countdowns

Pass a factory from `ContentLib.Api.Relics.Countdown.RelicCountdownDrivers` to `WithCountdownDriver`.

| Factory | Meaning |
| --- | --- |
| `Countdown(n)` | Activates once for every `n` uses. Tracks the remaining count across calls |
| `PerBattle(n)` | Allows up to `n` activations per battle |
| `PerRun(n)` | Allows up to `n` activations per run |

```csharp
.WithCountdownDriver(() => RelicCountdownDrivers.Countdown(5))
```

A use is whatever your gameplay hook passes to the manager. For Feather Lightning Bird, the test mod attempts a use when its peg-hit handler runs. The counter counts those calls, irrespective of elapsed time.

## RelicCountdownResetScope

`Shot` and `Battle` are invoked from Peglin's corresponding relic reset methods. Drivers that honor those scopes are reset on load as well. Run resets clear the active drivers. ContentLib stores the driver state in the profile's run data.
