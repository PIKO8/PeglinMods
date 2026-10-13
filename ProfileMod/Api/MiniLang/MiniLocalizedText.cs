using System.Text.RegularExpressions;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.Api.MiniLang;

[DisallowMultipleComponent]
public class MiniLocalizedText : MonoBehaviour
{
  [SerializeField] private TMP_Text? target;
  [SerializeField] private string template = string.Empty;

  private string? _source;
  private object?[]? _arguments;

  private static readonly Regex placeholderPattern = new Regex(
    """<noparse\s+id\s*=\s*(?:"(?<quoted>[^"]*)"|'(?<single>[^']*)'|(?<plain>[^\s>]+))\s*>(?<fallback>.*?)</noparse\s*>""",
    RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);

  public TMP_Text? Target
  {
    get => target;
    set
    {
      target = value;

      if (_source == null)
        ReadSourceFromTarget();

      Apply();
    }
  }

  public string Template
  {
    get => template;
    set
    {
      template = value;
      _source = value;
      Apply();
    }
  }

  public object?[]? Arguments
  {
    get => _arguments;
    set
    {
      _arguments = value;
      Apply();
    }
  }
  private void Awake()
  {
    EnsureTarget();
    ReadSourceFromTarget();
  }

  private void OnEnable()
  {
    MiniLocalization.OnLanguageChanged += OnLanguageChanged;
    MiniLocalization.OnTranslationsChanged += OnTranslationsChanged;
    Apply();
  }

  private void OnDisable()
  {
    MiniLocalization.OnLanguageChanged -= OnLanguageChanged;
    MiniLocalization.OnTranslationsChanged -= OnTranslationsChanged;
  }

  public static MiniLocalizedText? AddToButton(Button? button)
  {
    var text = button?.GetComponentInChildren<TMP_Text>(true);
    return text?.gameObject.AddComponent<MiniLocalizedText>();
  }
  
  [ContractAnnotation("gameObject:null => null")]
  public static MiniLocalizedText? AddToGameObject(GameObject? gameObject) => gameObject?.AddComponent<MiniLocalizedText>();
  
  public void SetId(string id, string? fallback = null)
  {
    template = BuildPlaceholder(id, fallback);
    _source = template;
    Apply();
  }

  public void SetId(string id, string? fallback, params object?[] args)
  {
    _arguments = args;
    SetId(id, fallback);
  }

  public void SetTemplate(string newTemplate)
  {
    template = newTemplate;
    _source = newTemplate;
    Apply();
  }

  public void SetTemplate(string newTemplate, params object?[] args)
  {
    _arguments = args;
    SetTemplate(newTemplate);
  }

  public void SetArguments(params object?[] args)
  {
    _arguments = args;
    Apply();
  }

  public void ClearArguments()
  {
    _arguments = null;
    Apply();
  }

  public void Refresh()
  {
    Apply();
  }

  private void OnLanguageChanged(string language)
  {
    Apply();
  }

  private void OnTranslationsChanged()
  {
    Apply();
  }

  private void EnsureTarget()
  {
    if (target == null)
      target = GetComponent<TMP_Text>();
  }

  private void ReadSourceFromTarget()
  {
    if (!string.IsNullOrEmpty(template))
    {
      _source = template;
      return;
    }

    if (_source == null && target != null)
      _source = target.text;
  }

  private void Apply()
  {
    EnsureTarget();

    if (target == null)
      return;

    if (_source == null)
      ReadSourceFromTarget();

    if (_source == null)
      return;

    var result = ReplacePlaceholders(_source);

    if (target.text != result)
      target.text = result;
  }

  private string ReplacePlaceholders(string input)
  {
    if (string.IsNullOrEmpty(input))
      return string.Empty;

    return placeholderPattern.Replace(input, match =>
    {
      var id = GetGroupValue(match, "quoted");

      if (string.IsNullOrEmpty(id))
        id = GetGroupValue(match, "single");

      if (string.IsNullOrEmpty(id))
        id = GetGroupValue(match, "plain");

      var fallback = GetGroupValue(match, "fallback");

      return MiniLocalization.Resolve(id, fallback, _arguments ?? []);
    });
  }

  private static string? GetGroupValue(Match match, string groupName)
  {
    var group = match.Groups[groupName];
    return group.Success ? group.Value : null;
  }

  public static string BuildPlaceholder(string id, string? fallback)
  {
    if (string.IsNullOrEmpty(id))
      return fallback ?? string.Empty;

    return $"<noparse id={id}>{fallback ?? string.Empty}</noparse>";
  }
}