# Mods API

Query information about loaded mods.

## Namespace

```csharp
using ProfileMod.Api;
using ProfileMod.Api.Info;
```

## Class: `ModsApi`

Provides access to information about loaded mods.

### Properties

| Property | Type | Description |
|----------|------|-------------|
| `Instance` | `ModsApi` | Singleton instance |
| `Mods` | `IReadOnlyCollection<ModInfo>` | All loaded mods |
| `ModsById` | `IReadOnlyDictionary<string, ModInfo>` | Mods indexed by ID |

### Methods

#### `Get(string id)`

Gets a mod by ID.

```csharp
public ModInfo? Get(string id)
```

**Returns**: The mod info, or `null` if not found.

**Example**:
```csharp
var myMod = ModsApi.Instance.Get("com.example.mymod");
if (myMod != null)
{
    Console.WriteLine($"Found: {myMod.Name} v{myMod.Version}");
}
```

## Complete Examples

### List All Mods

```csharp
public class ModLister : MonoBehaviour
{
    public void Start()
    {
        var modsApi = ModsApi.Instance;
        
        Console.WriteLine($"Loaded {modsApi.Mods.Count} mods:");
        
        foreach (var mod in modsApi.Mods)
        {
            Console.WriteLine($"  - {mod.Name} v{mod.Version}");
            Console.WriteLine($"    Authors: {string.Join(", ", mod.Authors)}");
            Console.WriteLine($"    Tags: {string.Join(", ", mod.ContentInfo.ToStringArray())}");
            Console.WriteLine($"    Progression: {mod.ContentInfo.Progression.ToDisplayName()}");
            Console.WriteLine($"    Difficulty: {mod.ContentInfo.Difficulty.ToDisplayName()}");
        }
    }
}
```

### Check Mod Properties

```csharp
public class ModChecker : MonoBehaviour
{
    public void CheckMod(string modId)
    {
        var mod = ModsApi.Instance.Get(modId);
        if (mod == null)
        {
            Console.WriteLine($"Mod {modId} not found");
            return;
        }
        
        Console.WriteLine($"Mod: {mod.Name}");
        Console.WriteLine($"Version: {mod.Version}");
        Console.WriteLine($"Description: {mod.Description}");
        
        // Check tags
        if (mod.ContentInfo.Has(ModTag.Content))
        {
            Console.WriteLine("This is a content mod");
        }
        
        if (mod.ContentInfo.Has(ModTag.QoL))
        {
            Console.WriteLine("This is a QoL mod");
        }
        
        // Check progression impact
        switch (mod.ContentInfo.Progression)
        {
            case ProgressionImpact.None:
                Console.WriteLine("Safe for achievements");
                break;
            case ProgressionImpact.Potential:
                Console.WriteLine("Potentially affects progression");
                break;
            case ProgressionImpact.OnUse:
                Console.WriteLine("Affects progression when used");
                break;
            case ProgressionImpact.Passive:
                Console.WriteLine("Always affects progression");
                break;
        }
        
        // Check difficulty impact
        if (mod.ContentInfo.Difficulty.HasFlag(DifficultyImpact.Easier))
        {
            Console.WriteLine("Makes game easier");
        }
        
        if (mod.ContentInfo.Difficulty.HasFlag(DifficultyImpact.Harder))
        {
            Console.WriteLine("Makes game harder");
        }
    }
}
```

### Filter Mods by Category

```csharp
public class ModFilter : MonoBehaviour
{
    public List<ModInfo> GetContentMods()
    {
        return ModsApi.Instance.Mods
            .Where(m => m.ContentInfo.Has(ModTag.Content))
            .ToList();
    }
    
    public List<ModInfo> GetQoLMods()
    {
        return ModsApi.Instance.Mods
            .Where(m => m.ContentInfo.Has(ModTag.QoL))
            .ToList();
    }
    
    public List<ModInfo> GetSafeMods()
    {
        return ModsApi.Instance.Mods
            .Where(m => m.ContentInfo.Progression == ProgressionImpact.None)
            .ToList();
    }
    
    public List<ModInfo> GetUnsafeMods()
    {
        return ModsApi.Instance.Mods
            .Where(m => m.ContentInfo.Progression >= ProgressionImpact.OnUse)
            .ToList();
    }
}
```

### Display Mod Information

```csharp
public class ModInfoDisplay : MonoBehaviour
{
    public string FormatModInfo(ModInfo mod)
    {
        var sb = new System.Text.StringBuilder();
        
        sb.AppendLine($"=== {mod.Name} v{mod.Version} ===");
        sb.AppendLine($"ID: {mod.Id}");
        sb.AppendLine($"Authors: {string.Join(", ", mod.Authors)}");
        sb.AppendLine($"Description: {mod.Description}");
        sb.AppendLine();
        sb.AppendLine("Categories:");
        foreach (var tag in mod.ContentInfo.ToStringArray())
        {
            sb.AppendLine($"  - {tag}");
        }
        sb.AppendLine();
        sb.AppendLine($"Progression Impact: {mod.ContentInfo.Progression.ToDisplayName()}");
        sb.AppendLine($"Difficulty Impact: {mod.ContentInfo.Difficulty.ToDisplayName()}");
        
        return sb.ToString();
    }
    
    public void DisplayAllMods()
    {
        foreach (var mod in ModsApi.Instance.Mods)
        {
            Console.WriteLine(FormatModInfo(mod));
        }
    }
}
```

## Related

- [Mod Info System](mod-info.md) - Describe your mod
- [ProfileMod API](profile-mod-api.md) - Main entry point
