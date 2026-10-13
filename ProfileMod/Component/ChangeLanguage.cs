using ProfileMod.Api.MiniLang;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ProfileMod.Component;

public class ChangeLanguage : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
  private bool _isHover;
  private TextMeshProUGUI _text = null!;

  private void Awake()
  {
    if (_text == null) _text = GetComponent<TextMeshProUGUI>();
  }

  private void OnEnable()
  {
    MiniLocalization.OnLanguageChanged += OnLanguageChanged;
    MiniLocalization.OnTranslationsChanged += OnTranslationsChanged;
    OnLanguageChanged(MiniLocalization.CurrentLanguage);
  }

  private void OnDisable()
  {
    MiniLocalization.OnLanguageChanged -= OnLanguageChanged;
    MiniLocalization.OnTranslationsChanged -= OnTranslationsChanged;
  }

  private void OnLanguageChanged(string language)
  {
    _text.text = MiniLocalization.TryGetTranslation(language, "lang", out var translation) ? translation : language;
  }
  
  private void OnTranslationsChanged() => OnLanguageChanged(MiniLocalization.CurrentLanguage);

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (_isHover) return;
    _isHover = true;
    _text.fontStyle |= FontStyles.Underline;
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!_isHover) return;
    _isHover = false;
    _text.fontStyle &= ~FontStyles.Underline;
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    CanvasManager.Instance.SelectLanguage(true);
  }
}