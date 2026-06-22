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
    sb.AppendLine($"Id: {info.Id}");
    sb.AppendLine($"Name: {info.Name}");
    sb.AppendLine($"Version: {info.Version}");
    if (info is ModInfo.Content content)
    {
      switch (content.Authors.Length)
      {
        case 0: break;
        case 1: sb.AppendLine($"Author: {content.Authors[0]}"); break;
        default: sb.AppendLine($"Authors: {string.Join(", ", content.Authors)}"); break;
      }

      var contentInfo = content.ContentInfo.ToStringArray();
      switch (contentInfo.Length)
      {
        case 0: break;
        case 1: sb.AppendLine($"Content Marker: {contentInfo[0]}"); break;
        default: sb.AppendLine($"Content Markers: {string.Join(", ", contentInfo)}"); break;
      }
    }
    return sb.ToString();
  }
}