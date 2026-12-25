# ContentLib

ContentLib lets Peglin mods add relics and status effects to the game. It registers content when you load a profile and connects it to relic pools, combat events, icons and localized tooltips.

## Installation

**Required packages** — BepInExPack for Peglin and ProfileMod. Use the versions listed under **Required** on this package’s Thunderstore page.

### r2modman

1. Open r2modman, select Peglin, and create or select a mod manager profile. [Download r2modman](https://thunderstore.io/c/peglin/p/ebkr/r2modman/)
2. Find `ContentLib` in the online mod list and install it. r2modman also installs the required dependencies.
3. Launch Peglin with **Start modded**.

### Thunderstore Mod Manager

1. Open Thunderstore Mod Manager, select Peglin, and create or select a mod manager profile. [Download Thunderstore Mod Manager](https://www.overwolf.com/app/thunderstore-thunderstore_mod_manager)
2. Search for `ContentLib` in the app, or use **Install with App** on the package page. The app installs the required dependencies.
3. Launch Peglin with **Modded** in the app.

### Manual installation with BepInEx

1. Install BepInExPack for Peglin in your game folder using the pack’s manual setup instructions. On Windows, the pack files go next to `Peglin.exe`. Launch once to initialize BepInEx, then close the game. [BepInExPack for Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/)
2. Download this package and its required mods, including PeglinCore, which is required by BepInExPack. Extract each mod ZIP to a temporary folder. If the ZIP contains a `plugins/` folder, use the files inside it. Otherwise, use the plugin files at the root of the ZIP. [BepInExPack dependencies](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/required)
3. Copy each mod’s DLL and its `Assets/` directory, if present, into its own folder under `Peglin/BepInEx/plugins/`. The DLL for this package should be at `BepInEx/plugins/ContentLib/ContentLib.dll`.
4. Launch Peglin normally with the manually installed BepInEx pack.

## For players

Install a content mod such as MoreRelics or MoreStatusEffects, then choose an in-game profile. The content mod supplies the relics and effects. ContentLib handles registration in dependency order.

## For mod authors

- Set global and class-specific relic rarities, limit uses per battle or run, and build countdowns that track one or several triggers.
- Choose which targets can receive a status, set stack limits and respond to applications, removals, intensity changes and turn resolution.
- Add enemy debuffs to the weighted pool used by Roundreloquence and random debuffs on crit. Set a fixed stack count or calculate it for each target.
- Load PNG icons, localize relic names and descriptions, and write separate player and enemy tooltips. TextMeshPro styles support inline icons and highlighted keywords.
- Use `ContentApi` to follow battle, deck and relic manager events.

Implement `IContentPlugin` and register content in `ContentRegister()`. MoreStatusEffects demonstrates custom status behavior. MoreRelics shows how to consume those effects and drive relic counters. [PeglinMods on GitHub](https://github.com/PIKO8/PeglinMods)

TestLibMod is a developer test mod. Its experimental content changes frequently and can significantly affect game balance. The ZIP will be published exclusively on GitHub Releases. [PeglinMods releases](https://github.com/PIKO8/PeglinMods/releases)

## Troubleshooting

If custom content is missing, check that the content mod itself is installed and enabled and that you selected an in-game profile after launch.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)
