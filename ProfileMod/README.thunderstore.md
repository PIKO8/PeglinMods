# ProfileMod

ProfileMod adds a profile picker before Peglin’s main menu. Each in-game profile keeps its own progress, statistics, and run in progress, so you can use separate saves for different mod setups or experiments.

## Installation

**Required packages** — BepInExPack for Peglin. Use the versions listed under **Required** on this package’s Thunderstore page.

### r2modman

1. Open r2modman, select Peglin, and create or select a mod manager profile. [Download r2modman](https://thunderstore.io/c/peglin/p/ebkr/r2modman/)
2. Find `ProfileMod` in the online mod list and install it. r2modman also installs the required dependencies.
3. Launch Peglin with **Start modded**.

### Thunderstore Mod Manager

1. Open Thunderstore Mod Manager, select Peglin, and create or select a mod manager profile. [Download Thunderstore Mod Manager](https://www.overwolf.com/app/thunderstore-thunderstore_mod_manager)
2. Search for `ProfileMod` in the app, or use **Install with App** on the package page. The app installs the required dependencies.
3. Launch Peglin with **Modded** in the app.

### Manual installation with BepInEx

1. Install BepInExPack for Peglin in your game folder using the pack’s manual setup instructions. On Windows, the pack files go next to `Peglin.exe`. Launch once to initialize BepInEx, then close the game. [BepInExPack for Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/)
2. Download this package and its required mods, including PeglinCore, which is required by BepInExPack. Extract each mod ZIP to a temporary folder. If the ZIP contains a `plugins/` folder, use the files inside it. Otherwise, use the plugin files at the root of the ZIP. [BepInExPack dependencies](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/required)
3. Copy each mod’s DLL and its `Assets/` directory, if present, into its own folder under `Peglin/BepInEx/plugins/`. The DLL for this package should be at `BepInEx/plugins/ProfileMod/ProfileMod.dll`. ProfileMod includes its UI resources in the DLL.
4. Launch Peglin normally with the manually installed BepInEx pack.

## Using profiles

1. Launch Peglin with ProfileMod and create a profile in the startup picker.
2. To bring over existing unlocks, progress, and statistics, enable the option to copy the standard save when creating the profile. An in-progress run stays in its original save.
3. Select the profile and click **Play** to enter the main menu. If plugins have been added, removed, or updated since the last time you used it, review the changes before continuing.

Your mod manager profile controls which plugins load. To change the active mods, update that profile and relaunch the game. The in-game picker selects which save data those plugins use.

## Beta and backups

The Vanilla entry and the achievement toggle for new profiles are disabled in this beta. ProfileMod takes a snapshot of the standard saves at startup and of the selected profile before it opens the main menu. Look for these snapshots in `BetaBackups/` inside Peglin’s save directory. Individual profile saves are stored under `Profiles/<id>/`.

## Troubleshooting

If the profile picker fails to open, check that BepInEx loads ProfileMod from the intended plugins directory.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)

## Credits

The mod list uses Liberation Sans under the SIL Open Font License 1.1. The font and license are embedded in ProfileMod.dll and cached in `BepInEx/cache/ProfileMod/`.
