# Orb Guide

Search the in-game guide and review relics you skipped this run.

Игровой справочник с поиском и списком пропущенных за забег реликвий.

Press **F7** to toggle the guide. Change the key in `BepInEx/config/ru.piko.peglin.orbguide.cfg`.

## Installation

Install BepInEx 5, ProfileMod, ContentLib and OrbGuide. For manual installation place the plugin DLLs in `BepInEx/plugins`. MoreRelics and MoreStatusEffects are optional.

The guide uses English and Russian controls. Game text follows the current game language.

## Adding a chapter

Reference OrbGuide.dll and declare `[BepInDependency("ru.piko.peglin.orbguide", "0.1.0")]` on your plugin. Register once in your plugin's `Start` method. Use a unique chapter ID and supply current, localized data when the player opens it.

```csharp
OrbGuide.GuideApi.RegisterChapter("example.terrain", () => "Terrain", () => new[]
{
    new OrbGuide.GuideEntry("Spring", "Forest", "Example Mod", null,
        () => "Restores health when visited.")
});
```

The fourth argument accepts a Unity sprite. The last argument builds the description when the card is selected. Set `GuideEntry.Discovered` to your own unlock condition to hide a card until the player discovers it. Entries are visible by default.

## Extending an existing chapter

Use `GuideApi.ChapterIds` to list registered IDs. The built-in IDs are `relics`, `orbs`, `monsters`, `statuses`, `pegs`, `classes`, `challenges`, `scenarios` and `nodes`. Register after the chapter owner. Providers run on the Unity thread each time the chapter opens. The guide groups entries by the supplied category or mod name.

```csharp
OrbGuide.GuideApi.RegisterEntries("pegs", () => new[]
{
    new OrbGuide.GuideEntry("Frost", "Overlays", "Example Mod", null,
        () => "Freezes this peg for one turn.")
});
```
