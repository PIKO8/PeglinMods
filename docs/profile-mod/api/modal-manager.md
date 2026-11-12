# Modal Manager

System for creating and managing custom modal windows on the profile selection screen.

## Namespace

```csharp
using ProfileMod.Component.Modal;
```

## Class: `ModalManager`

MonoBehaviour that manages modal windows.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Instance` | `ModalManager` | Singleton instance |
| `Width` | `float` | Gets or sets the modal width |
| `Height` | `float` | Gets or sets the modal height |

### Constants

| Constant | Value | Description |
|----------|-------|-------------|
| `TextPlaceholder` | `"This is a text placeholder."` | Placeholder text constant |

### Methods

#### `Init()`

Initializes the modal manager.

```csharp
public void Init()
```

**Note**: Called automatically when showing a modal.

#### `Register<TVariant>(string id)`

Registers a modal variant.

```csharp
public void Register<TVariant>(string id) where TVariant : ModalVariant, new()
```

**Parameters**:
- `id`: Unique identifier for the modal variant
- `TVariant`: Type of the modal variant

**Example**:
```csharp
ModalManager.Instance.Register<ModalChoiceVariant>("confirm_delete");
```

#### `Register<TVariant>(string id, IRefResource<GameObject> prefab)`

Registers a modal variant with a custom prefab.

```csharp
public void Register<TVariant>(string id, IRefResource<GameObject> prefab) where TVariant : ModalVariant, new()
```

#### `Register(string id, ModalVariant variant, IRefResource<GameObject>? prefab = null)`

Registers a modal variant instance.

```csharp
public void Register(string id, ModalVariant variant, IRefResource<GameObject>? prefab = null)
```

#### `Builder<TVariant>(string id)`

Creates a builder for configuring a modal.

```csharp
public ModalBuilder<TVariant> Builder<TVariant>(string id) where TVariant : ModalVariant
```

**Example**:
```csharp
var builder = ModalManager.Instance.Builder<ModalChoiceVariant>("confirm_delete");
builder
    .SetTitle("Delete Profile?")
    .SetMessage("Are you sure you want to delete this profile?")
    .AddButton("Yes", () => DeleteProfile())
    .AddButton("No", () => Cancel());
```

#### `Show(string id, Action<ModalVariant>? configure = null)`

Shows a modal window.

```csharp
public ModalVariant? Show(string id, Action<ModalVariant>? configure = null)
```

**Parameters**:
- `id`: ID of the registered modal variant
- `configure`: Optional configuration callback

**Returns**: The shown modal variant, or `null` if not found.

**Example**:
```csharp
ModalManager.Instance.Show("confirm_delete", modal =>
{
    modal.Width = 400f;
    modal.Height = 200f;
});
```

#### `Show<TVariant>(string id, Action<TVariant>? configure = null)`

Shows a modal window with type safety.

```csharp
public TVariant? Show<TVariant>(string id, Action<TVariant>? configure = null) where TVariant : ModalVariant
```

#### `Hide()`

Hides the current modal.

```csharp
public void Hide()
```

**Example**:
```csharp
ModalManager.Instance.Hide();
```

## Class: `ModalVariant`

Base class for modal variants.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `IsBound` | `bool` | True if the variant is bound to a UI element |

### Methods

#### `Bind(GameObject root)`

Binds the variant to a UI root object.

```csharp
public abstract void Bind(GameObject root)
```

#### `SetVisible(bool visible)`

Shows or hides the modal.

```csharp
public abstract void SetVisible(bool visible)
```

#### `Cleanup()`

Cleans up the modal when hidden.

```csharp
public virtual void Cleanup()
```

## Class: `ModalChoiceVariant`

Modal variant with choice buttons.

### Methods

#### `SetTitle(string title)`

Sets the modal title.

```csharp
public ModalChoiceVariant SetTitle(string title)
```

#### `SetMessage(string message)`

Sets the modal message.

```csharp
public ModalChoiceVariant SetMessage(string message)
```

#### `AddButton(string text, Action onClick)`

Adds a button to the modal.

```csharp
public ModalChoiceVariant AddButton(string text, Action onClick)
```

**Example**:
```csharp
var modal = ModalManager.Instance.Show<ModalChoiceVariant>("confirm", m =>
{
    m.SetTitle("Confirm Action")
     .SetMessage("Are you sure?")
     .AddButton("Yes", () => {
         Console.WriteLine("Confirmed!");
         ModalManager.Instance.Hide();
     })
     .AddButton("No", () => {
         Console.WriteLine("Cancelled!");
         ModalManager.Instance.Hide();
     });
});
```

## Class: `ModalDoneVariant`

Modal variant with a single "Done" button.

### Methods

#### `SetTitle(string title)`

Sets the modal title.

```csharp
public ModalDoneVariant SetTitle(string title)
```

#### `SetMessage(string message)`

Sets the modal message.

```csharp
public ModalDoneVariant SetMessage(string message)
```

#### `SetButtonText(string text)`

Sets the button text.

```csharp
public ModalDoneVariant SetButtonText(string text)
```

#### `SetOnClick(Action onClick)`

Sets the button click handler.

```csharp
public ModalDoneVariant SetOnClick(Action onClick)
```

## Class: `ModalDropdownVariant`

Modal variant with dropdown selection.

### Methods

#### `SetTitle(string title)`

Sets the modal title.

```csharp
public ModalDropdownVariant SetTitle(string title)
```

#### `SetOptions(IReadOnlyList<string> options)`

Sets the dropdown options.

```csharp
public ModalDropdownVariant SetOptions(IReadOnlyList<string> options)
```

#### `SetOnSelect(Action<int> onSelect)`

Sets the selection handler.

```csharp
public ModalDropdownVariant SetOnSelect(Action<int> onSelect)
```

**Example**:
```csharp
var modal = ModalManager.Instance.Show<ModalDropdownVariant>("select_profile", m =>
{
    m.SetTitle("Select Profile")
     .SetOptions(new List<string> { "Profile 1", "Profile 2", "Profile 3" })
     .SetOnSelect(index => {
         Console.WriteLine($"Selected: {index}");
         ModalManager.Instance.Hide();
     });
});
```

## Class: `ModalBuilder<TVariant>`

Fluent builder for configuring modals.

### Methods

See the specific variant class for available methods.

## Complete Example: Confirmation Dialog

```csharp
public class ProfileManager : MonoBehaviour
{
    public void ConfirmDeleteProfile(string profileName)
    {
        ModalManager.Instance.Register<ModalChoiceVariant>("confirm_delete");
        
        var modal = ModalManager.Instance.Show<ModalChoiceVariant>("confirm_delete", m =>
        {
            m.SetTitle("Delete Profile")
             .SetMessage($"Are you sure you want to delete '{profileName}'?")
             .AddButton("Delete", () => {
                 DeleteProfile(profileName);
                 ModalManager.Instance.Hide();
             })
             .AddButton("Cancel", () => {
                 ModalManager.Instance.Hide();
             });
        });
    }
    
    private void DeleteProfile(string profileName)
    {
        // Delete logic here
        Console.WriteLine($"Deleted: {profileName}");
    }
}
```

## Complete Example: Info Dialog

```csharp
public void ShowInfo(string title, string message)
{
    ModalManager.Instance.Register<ModalDoneVariant>("info");
    
    ModalManager.Instance.Show<ModalDoneVariant>("info", m =>
    {
        m.SetTitle(title)
         .SetMessage(message)
         .SetButtonText("OK")
         .SetOnClick(() => ModalManager.Instance.Hide());
    });
}
```

## Related

- [MiniLang](mini-lang.md) - Localize modal text
- [ProfileMod API](profile-mod-api.md) - Main entry point
