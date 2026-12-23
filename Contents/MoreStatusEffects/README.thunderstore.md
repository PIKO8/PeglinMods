# MoreStatusEffects

MoreStatusEffects adds seven stackable status effects to Peglin. Each comes with an icon and localized names and tooltips in English and Russian.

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

## Status effects

| Effect | Target | Effect per stack |
|--------|--------|------------------|
| **Deflataball** | Enemy | Reduces the affected enemy’s damage by 1. |
| **Crookspin** | Player | Reduces your orbs’ critical damage per peg by 1. |
| **Wobblance** | Player | Reduces your orbs’ regular and critical damage per peg by 1 each. |
| **Ballrenaline** | Player | Adds 1 regular damage per peg to all orbs. Wears off after the shot. |
| **Ballrenaline** | Enemy | Increases the affected enemy’s damage by 1. |
| **Spinrush** | Player | Adds 1 critical damage per peg to all orbs. Wears off after the shot. |
| **Explosiballity** | Enemy | Adds 1 damage from each bomb that hits the affected enemy. Stacks up to 99,000. |
| **Bountiball** | Enemy | Each stack sends one coin from the defeated enemy to the pegboard. |

## How to encounter them

After selecting an in-game profile, use Roundreloquence to see Deflataball in play. The relic can roll it when applying a random debuff to an enemy. With MoreRelics installed, the Wanted Poster relic gives every enemy 2 stacks of Bountiball when it spawns.

## For mod authors

MoreStatusEffects registers its entries through ContentLib. Other mods can reference the registered effects to apply them or display their names and icons in localized relic tooltips.

## Troubleshooting

If status effect icons are missing after a manual installation, check for `Assets/StatusEffect/` under the folder containing `MoreStatusEffects.dll`.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)
