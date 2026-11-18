# AssetsLoader

`ContentLib.Api.AssetsLoader(path, modName)` scans an existing directory and its subdirectories for PNGs. Keys are case-sensitive, relative to the supplied directory, use forward slashes and omit the `.png` extension.

| File under the asset root | Asset key | Builder call |
| --- | --- | --- |
| `Relics/sharp_coin.png` | `Relics/sharp_coin` | `Relic(...).WithIcon("sharp_coin")` |
| `StatusEffect/DebuffStrength.png` | `StatusEffect/DebuffStrength` | `StatusEffect(...).WithIcon("DebuffStrength")` |

The builders prepend their respective directories. Both also accept `WithIcon(Func<Sprite?>)`. Use `GetSprite(key)` for direct lookup. A missing key logs an error and returns null. Pass `assets: null` to `Registration` when no files are needed.
