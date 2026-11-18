# StatusEffectBuilder<T>

Create the builder with `Registration.StatusEffect(id)`, then finish with `Register()`. The returned `StatusEffectEntry<T>` exposes `Type` (Peglin's `StatusEffectType` value) and `Effect` (the custom definition).

- Describe the effect with the buff, debuff, positive, negative, perishable and ephemeral flags as applicable. Those flags let game code classify the effect.
- Set the intensity cap with `WithMaxStack`. Configure allowed recipients with `WithTargets` or the player/enemy convenience methods.
- Use `LocalizeName`, `LocalizePlayerDesc` and `LocalizeEnemyDesc` to describe its behavior. Keep the two descriptions distinct where actors use different rules.
- `WithStyle` defines a TextMeshPro keyword style. Use `WithIcon` for the effect's sprite and `WithRandomEnemyDebuff` to opt in to the [Roundreloquence pool](random-enemy-status-pool.md).

The builder supplies metadata and hooks. MoreStatusEffects implements Deflataball's damage changes in [its gameplay patches](../../../Contents/MoreStatusEffects/Patches.cs), using the effect's intensity from the player controller or enemy status list.

## StatusEffectTarget

`ContentLib.Api.StatusEffects.StatusEffectTarget` is a flags enum with `None`, `Player`, `Enemy` and `All`.
