using System.Collections.Generic;
using ProfileMod.Api.MiniLang;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProfileMod.Component.Modal;

public class ModalDropdownVariant : ModalVariant<ModalDropdownVariant>
{
  private MiniLocalizedText? _heading;
  private MiniLocalizedDropdown? _dropdown;
  private Button? _ok;

  public ModalDropdownVariant SetHeading(string text, string? locKey = null, params object?[] args)
  {
    if (_heading == null) return Self;
    if (locKey != null)
      _heading.SetId(locKey, text, args);
    else
      _heading.Template = text;
    return Self;
  }

  public ModalDropdownVariant SetDropdownOptions(IEnumerable<string> options)
  {
    if (_dropdown == null) return Self;
    _dropdown.ClearAll();
    foreach (var o in options) _dropdown.AddOptionTemplate(o);
    return Self;
  }

  public ModalDropdownVariant SetDropdownOptions(IEnumerable<(string locKey, string? fallback)> options)
  {
    if (_dropdown == null) return Self;
    _dropdown.ClearAll();
    foreach (var o in options) _dropdown.AddOptionId(o.locKey, o.fallback);
    return Self;
  }

  public ModalDropdownVariant SetDropdownValue(int value)
  {
    if (_dropdown?.Target != null) _dropdown.Target.value = value;
    return Self;
  }

  public ModalDropdownVariant SetDropdownListener(UnityAction<int> action)
  {
    if (_dropdown == null || _dropdown.Target == null) return Self;
    _dropdown.Target.onValueChanged.RemoveAllListeners();
    _dropdown.Target.onValueChanged.AddListener(action);
    return Self;
  }

  public ModalDropdownVariant AddDropdownListener(UnityAction<int> action)
  {
    if (_dropdown == null || _dropdown.Target == null) return Self;
    _dropdown.Target.onValueChanged.AddListener(action);
    return Self;
  }
  
  public ModalDropdownVariant SetOkListener(UnityAction action)
  {
    ReplaceClickListener(_ok, action);
    return Self;
  }

  public ModalDropdownVariant AddOkListener(UnityAction action)
  {
    AddClickListener(_ok, action);
    return Self;
  }

  protected override void OnBind()
  {
    _heading = FindOrAddComponent<MiniLocalizedText>("Heading");
    _dropdown = FindOrAddComponent<MiniLocalizedDropdown>("Content/Dropdown");
    _dropdown?.ClearAll();
    _ok = FindComponent<Button>("Buttons/Ok");
  }

  protected override void OnCleanup()
  {
    if (_heading != null)
      _heading.Template = ModalManager.TextPlaceholder;

    if (_dropdown != null)
      _dropdown.ClearAll();
      
    ClearClickListener(_ok);
  }
}

public static class ModalBuilderLangExtensions
{
  public static ModalBuilder<ModalDropdownVariant> BuilderDropdown(this ModalManager manager) => manager.Builder<ModalDropdownVariant>("Dropdown");
  
  
  public static ModalBuilder<ModalDropdownVariant> Heading(this ModalBuilder<ModalDropdownVariant> builder, string text, string? locKey = null, params object?[] args)
    => builder.Configure(variant => variant.SetHeading(text, locKey, args));
  
  public static ModalBuilder<ModalDropdownVariant> Options(this ModalBuilder<ModalDropdownVariant> builder, IEnumerable<string> options)
    => builder.Configure(variant => variant.SetDropdownOptions(options));
  
  public static ModalBuilder<ModalDropdownVariant> Options(this ModalBuilder<ModalDropdownVariant> builder, IEnumerable<(string locKey, string? fallback)> options)
    => builder.Configure(variant => variant.SetDropdownOptions(options));

  public static ModalBuilder<ModalDropdownVariant> Value(this ModalBuilder<ModalDropdownVariant> builder, int value)
    => builder.Configure(variant => variant.SetDropdownValue(value));
  public static ModalBuilder<ModalDropdownVariant> OnDropdown(this ModalBuilder<ModalDropdownVariant> builder, UnityAction<int> action)
    => builder.Configure(variant => variant.SetDropdownListener(action));
  
  public static ModalBuilder<ModalDropdownVariant> AddOnDropdown(this ModalBuilder<ModalDropdownVariant> builder, UnityAction<int> action)
    => builder.Configure(variant => variant.AddDropdownListener(action));
  
  public static ModalBuilder<ModalDropdownVariant> OnOk(this ModalBuilder<ModalDropdownVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.SetOkListener(action));

  public static ModalBuilder<ModalDropdownVariant> AddOnOk(this ModalBuilder<ModalDropdownVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.AddOkListener(action));
}