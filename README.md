# Peglin Modding Libraries

Gameplay mods, a field guide and shared libraries for [Peglin](https://store.steampowered.com/app/1296610/Peglin/).

[Russian documentation](docs/README_RU.md)

## Overview

This repository contains seven mods.

| Mod | Description | Status |
|-----|-------------|--------|
| [ProfileMod](ProfileMod/) | Keep saves separate across profiles and get a warning when your mod list changes. | Active |
| [ContentLib](ContentLib/) | A shared library for adding custom relics and status effects to Peglin. | Active |
| [MoreStatusEffects](Contents/MoreStatusEffects/README.thunderstore.md) | Adds seven stackable status effects for players and enemies. | Content mod |
| [MoreRelics](Contents/MoreRelics/README.thunderstore.md) | Adds 25 common and rare relics. | Content mod |
| [OrbGuide](OrbGuide/README.thunderstore.md) | Search the in-game guide and review relics you skipped this run. | Quality of life |
| [DevMod](DevMod/) | Developer tools for modding | In development |
| [TestLibMod](TestLibMod/) | Example/test mod for ContentLib | Reference |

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
