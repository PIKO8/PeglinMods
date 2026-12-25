# Orb Guide

Orb Guide is a searchable field guide for Peglin. Compare orb upgrades, check a monster’s research progress or look up a relic you passed over earlier in the run. The Encirclepedia and run history stay available.

Press **F7** in the main menu or during a run, or click **Orb Guide** in the main menu or pause menu. Opening the guide freezes the action. Closing it restores the previous game speed. Use **F7** or **Close** to return. **Esc** dismisses an open index or settings panel first. Change the key in `BepInEx/config/ru.piko.peglin.orbguide.cfg`.

## Browse nine chapters

The header shows four chapter shortcuts. **All chapters** opens a scrollable index that also lists chapters from other mods. Search by name within a chapter, browse **Categories** or switch to **Mods** to group entries by source. Each group shows how many entries you’ve discovered.

| Chapter | What you can look up |
| --- | --- |
| **Relics** | Browse the current character’s common, rare, boss, shop, scenario, other-class and unavailable relics. Cards identify the source of ContentLib relics and show ownership and skipped offers during a run. |
| **Orbs** | Compare regular damage per peg, critical damage per peg and the description at each upgrade level. Browse common, uncommon, rare, scenario-only and unavailable orbs. |
| **Monsters** | Browse the bestiary by area. Cards show health where known, defeat counts, research progress and, once enough research is complete, descriptions and lore. |
| **Statuses** | Browse buffs, debuffs and other effects from Peglin and ContentLib. Cards separate player and enemy descriptions when they differ. |
| **Pegs** | Check regular, refresh, critical, dull, vine, Spinfection and max HP pegs, bombs, crystals and bouncers. The chapter also covers coin, shield, fire and web overlays, plus sticky slime, yolk, bouncy, healing, lightning, double damage, poison and protective slime. |
| **Classes** | Read each class description, check the starting deck and orb counts, and inspect starting relics and their effects. |
| **Challenges** | Look up challenge relics and their effects as you unlock them in Custom Start. |
| **Scenarios** | Revisit the opening dialogue of supported story events by area. Cards leave the choices and outcomes for you to discover. |
| **Map nodes** | Identify battles, minibosses, bosses, shops, treasure, unknown rooms, scenarios and peg minigames. |

## Discoveries and spoilers

Orb Guide reads your relic, orb, class and challenge unlocks from Peglin. Monster cards follow the bestiary. The guide starts tracking status icons and scenario visits when you install it. Each modded profile keeps its own record of those discoveries and its own spoiler setting.

Locked cards hide their names, icons and descriptions. A name search skips them. Select a lock for a discovery hint, then **Reveal spoiler** to preview that card until you leave it. **Reveal description** lets you read a monster’s full entry before finishing its research.

To browse all entries, open the three-line menu beside **Close** and choose **Show everything in the guide**. Choose **Hide undiscovered entries** to restore the locks. Neither previews nor the full view change game unlocks or discovery counts.

## Which relics did I skip?

During a run, open **Relics** and select **Skipped**. Gold markers flag skipped relics. Green markers identify relics you own.

The journal records the relics left behind after the opening choice, battle and chest rewards, story events and peg minigames. It also records unsold relics when you leave a shop. Inspecting an offer does not count as a decision. Repeated offers share one entry, and taking a relic later removes it from the list.

The journal leaves reward queues untouched. It follows the run across saves and resets for a new run. If you install Orb Guide mid-run, tracking starts at your next choice.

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
