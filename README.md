# Peglin Modding Libraries

Gameplay mods, a field guide and shared libraries for [Peglin](https://store.steampowered.com/app/1296610/Peglin/).

[Russian documentation](docs/README_RU.md)

## Overview

This repository contains seven mods.

| Mod | Description | Status |
|-----|-------------|--------|
| [ProfileMod](ProfileMod/) | Keeps saves and runs separate, backs up files and flags changes to the loaded plugin list. | Active |
| [ContentLib](ContentLib/) | Registers relics and status effects, integrates icons and tooltips, and provides countdowns and battle events. | Active |
| [MoreStatusEffects](Contents/MoreStatusEffects/) | Seven effects alter orb and enemy damage, bomb hits and coin drops. | Content mod |
| [MoreRelics](Contents/MoreRelics/) | 25 relics reward reloads, discards, HP loss, crits, refreshes and enemy defeats. | Content mod |
| [OrbGuide](OrbGuide/README.thunderstore.md) | Search nine chapters, track discoveries and review relics passed over during a run. | Quality of life |
| [DevMod](DevMod/) | Developer tools for modding | In development |
| [TestLibMod](TestLibMod/) | Example/test mod for ContentLib | Reference |

## Gameplay

### MoreRelics

The 18 common and 7 rare relics fall into four groups. The [relic list](Contents/MoreRelics/README.thunderstore.md) explains each trigger and how the effects interact.

- **Shot bonuses.** Heavy Burden and Ace in the Hole prime a shot after a reload. Battle Cry rewards discards, Hot Pepper responds to enemy attacks and Adrenaline counts HP lost. Cold Calculation boosts the opening shot, Lucky Face rolls on every shot and Reflected Gleam rewards a missed crit. Borrowed Time and Rechargeable Battery let you keep buffs between shots.
- **Bomb damage.** Volatile Mixture applies Explosiballity as enemies spawn. Powder Mortar spreads it on reload, Demolition Pick applies it on orb hits and Blowtorch targets one enemy on refresh. Domino Effect picks the nearest survivor after a kill. Pressure Gauge adds extra stacks.
- **Bounties.** Wanted Poster, Bounty Contract, Golden Mark, Dead or Alive and Debt Ledger mark enemies. Increased Bounty adds stacks, Blank Check raises the cap and Advance Payment converts an existing mark into a board coin before the enemy dies.
- **Ballance.** Lemon keeps separate counts of crits and board refreshes. Complete both counters to gain Ballance.

### MoreStatusEffects

Ballrenaline boosts regular damage for a shot. Spinrush boosts critical damage. Ballrenaline can also strengthen enemy attacks. Crookspin lowers critical damage, and Wobblance lowers both damage values. Deflataball weakens enemy attacks, Explosiballity makes each bomb hit harder, and Bountiball puts coins on the board when a marked enemy dies. The [effect list](Contents/MoreStatusEffects/README.thunderstore.md) covers targets, timing and sources.

### Orb Guide

Press **F7** to browse relics, orbs, monsters, statuses, pegs, classes, challenges, scenarios and map nodes. Search by name, filter by category or source, and preview locked entries without changing unlocks. The guide saves status and scenario discoveries per profile and tracks skipped relics separately for each run. Other mods can add chapters or extend existing ones.

## Documentation

Full documentation is available in the [`docs/`](docs/) directory:

- **[ProfileMod Documentation](docs/profile-mod/README.md)** - Profile management, save API, mod info system
- **[ContentLib Documentation](docs/content-lib/README.md)** - Custom relics, status effects, localization
- **[DevMod Documentation](docs/dev-mod/README.md)** - Developer tools
- **[TestLibMod Documentation](docs/test-lib-mod/README.md)** - Code examples and reference

## Roadmap

### ProfileMod

- [x] Simple profile selection screen
  - [x] Create new profiles
  - [x] Mod list display
- [x] Small localization system (MiniLang)
- [x] Confirmation modal windows
- [x] Mod integration API (descriptions and tags)
- [x] Update screen style and layout
- [ ] Add settings/info button for profiles
- [ ] Extract modal windows to a separate mod and improve them
- [ ] Allow saves to pull new data from the standard save
- [ ] Finish API for custom profile types
- [ ] Balance system for achievements with QoL mods only
- [ ] Enable vanilla save gameplay (disabled in beta)

### ContentLib

Create custom:
- [x] Relics
- [x] Status Effects
- [ ] Challenge Relics
- [ ] Orbs
- [ ] Classes
- [ ] Cruciballs
- [ ] Map
  - [ ] Nodes
  - [ ] Encounters
  - [ ] Enemies
  - [ ] Board
  - [ ] Fights
  - [ ] Bosses
  - [ ] Floors
- [ ] Special pegs
- [ ] Separate game modes
- [ ] Create a separate challenge mod (not Challenge Relics)

### DevMod

- [x] Add an in-game developer panel
- [x] Move battle, progression, export, and diagnostic tools out of the input component

### TestLibMod

This mod is only for examples and testing new features. All content will eventually be moved to proper content mods.

## Building

See [CONTRIBUTING_EN.md](docs/CONTRIBUTING_EN.md) for build instructions.

## License

See individual mod directories for license information.
