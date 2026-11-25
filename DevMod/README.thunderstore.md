# DevMod

DevMod adds an in-game developer panel. Apply statuses, inspect tooltips, change unlocks in a test profile, and export game data.

## Installation

**Required packages** — BepInExPack for Peglin, ProfileMod, and ContentLib. Use the versions listed under **Required** on this package’s Thunderstore page.

### r2modman

1. Open r2modman, select Peglin, and create or select a mod manager profile. [Download r2modman](https://thunderstore.io/c/peglin/p/ebkr/r2modman/)
2. Find `PIKO8-DevMod` in the online mod list and install it. r2modman also installs the required dependencies.
3. Launch Peglin with **Start modded**.

### Thunderstore Mod Manager

1. Open Thunderstore Mod Manager, select Peglin, and create or select a mod manager profile. [Download Thunderstore Mod Manager](https://www.overwolf.com/app/thunderstore-thunderstore_mod_manager)
2. Search for `PIKO8-DevMod` in the app, or use **Install with App** on the package page. The app installs the required dependencies.
3. Launch Peglin with **Modded** in the app.

### Manual installation with BepInEx

1. Install BepInExPack for Peglin in your game folder using the pack’s manual setup instructions. On Windows, the pack files go next to `Peglin.exe`. Launch once to initialize BepInEx, then close the game. [BepInExPack for Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/)
2. Download this package and its required mods, including PeglinCore, which is required by BepInExPack. Extract each mod ZIP to a temporary folder. If the ZIP contains a `plugins/` folder, use the files inside it. Otherwise, use the plugin files at the root of the ZIP. [BepInExPack dependencies](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/required)
3. Copy each mod’s DLL and its `Assets/` directory, if present, into its own folder under `Peglin/BepInEx/plugins/`. The DLL for this package should be at `BepInEx/plugins/DevMod/DevMod.dll`.
4. Launch Peglin normally with the manually installed BepInEx pack.

## Testing a mod

Press **F8** to open or close DevMod. The key is configurable under `[Interface]` → `ToggleKey` in the DevMod BepInEx configuration.

- **Battle** applies built-in and ContentLib status effects while aiming the next shot. Choose the player, one enemy, or all living enemies, then select an effect and enter its intensity.
- **Profile** changes unlocks for the active profile. Hover over an entry in the loadout editor before opening DevMod to select that item.
- **Exports** writes assets, game data, and decoded saves to the `Extract/` folder beside `DevMod.dll`.
- **Diagnostics** provides tooltip logging, relic sprite information, and the command to proceed to the Core map through the victory flow.

## Troubleshooting

If the panel does not open, leave the active game text field and check the configured toggle key. Some commands require data from the current scene.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)
