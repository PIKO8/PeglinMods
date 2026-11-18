# Custom save types

`ProfileMod.Api.Files.Type.CustomSaveTypes` defines the filename and optional backup type used by each serializer.

| Member | Profile filename | Purpose |
| --- | --- | --- |
| `Base` | `Base.data` | Peglin's persistent save |
| `Run` | `Run.data` | Current run |
| `Stats` | `Stats.data` | Peglin's statistics |
| `Backup` | `Base.data.bak` | Base save backup |
| `Custom` | `Custom.data` | Shared mod data |
| `CustomBackup` | `Custom.data.bak` | Shared mod data backup |

Use `GetOrCreate(name, file, backup)` for a dedicated file. Reusing a name returns the registered type. Use stable, mod-specific names and filenames. `Get(name)` looks up a registered type. `FromOriginal(saveType)` maps a Peglin `DataSerializer.SaveType` to its profile counterpart.
