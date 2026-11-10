using System.Text;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class ModEntry : MonoBehaviour
{
  public TMP_Text Name { get; protected set; } = null!;
  public TMP_Text Version { get; protected set; } = null!;
  public ModEntryStateController Clickable { get; protected set; } = null!;

  public ModInfo Info { get; private set; } = null!;

  public event System.Action<ModEntry>? OnClick;

  internal void Init(ModInfo info)
  {
    Info = info;
    OnLoad(info);
  }

  protected void OnLoad(ModInfo info)
  {
    Name = transform.Find("Name")?.GetComponent<TMP_Text>()!;
    Version = transform.Find("Version")?.GetComponent<TMP_Text>()!;
    Clickable = transform.Find("Clickable")!.gameObject.AddComponent<ModEntryStateController>();
    Clickable.backgroundImage = transform.Find("Background")!.GetComponent<Image>();
    Clickable.OnTabSelected += () => OnClick?.Invoke(this);

    Name.text = info.Name;
    Version.text = info.Version.ToString();
  }

  public void Deselect()
  {
    Clickable.SetSelected(false);
  }

  public string CreateText()
  {
    var info = Info;
    var sb = new StringBuilder();
    sb.AppendLine($"<noparse id=profilemod.modlist.entry.id>Id</noparse>: {info.Id}");
    sb.AppendLine($"<noparse id=profilemod.modlist.entry.name>Name</noparse>: {info.Name}");
    sb.AppendLine($"<noparse id=profilemod.modlist.entry.version>Version</noparse>: {info.Version}");

    if (info.Kind == ModKind.Content)
    {
      switch (info.Authors.Count)
      {
        case 0: break;
        case 1: sb.AppendLine($"<noparse id=profilemod.modlist.entry.author>Author</noparse>: {info.Authors[0]}"); break;
        default: sb.AppendLine($"<noparse id=profilemod.modlist.entry.authors>Authors</noparse>: {string.Join(", ", info.Authors)}"); break;
      }
      
      var tags = info.ContentInfo.GetLocalizedTags();
      switch (tags.Length)
      {
        case 0: break;
        case 1:
          sb.AppendLine($"<noparse id=profilemod.modlist.entry.tags>Tag</noparse>: {tags[0]}"); break;
        default:
          sb.AppendLine($"<noparse id=profilemod.modlist.entry.tags>Tags</noparse>: {string.Join(", ", tags)}"); break;
      }

      var progression = info.ContentInfo.Progression.ToDisplayLocalizedName();
      sb.AppendLine($"<noparse id=profilemod.modinfo.progression.label>Progression</noparse>: {progression}");

      var difficulty = info.ContentInfo.Difficulty.ToDisplayLocalizedName();
      sb.AppendLine($"<noparse id=profilemod.modinfo.difficulty.label>Difficulty</noparse>: {difficulty}");
    }

    return sb.ToString();
  }
}