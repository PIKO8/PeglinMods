using System;
using ProfileMod.Api.Profile;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class ProfileEntry : MonoBehaviour
{
  [SerializeField] private Image? icon;
  [SerializeField] private TextMeshProUGUI? textName;
  [SerializeField] private Button? infoButton;
  [SerializeField] private Button? playButton;

  public IReadOnlyProfile Profile { get; private set; } = null!;
    
  public event System.Action<IReadOnlyProfile>? OnInfo;
  public event System.Action<IReadOnlyProfile>? OnPlay;

  private void OnDestroy()
  {
    OnInfo = null;
    OnPlay = null;
  }

  public void Init()
  {
    icon = transform.Find("Icon")?.GetComponent<Image>();
    textName = transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
    infoButton = transform.Find("InfoButton")?.GetComponent<Button>();
    playButton = transform.Find("PlayButton")?.GetComponent<Button>();
    var font = UiUtils.GetFont();
    if (font is not null)
    {
      if (textName is not null) textName.font = font;
      if (infoButton is not null) infoButton.GetComponentInChildren<TextMeshProUGUI>().font = font;
      if (playButton is not null) playButton.GetComponentInChildren<TextMeshProUGUI>().font = font;
    }
  }

  public void Load(IReadOnlyProfile profile)
  {
    Profile = profile;
    infoButton?.onClick.AddListener(() => OnInfo?.Invoke(Profile));
    playButton?.onClick.AddListener(() => OnPlay?.Invoke(Profile));
    if (textName is null) ProfileModPlugin.Logger.LogError($"[ProfileEntry] textName is null");
    else textName.text = profile.Name;

    if (icon is null) ProfileModPlugin.Logger.LogError($"[ProfileEntry] icon is null");
    else
    {
      var icon1 = profile.RefIcon?.Acquire();
      if (icon1 is not null) this.icon.sprite = icon1;
      else 
      {
        this.icon.gameObject.SetActive(false);

        if (textName is not null)
        {
          var rect = textName.rectTransform;
          rect.offsetMin = new Vector2(15, rect.offsetMin.y);
        }
      }
    };
  }
}