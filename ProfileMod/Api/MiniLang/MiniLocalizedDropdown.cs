namespace ProfileMod.Api.MiniLang;

using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class MiniLocalizedDropdown : MonoBehaviour
{
  [SerializeField] private TMP_Dropdown? target;
  [SerializeField] private string captionTemplate = string.Empty;
  [SerializeField] private List<string> optionTemplates = new List<string>();

  private string? _captionSource;
  private readonly List<string?> _optionSources = new List<string?>();
  private bool _sourcesInitialized;
  private bool _hasCustomOptionSources;
  private TMP_Dropdown? _attachedDropdown;

  private static readonly Regex placeholderPattern = new Regex(
    @"<noparse\s+id\s*=\s*(?:""(?<quoted>[^""]*)""|'(?<single>[^']*)'|(?<plain>[^\s>]+))\s*>(?<fallback>.*?)</noparse\s*>",
    RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);

  public TMP_Dropdown? Target
  {
    get => target;
    set
    {
      DetachDropdownListener();
      target = value;

      if (!_sourcesInitialized || (!_hasCustomOptionSources && optionTemplates.Count == 0))
        InitializeSources();

      if (isActiveAndEnabled)
        AttachDropdownListener();

      Apply();
    }
  }

  public string CaptionTemplate
  {
    get => captionTemplate;
    set => SetCaptionTemplate(value);
  }

  public IReadOnlyList<string?> OptionSources => _optionSources;

  private void Awake()
  {
    EnsureTarget();
    InitializeSources();
  }

  private void OnEnable()
  {
    MiniLocalization.OnLanguageChanged += OnLanguageChanged;
    MiniLocalization.OnTranslationsChanged += OnTranslationsChanged;
    AttachDropdownListener();
    Apply();
  }

  private void OnDisable()
  {
    MiniLocalization.OnLanguageChanged -= OnLanguageChanged;
    MiniLocalization.OnTranslationsChanged -= OnTranslationsChanged;
    DetachDropdownListener();
  }

  public void SetOptionId(int index, string id, string? fallback = null)
  {
    SetOptionTemplate(index, MiniLocalizedText.BuildPlaceholder(id, fallback));
  }

  public void SetOptionTemplate(int index, string? template)
  {
    if (index < 0)
      return;

    EnsureTarget();

    if (target == null)
      return;

    if (!_sourcesInitialized)
      InitializeSources();

    _hasCustomOptionSources = true;

    EnsureOptionCount(index + 1);
    SyncSourcesWithOptionCount();

    while (_optionSources.Count <= index)
      _optionSources.Add(null);

    _optionSources[index] = template;

    Apply();
  }

  public void AddOptionId(string id, string? fallback = null)
  {
    AddOptionTemplate(MiniLocalizedText.BuildPlaceholder(id, fallback));
  }

  public void AddOptionTemplate(string? template)
  {
    EnsureTarget();

    if (target == null)
      return;

    if (!_sourcesInitialized)
      InitializeSources();

    var index = target.options?.Count ?? 0;
    SetOptionTemplate(index, template);
  }

  public void SetCaptionId(string id, string? fallback = null)
  {
    SetCaptionTemplate(MiniLocalizedText.BuildPlaceholder(id, fallback));
  }

  public void SetCaptionTemplate(string? template)
  {
    captionTemplate = template ?? string.Empty;
    _captionSource = string.IsNullOrEmpty(template) ? null : template;
    Apply();
  }

  public void ClearCaption()
  {
    captionTemplate = string.Empty;
    _captionSource = null;

    if (target != null)
      target.RefreshShownValue();
  }

  public void ReloadFromDropdown()
  {
    EnsureTarget();

    optionTemplates.Clear();

    _captionSource = string.IsNullOrEmpty(captionTemplate) ? null : captionTemplate;
    _optionSources.Clear();

    if (target != null && target.options != null)
    {
      foreach (var option in target.options)
        _optionSources.Add(option != null ? option.text : string.Empty);
    }

    _hasCustomOptionSources = false;
    _sourcesInitialized = true;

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

  private void OnDropdownValueChanged(int index)
  {
    ApplyCaption();
  }

  private void EnsureTarget()
  {
    if (target == null)
      target = GetComponent<TMP_Dropdown>();
  }

  private void InitializeSources()
  {
    _optionSources.Clear();
    _captionSource = string.IsNullOrEmpty(captionTemplate) ? null : captionTemplate;
    _hasCustomOptionSources = optionTemplates.Count > 0;

    if (optionTemplates.Count > 0)
    {
      foreach (var optionTemplate in optionTemplates)
        _optionSources.Add(optionTemplate);

      EnsureOptionCount(optionTemplates.Count);
    }
    else if (target != null && target.options != null)
    {
      foreach (var option in target.options)
        _optionSources.Add(option != null ? option.text : string.Empty);
    }

    _sourcesInitialized = true;
  }

  private void AttachDropdownListener()
  {
    if (target == null || _attachedDropdown != null)
      return;

    target.onValueChanged.AddListener(OnDropdownValueChanged);
    _attachedDropdown = target;
  }

  private void DetachDropdownListener()
  {
    if (_attachedDropdown == null)
      return;

    _attachedDropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
    _attachedDropdown = null;
  }

  private void EnsureOptionCount(int count)
  {
    EnsureTarget();

    if (target == null || count < 0)
      return;

    target.options ??= [];

    while (target.options.Count < count)
      target.options.Add(new TMP_Dropdown.OptionData { text = string.Empty });
  }

  private void SyncSourcesWithOptionCount()
  {
    if (target == null || target.options == null)
      return;

    while (_optionSources.Count < target.options.Count)
    {
      var option = target.options[_optionSources.Count];
      _optionSources.Add(option != null ? option.text : string.Empty);
    }

    if (!_hasCustomOptionSources && _optionSources.Count > target.options.Count)
      _optionSources.RemoveRange(target.options.Count, _optionSources.Count - target.options.Count);
  }

  private void Apply()
  {
    EnsureTarget();

    if (target == null)
      return;

    if (!_sourcesInitialized)
      InitializeSources();

    if (_hasCustomOptionSources)
      EnsureOptionCount(_optionSources.Count);

    SyncSourcesWithOptionCount();

    if (target.options != null)
    {
      for (var i = 0; i < target.options.Count; i++)
      {
        var option = target.options[i];

        if (option == null)
          continue;

        var source = i < _optionSources.Count ? _optionSources[i] : option.text;
        var result = ReplacePlaceholders(source);

        if (option.text != result)
          option.text = result;
      }
    }

    target.RefreshShownValue();
    ApplyCaption();
  }

  private void ApplyCaption()
  {
    if (target == null || target.captionText == null || _captionSource == null)
      return;

    var result = ReplacePlaceholders(_captionSource);

    if (target.captionText.text != result)
      target.captionText.text = result;
  }

  private static string ReplacePlaceholders(string? input)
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

      return MiniLocalization.Resolve(id, fallback);
    });
  }

  private static string? GetGroupValue(Match match, string groupName)
  {
    var group = match.Groups[groupName];
    return group.Success ? group.Value : null;
  }

  public void ClearOptions(bool clearSerializedTemplates = true)
  {
    EnsureTarget();

    if (target == null)
      return;

    ClearOptionSources(clearSerializedTemplates);

    target.ClearOptions();
    target.RefreshShownValue();

    ApplyCaption();

    _sourcesInitialized = true;
  }

  public void ClearOptionSources(bool clearSerializedTemplates = true)
  {
    _optionSources.Clear();
    _hasCustomOptionSources = false;

    if (clearSerializedTemplates)
      optionTemplates.Clear();
  }

  public void ClearAll(bool clearSerializedTemplates = true)
  {
    ClearOptions(clearSerializedTemplates);
    ClearCaption();
  }
}