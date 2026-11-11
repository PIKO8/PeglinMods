using System;
using ProfileMod.Api.MiniLang;
using ProfileMod.Api.Profile;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class ProfileEntry : MonoBehaviour
{
  [SerializeField] private RefImage? icon;
  [SerializeField] private MiniLocalizedText? textName;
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
    icon = transform.Find("Icon")?.gameObject.AddComponent<RefImage>();
    textName = MiniLocalizedText.AddToGameObject(transform.Find("Name")?.gameObject);
    infoButton = transform.Find("InfoButton")?.GetComponent<Button>();
    playButton = transform.Find("PlayButton")?.GetComponent<Button>();
    infoButton?.gameObject.SetActive(false); // TODO: find good icon
    if (icon is not null)
    {
      icon.OnAcquire += image => image.gameObject.SetActive(true);
      icon.OnRelease += image => image.gameObject.SetActive(false);
    }
    var font = UiUtils.GetFont();
    if (font is not null)
    {
      if (textName is not null && textName.Target is not null) textName.Target.font = font;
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
    else textName.Template = profile.Name;

    if (icon is null) ProfileModPlugin.Logger.LogError($"[ProfileEntry] icon is null");
    else
    {
      var refSprite = profile.RefIcon;
      if (refSprite is not null)
      {
        this.icon.gameObject.SetActive(true);
        icon.SetResource(refSprite);
      }
      else 
      {
        this.icon.gameObject.SetActive(false);

        if (textName is not null && textName.Target is not null)
        {
          var rect = textName.Target.rectTransform;
          rect.offsetMin = new Vector2(15, rect.offsetMin.y);
        }
      }
    };
  }
}