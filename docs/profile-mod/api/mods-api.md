# ModsApi

`ProfileMod.Api.ModsApi` exposes the mod catalog as static members.

- `Mods` returns the collected `ModInfo` entries.
- `ModsById` indexes those entries by BepInEx GUID.
- `Get(guid)` returns an entry or null.

The catalog is populated in ProfileMod's `Start`. It is available when a profile is selected. Entries can describe content, utilities, libraries or plugins with basic BepInEx metadata. See [mod metadata](mod-info.md) for supplying your own entry.
