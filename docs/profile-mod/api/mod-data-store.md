# ModDataStore

`ProfileMod.Api.Files.ModDataStore(IDataSerializer serializer, string prefix)` wraps a serializer with a key prefix. With the prefix `example.mod`, the key `progress` is stored as `example.mod:progress`.

Use `Save`, `Load`, `TryLoad`, `Has` and `Delete` for typed data. `Save` and `Delete` default to persisting the file. When batching operations with `saveFile: false`, finish with `serializer.SaveFile()`. See [SaveApi](save-api.md) for initializing the serializer.
