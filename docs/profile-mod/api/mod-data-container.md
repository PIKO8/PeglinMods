# ModDataContainer

`ProfileMod.Api.Files.ModDataContainer` wraps an Odin binary payload with a type name and a UTC Unix timestamp. `Create(value)` serializes a value and `Load<T>(container)` deserializes it. `GetKey<T>()` uses the type's full CLR name when available. That name matters for callers that use it as a saved key.

The `SaveModData`, `LoadModData`, `TryLoadModData` and `DeleteModData` extensions on `IDataSerializer` use an explicit key. These are the methods behind [ModDataStore](mod-data-store.md).

`SaveModDataContainer` wraps a container as Peglin `SaveObjectData` with a selected save type. ContentLib uses this path to save relic drivers.
