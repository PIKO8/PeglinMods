# Profile dialogs

The profile scene configures a `ProfileMod.Component.Modal.ModalManager` with three variants, `Done`, `Choice` and `Dropdown`. Its instance belongs to the profile scene's canvas. Use it after that canvas is initialized.

```csharp
using ProfileMod.Component.Modal;

ModalManager.Instance.BuilderDone()
    .Heading("Profile information")
    .Message("This profile has its own saves.")
    .OnDone(() => ModalManager.Instance.Hide())
    .Show();
```

`BuilderChoice()` supports separate confirmation and cancellation handlers. `BuilderDropdown()` shows a list of choices. Use `Configure` for variant-specific options and `SetSize` to set the shell dimensions.
