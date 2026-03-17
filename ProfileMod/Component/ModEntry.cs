using ProfileMod.Api;
using ProfileMod.Api.Info;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class ModEntry : MonoBehaviour
{
  public TMP_Text Name { get; protected set; }
  public Button Info { get; protected set; }
  
  public event System.Action<ModEntry> OnInfo
  {
    add => Info.onClick.AddListener(() => value.Invoke(this));
    remove => Info.onClick.RemoveListener(() => value.Invoke(this));
  }
  protected void Load(ModInfo info)
  {
    Name = transform.Find("Name")?.GetComponent<TMP_Text>();
    Info = transform.Find("Info")?.GetComponent<Button>();
  }
}