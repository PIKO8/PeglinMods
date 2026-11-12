# ProfileMod

A BepInEx plugin that adds a profile selection screen to Peglin, allowing you to manage multiple save slots with isolated data.

## Features

- **Profile Selection Screen**: Choose between different save profiles on game launch
- **Save Isolation**: Each profile has its own save files, relics, orbs, and progress
- **Mod Integration API**: Describe your mods with tags, progression impact, and difficulty
- **MiniLang**: Small localization system for profile screen UI
- **Modal Windows**: Confirmation dialogs and custom modal windows

## Installation
**With a mod manager (recommended):**
1. Install r2modman or the Thunderstore Mod Manager.
2. Search for ProfileMod and install it. BepInEx is installed for you.
3. Launch Peglin.

**Manually:**
1. Install [BepInExPack_Peglin](https://thunderstore.io/c/peglin/p/BepInEx/BepInExPack_Peglin/).
2. Extract the downloaded archive into `Peglin/BepInEx/plugins/` as its own folder (with the same name as the archive).
3. Start the game once to create the config file.

## For Players

- Click "Create New Profile" to start fresh
- Select an existing profile to continue playing
- Each profile keeps its own save data separate
- See the mod list to understand which mods affect your game

## For Mod Developers

### Describing Your Mod

Implement `IModInfoHolder` to describe your mod to ProfileMod:

```csharp
public class MyMod : BaseUnityPlugin, IModInfoHolder
{
    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder
            .Authors("Your Name")
            .Description("What your mod does")
            .Tag(ModTag.Content | ModTag.QoL)
            .ProgressionImpact(ProgressionImpact.None)
            .DifficultyImpact(DifficultyImpact.None);
    }
}
```

### Available Tags

| Tag           |                 Description                 |
|---------------|:-------------------------------------------:|
| `Content`     |      Adds or changes gameplay content       |
| `Utility`     | Utility mod for player or gameplay support  |
| `Library`     |   Library or framework used by other mods   |
| `Development` | Development, debugging, or diagnostics tool |
| `QoL`         |         Quality of Life improvement         |

### Progression Impact

| Value       |                          Description                          |
|-------------|:-------------------------------------------------------------:|
| `None`      |             Safe for achievements (QoL, UI mods)              |
| `Potential` | Could affect progression if deliberately used (debug console) |
| `OnUse`     |   Affects progression when triggered by player (cheat menu)   |
| `Passive`   |               Affects progression automatically               |

### Difficulty Impact

| Value    |              Description               |
|----------|:--------------------------------------:|
| `None`   |   No measurable change to difficulty   |
| `Easier` |         Makes the game easier          |
| `Harder` |         Makes the game harder          |
| `Mixed`  |    Both simplifies and complicates     |

## Documentation

Full API documentation is available at [docs/profile-mod/README.md](../docs/profile-mod/README.md).
