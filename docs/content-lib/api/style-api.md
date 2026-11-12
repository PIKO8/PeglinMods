# StyleApi

Rich text formatting with sprites and colors for descriptions.

## Namespace

```csharp
using ContentLib.Api;
```

## Class: `StyleApi`

Provides rich text formatting helpers.

### Sprite Constants

#### Generic

| Constant | Markup | Description |
|----------|--------|-------------|
| `Bullet` | `<sprite name="BULLET">` | Bullet point |

#### Pegs

| Constant | Markup | Description |
|----------|--------|-------------|
| `Peg` | `<sprite name="PEG">` | Regular peg |
| `PegCleared` | `<sprite name="PEG_CLEARED">` | Cleared peg |
| `PegShielded` | `<sprite name="PEG_SHIELDED">` | Shielded peg |
| `PegShield` | `<sprite name="PEG_SHIELD">` | Shield (no background) |
| `PegCritActive` | `<sprite name="PEG_CRIT_ACTIVE">` | Crit-activated peg |
| `UnpopPeg` | `<sprite name="UNPOP_PEG">` | Unpopped peg |
| `VinePeg` | `<sprite name="VINE_PEG">` | Vine peg |
| `LongPeg` | `<sprite name="LONG_PEG">` | Long peg |

#### Slime Pegs

| Constant | Markup | Description |
|----------|--------|-------------|
| `SlimeDoubleDamage` | `<style=upgr_slime><sprite name="SLIME_DAMAGE">` | Double damage slime |
| `SlimeHeal` | `<style=upgr_slime><sprite name="SLIME_HEAL">` | Heal slime |
| `SlimePoison` | `<style=upgr_slime><sprite name="SLIME_POISON">` | Poison slime |
| `SlimeRubber` | `<style=upgr_slime><sprite name="SLIME_RUBBER">` | Rubber slime |
| `SlimeShield` | `<style=upgr_slime><sprite name="SLIME_SHIELD">` | Shield slime |
| `SlimeLightning` | `<style=upgr_slime><sprite name="SLIME_LIGHTNING">` | Lightning slime |

#### Items

| Constant | Markup | Description |
|----------|--------|-------------|
| `BombRegular` | `<sprite name="BOMB_REGULAR">` | Regular bomb |
| `RiggedBomb` | `<sprite name="RIGGED_BOMB">` | Rigged bomb |
| `Bomb` | `<sprite name="BOMB">` | Bomb |
| `Gold` | `<sprite name="GOLD">` | Gold |
| `CoinOnly` | `<sprite name="COIN_ONLY">` | Coin (no gold text) |
| `Coin` | `<sprite name="COIN">` | Coin |
| `PegCoin` | `<sprite name="PEG_COIN">` | Peg coin |
| `RefreshPeg` | `<sprite name="REFRESH_PEG">` | Refresh peg |
| `TempRefresh` | `<sprite name="TEMP_REFRESH">` | Temporary refresh |
| `CritPeg` | `<sprite name="CRIT_PEG">` | Crit peg |
| `TempCrit` | `<sprite name="TEMP_CRIT">` | Temporary crit |

#### Status Effect Icons

| Constant | Markup | Description |
|----------|--------|-------------|
| `StunnedIcon` | `<sprite name="STUNNED">` | Stunned icon |
| `ReflectIcon` | `<sprite name="REFLECT">` | Reflect icon |
| `ShieldIcon` | `<style=shield><sprite name="BALLWARK">` | Shield icon |
| `ExploitaballIcon` | `<style=exploitaball><sprite name="EXPLOITABALL">` | Exploitaball icon |
| `BlindIcon` | `<style=blind><sprite name="BLIND">` | Blind icon |
| `BrambleIcon` | `<style=bramble><sprite name="THORNED">` | Bramble icon |
| `PoisonIcon` | `<style=poison><sprite name="POISON">` | Poison icon |
| `DodgeIcon` | `<style=dodge><sprite name="BALLUSION">` | Dodge icon |
| `ConfuseIcon` | `<style=confuse><sprite name="CONFUSION">` | Confusion icon |
| `DexterityIcon` | `<style=dexterity><sprite name="DEXTERITY">` | Dexterity icon |
| `StrengthIcon` | `<style=strength><sprite name="STENGTH">` | Strength icon |
| `FinesseIcon` | `<style=finesse><sprite name="FINESSE">` | Finesse icon |
| `BalanceIcon` | `<style=balance><sprite name="BALLANCE">` | Balance icon |

### Methods

#### `Sprite(string name)`

Creates a sprite markup.

```csharp
public static string Sprite(string name)
```

**Example**:
```csharp
var sprite = StyleApi.Sprite("MY_CUSTOM_SPRITE");
// Returns: "<sprite name="MY_CUSTOM_SPRITE">"
```

#### `Style(string style, string text)`

Applies a style to text.

```csharp
public static string Style(string style, string text)
```

**Example**:
```csharp
var styled = StyleApi.Style("damage", "10");
// Returns: "<style=damage>10</style>"
```

### Style Methods

#### Damage Styles

| Method | Description |
|--------|-------------|
| `Damage(string text)` | Damage text |
| `DamageBonus(string text)` | Bonus damage text |
| `DamageNegative(string text)` | Negative damage text |
| `DamageLimit(string text)` | Damage limit text |
| `Heal(string text)` | Heal text |

#### Action Styles

| Method | Description |
|--------|-------------|
| `Hit(string text)` | Hit text |
| `Pop(string text)` | Pop text |
| `Activate(string text)` | Activate text |

#### Upgrade Styles

| Method | Description |
|--------|-------------|
| `UpgradeSlime(string text)` | Upgrade slime text |
| `Durable(string text)` | Durable text |
| `Destroy(string text)` | Destroy text |

#### Orb/Relic Effect Styles

| Method | Description |
|--------|-------------|
| `Overflow(string text)` | Overflow (En: Overflow, Ru: Перебор) |
| `Persist(string text)` | Persist (En: Persist, Ru: Упорство) |
| `Morbit(string text)` | Morbit (En: Morbit, Ru: Болезненный) |
| `Echo(string text)` | Echo (En: Echo, Ru: Эхо) |

#### Player/Enemy Status Styles

| Method | Description |
|--------|-------------|
| `Strength(string text)` | Muscircle (En: Muscircle, Ru: Круглипцис) |
| `Finesse(string text)` | Spinesse (En: Spinesse, Ru: Кругловкость) |
| `Balance(string text)` | Ballance (En: Ballance, Ru: Шаровновесие) |
| `Dodge(string text)` | Ballusion (En: Ballusion, Ru: Стремячельность) |
| `Poison(string text, bool isOnPlayer = false)` | Spinfection (En: Spinfection, Ru: Заражарий) |
| `Blind(string text)` | Blind (En: Blind, Ru: Слепота) |
| `Bramble(string text)` | Bramble (En: Bramble, Ru: Колючки) |
| `Shield(string text)` | Ballwark (En: Ballwark, Ru: Бронебублики) |
| `Exploitaball(string text)` | Exploitaball (En: Exploitaball, Ru: Уязвимяч/Ушаримость) |
| `Multiball(string text)` | Multiball (En: Multiball, Ru: Мультишар) |
| `Transpherency(string text)` | Transpherency (En: Transpherency, Ru: Прозмячность) |
| `Confuse(string text)` | Confusion (En: Confusion, Ru: Сотрясферение мозга) |
| `Dexterity(string text)` | Dexterity (not used in game) |

## Usage Examples

### Basic Formatting

```csharp
var description = $"Deals {StyleApi.Damage("10 damage")} to all enemies";
// Result: "Deals <style=damage>10 damage</style> to all enemies"
```

### With Sprites

```csharp
var description = $"Collect {StyleApi.CoinOnly} to gain {StyleApi.Gold}";
// Result: "Collect <sprite name="COIN_ONLY"> to gain <sprite name="GOLD">"
```

### Complex Description

```csharp
var description = $"Every {StyleApi.Peg} {StyleApi.Hit("hit")} deals {StyleApi.Damage("5 damage")}";
// Result: "Every <sprite name="PEG"> <style=hit>hit</style> deals <style=damage>5 damage</style>"
```

### With Status Effects

```csharp
var description = $"Gives {StyleApi.Strength("Muscircle 2")} and {StyleApi.Shield("Ballwark 5")}";
// Result: "Gives <style=strength>Muscircle 2</style> and <style=shield>Ballwark 5</style>"
```

### In Relic Description

```csharp
Registration.Relic("fire_relic")
    .LocalizeDescription(Lang.English, 
        $"Deals {StyleApi.Damage("10 damage")} to all {StyleApi.Peg} when {StyleApi.Activate("activated")}")
    .Register();
```

### In Status Effect Description

```csharp
Registration.StatusEffect("burn")
    .LocalizeEnemyDesc(Lang.English, s => 
        $"{s.Style("Burn")} deals {StyleApi.Damage("2 damage")} per turn")
    .Register();
```

## Custom Sprites

If you have custom sprites registered via `TmpContentRegistrar`:

```csharp
var customSprite = StyleApi.Sprite("MODNAME:MY_SPRITE");
var description = $"Uses {customSprite} to activate";
```

## Related

- [RelicBuilder](relic-builder.md) - Use in relic descriptions
- [StatusEffectBuilder](status-effect-builder.md) - Use in effect descriptions
- [Registration](registration.md) - Content registration
