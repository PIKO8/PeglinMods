# ProfileMod Documentation

Complete API documentation for ProfileMod - the profile management system for Peglin.

## Overview

ProfileMod provides:
- **Profile Management**: Create, select, and manage isolated save slots
- **Mod Information System**: Describe mods with tags, descriptions, and impact
- **Save API**: Store and load custom data per profile
- **MiniLang**: Lightweight localization for profile UI
- **Modal System**: Custom modal windows

## Quick Links

### Core Concepts
- [ProfileMod API](api/profile-mod-api.md) - Main entry point and events
- [Profile System](api/profile-system.md) - Profile types and management

### Mod Integration
- [Mod Info System](api/mod-info.md) - Describe your mod to ProfileMod
- [Mods API](api/mods-api.md) - Query information about loaded mods

### Save System
- [Save API](api/save-api.md) - Store and load custom data
- [Mod Data Container](api/mod-data-container.md) - Serialization wrapper
- [Custom Save Types](api/custom-save-types.md) - Define new save file types

### UI & Localization
- [MiniLang](api/mini-lang.md) - Lightweight localization system
- [Modal Manager](api/modal-manager.md) - Custom modal windows

## Getting Started

### Describing Your Mod

```csharp
[BepInPlugin("your.guid", "YourMod", "1.0.0")]
[BepInDependency("ru.piko.peglin.gameprofile")]
public class YourMod : BaseUnityPlugin, IModInfoHolder
{
    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder
            .Authors("Your Name")
            .Description("What your mod does")
            .Tag(ModTag.Content)
            .ProgressionImpact(ProgressionImpact.None)
            .DifficultyImpact(DifficultyImpact.None);
    }
}
```

### Storing Custom Data

```csharp
// Get serializer for the current profile
var serializer = SaveApi.Instance.GetSerializer(CustomSaveTypes.Custom);

// Save data
serializer.SaveModData("myKey", myData);

// Load data
var data = serializer.LoadModData<MyData>("myKey");
```

## Architecture

```
ProfileMod/
├── Api/
│   ├── ProfileModApi.cs        # Main API entry point
│   ├── ModsApi.cs              # Query loaded mods
│   ├── SaveApi.cs              # Save system access
│   ├── Files/
│   │   ├── ModDataContainer.cs # Serialization wrapper
│   │   ├── ModDataStore.cs     # Key-value store helper
│   │   ├── SaveModDataContainer.cs # Save integration
│   │   ├── CustomDataSerializer.cs # Serializer implementation
│   │   └── Type/
│   │       ├── CustomSaveType.cs    # Save type definition
│   │       └── CustomSaveTypes.cs   # Predefined save types
│   ├── Info/
│   │   ├── IModInfoHolder.cs   # Mod description interface
│   │   ├── ModInfo.cs          # Final mod info
│   │   ├── ModInfoBuilder.cs   # Builder pattern
│   │   ├── ModTag.cs           # Category flags
│   │   ├── ModContentInfo.cs   # Content metadata
│   │   ├── ProgressionImpact.cs # Achievement safety
│   │   └── DifficultyImpact.cs # Difficulty change
│   ├── MiniLang/
│   │   ├── MiniLocalization.cs # Localization system
│   │   ├── MiniLocalizedText.cs # UI component
│   │   └── MiniLangBuilder.cs  # Builder
│   └── Profile/
│       ├── IReadOnlyProfile.cs # Profile interface
│       └── Profile.cs          # Profile implementation
├── Systems/
│   ├── ProfileSystem.cs        # Profile management
│   └── SaveProfile/
│       ├── AbstractSaveProfile.cs
│       └── SimpleSaveProfile.cs
└── Component/
    └── Modal/
        ├── ModalManager.cs     # Modal system
        └── ModalVariant.cs     # Modal types
```

## API Reference

### Classes

| Class | Description |
|-------|-------------|
| [ProfileModApi](api/profile-mod-api.md) | Main entry point for profile operations |
| [ModsApi](api/mods-api.md) | Query information about loaded mods |
| [SaveApi](api/save-api.md) | Access to save system |
| [ModDataContainer](api/mod-data-container.md) | Serialization wrapper |
| [ModDataStore](api/mod-data-store.md) | Key-value store helper |
| [CustomDataSerializer](api/custom-data-serializer.md) | Serializer implementation |
| [MiniLocalizedText](api/mini-lang.md) | UI localization component |
| [ModalManager](api/modal-manager.md) | Modal window system |

### Interfaces

| Interface | Description |
|-----------|-------------|
| [IModInfoHolder](api/mod-info.md) | Implement to describe your mod |
| [IModContentInterface](api/mod-info.md) | Expose content to other mods |
| [ICustomFileSystemInterface](api/save-api.md) | Custom file system for saves |
| [IReadOnlyProfile](api/profile-system.md) | Read-only profile interface |

### Enums

| Enum | Description |
|------|-------------|
| [ModTag](api/mod-info.md#modtag) | Mod category flags |
| [ModKind](api/mod-info.md#modkind) | Mod info type |
| [ProgressionImpact](api/mod-info.md#progressionimpact) | Achievement safety level |
| [DifficultyImpact](api/mod-info.md#difficultyimpact) | Difficulty change flags |

## Examples

See [TestLibMod](../test-lib-mod/README.md) for complete working examples.

## Related

- [ContentLib Documentation](../content-lib/README.md) - Create custom content
- [DevMod Documentation](../dev-mod/README.md) - Developer tools
