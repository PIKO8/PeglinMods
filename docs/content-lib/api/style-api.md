# StyleApi

`ContentLib.Api.StyleApi` returns Peglin's TextMeshPro markup for UI and content text. Helpers such as `Damage(text)`, `DamageNegative(text)`, `Hit(text)` and `Activate(text)` apply named styles. Constants such as `Peg`, `CritPeg`, `RefreshPeg` and `CoinOnly` emit sprite tags.

```csharp
$"{StyleApi.Hit("Hit")} {StyleApi.Peg} {StyleApi.Damage("for bonus damage")}."
```

`Style(style, text)` and `Sprite(name)` use existing style and sprite IDs. Style markup changes how a description renders. Gameplay changes belong in the relic, status or game hook that applies them. Use a status entry's `Style` or `StyleDesc` to refer to its registered keyword.

Use `ContentLib.Api.Text.TmpContentRegistrar.Instance` to queue custom `RegisterStyle` or `RegisterSprite` calls during `ContentRegister`. ContentLib installs queued styles and sprites after processing the content plugins. Refer to them by name in the markup.
