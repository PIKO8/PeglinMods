# MiniLang

Lightweight localization system for ProfileMod UI.

## Namespace

```csharp
using ProfileMod.Api.MiniLang;
```

## Overview

MiniLang is a small localization system used on the profile selection screen. It is **not** connected to the game's main localization system.

### Features
- Template-based translations
- Argument substitution
- Multiple language support
- Runtime language switching
- Fallback text when translation is missing

## Class: `MiniLocalization`

Static class managing translations.

### Events

| Event | Type | Description |
|-------|------|-------------|
| `OnLanguageChanged` | `Action<string>?` | Fired when language changes |
| `OnTranslationsChanged` | `Action?` | Fired when translations are updated |

### Methods

#### `AddTranslation(string language, string id, string text)`

Adds a translation.

```csharp
public static void AddTranslation(string language, string id, string text)
```

**Parameters**:
- `language`: Language code (e.g., "en", "ru")
- `id`: Translation identifier
- `text`: Translated text

**Example**:
```csharp
MiniLocalization.AddTranslation("en", "welcome", "Welcome!");
MiniLocalization.AddTranslation("ru", "welcome", "Добро пожаловать!");
```

#### `Resolve(string id, string? fallback, object?[] args)`

Resolves a translation with optional arguments.

```csharp
public static string Resolve(string id, string? fallback, object?[] args)
```

**Parameters**:
- `id`: Translation identifier
- `fallback`: Fallback text if translation is missing
- `args`: Arguments for substitution

**Returns**: The resolved translation or fallback.

## Class: `MiniLocalizedText`

MonoBehaviour component for automatic text localization.

### Fields

| Field | Type | Description |
|-------|------|-------------|
| `target` | `TMP_Text?` | Target text component |
| `template` | `string` | Localization template |

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Target` | `TMP_Text?` | Gets or sets the target text component |
| `Template` | `string` | Gets or sets the localization template |
| `Arguments` | `object?[]?` | Gets or sets substitution arguments |

### Static Methods

#### `AddToButton(Button? button)`

Adds localization to a button's text.

```csharp
public static MiniLocalizedText? AddToButton(Button? button)
```

**Example**:
```csharp
var localizedText = MiniLocalizedText.AddToButton(myButton);
localizedText?.SetId("button.confirm", "Confirm");
```

#### `AddToGameObject(GameObject? gameObject)`

Adds localization to a game object.

```csharp
public static MiniLocalizedText? AddToGameObject(GameObject? gameObject)
```

**Example**:
```csharp
var localizedText = MiniLocalizedText.AddToGameObject(textObject);
localizedText?.SetId("title", "My Title");
```

#### `BuildPlaceholder(string id, string? fallback)`

Builds a placeholder string for templates.

```csharp
public static string BuildPlaceholder(string id, string? fallback)
```

**Returns**: A string in the format `<noparse id={id}>{fallback}</noparse>`.

**Example**:
```csharp
var placeholder = MiniLocalizedText.BuildPlaceholder("welcome", "Welcome!");
// Returns: "<noparse id=welcome>Welcome!</noparse>"
```

### Methods

#### `SetId(string id, string? fallback)`

Sets the translation ID and fallback.

```csharp
public void SetId(string id, string? fallback)
```

**Example**:
```csharp
localizedText.SetId("button.confirm", "Confirm");
```

#### `SetId(string id, string? fallback, params object?[] args)`

Sets the translation ID with arguments.

```csharp
public void SetId(string id, string? fallback, params object?[] args)
```

**Example**:
```csharp
localizedText.SetId("counter", "Count: {0}", 42);
```

#### `SetTemplate(string newTemplate)`

Sets a custom template.

```csharp
public void SetTemplate(string newTemplate)
```

**Example**:
```csharp
var placeholder = MiniLocalizedText.BuildPlaceholder("name", "Player");
localizedText.SetTemplate($"Hello, {placeholder}!");
```

#### `SetArguments(params object?[] args)`

Sets substitution arguments.

```csharp
public void SetArguments(params object?[] args)
```

#### `ClearArguments()`

Clears substitution arguments.

```csharp
public void ClearArguments()
```

#### `Refresh()`

Forces a refresh of the localized text.

```csharp
public void Refresh()
```

## Class: `MiniLangBuilder`

Fluent builder for creating localized strings.

### Constructor

```csharp
public MiniLangBuilder(string id)
```

### Methods

#### `Fallback(string text)`

Sets the fallback text.

```csharp
public MiniLangBuilder Fallback(string text)
```

#### `WithLanguage(string language, string text)`

Adds a translation for a specific language.

```csharp
public MiniLangBuilder WithLanguage(string language, string text)
```

#### `English(string text, bool fallback = true)`

Adds English translation.

```csharp
public MiniLangBuilder English(string text, bool fallback = true)
```

#### `Russian(string text)`

Adds Russian translation.

```csharp
public MiniLangBuilder Russian(string text)
```

#### `Build()`

Builds the final placeholder string.

```csharp
public string Build()
```

**Returns**: A placeholder string for use in templates.

**Example**:
```csharp
var builder = new MiniLangBuilder("greeting")
    .English("Hello!")
    .Russian("Привет!")
    .Build();

// Use in ModInfoBuilder
builder.LocalizedDescription(b => b
    .English("Adds new relics")
    .Russian("Добавляет новые реликвии")
    .Build());
```

## Template Syntax

### Basic Placeholder

```
<noparse id=translationId>Fallback Text</noparse>
```

### With Arguments

```
<noparse id=translationId>Count: {0}</noparse>
```

### Mixed Text

```
Hello, <noparse id=playerName>Player</noparse>! You have <noparse id=itemCount>0</noparse> items.
```

## Complete Example: Localized Mod Description

```csharp
public class MyMod : BaseUnityPlugin, IModInfoHolder
{
    public void BuildModInfo(ModInfoBuilder builder)
    {
        builder
            .Authors("Your Name")
            .LocalizedDescription(b => b
                .English("Adds 5 new relics to the game")
                .Russian("Добавляет 5 новых реликвий в игру")
                .French("Ajoute 5 nouvelles reliques au jeu")
                .Build())
            .Tag(ModTag.Content);
    }
}
```

## Complete Example: Localized UI Text

```csharp
public class MyUI : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text subtitleText;
    
    public void Awake()
    {
        // Add localization to title
        var titleLoc = MiniLocalizedText.AddToGameObject(titleText.gameObject);
        titleLoc?.SetId("myui.title", "My Title");
        
        // Add localization to subtitle with arguments
        var subtitleLoc = MiniLocalizedText.AddToGameObject(subtitleText.gameObject);
        subtitleLoc?.SetId("myui.subtitle", "Welcome, {0}!", "Player");
    }
}
```

## Related

- [Mod Info System](mod-info.md) - Use MiniLang for mod descriptions
- [Modal Manager](modal-manager.md) - Localized modal windows
