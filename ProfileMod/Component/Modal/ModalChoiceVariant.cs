using ProfileMod.Api.MiniLang;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProfileMod.Component.Modal;

public class ModalChoiceVariant : ModalVariant<ModalChoiceVariant>
{
  private MiniLocalizedText? _heading;
  private MiniLocalizedText? _message;
  private Button? _confirm;
  private Button? _cancel;

  public ModalChoiceVariant SetHeading(string text, string? locKey = null, params object?[] args)
  {
    if (_heading == null) return Self;
    if (locKey != null)
      _heading.SetId(locKey, text, args);
    else
      _heading.Template = text;
    return Self;
  }

  public ModalChoiceVariant SetMessage(string text, string? locKey = null, params object?[] args)
  {
    if (_message == null) return Self;
    if (locKey != null)
      _message.SetId(locKey, text, args);
    else
    {
      if (args.Length > 0)
      {
        _message.Arguments = args;
      }
      _message.Template = text;
    }
    return Self;
  }

  public ModalChoiceVariant SetConfirmLabel(string text, string? locKey = null)
  {
    SetButtonText(_confirm, text, locKey);
    return Self;
  }

  public ModalChoiceVariant SetCancelLabel(string text, string? locKey = null)
  {
    SetButtonText(_cancel, text, locKey);
    return Self;
  }

  public ModalChoiceVariant SetConfirmListener(UnityAction action)
  {
    ReplaceClickListener(_confirm, action);
    return Self;
  }

  public ModalChoiceVariant AddConfirmListener(UnityAction action)
  {
    AddClickListener(_confirm, action);
    return Self;
  }

  public ModalChoiceVariant SetCancelListener(UnityAction action)
  {
    ReplaceClickListener(_cancel, action);
    return Self;
  }

  public ModalChoiceVariant AddCancelListener(UnityAction action)
  {
    AddClickListener(_cancel, action);
    return Self;
  }

  protected override void OnBind()
  {
    _heading = FindOrAddComponent<MiniLocalizedText>("Heading");
    _message = FindOrAddComponent<MiniLocalizedText>("Message");
    _confirm = FindComponent<Button>("Buttons/Ok");
    _cancel = FindComponent<Button>("Buttons/Cancel");
  }

  protected override void OnCleanup()
  {
    if (_heading != null)
      _heading.Template = ModalManager.TextPlaceholder;

    if (_message != null)
      _message.Template = ModalManager.TextPlaceholder;

    SetButtonText(_confirm, "Ok");
    SetButtonText(_cancel, "Cancel", "profilemod.panel.cancel");

    ClearClickListener(_confirm);
    ClearClickListener(_cancel);
  }
}



public static class ModalChoiceExtensions
{
  public static ModalBuilder<ModalChoiceVariant> BuilderChoice(this ModalManager manager) => manager.Builder<ModalChoiceVariant>("Choice");
  
  public static ModalBuilder<ModalChoiceVariant> Localized(this ModalBuilder<ModalChoiceVariant> builder, string locKey)
    => builder.Configure(variant => 
      variant
        .SetHeading(MiniLocalizedText.BuildPlaceholder($"{locKey}.heading", locKey))
        .SetMessage(MiniLocalizedText.BuildPlaceholder($"{locKey}.message", locKey))
    );
  
  public static ModalBuilder<ModalChoiceVariant> Heading(this ModalBuilder<ModalChoiceVariant> builder, string text, string? locKey = null, params object?[] args)
    => builder.Configure(variant => variant.SetHeading(text, locKey, args));

  public static ModalBuilder<ModalChoiceVariant> Message(this ModalBuilder<ModalChoiceVariant> builder, string text, string? locKey = null, params object?[] args)
    => builder.Configure(variant => variant.SetMessage(text, locKey, args));

  public static ModalBuilder<ModalChoiceVariant> ConfirmLabel(this ModalBuilder<ModalChoiceVariant> builder, string text, string? locKey = null)
    => builder.Configure(variant => variant.SetConfirmLabel(text, locKey));

  public static ModalBuilder<ModalChoiceVariant> CancelLabel(this ModalBuilder<ModalChoiceVariant> builder, string text, string? locKey = null)
    => builder.Configure(variant => variant.SetCancelLabel(text, locKey));

  public static ModalBuilder<ModalChoiceVariant> OnConfirm(this ModalBuilder<ModalChoiceVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.SetConfirmListener(action));

  public static ModalBuilder<ModalChoiceVariant> AddOnConfirm(this ModalBuilder<ModalChoiceVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.AddConfirmListener(action));

  public static ModalBuilder<ModalChoiceVariant> OnCancel(this ModalBuilder<ModalChoiceVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.SetCancelListener(action));

  public static ModalBuilder<ModalChoiceVariant> AddOnCancel(this ModalBuilder<ModalChoiceVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.AddCancelListener(action));
}