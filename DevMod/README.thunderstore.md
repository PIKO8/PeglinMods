# DevMod

DevMod adds keyboard shortcuts for inspecting Peglin’s data and testing mods. You can inspect tooltips, unlock items in a test profile, and export assets or game data for reference.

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

Launch modded Peglin and select a test profile before using shortcuts that change unlocks. Open the loadout editor to lock or unlock an individual entry. DevMod ignores shortcuts while a text input field has focus, and some commands need data from the current scene.

| Shortcut  | Action                                                        |
|-----------|---------------------------------------------------------------|
| `H` / `J` | Unlock or lock the selected loadout entry.                    |
| `Y` / `I` | Unlock relics or orbs in the active profile.                  |
| `K`       | Toggle tooltip debugging.                                     |
| `Num 2`   | Proceed to the map when the relevant controller is available. |

## Exporting game data

Exports go into the `Extract/` folder beside `DevMod.dll`. Save decodes are written to a timestamped folder under `Extract/SaveDecodes/`.

| Shortcut             | Export                                                          |
|----------------------|-----------------------------------------------------------------|
| `L` / `O` / `P`      | Orb component data, orb sprites, or status-effect data.         |
| `R` / `Left Shift+R` | Relic sprites, with additional logging when holding Left Shift. |
| `N` / `Num 0`        | The TextMeshPro style sheet or sprite sheets.                   |
| `Num 1` / `Num 3`    | Map data or relic localization for the current language.        |
| `S` / `U`            | Class assets and data or decoded save data.                     |

## Troubleshooting

If a shortcut has no effect, leave any active text field and open the relevant game screen before trying again.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)
