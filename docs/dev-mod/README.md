# DevMod Documentation

Developer tools for Peglin modding.

## Overview

DevMod provides debugging and development tools for mod creators.

**⚠️ Warning**: This mod is in early development and many features are incomplete or unstable.

## Current Features

### Tooltip Debugging
- View detailed information about relics, orbs, and enemies
- Debug tooltip rendering
- Inspect game objects

### Save File Inspection
- View save file contents
- Inspect serialized data
- Debug save/load issues

### Component Exporting
- Export Unity components
- Inspect component hierarchy
- Debug UI elements

### Map Data Extraction
- Extract map information
- Debug node types
- Inspect encounter data

## Installation

1. Install BepInEx 5.4.x
2. Download DevMod
3. Extract `DevMod.dll` to `BepInEx/plugins/`

## Usage

Most features are accessed through:
- Keyboard shortcuts
- In-game menu (when available)
- Console commands

See the source code for available features and shortcuts.

## Planned Features

- [ ] Proper UI window with features
- [ ] Code cleanup and refactoring
- [ ] Better debugging tools
- [ ] Map data extraction improvements
- [ ] Relic testing tools
- [ ] Status effect inspector

## Architecture

```
DevMod/
├── DevMod.cs              # Main plugin
├── DevModMono.cs          # MonoBehaviour for runtime features
├── Extract/
│   └── MapDataExtract.cs  # Map data extraction
├── Helpers/
│   ├── ProfileModHelper.cs
│   └── SaveHelper.cs
├── Patches/
│   ├── LoadoutIconPatch.cs
│   ├── LoadoutManagerPatch.cs
│   └── TooltipPatch.cs
└── Utils/
    ├── ComponentExporter.cs
    ├── FieldUtils.cs
    ├── PersistentPlayerDataUtil.cs
    └── ScriptableObjectFinder.cs
```

## Development Status

**Current State**: Poor - needs major refactoring

**Priority**: Low - focus is on ProfileMod and ContentLib

## Contributing

If you want to improve DevMod:
1. Check the source code
2. Identify areas for improvement
3. Submit pull requests

## Related

- [ProfileMod Documentation](../profile-mod/README.md) - Profile system
- [ContentLib Documentation](../content-lib/README.md) - Content creation
- [TestLibMod Documentation](../test-lib-mod/README.md) - Examples
