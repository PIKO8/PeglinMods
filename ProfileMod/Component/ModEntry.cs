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
    if (info is ModInfo.Content content)
    {
      switch (content.Authors.Length)
      {
        case 0: break;
        case 1: sb.AppendLine($"<noparse id=profilemod.modlist.entry.author>Author</noparse>: {content.Authors[0]}"); break;
        default: sb.AppendLine($"<noparse id=profilemod.modlist.entry.authors>Authors</noparse>: {string.Join(", ", content.Authors)}"); break;
      }

      var contentInfo = content.ContentInfo.ToStringArrayLocalized();
      switch (contentInfo.Length)
      {
        case 0: break;
        case 1: sb.AppendLine($"<noparse id=profilemod.modlist.entry.content_marker>Content Marker</noparse>: {contentInfo[0]}"); break;
        default: sb.AppendLine($"<noparse id=profilemod.modlist.entry.content_markers>Content Markers</noparse>: {string.Join(", ", contentInfo)}"); break;
      }
      var cheat = content.ContentInfo.Balance.ToDisplayLocalizedName();
      sb.AppendLine($"<noparse id=profilemod.modinfo.cheat.label>Cheat</noparse>: {cheat}");
    }
    return sb.ToString();
  }
}