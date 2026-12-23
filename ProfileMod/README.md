# ProfileMod

ProfileMod adds a profile selector before Peglin's main menu. A profile has its own save files. Creating a profile can copy the base save and statistics from the standard save. On subsequent launches, ProfileMod warns when the loaded mod list differs from the one recorded for that profile.

The beta disables playing through the Vanilla entry and takes snapshots of save data in `BetaBackups/`. Install `ProfileMod.dll` on its own. The UI is built in C# at runtime and its icons are embedded in the DLL. The mod list uses Liberation Sans under the [SIL Open Font License](Resources/LiberationSans%20-%20OFL.txt). The embedded font is cached in `BepInEx/cache/ProfileMod/` for Unity.

- [Profile and save APIs](../docs/profile-mod/README.md)
- [Build the solution](../docs/CONTRIBUTING_EN.md)
