using ProfileMod.Api.MiniLang;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProfileMod.Component.Modal;

public abstract class ModalVariant<TVariant> : ModalVariant where TVariant : ModalVariant<TVariant>
{
  protected TVariant Self => (TVariant)this;
}

public abstract class ModalVariant
{
  public GameObject? Root { get; private set; }
  public bool IsBound => Root != null;
  public bool IsVisible => Root != null && Root.activeSelf;

  public void Bind(GameObject root)
  {
    Root = root;
    OnBind();
  }

  public void SetVisible(bool visible)
  {
    if (Root != null)
      Root.SetActive(visible);
  }

  public void Cleanup()
  {
    OnCleanup();
  }

  protected abstract void OnBind();
  protected abstract void OnCleanup();

  protected T? FindComponent<T>(string path) where T : UnityEngine.Component
  {
    if (Root == null)
      return null;

    var child = Root.transform.Find(path);
    if (child == null)
      return null;

    return child.GetComponent<T>();
  }
  protected T? FindOrAddComponent<T>(string path) where T : UnityEngine.Component
  {
    if (Root == null)
      return null;

    var child = Root.transform.Find(path);
    if (child == null)
      return null;

    return child.TryGetComponent<T>(out var c) ? c : child.gameObject.AddComponent<T>();
  }

  protected static void SetButtonText(Button? button, string text, string? locKey = null, params object?[] args)
  {
    if (button == null)
      return;

    var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
    if (label == null) return;
    var localizedLabel = label.TryGetComponent<MiniLocalizedText>(out var localized)
      ? localized
      : label.gameObject.AddComponent<MiniLocalizedText>();

    if (locKey != null)
    {
      localizedLabel.SetId(locKey, text, args);
    }
    else
    {
      localizedLabel.Template = text;
    }
  }

  protected static void ReplaceClickListener(Button? button, UnityAction action)
  {
    if (button == null)
      return;

    button.onClick.RemoveAllListeners();
    button.onClick.AddListener(action);
  }

  protected static void AddClickListener(Button? button, UnityAction action)
  {
    if (button == null)
      return;

    button.onClick.AddListener(action);
  }

  protected static void ClearClickListener(Button? button)
  {
    if (button == null)
      return;

    button.onClick.RemoveAllListeners();
  }
}