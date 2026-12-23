# Orb Guide

Press **F7** in the main menu or during a run. You can also click **Orb Guide** in the main menu or pause menu. Use **Esc**, **F7** or **Close** to return. Change the key in `BepInEx/config/ru.piko.peglin.orbguide.cfg`.

- **Relics** use the seven Custom Start categories for the current character.
- **Orbs** show base damage, critical damage and the effects of each upgrade.
- **Monsters** are grouped by area. Cards include health, kills, descriptions and lore.
- **Statuses** show player and enemy descriptions when they differ.

Search by name, choose a category or switch to **Mods** to browse the base game and ContentLib sources separately. The guide shows undiscovered content without unlocking it. The game’s own Encirclepedia and run history remain available.

## During a run

Open **Relics** and select **Skipped** to see the relics you passed up. Gold dots mark skipped relics and green dots mark owned ones. The list includes the starting choice, battle and chest rewards, event choices, minigame rewards and unsold shop stock. Inspecting an offer does not count as skipping it.

A skipped relic can appear again. Taking it removes it from the list. Orb Guide does not change the reward queues. The list is saved with each run and starts empty on a new run. Installing mid-run only tracks subsequent choices.

## Installation

Install BepInEx 5, ProfileMod, ContentLib and OrbGuide. For manual installation place the plugin DLLs in `BepInEx/plugins`. MoreRelics and MoreStatusEffects are optional.

The guide uses English and Russian controls. Game text follows the current game language.

## Adding a chapter

Reference OrbGuide.dll and declare a BepInEx dependency on `ru.piko.peglin.orbguide`. Register once in your plugin's `Start` method. Use a unique chapter ID and supply current, localized data when the player opens it.

```csharp
OrbGuide.GuideApi.RegisterChapter("example.terrain", () => "Terrain", () => new[]
{
    new OrbGuide.GuideEntry("Spring", "Forest", "Example Mod", null,
        () => "Restores health when visited.")
});
```

The fourth argument accepts a Unity sprite. The last argument builds the description when the card is selected.
