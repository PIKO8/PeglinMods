# MoreStatusEffects

Adds seven stackable status effects for players and enemies.

Добавляет семь суммируемых статусных эффектов для игрока и врагов.

## Installation

**Required packages** — BepInExPack for Peglin, ProfileMod, and ContentLib. Use the versions listed under **Required** on this package’s Thunderstore page.

### r2modman

1. Open r2modman, select Peglin, and create or select a mod manager profile. [Download r2modman](https://thunderstore.io/c/peglin/p/ebkr/r2modman/)
2. Find `MoreStatusEffects` in the online mod list and install it. r2modman also installs the required dependencies.
3. Launch Peglin with **Start modded**.

### Thunderstore Mod Manager

1. Open Thunderstore Mod Manager, select Peglin, and create or select a mod manager profile. [Download Thunderstore Mod Manager](https://www.overwolf.com/app/thunderstore-thunderstore_mod_manager)
2. Search for `MoreStatusEffects` in the app, or use **Install with App** on the package page. The app installs the required dependencies.
3. Launch Peglin with **Modded** in the app.

### Manual installation with BepInEx

1. Install BepInExPack for Peglin in your game folder using the pack’s manual setup instructions. On Windows, the pack files go next to `Peglin.exe`. Launch once to initialize BepInEx, then close the game. [BepInExPack for Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/)
2. Download this package and its required mods, including PeglinCore, which is required by BepInExPack. Extract each mod ZIP to a temporary folder. If the ZIP contains a `plugins/` folder, use the files inside it. Otherwise, use the plugin files at the root of the ZIP. [BepInExPack dependencies](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/required)
3. Copy each mod’s DLL and its `Assets/` directory, if present, into its own folder under `Peglin/BepInEx/plugins/`. The DLL for this package should be at `BepInEx/plugins/MoreStatusEffects/MoreStatusEffects.dll`. Keep the `Assets` folder beside `MoreStatusEffects.dll` so the game can load the status effect icons.
4. Launch Peglin normally with the manually installed BepInEx pack.

## For mod authors

MoreStatusEffects registers all seven entries through ContentLib. Use the registered types to apply effects and the style helpers to embed localized keywords and icons in relic tooltips. Subscribe to `ShotBuffs.ModifyConsumption` to adjust how many Ballrenaline and Spinrush stacks a shot consumes. The callback receives the shot’s critical state and separate removal counts for both buffs.

## Troubleshooting

If status effect icons are missing after a manual installation, check for `Assets/StatusEffect/` under the folder containing `MoreStatusEffects.dll`.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)
