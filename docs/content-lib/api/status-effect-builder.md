# StatusEffectBuilder

Fluent builder for creating custom status effects.

## Namespace

```csharp
using ContentLib.Custom.Status;
using Battle.StatusEffects;
```

## Class: `StatusEffectBuilder<T>`

Generic builder for creating status effects of type `T`.

### Methods

#### `WithId(string id)`

Sets the effect ID.

```csharp
public StatusEffectBuilder<T> WithId(string id)
```

#### `WithMaxStack(int maxStack)`

Sets the maximum stack count.

```csharp
public StatusEffectBuilder<T> WithMaxStack(int maxStack)
```

**Default**: 999

**Example**:
```csharp
.WithMaxStack(10)
```

#### `WithIsBuff(bool isBuff)`

Marks the effect as a buff.

```csharp
public StatusEffectBuilder<T> WithIsBuff(bool isBuff)
```

#### `WithIsDebuff(bool isDebuff)`

Marks the effect as a debuff.

```csharp
public StatusEffectBuilder<T> WithIsDebuff(bool isDebuff)
```

#### `WithIsPerishable(bool isPerishable)`

Marks the effect as perishable (decreases over time).

```csharp
public StatusEffectBuilder<T> WithIsPerishable(bool isPerishable)
```

#### `WithIsEphemeral(bool isEphemeral)`

Marks the effect as ephemeral (temporary, doesn't persist).

```csharp
public StatusEffectBuilder<T> WithIsEphemeral(bool isEphemeral)
```

#### `WithIsPositive(bool isPositive)`

Marks the effect as positive.

```csharp
public StatusEffectBuilder<T> WithIsPositive(bool isPositive)
```

#### `WithIsNegative(bool isNegative)`

Marks the effect as negative.

```csharp
public StatusEffectBuilder<T> WithIsNegative(bool isNegative)
```

#### `WithIcon(string icon)`

Sets the effect icon from assets.

```csharp
public StatusEffectBuilder<T> WithIcon(string icon)
```

**Example**:
```csharp
.WithIcon("my_effect")  // Loads from Assets/StatusEffect/my_effect.png
```

#### `WithIcon(Func<Sprite?> icon)`

Sets the effect icon from a function.

```csharp
public StatusEffectBuilder<T> WithIcon(Func<Sprite?> icon)
```

#### `WithTargets(StatusEffectTarget targets)`

Sets which targets the effect can apply to.

```csharp
public StatusEffectBuilder<T> WithTargets(StatusEffectTarget targets)
```

**Example**:
```csharp
.WithTargets(StatusEffectTarget.Player | StatusEffectTarget.Enemy)
```

#### `WithCanApplyToPlayer(bool value)`

Sets whether the effect can apply to the player.

```csharp
public StatusEffectBuilder<T> WithCanApplyToPlayer(bool value)
```

**Example**:
```csharp
.WithCanApplyToPlayer(true)   // Can apply to player
.WithCanApplyToPlayer(false)  // Cannot apply to player
```

#### `WithCanApplyToEnemy(bool value)`

Sets whether the effect can apply to enemies.

```csharp
public StatusEffectBuilder<T> WithCanApplyToEnemy(bool value)
```

#### `WithRandomEnemyDebuff(int intensity = 1, int weight = 100)`

Adds the effect to the random enemy debuff pool.

```csharp
public StatusEffectBuilder<T> WithRandomEnemyDebuff(int intensity = 1, int weight = 100)
```

**Parameters**:
- `intensity`: Default intensity when applied
- `weight`: Weight in the random pool (higher = more likely)

**Example**:
```csharp
.WithRandomEnemyDebuff(1, 100)  // Intensity 1, weight 100
```

#### `WithRandomEnemyDebuff(Func<Enemy, int> intensity, int weight = 100)`

Adds the effect to the random pool with dynamic intensity.

```csharp
public StatusEffectBuilder<T> WithRandomEnemyDebuff(Func<Enemy, int> intensity, int weight = 100)
```

**Example**:
```csharp
.WithRandomEnemyDebuff(enemy => enemy.MaxHealth / 10, 100)
```

#### `WithStyle(string color, bool icon = true)`

Sets the text style with a color.

```csharp
public StatusEffectBuilder<T> WithStyle(string color, bool icon = true)
```

**Parameters**:
- `color`: HTML color code (e.g., "#FF0000")
- `icon`: Whether to include the icon in the style

**Example**:
```csharp
.WithStyle("#FF0000")  // Red text with icon
.WithStyle("#00FF00", false)  // Green text without icon
```

#### `WithStyleIcon(bool icon)`

Sets whether to include the icon in the style.

```csharp
public StatusEffectBuilder<T> WithStyleIcon(bool icon)
```

#### `WithStyleText(string open, string close)`

Sets custom style tags.

```csharp
public StatusEffectBuilder<T> WithStyleText(string open, string close)
```

**Example**:
```csharp
.WithStyleText("<b>", "</b>")  // Bold text
```

#### `WithStyleText(string color, string open, string close)`

Sets custom style tags with color.

```csharp
public StatusEffectBuilder<T> WithStyleText(string color, string open, string close)
```

**Example**:
```csharp
.WithStyleText("#FF0000", "<b>", "</b>")  // Red bold text
```

#### `SetSeed(uint seed)`

Sets a custom seed for ID generation.

```csharp
public StatusEffectBuilder<T> SetSeed(uint seed)
```

#### `LocalizeName(Lang lang, string translation)`

Sets the localized name.

```csharp
public StatusEffectBuilder<T> LocalizeName(Lang lang, string translation)
```

#### `LocalizeName(Lang lang, Func<StatusStyle, string> translation)`

Sets the localized name with style access.

```csharp
public StatusEffectBuilder<T> LocalizeName(Lang lang, Func<StatusStyle, string> translation)
```

**Example**:
```csharp
.LocalizeName(Lang.English, s => s.Style("My Effect"))
```

#### `LocalizePlayerDesc(Lang lang, string translation)`

Sets the localized description for player application.

```csharp
public StatusEffectBuilder<T> LocalizePlayerDesc(Lang lang, string translation)
```

#### `LocalizePlayerDesc(Lang lang, Func<StatusStyle, string> translation)`

Sets the localized player description with style access.

```csharp
public StatusEffectBuilder<T> LocalizePlayerDesc(Lang lang, Func<StatusStyle, string> translation)
```

**Example**:
```csharp
.LocalizePlayerDesc(Lang.English, s => 
    $"{s.Style("My Effect")} gives you power")
```

#### `LocalizeEnemyDesc(Lang lang, string translation)`

Sets the localized description for enemy application.

```csharp
public StatusEffectBuilder<T> LocalizeEnemyDesc(Lang lang, string translation)
```

#### `LocalizeEnemyDesc(Lang lang, Func<StatusStyle, string> translation)`

Sets the localized enemy description with style access.

```csharp
public StatusEffectBuilder<T> LocalizeEnemyDesc(Lang lang, Func<StatusStyle, string> translation)
```

**Example**:
```csharp
.LocalizeEnemyDesc(Lang.English, s => 
    $"{s.Style("My Effect")} reduces enemy damage")
```

#### `Register()`

Registers the status effect and returns the entry.

```csharp
public StatusEffectEntry<T> Register()
```

## Enum: `StatusEffectTarget`

Flags enum for effect targets.

| Value | Flag | Description |
|-------|------|-------------|
| `None` | `0` | No targets |
| `Player` | `1` | Player |
| `Enemy` | `2` | Enemies |
| `All` | `Player \| Enemy` | Both player and enemies |

## Struct: `StatusStyle`

Helper for styling effect text.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `StyleId` | `string` | Style ID |
| `StyleIdPlayer` | `string` | Player-specific style ID |
| `StyleIdEnemy` | `string` | Enemy-specific style ID |
| `IconId` | `string` | Icon ID |
| `TextIcon` | `string` | Text icon markup |

### Methods

#### `Style(string content)`

Applies the style to content.

```csharp
public string Style(string content)
```

**Example**:
```csharp
var styled = style.Style("My Effect");
// Returns: "<style=ModId:EffectId>My Effect</style>"
```

#### `StyleDesc(string content, bool player = true)`

Applies description style.

```csharp
public string StyleDesc(string content, bool player = true)
```

## Class: `StatusEffectEntry`

Abstract base class for status effect entries.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Type` | `StatusEffectType` | The effect type enum value |
| `TextIcon` | `string` | Text icon markup |
| `StyleId` | `string` | Style ID |
| `IconId` | `string` | Icon ID |
| `StyleIdPlayer` | `string` | Player style ID |
| `StyleIdEnemy` | `string` | Enemy style ID |

### Methods

#### `Style(string content)`

Applies the style to content.

```csharp
public abstract string Style(string content)
```

#### `StyleDesc(string content, bool player = true)`

Applies description style.

```csharp
public abstract string StyleDesc(string content, bool player = true)
```

## Class: `StatusEffectEntry<T>`

Generic status effect entry with type safety.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Effect` | `T` | The typed effect instance |

## Complete Examples

### Simple Buff

```csharp
Registration.StatusEffect("simple_buff")
    .WithIsBuff(true)
    .WithIsPositive(true)
    .WithCanApplyToPlayer(true)
    .WithMaxStack(5)
    .WithIcon("simple_buff")
    .LocalizeName(Lang.English, "Simple Buff")
    .LocalizePlayerDesc(Lang.English, "Increases your power")
    .Register();
```

### Simple Debuff

```csharp
Registration.StatusEffect("simple_debuff")
    .WithIsDebuff(true)
    .WithIsNegative(true)
    .WithCanApplyToEnemy(true)
    .WithMaxStack(10)
    .WithIcon("simple_debuff")
    .LocalizeName(Lang.English, "Simple Debuff")
    .LocalizeEnemyDesc(Lang.English, "Reduces enemy damage")
    .Register();
```

### Effect with Style

```csharp
Registration.StatusEffect("styled_effect")
    .WithIsBuff(true)
    .WithIcon("styled_effect")
    .WithStyle("#FF00FF")  // Purple
    .LocalizeName(Lang.English, s => s.Style("Styled Effect"))
    .LocalizePlayerDesc(Lang.English, s => 
        $"{s.Style("Styled Effect")} gives you power")
    .Register();
```

### Random Enemy Debuff

```csharp
Registration.StatusEffect("random_debuff")
    .WithIsDebuff(true)
    .WithCanApplyToEnemy(true)
    .WithRandomEnemyDebuff(1, 100)  // Intensity 1, weight 100
    .WithIcon("random_debuff")
    .LocalizeName(Lang.English, "Random Debuff")
    .Register();
```

### Multi-Language Effect

```csharp
Registration.StatusEffect("multilang_effect")
    .WithIsBuff(true)
    .WithCanApplyToPlayer(true)
    .WithIcon("multilang_effect")
    .LocalizeName(Lang.English, "Multi-Language Effect")
    .LocalizeName(Lang.Russian, "Многоязычный Эффект")
    .LocalizePlayerDesc(Lang.English, "Works in multiple languages")
    .LocalizePlayerDesc(Lang.Russian, "Работает на нескольких языках")
    .Register();
```

## Related

- [Registration](registration.md) - Content registration
- [CustomStatusEffect](custom-status-effect.md) - Base effect class
- [RandomEnemyStatusPool](random-enemy-status-pool.md) - Random debuff pool
- [StyleApi](style-api.md) - Rich text formatting
