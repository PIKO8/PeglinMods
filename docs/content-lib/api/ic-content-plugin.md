# IContentPlugin

`ContentLib.Api.IContentPlugin` extends `ProfileMod.Api.Info.IModInfoHolder` and requires `Registration Registration { get; }` and `void ContentRegister()`. Supply mod metadata through `BuildModInfo` and include `ModTag.Content`.

ProfileMod builds the mod list during startup. On profile selection, ContentLib finds the loaded plugins that implement this interface, sorts them by their BepInEx dependencies, calls `ContentRegister()` and freezes each plugin's registries. It then installs the accumulated relics, localization and tooltip styles for the game. Declare dependencies on content providers when your registration refers to their entries.

See the [complete plugin example](../README.md#create-a-content-plugin).
