# MiniLang

`ProfileMod.Api.MiniLang` is the lightweight localization layer for the profile UI and mod descriptions. Plug-ins can add a translation with `MiniLocalization.AddTranslation(language, id, value)` or use `MiniLangBuilder` through `ModInfoBuilder.LocalizedDescription`.

`MiniLocalization.Resolve(id, fallback, args)` looks up the selected language, falls back to English and uses the supplied fallback text if the key is absent. `MiniLocalizedText` resolves templates for a TextMeshPro component and can refresh when translations or the active language change.

```csharp
MiniLocalization.AddTranslation("en", "example.mod.greeting", "Hello, {0}!");
localizedText.SetId("example.mod.greeting", "Hello, {0}!", playerName);
```

Use [ContentLib localization](../../content-lib/api/registration.md#lang) for relic and status terms in the game's UI.
