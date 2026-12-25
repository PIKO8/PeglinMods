using System.Text;
using static ProfileMod.UI.Ui;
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
    var background = Round(Fill(transform, "Background"), Tile, radius: 11);
    Name = ModsListManager.ModLabel(Box(transform, "Name", 14, 8, 214, 32), 19, 14, TextAlignmentOptions.Left);
    Version = ModsListManager.ModLabel(Fill(transform, "Version", 236, 10, 14, 10), 16, 12, TextAlignmentOptions.Right);
    Version.color = Muted;
    var hit = Fill(transform, "Clickable");
    Paint(hit, Color.clear, true);
    Clickable = hit.gameObject.AddComponent<ModEntryStateController>();
    Clickable.backgroundImage = background;
    Clickable.SetSelected(false);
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

      var progression = info.ContentInfo.Progression;
      if (progression != ProgressionImpact.None)
        sb.AppendLine($"<noparse id=profilemod.modinfo.progression.label>Progression</noparse>: {progression.ToDisplayLocalizedName()}");

      var difficulty = info.ContentInfo.Difficulty;
      if (difficulty != DifficultyImpact.None)
        sb.AppendLine($"<noparse id=profilemod.modinfo.difficulty.label>Difficulty</noparse>: {difficulty.ToDisplayLocalizedName()}");
    }

    return sb.ToString();
  }
}
