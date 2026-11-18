# ProfileModApi

Use the static API in `ProfileMod.Api`.

| Member | Meaning |
| --- | --- |
| `CurrentProfile` | The selected profile, or null before selection |
| `Profiles` | Read-only view of the disk-backed profiles, populated at startup |
| `IsLoadingProfile` | True once a profile has been selected. Stays true after the scene transition |
| `OnProfileLoaded` | Raised after the profile is set and before the transition back through Peglin's pre-main-menu scene |
| `IsBeta` | The profile selector uses this flag for the Vanilla entry |
| `RegisterModInfo(guid, factory)` | Supplies metadata for a plugin that does not implement the info-holder interface |

Subscribe during plugin startup if you need the selection event. Read `CurrentProfile` when initializing later. See [SaveApi](save-api.md) for the earlier file-system initialization hook.
