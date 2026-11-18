# CustomStatusEffect

`ContentLib.Api.StatusEffects.CustomStatusEffect` is a definition shared across targets. Use the constructor overload of `Registration.StatusEffect` when implementing custom lifecycle hooks. Apply the registered `Type` through Peglin's status system using a `Battle.StatusEffects.StatusEffect` and the appropriate source and recipient.

| Hook | Intended use |
| --- | --- |
| `OnApplied` | Respond to the initial application of a persistent effect |
| `OnIntensityChanged` | Respond to stacking or other changes handled by the patched status methods |
| `OnRemoved` | Respond when the effect is removed |
| `OnTurnResolved` | Apply logic when the actor's status effects resolve |
| `OnEphemeralApplied` | Handle an ephemeral application. The ephemeral path also calls `OnApplied` |

`StatusEffectContext` identifies the player controller or enemy, current and previous intensity, and the source if the game path supplies it. Read stacks from the context or actor. Keep actor-specific runtime state out of the shared definition.

Peglin's player orbs have normal and critical damage per peg. In [MoreStatusEffects](../../../Contents/MoreStatusEffects/MoreStatusEffects.cs), Deflataball targets enemies and subtracts its intensity from the enemy damage buff. The attack patch also accounts for Deflataball if it is present on the player. Crookspin reduces the player's critical damage per peg. Wobblance reduces both damage values.
