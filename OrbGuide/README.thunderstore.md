# Orb Guide

Press **F7** in the main menu or during a run. You can also click **Orb Guide** in the main menu or pause menu. Use **Esc**, **F7** or **Close** to return. Change the key in `BepInEx/config/ru.piko.peglin.orbguide.cfg`.

- **Relics** use the seven Custom Start categories for the current character.
- **Orbs** show base damage, critical damage and the effects of each upgrade.
- **Monsters** are grouped by area. Cards include health, kills, descriptions and lore.
- **Statuses** show player and enemy descriptions when they differ.

Search by name, choose a category or switch to **Mods** to browse the base game and ContentLib sources separately. The game’s own Encirclepedia and run history remain available.

## Discoveries and spoilers

The guide reads relic and orb unlocks from Custom Start and monster discoveries from the bestiary. Monster lore follows the bestiary's research progress. Status tracking starts when you install the guide. A status is discovered the first time its icon appears on you or an enemy during a run.

Locked entries hide their names, icons and descriptions, including in search. Select **Reveal spoiler** to see a single entry until you leave the card or close the guide. To see the full catalog, open the three-line menu beside **Close** and choose **Show everything in the guide**. Use the same menu to hide undiscovered entries again.

The guide saves this preference and status discoveries separately in each modded profile. Neither viewing mode changes game unlocks or discovery counts.

## During a run

Open **Relics** and select **Skipped** to see the relics you passed up. Gold markers indicate skipped relics and green markers indicate owned ones. The list includes the starting choice, battle and chest rewards, event choices, minigame rewards and unsold shop stock. Inspecting an offer does not count as skipping it.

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

The fourth argument accepts a Unity sprite. The last argument builds the description when the card is selected. Set `GuideEntry.Discovered` to your own unlock condition to hide a card until the player discovers it. Entries are visible by default.
