# Profile system

A profile is stored in `Application.persistentDataPath/Profiles/<id>/`. The folder contains `profile.json` and any associated save files. Profile creation can copy `Save_0.data` and `Stats_0.data` from the standard save into the new profile as `Base.data` and `Stats.data`. An in-progress run is separate in `Run.data`.

On selection, ProfileMod compares the loaded plugins with the last recorded list in `mods_list.json`. If it finds added, removed or updated mods, it asks the player whether to continue. The list describes the BepInEx plugins already loaded in this process. To change that set, restart Peglin with the desired plugins.

The beta blocks playing through the Vanilla entry and takes backup snapshots of the standard saves at startup and of the selected profile before entering the main menu. Snapshots are stored under `Application.persistentDataPath/BetaBackups/`.

## IReadOnlyProfile

`ProfileMod.Api.Profile.IReadOnlyProfile` exposes `Type`, `Id`, `Name`, `DirectoryPath`, `RefIcon`, `IsVanilla` and `CanUnlockAchievements`. The vanilla entry is constructed separately for the profile screen. The achievement toggle for new profiles is disabled in the beta.

The built-in profile type is `SimpleProfileType`. The source exposes type registration and a metadata converter, but the custom profile type workflow is still in development.
