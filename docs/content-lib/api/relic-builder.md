# RelicBuilder

Fluent builder for creating custom relics.

## Namespace

```csharp
using ContentLib.Custom.Relic;
using ContentLib.Custom.Relic.Countdown;
using Peglin.ClassSystem;
using Relics;
```

## Class: `RelicBuilder<T>`

Generic builder for creating relics of type `T`.

### Methods

#### `WithId(string id)`

Sets the relic ID.

```csharp
public RelicBuilder<T> WithId(string id)
```

**Note**: Usually set automatically when calling `Registration.Relic(id)`.

#### `WithIcon(string icon)`

Sets the relic icon from assets.

```csharp
public RelicBuilder<T> WithIcon(string icon)
```

**Parameters**:
- `icon`: Path relative to `Assets/Relics/` (without `.png` extension)

**Example**:
```csharp
.WithIcon("my_relic")  // Loads from Assets/Relics/my_relic.png
```

#### `WithIcon(Func<Sprite?> icon)`

Sets the relic icon from a function.

```csharp
public RelicBuilder<T> WithIcon(Func<Sprite?> icon)
```

**Example**:
```csharp
.WithIcon(() => MyCustomSpriteLoader.Load("my_relic"))
```

#### `WithGlobalRarity(RelicRarity rarity)`

Sets the global rarity for all classes.

```csharp
public RelicBuilder<T> WithGlobalRarity(RelicRarity rarity)
```

**Example**:
```csharp
.WithGlobalRarity(RelicRarity.RARE)
```

#### `WithClassRarity(Class characterClass, RelicRarity rarity)`

Sets rarity for a specific character class.

```csharp
public RelicBuilder<T> WithClassRarity(Class characterClass, RelicRarity rarity)
```

**Example**:
```csharp
.WithClassRarity(Class.Peglin, RelicRarity.BOSS)
.WithClassRarity(Class.Balladin, RelicRarity.COMMON)
```

#### `WithCountdownDriver(Func<RelicCountdownDriver> factory)`

Sets a custom countdown driver factory.

```csharp
public RelicBuilder<T> WithCountdownDriver(Func<RelicCountdownDriver> factory)
```

**Example**:
```csharp
.WithCountdownDriver(() => RelicCountdownDrivers.Countdown(5))
```

#### `WithModifier(RelicModifier modifier)`

Sets a relic modifier (cooldown, uses per battle, etc.).

```csharp
public RelicBuilder<T> WithModifier(RelicModifier modifier)
```

**Note**: This is a convenience method that creates the appropriate countdown driver.

**Example**:
```csharp
.WithModifier(new RelicModifier.Cooldown(5))
.WithModifier(new RelicModifier.UsesPerBattle(3))
.WithModifier(new RelicModifier.UsesPerRun(1))
```

#### `WithAdditionalData(string key, object value)`

Attaches additional data to the relic.

```csharp
public RelicBuilder<T> WithAdditionalData(string key, object value)
```

**Example**:
```csharp
.WithAdditionalData("damage", 10)
.WithAdditionalData("chance", 0.25f)
```

#### `LocalizeName(Lang lang, string translation)`

Sets the localized name.

```csharp
public RelicBuilder<T> LocalizeName(Lang lang, string translation)
```

**Example**:
```csharp
.LocalizeName(Lang.English, "My Relic")
.LocalizeName(Lang.Russian, "Моя Реликвия")
```

#### `LocalizeDescription(Lang lang, string translation)`

Sets the localized description.

```csharp
public RelicBuilder<T> LocalizeDescription(Lang lang, string translation)
```

**Example**:
```csharp
.LocalizeDescription(Lang.English, "Does something cool")
.LocalizeDescription(Lang.Russian, "Делает что-то крутое")
```

#### `LocalizeLockedInfo(Lang lang, string translation)`

Sets the localized locked info (shown before discovery).

```csharp
public RelicBuilder<T> LocalizeLockedInfo(Lang lang, string translation)
```

**Example**:
```csharp
.LocalizeLockedInfo(Lang.English, "Find this relic to unlock")
```

#### `SetSeed(uint seed)`

Sets a custom seed for ID generation.

```csharp
public RelicBuilder<T> SetSeed(uint seed)
```

**Note**: Use this if you have ID conflicts.

#### `Register()`

Registers the relic and returns the entry.

```csharp
public RelicEntry<T> Register()
```

**Returns**: The registered relic entry.

## Class: `RelicEntry`

Abstract base class for relic entries.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Type` | `RelicEffect` | The relic effect enum value |
| `RelicKey` | `string` | Unique key (ModId:Id) |
| `RelicId` | `string` | Relic ID |
| `ModId` | `string` | Mod ID |
| `IconId` | `string` | Icon ID for style system |
| `CustomRelic` | `CustomRelic` | The custom relic instance |

## Class: `RelicEntry<T>`

Generic relic entry with type safety.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Relic` | `T` | The typed relic instance |

### Implicit Conversion

```csharp
public static implicit operator RelicEffect(RelicEntry entry)
```

**Example**:
```csharp
RelicEntry<CustomRelic> entry = Registration.Relic("my_relic").Register();
RelicEffect effect = entry;  // Implicit conversion
```

## Extension Methods

### `Data<TData>(this RelicEntry<CustomRelic<TData>> entry)`

Gets attached data from a data relic.

```csharp
public static TData Data<TData>(this RelicEntry<CustomRelic<TData>> entry)
```

**Example**:
```csharp
var entry = Registration.Relic("my_relic", new MyData { Value = 42 }).Register();
var data = entry.Data();  // Returns MyData
```

## Complete Examples

### Simple Relic

```csharp
Registration.Relic("simple_relic")
    .LocalizeName(Lang.English, "Simple Relic")
    .LocalizeDescription(Lang.English, "A simple relic")
    .WithIcon("simple_relic")
    .Register();
```

### Relic with Rarity

```csharp
Registration.Relic("rare_relic")
    .LocalizeName(Lang.English, "Rare Relic")
    .LocalizeDescription(Lang.English, "A rare relic")
    .WithIcon("rare_relic")
    .WithGlobalRarity(RelicRarity.RARE)
    .Register();
```

### Relic with Class-Specific Rarity

```csharp
Registration.Relic("class_relic")
    .LocalizeName(Lang.English, "Class Relic")
    .LocalizeDescription(Lang.English, "Different rarity per class")
    .WithIcon("class_relic")
    .WithClassRarity(Class.Peglin, RelicRarity.BOSS)
    .WithClassRarity(Class.Balladin, RelicRarity.RARE)
    .WithClassRarity(Class.Spinventor, RelicRarity.COMMON)
    .Register();
```

### Relic with Countdown

```csharp
Registration.Relic("cooldown_relic")
    .LocalizeName(Lang.English, "Cooldown Relic")
    .LocalizeDescription(Lang.English, "Activates every 5 hits")
    .WithIcon("cooldown_relic")
    .WithCountdownDriver(() => RelicCountdownDrivers.Countdown(5))
    .Register();
```

### Relic with Data

```csharp
public class MyRelicData
{
    public int Damage { get; set; }
    public float Chance { get; set; }
}

var data = new MyRelicData { Damage = 10, Chance = 0.25f };

var entry = Registration.Relic("data_relic", data)
    .LocalizeName(Lang.English, "Data Relic")
    .LocalizeDescription(Lang.English, $"Deals {data.Damage} damage with {data.Chance * 100}% chance")
    .WithIcon("data_relic")
    .Register();

// Access data later
var relicData = entry.Data();
Console.WriteLine($"Damage: {relicData.Damage}, Chance: {relicData.Chance}");
```

### Multi-Language Relic

```csharp
Registration.Relic("multilang_relic")
    .LocalizeName(Lang.English, "Multi-Language Relic")
    .LocalizeName(Lang.Russian, "Многоязычная Реликвия")
    .LocalizeName(Lang.French, "Relique Multi-Langue")
    .LocalizeDescription(Lang.English, "Supports multiple languages")
    .LocalizeDescription(Lang.Russian, "Поддерживает несколько языков")
    .LocalizeDescription(Lang.French, "Prend en charge plusieurs langues")
    .WithIcon("multilang_relic")
    .Register();
```

### Relic with Rich Text

```csharp
Registration.Relic("rich_relic")
    .LocalizeName(Lang.English, "Rich Relic")
    .LocalizeDescription(Lang.English, 
        $"Deals {StyleApi.Damage("10 damage")} to all {StyleApi.Peg} when activated")
    .WithIcon("rich_relic")
    .Register();
```

## Related

- [Registration](registration.md) - Content registration
- [CustomRelic](custom-relic.md) - Base relic class
- [RelicCountdown](relic-countdown.md) - Countdown system
- [StyleApi](style-api.md) - Rich text formatting
