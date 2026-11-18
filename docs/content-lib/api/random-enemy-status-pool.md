# Roundreloquence status pool

ContentLib patches Peglin's `AddRandomStatusEffectOnHit.AffectEnemy`, the behavior associated with Roundreloquence. The pool starts with Peglin's original status types and intensities, each with weight 100. ContentLib selects one entry by relative weight and applies its configured intensity to the enemy as a player-sourced status.

Use `WithRandomEnemyDebuff(intensity, weight)` on a status builder. An overload accepts `Func<Enemy, int>` to compute the intensity for the actual target. Nonpositive weights are ignored. A weight of 100 gives the entry the same chance as each individual vanilla entry, and the recipient's status application rules still apply.

`ContentLib.Api.StatusEffects.RandomEnemyStatusPool` also exposes `Add` and `TryChoose` for explicit pool access.
