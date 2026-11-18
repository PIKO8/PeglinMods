# Data serializers

`ProfileMod.Api.Files.IDataSerializer` provides typed key access and file operations. `SaveApi.GetSerializer` chooses the implementation:

- `OriginalDataSerializer` delegates to Peglin's `ToolBox.Serialization.DataSerializer` for types such as `Base` and `Run`.
- `CustomDataSerializer` stores an Odin-serialized dictionary in the active profile for a custom type. Call `LoadFile()` before using its key methods.

`Save` and `Delete` update the in-memory data. `SaveFile` persists it. The mod data extensions can persist immediately or defer it for a batch. For most callers the [ModDataStore](mod-data-store.md) is the convenient entry point.
