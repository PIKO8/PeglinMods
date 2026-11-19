# TestLibMod

TestLibMod is a developer test mod for ContentLib. Its experimental relics and mechanics change frequently and can significantly affect game balance. The ZIP will be published exclusively on GitHub Releases. [PeglinMods releases](https://github.com/PIKO8/PeglinMods/releases)

## Installation

1. Set up BepInExPack for Peglin, including its PeglinCore dependency, and install ProfileMod, ContentLib, and DevMod. The TestLibMod ZIP lists the required versions in `manifest.json`. [BepInExPack for Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/)
2. Extract `TestLibMod.zip` and copy `TestLibMod.dll` and its `Assets/` folder into `BepInEx/plugins/TestLibMod/` in the same installation as the dependencies. Keep `Assets/` beside the DLL.
3. Launch modded Peglin and select a test profile.

MoreStatusEffects is an optional add-on. Install it to test the Deflataball interactions referenced by Weakening Greed and Weakening Gold.

## For mod authors

The source shows how to register relics with icons and English and Russian tooltips, create countdowns, and connect relic effects to events such as peg hits. [PeglinMods on GitHub](https://github.com/PIKO8/PeglinMods)

## Troubleshooting

If the debuff references in the Weakening relics are missing, check that MoreStatusEffects is installed and enabled in the same setup.

Check `BepInEx/LogOutput.log` in your mod manager profile or manual installation for loading errors. When reporting a problem, include your Peglin version, mod versions, and the steps that reproduce it. [PeglinMods issue tracker](https://github.com/PIKO8/PeglinMods/issues)
