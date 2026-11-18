# SaveApi

Use `ProfileMod.Api.SaveApi.GetSerializer(type)` after ProfileMod has installed the selected profile's file system. The method returns null until that point. Static `SaveApi.OnInit` signals that the file system is available. It fires before `ProfileModApi.OnProfileLoaded`, which supplies the selected profile and is a convenient place to initialize mod data.

Use a dedicated save type for persistent mod data or use a prefixed key in a shared file. For a dedicated type, load the file once before using a `ModDataStore`.

```csharp
using ProfileMod.Api;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;

static ModDataStore? OpenProfileStore()
{
    var type = CustomSaveTypes.GetOrCreate("example.progress", "ExampleProgress.data");
    var serializer = SaveApi.GetSerializer(type);
    if (serializer is null)
        return null;

    serializer.LoadFile();
    return new ModDataStore(serializer, "example.peglin.content");
}
```

`CustomFileSystem` provides the active `ICustomFileSystemInterface` for lower-level file operations. For game-managed save types such as `Run`, use the serializer at the relevant game save/load hook, when Peglin's data is ready.
