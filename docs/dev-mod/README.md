# DevMod

Press **F8** to open or close the DevMod panel. Change the key under `[Interface]` → `ToggleKey` in `BepInEx/config/ru.piko.peglin.devmod.cfg`. DevMod requires ContentLib and ProfileMod.

## Battle

Open **Battle** while aiming the next shot. Choose **Player**, **One enemy**, or **All enemies**, find a status by name or ID, enter a positive intensity, and click **Apply status**. **Effect source** controls whether Peglin treats the effect as coming from the player or an enemy.

The list includes Peglin statuses and effects registered with ContentLib. Custom effects appear for the targets they support. The panel sends effects through the regular application methods, so immunities, intensity modifiers, and custom callbacks follow the game's normal rules.

For a manual check with MoreStatusEffects loaded, apply `debuff_crit` to the player and `debuff_strength` to one enemy, then to all living enemies. Check the status icons, the target-specific search results, and that a click on **Apply status** never launches an orb.

## Other tabs

- **Profile** changes unlocks for the active profile. Hover over an entry in the loadout editor before pressing **F8** to lock or unlock that item.
- **Exports** writes assets, game data, and decoded saves to `Extract/` beside `DevMod.dll`.
- **Diagnostics** toggles tooltip logging, logs information about the first relic sprite, and can proceed to the Core map through the victory flow.
