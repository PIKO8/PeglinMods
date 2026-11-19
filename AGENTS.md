# Peglin mod code

This repository contains C# plugins for Peglin built on BepInEx 5 and a Thunderstore packaging script. All five projects are part of `ContentLib.sln`.

Use English for new or revised documentation, code comments, and other repository prose. Follow the target language when editing translations or localized game text.

- `ProfileMod/` adds a profile selection screen before the main menu and keeps saves separate per profile. Start with `ProfileMod/ProfileModPlugin.cs` for scene and asset loading and `ProfileMod/Component/CanvasManager.cs` for screen behavior.
- `ContentLib/` provides APIs for registering relics and status effects. The public API is under `ContentLib/Api/`.
- `Contents/MoreStatusEffects/` uses ContentLib to add gameplay status effects.
- `DevMod/` provides debugging and game data export tools.
- `TestLibMod/` contains working examples and manual in-game checks for ContentLib.

## Build and verify

- From the repository root, run `dotnet build ContentLib.sln`. Use an SDK that supports C# 12, such as .NET 8, and set `PEGLIN_PATH` to the Peglin installation containing `Peglin_Data/Managed/`. [Build guide](docs/CONTRIBUTING_EN.md)
- Verify gameplay changes in Peglin with BepInEx 5. If the shared workspace is available, `../DecompileGame/Assembly-CSharp/` is a reference snapshot of Peglin 2.0.12. The build uses DLLs from the installed game.
- `build_thunderstore.py` builds Release binaries and packages the mods. Package configuration and dependencies are in `thunderstore/packages.json`. Each package description comes from `README.thunderstore.md` beside its `.csproj`.

## Unity integration

The ProfileMod scene and prefabs live in the assets repository, usually checked out at `../UnityAssetsProject/`. When changing asset paths, check `ProfileModPlugin.cs` and the `LoadAsset` calls in `ProfileMod/`. At runtime, the plugin looks for `profile_mod.bundle` and `profile_mod_scenes.bundle` in the `Assets/` folder beside `ProfileMod.dll`. [Assets repository](https://github.com/PIKO8/PeglinModsAssets)
