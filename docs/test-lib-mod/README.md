# TestLibMod

TestLibMod exercises ContentLib with experimental relics. Read the current source when adapting an example.

| Example | Source |
| --- | --- |
| BepInEx dependencies, asset loading and the registration callback | [TestLibMod.cs](../../TestLibMod/TestLibMod.cs) |
| Registering relic entries, translations and countdown factories | [ModRelics.cs](../../TestLibMod/Index/ModRelics.cs) |
| Peg-hit and other gameplay hooks that activate relics | [TestRelicManager.cs](../../TestLibMod/Relic/TestRelicManager.cs) |
| Referring to optional status entries from MoreStatusEffects | [ModStatusEffects.cs](../../TestLibMod/Index/ModStatusEffects.cs) |

The relic entries include Sharp Coin, Feather Lightning Bird, Euphoria, The King of Slimes, Boss Rush, Amplifier, The Mirror Shield, Weakening Greed and Weakening Gold. MoreStatusEffects owns the active definitions for Deflataball, Crookspin and Wobblance. Its [builders](../../Contents/MoreStatusEffects/MoreStatusEffects.cs) describe the effects and its [patches](../../Contents/MoreStatusEffects/Patches.cs) change player or enemy damage.
