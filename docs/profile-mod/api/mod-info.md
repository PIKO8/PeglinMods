# Mod metadata

Implement `ProfileMod.Api.Info.IModInfoHolder` on your BepInEx plugin. ProfileMod calls `BuildModInfo` while collecting plugin metadata. ContentLib's `IContentPlugin` extends this interface.

```csharp
public void BuildModInfo(ModInfoBuilder builder)
{
    builder.Authors("Example Author")
        .LocalizedDescription(text => text
            .English("Displays additional run information.")
            .Russian("Показывает дополнительную информацию о забеге.")
            .Build())
        .Tags(ModTag.Utility, ModTag.QoL)
        .ProgressionImpact(ProgressionImpact.None);
}
```

Use `Description` for plain text, `Icon` for a resource, or `ContentInterface` to expose an `IModContentInterface` to other code. For an existing plugin without this interface, call `ProfileModApi.RegisterModInfo(guid, factory)` before ProfileMod builds the mod list. The factory returns an `IModInfoHolder` or a `ModInfo` object. An implementation on the plugin itself takes precedence.

## ModTag

Tags describe what the mod does. Combine `Content`, `Utility`, `Library`, `Development` and `QoL` as applicable.

## ProgressionImpact

The mod list hides each impact row independently when its value is `None`. Set either impact to `Unknown` to show that testing is still in progress.

`None` covers changes that leave progression alone. `Potential` describes features that could affect progression if used deliberately. `OnUse` describes progression-affecting actions triggered by the player, and `Passive` covers automatic effects. These values are metadata for the mod list. The beta's achievement controls are described in the [profile guide](profile-system.md).

## DifficultyImpact

Use `None`, `Easier`, `Harder` or `Mixed` to describe changes to the difficulty of play, independently of progression impact.
