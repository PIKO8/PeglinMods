# Registration

Content registration system for managing relics, status effects, and localization.

## Namespace

```csharp
using ContentLib.Custom;
using ContentLib.Custom.Relic;
using ContentLib.Custom.Status;
```

## Class: `Registration`

Main class for registering custom content.

### Constructor

```csharp
public Registration(string mod, string modGuid, AssetsLoader? assets)
```

**Parameters**:
- `mod`: Short mod identifier (used in keys)
- `modGuid`: Full mod GUID
- `assets`: Optional assets loader for sprites

**Example**:
```csharp
Registration = new Registration("mymod", "com.example.mymod", AssetsLoader);
```

### Properties

| Property             | Type            | Description                |
|----------------------|-----------------|----------------------------|
| `ModId`              | `string`        | Short mod identifier       |
| `ModGuid`            | `string`        | Full mod GUID              |
| `ModLocalizationKey` | `string`        | Localization key prefix    |
| `Assets`             | `AssetsLoader?` | Assets loader              |
| `view`               | `View`          | Internal view for builders |
| `ModRegistries`      | `Registries`    | All registered content     |

### Methods

#### `Id(string id, uint offset = 1000U, uint seed = 0U)`

Generates a unique ID for content.

```csharp
public int Id(string id, uint offset = 1000U, uint seed = 0U)
```

**Parameters**:
- `id`: Content identifier
- `offset`: Hash offset (use different offsets for different content types)
- `seed`: Optional seed for variations

**Returns**: Unique integer ID.

**Example**:
```csharp
var relicId = Registration.Id("my_relic", 2000U);
var effectId = Registration.Id("my_effect", 200U);
```

#### `LocalizationKey(string prefix, string postfix)`

Builds a localization key.

```csharp
public string LocalizationKey(string prefix, string postfix)
```

**Returns**: Full localization key in format `{prefix}Mod:{ModId}/{postfix}`.

**Example**:
```csharp
var key = Registration.LocalizationKey("Relics/", "my_relic_name");
// Returns: "Relics/Mod:mymod/my_relic_name"
```

#### `Relic(string id)`

Creates a relic builder for `CustomRelic`.

```csharp
public RelicBuilder<CustomRelic> Relic(string id)
```

**Example**:
```csharp
Registration.Relic("my_relic")
    .LocalizeName(Lang.English, "My Relic")
    .LocalizeDescription(Lang.English, "Does something")
    .WithIcon("my_relic")
    .Register();
```

#### `Relic<T>(string id, Func<CustomRelic.Properties, T> constructor)`

Creates a relic builder for custom relic types.

```csharp
public RelicBuilder<T> Relic<T>(string id, Func<CustomRelic.Properties, T> constructor)
    where T : CustomRelic
```

**Example**:
```csharp
public class MyCustomRelic : CustomRelic
{
    public MyCustomRelic(Properties properties) : base(properties) { }
    
    public override void OnAdded()
    {
        // Custom logic
    }
}

Registration.Relic("my_relic", props => new MyCustomRelic(props))
    .LocalizeName(Lang.English, "My Custom Relic")
    .Register();
```

#### `Relic<TData>(string id, TData data)`

Creates a relic builder with attached data.

```csharp
public RelicBuilder<CustomRelic<TData>> Relic<TData>(string id, TData data)
```

**Example**:
```csharp
var myData = new MyRelicData { Value = 42 };

Registration.Relic("my_relic", myData)
    .LocalizeName(Lang.English, "Data Relic")
    .Register();

// Access data later
var entry = Registration.ModRegistries.Relic.Get("my_relic");
var data = entry.Data(); // Returns MyRelicData
```

#### `StatusEffect(string id)`

Creates a status effect builder for `CustomStatusEffect`.

```csharp
public StatusEffectBuilder<CustomStatusEffect> StatusEffect(string id)
```

**Example**:
```csharp
Registration.StatusEffect("my_effect")
    .WithIsBuff(true)
    .LocalizeName(Lang.English, "My Effect")
    .Register();
```

#### `StatusEffect<T>(string id, Func<CustomStatusEffect.Properties, T> constructor)`

Creates a status effect builder for custom effect types.

```csharp
public StatusEffectBuilder<T> StatusEffect<T>(string id, Func<CustomStatusEffect.Properties, T> constructor)
    where T : CustomStatusEffect
```

**Example**:
```csharp
public class MyCustomEffect : CustomStatusEffect
{
    public MyCustomEffect(Properties properties) : base(properties) { }
    
    public override void OnApplied(StatusEffectContext context)
    {
        // Custom logic when effect is applied
    }
}

Registration.StatusEffect("my_effect", props => new MyCustomEffect(props))
    .WithIsBuff(true)
    .Register();
```

## Struct: `View`

Internal view for builders providing access to registration data.

### Properties

| Property     | Type         | Description            |
|--------------|--------------|------------------------|
| `ModId`      | `string`     | Mod identifier         |
| `Registries` | `Registries` | All registered content |

### Methods

#### `GetSprite(string key)`

Gets a sprite by key.

```csharp
public Sprite? GetSprite(string key)
```

#### `LocalizationKey(string prefix, string postfix)`

Builds a localization key.

```csharp
public string LocalizationKey(string prefix, string postfix)
```

#### `RelicEffect(string id, uint seed = 0U)`

Gets the `RelicEffect` enum value for a relic.

```csharp
public RelicEffect RelicEffect(string id, uint seed = 0U)
```

#### `StatusEffect(string id, uint seed = 0U)`

Gets the `StatusEffectType` enum value for an effect.

```csharp
public StatusEffectType StatusEffect(string id, uint seed = 0U)
```

## Class: `Registries`

Container for all registered content.

### Fields

| Field           | Type                                                | Description            |
|-----------------|-----------------------------------------------------|------------------------|
| `Localization`  | `Registry<Dictionary<Lang, string>>`                | Localization registry  |
| `Style`         | `Registry<string>`                                  | Style registry         |
| `StatusEffects` | `EnumRegistry<StatusEffectEntry, StatusEffectType>` | Status effect registry |
| `Relic`         | `EnumRegistry<RelicEntry, RelicEffect>`             | Relic registry         |

## Struct: `Lang`

Language definition.

### Static Fields

| Field                | Name              | Code               |
|----------------------|-------------------|--------------------|
| `English`            | English           | English            |
| `Russian`            | Русский           | Russian            |
| `French`             | Français          | French             |
| `Spanish`            | Español           | Spanish            |
| `German`             | Deutsch           | German             |
| `Dutch`              | Nederlands        | Dutch              |
| `Italian`            | Italiano          | Italian            |
| `Portuguese`         | PortuguêsDoBrasil | Portuguese         |
| `Chinese`            | 简体中文              | Chinese            |
| `TraditionalChinese` | 繁体中文              | TraditionalChinese |
| `Japanese`           | 日本語               | Japanese           |
| `Korean`             | 한국어               | Korean             |
| `Swedish`            | Svenska           | Swedish            |
| `Polish`             | Polski            | Polish             |
| `Turkish`            | Türkçe            | Turkish            |

### Example

```csharp
Registration.Relic("my_relic")
    .LocalizeName(Lang.English, "My Relic")
    .LocalizeName(Lang.Russian, "Моя Реликвия")
    .LocalizeName(Lang.French, "Ma Relique")
    .Register();
```

## Complete Example

```csharp
public class MyMod : BaseUnityPlugin, IContentPlugin
{
    public Registration Registration { get; private set; }
    public AssetsLoader AssetsLoader { get; private set; }
    
    public void Awake()
    {
        var folder = Path.GetDirectoryName(Info.Location);
        AssetsLoader = new AssetsLoader(Path.Combine(folder, "Assets"), "MyMod");
        Registration = new Registration("mymod", "com.example.mymod", AssetsLoader);
    }
    
    public void ContentRegister()
    {
        // Register relics
        Registration.Relic("fire_relic")
            .LocalizeName(Lang.English, "Fire Relic")
            .LocalizeDescription(Lang.English, "Burns enemies")
            .WithIcon("fire_relic")
            .WithGlobalRarity(RelicRarity.RARE)
            .Register();
        
        // Register status effects
        Registration.StatusEffect("burn")
            .WithIsDebuff(true)
            .WithIsNegative(true)
            .WithCanApplyToEnemy(true)
            .WithMaxStack(10)
            .LocalizeName(Lang.English, "Burn")
            .LocalizeEnemyDesc(Lang.English, "Takes damage over time")
            .Register();
    }
}
```

## Related

- [IContentPlugin](ic-content-plugin.md) - Plugin interface
- [RelicBuilder](relic-builder.md) - Relic builder
- [StatusEffectBuilder](status-effect-builder.md) - Status effect builder
- [AssetsLoader](assets-loader.md) - Asset loading
