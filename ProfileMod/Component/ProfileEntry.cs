using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.Component
{
  public class ProfileEntry : MonoBehaviour
  {
    public Image icon;
    public TMPro.TextMeshProUGUI textName;
    public Button infoButton;
    public Button playButton;

    public void Awake()
    {
      this.icon = this.transform.Find("Icon")?.GetComponent<Image>();
      this.textName = this.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
      this.infoButton = this.transform.Find("InfoButton")?.GetComponent<Button>();
      this.playButton = this.transform.Find("PlayButton")?.GetComponent<Button>();
      var font = UiUtils.GetFont();
      if (font != null)
      {
        if (textName != null) textName.font = font;
        if (infoButton != null) infoButton.GetComponentInChildren<TextMeshProUGUI>().font = font;
        if (playButton != null) playButton.GetComponentInChildren<TextMeshProUGUI>().font = font;
      }
    }

    public void PostInit()
    {
      if (this.icon.sprite == null)
      {
        this.icon.gameObject.SetActive(false);

        // this.name.rectTransform.offsetMin.x = 15;
        var rect = this.textName.rectTransform;
        rect.offsetMin = new Vector2(15, rect.offsetMin.y);
      }
    }
  }
}