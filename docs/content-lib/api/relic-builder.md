# RelicBuilder<T>

`Registration.Relic(...)` creates a `ContentLib.Api.Relics.RelicBuilder<T>`. Call `Register()` during `ContentRegister()` and keep the returned `RelicEntry<T>` to refer to the same relic later.

- `LocalizeName`, `LocalizeDescription` and `LocalizeLockedInfo` accept a language and text.
- `WithIcon` accepts a name beneath `Assets/Relics/` or a sprite factory.
- `WithGlobalRarity` sets the game's global rarity. The default is `RelicRarity.COMMON`.
- `WithCountdownDriver` supplies a factory for a counter created when the relic is acquired.
- Use `Relic(id, data)` for configuration data or pass a constructor for a `CustomRelic` subclass.

A description and a countdown define presentation and activation conditions. Implement the action using a gameplay hook. See [Sharp Coin and Feather Lightning Bird](../../../TestLibMod/Index/ModRelics.cs), with their gameplay code in [TestRelicManager.cs](../../../TestLibMod/Relic/TestRelicManager.cs).
