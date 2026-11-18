# Registration

`ContentLib.Api.Registration(string mod, string modGuid, AssetsLoader? assets)` associates a stable content ID with a BepInEx GUID. The content ID must be unique across loaded content plugins.

- Use `Relic(id)`, `Relic(id, data)`, or the overload with a custom relic constructor.
- Use `StatusEffect(id)` or the overload with a custom effect constructor.
- Each builder's `Register()` returns a typed entry containing the game's enum value.
- `ModRegistries` exposes localization, styles, relics and status effects for the plugin. Registration entries become read-only through the registry APIs after the registration callback.

## Identifiers

`Id` hashes the content ID and item ID together with MurmurHash3. The relic and status builders use different offsets. Keep the content ID, item ID and seed stable when updating a released mod so the same identifiers can be resolved in saves. Relics also use the string key `mod:item` for their countdown-driver state.

## Lang

Use `ContentLib.Api.Lang` values such as `Lang.English` and `Lang.Russian` with each builder's localization methods. The library registers terms with Peglin's localization manager. Relics use the `Relics/` prefix and status effects use `Statuses/`; the mod namespace is `Mod:<mod>/`.
