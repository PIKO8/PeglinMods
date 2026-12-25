# MoreStatusEffects

MoreStatusEffects adds **seven stackable effects**. They change regular and critical damage, weaken enemy attacks, make bombs hit harder and turn marked enemies into a source of coins. Each effect has an icon and English and Russian tooltips.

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

## What the stacks do

| Effect | Target | Effect per stack |
| --- | --- | --- |
| **Deflataball** | Enemy | Reduces the enemy’s attack damage by one. |
| **Crookspin** | Player | Reduces critical damage per peg by one. |
| **Wobblance** | Player | Reduces regular and critical damage per peg by one each. |
| **Ballrenaline** | Player or enemy | Increases the player’s regular damage per peg or the enemy’s attack damage by one. |
| **Spinrush** | Player | Adds one critical damage per peg. |
| **Explosiballity** | Enemy | Adds one damage per bomb hit after the target’s bomb damage multiplier applies. |
| **Bountiball** | Enemy | Sends one coin to the pegboard when the enemy dies. Fleeing enemies pay nothing. |

### Timing a shot

On the player, Ballrenaline and Spinrush normally expire after an orb attack, before enemies take their turns. Discarding an orb does not spend them. A non-critical shot still spends Spinrush. Peglin’s own orb rules can convert or ignore these flat bonuses. Any remaining shot buffs clear at the end of battle.

### Collecting a bounty

Coins go to eligible pegs, favoring those that hold fewer coins. If the board runs out of space, the remaining coins wait for a refresh or a coin collection. The queue clears when battle ends.

## Where the effects appear

Roundreloquence and the random debuff triggered by crits can roll **Deflataball**, **Explosiballity** or **Bountiball**. Deflataball has a lower roll weight than the other two.

MoreRelics adds sources of Ballrenaline, Spinrush, Explosiballity and Bountiball. Its relics can also preserve shot buffs, raise the bounty cap or cash in a mark early. Neither package applies Crookspin or Wobblance on its own. Both are available to other mods.

## For mod authors

MoreStatusEffects registers all seven entries through ContentLib. Use the registered types to apply effects and the style helpers to embed localized keywords and icons in relic tooltips. Subscribe to `ShotBuffs.ModifyConsumption` to adjust how many Ballrenaline and Spinrush stacks a shot consumes. The callback receives the shot’s critical state and separate removal counts for both buffs.

## Troubleshooting

If status effect icons are missing after a manual installation, check for `Assets/StatusEffect/` under the folder containing `MoreStatusEffects.dll`.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)
