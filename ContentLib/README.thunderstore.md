# ContentLib

ContentLib is a shared library for Peglin mods that add custom relics and status effects. It handles registration, localization, and integration with game systems so content mods can focus on their own mechanics.

## Installation

**Required packages** — BepInExPack for Peglin and ProfileMod. Use the versions listed under **Required** on this package’s Thunderstore page.

### r2modman

1. Open r2modman, select Peglin, and create or select a mod manager profile. [Download r2modman](https://thunderstore.io/c/peglin/p/ebkr/r2modman/)
2. Find `PIKO8-ContentLib` in the online mod list and install it. r2modman also installs the required dependencies.
3. Launch Peglin with **Start modded**.

### Thunderstore Mod Manager

1. Open Thunderstore Mod Manager, select Peglin, and create or select a mod manager profile. [Download Thunderstore Mod Manager](https://www.overwolf.com/app/thunderstore-thunderstore_mod_manager)
2. Search for `PIKO8-ContentLib` in the app, or use **Install with App** on the package page. The app installs the required dependencies.
3. Launch Peglin with **Modded** in the app.

### Manual installation with BepInEx

1. Install BepInExPack for Peglin in your game folder using the pack’s manual setup instructions. On Windows, the pack files go next to `Peglin.exe`. Launch once to initialize BepInEx, then close the game. [BepInExPack for Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/)
2. Download this package and its required mods, including PeglinCore, which is required by BepInExPack. Extract each mod ZIP to a temporary folder. If the ZIP contains a `plugins/` folder, use the files inside it. Otherwise, use the plugin files at the root of the ZIP. [BepInExPack dependencies](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/required)
3. Copy each mod’s DLL and its `Assets/` directory, if present, into its own folder under `Peglin/BepInEx/plugins/`. The DLL for this package should be at `BepInEx/plugins/ContentLib/ContentLib.dll`.
4. Launch Peglin normally with the manually installed BepInEx pack.

## For players

Install a content mod that uses the library, such as MoreStatusEffects, then select a profile in modded Peglin. ContentLib registers the mod’s content when you select a profile.

## For mod authors

- Register custom relics, set their rarities, and attach countdowns for effects that trigger after a number of actions.
- Define status effects with stack rules, player or enemy targeting, and optional inclusion in the Roundreloquence debuff pool.
- Load PNG icons and supply localized names and tooltips with TextMeshPro styles and inline icons.
- Implement `IContentPlugin` and register content in `ContentRegister()`. MoreStatusEffects shows how the registration API connects to gameplay code. [PeglinMods on GitHub](https://github.com/PIKO8/PeglinMods)

TestLibMod is a developer test mod. Its experimental content changes frequently and can significantly affect game balance. The ZIP will be published exclusively on GitHub Releases. [PeglinMods releases](https://github.com/PIKO8/PeglinMods/releases)

## Troubleshooting

If custom content is missing, check that the content mod itself is installed and enabled and that you selected an in-game profile after launch.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)
