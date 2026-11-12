# Plans & Ideas

These are ideas for future development of ContentLib - **not guarantees**.

## Overview

This document outlines potential additions and improvements to ContentLib. These are ideas that could enhance the library but are not currently implemented or guaranteed.

## Potential Additions

### Orb System
**Status**: Not implemented  
**Difficulty**: High

Create custom orb types with unique mechanics.

**Ideas**:
- Custom orb types with unique behavior
- Orb-specific relics and effects
- Orb upgrade system
- Orb fusion mechanics

**Challenges**:
- Deep integration with game's orb system
- Complex UI requirements
- Balance considerations

### Class System
**Status**: Not implemented  
**Difficulty**: High

Create custom character classes.

**Ideas**:
- Custom classes with unique abilities
- Class-specific relics
- Class progression system
- Class-based starting loadouts

**Challenges**:
- Major game system changes
- Requires extensive UI work
- Balance across classes

### Map Nodes
**Status**: Not implemented  
**Difficulty**: Medium

Create custom node types and encounters.

**Ideas**:
- Custom node types (shops, events, challenges)
- Custom encounter logic
- Node-specific rewards
- Branching paths

**Challenges**:
- Map generation integration
- Event system complexity
- UI for custom nodes

### Boss System
**Status**: Not implemented  
**Difficulty**: High

Create custom bosses with unique mechanics.

**Ideas**:
- Custom boss AI
- Boss-specific mechanics
- Multi-phase bosses
- Boss relics and rewards

**Challenges**:
- Complex AI systems
- Balance difficulty
- Unique mechanic implementation

### Cruciball System
**Status**: Not implemented  
**Difficulty**: Medium

Create custom cruciballs.

**Ideas**:
- Custom cruciball types
- Cruciball-specific effects
- Cruciball progression

**Challenges**:
- Integration with existing system
- Balance considerations

### Board System
**Status**: Not implemented  
**Difficulty**: Medium

Create custom boards/arena layouts.

**Ideas**:
- Custom board layouts
- Board-specific mechanics
- Dynamic board elements

**Challenges**:
- Peg placement logic
- Balance across boards
- UI integration

### Challenge Relics
**Status**: Not implemented  
**Difficulty**: Medium

Special relics that modify game rules.

**Ideas**:
- Relics that change core mechanics
- Challenge modes
- Achievement-based unlocks

**Challenges**:
- Balance complexity
- Testing requirements
- Player communication

### Enemy System
**Status**: Not implemented  
**Difficulty**: High

Create custom enemies with AI.

**Ideas**:
- Custom enemy types
- Enemy AI behaviors
- Enemy-specific mechanics
- Enemy variations

**Challenges**:
- AI system complexity
- Balance across enemies
- Animation and art requirements

### Floor System
**Status**: Not implemented  
**Difficulty**: Medium

Create custom floors with unique themes.

**Ideas**:
- Custom floor themes
- Floor-specific enemies
- Floor-specific relics
- Progressive difficulty

**Challenges**:
- Content volume required
- Balance across floors
- Theme consistency

## What's Currently Possible

The library already supports:

### Relics
✅ Custom relics with full lifecycle hooks  
✅ Countdown system (per-hit, per-battle, per-run)  
✅ Relic data attachment  
✅ Multi-language localization  
✅ Rich text formatting with sprites  
✅ Save/load integration with ProfileMod  

### Status Effects
✅ Custom status effects with lifecycle hooks  
✅ Buff/debuff system  
✅ Perishable and ephemeral effects  
✅ Max stack control  
✅ Target filtering (player/enemy)  
✅ Random enemy debuff pool  
✅ Multi-language localization  

### Integration
✅ ProfileMod integration for saves  
✅ ContentApi for game system access  
✅ Asset loading system  
✅ Style system for rich text  

## What Could Be Expanded

### Relic Interactions
- More hooks for relic-to-relic interactions
- Relic combination mechanics
- Relic upgrade paths

### Event System
- More game events for content mods to react to
- Priority-based event handling
- Event filtering

### UI Components
- More UI building blocks for mod menus
- Custom HUD elements
- Modal dialog system

### Data Persistence
- Extended save data support beyond relics
- Profile-specific settings
- Cross-profile data

### Performance
- Better caching for frequently accessed data
- Lazy loading for content
- Memory optimization

### Developer Tools
- Better debugging tools
- Hot reload for content
- Testing utilities

## Contributing Ideas

If you have ideas for ContentLib improvements:

1. **Check existing issues** - Your idea might already be discussed
2. **Consider feasibility** - Some ideas require major game changes
3. **Think about scope** - Start small and expand
4. **Consider balance** - How does it affect gameplay?
5. **Think about integration** - How does it work with existing systems?

## Realistic Timeline

These are rough estimates and subject to change:

- **Short-term (1-3 months)**: Bug fixes, documentation improvements, small quality-of-life features
- **Medium-term (3-6 months)**: New content types (if feasible), API improvements
- **Long-term (6+ months)**: Major new systems (orbs, classes, etc.)

## Conclusion

ContentLib provides a solid foundation for creating custom content in Peglin. While there are many exciting possibilities for expansion, the focus remains on stability, usability, and maintaining compatibility with the base game.

The ideas listed here represent potential directions, but implementation depends on:
- Technical feasibility
- Community interest
- Available development time
- Game update compatibility

## Related

- [ContentLib Documentation](README.md) - Current capabilities
- [TestLibMod](../test-lib-mod/README.md) - Examples of current features
- [ProfileMod Documentation](../profile-mod/README.md) - Save system integration
