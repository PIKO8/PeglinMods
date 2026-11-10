using ProfileMod.Api.MiniLang;
using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProfileMod.Component.Modal;

public class ModalDoneVariant : ModalVariant<ModalDoneVariant>
{
  private MiniLocalizedText? _heading;
  private MiniLocalizedText? _message;
  private Button? _done;

  public ModalDoneVariant SetHeading(string text, string? locKey = null, params object?[] args)
  {
    if (_heading == null) return Self;
    if (locKey != null)
      _heading.SetId(locKey, text, args);
    else
      _heading.Template = text;
    return Self;
  }

  public ModalDoneVariant SetMessage(string text, string? locKey = null, params object?[] args)
  {
    if (_message == null) return Self;
    if (locKey != null)
      _message.SetId(locKey, text, args);
    else
      _message.Template = text;
    return Self;
  }

  public ModalDoneVariant SetDoneListener(UnityAction action)
  {
    ReplaceClickListener(_done, action);
    return Self;
  }

  public ModalDoneVariant AddDoneListener(UnityAction action)
  {
    AddClickListener(_done, action);
    return Self;
  }

  protected override void OnBind()
  {
    _heading = FindOrAddComponent<MiniLocalizedText>("Heading");
    _message = FindOrAddComponent<MiniLocalizedText>("Message");
    _done = FindComponent<Button>("Buttons/Done");
  }

  protected override void OnCleanup()
  {
    if (_heading != null)
      _heading.Template = ModalManager.TextPlaceholder;

    if (_message != null)
      _message.Template = ModalManager.TextPlaceholder;

    ClearClickListener(_done);
  }
}

public static class ModalDoneExtensions
{
  public static ModalBuilder<ModalDoneVariant> BuilderDone(this ModalManager manager) => manager.Builder<ModalDoneVariant>("Done");
  public static ModalBuilder<ModalDoneVariant> Localized(this ModalBuilder<ModalDoneVariant> builder, string locKey)
    => builder.Configure(variant => 
      variant
        .SetHeading(MiniLocalizedText.BuildPlaceholder($"{locKey}.heading", locKey))
        .SetMessage(MiniLocalizedText.BuildPlaceholder($"{locKey}.message", locKey))
    );
  public static ModalBuilder<ModalDoneVariant> Heading(this ModalBuilder<ModalDoneVariant> builder, string text, string? locKey = null, params object?[] args)
    => builder.Configure(variant => variant.SetHeading(text, locKey, args));

  public static ModalBuilder<ModalDoneVariant> Message(this ModalBuilder<ModalDoneVariant> builder, string text, string? locKey = null, params object?[] args)
    => builder.Configure(variant => variant.SetMessage(text, locKey, args));

  public static ModalBuilder<ModalDoneVariant> OnDone(this ModalBuilder<ModalDoneVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.SetDoneListener(action));

  public static ModalBuilder<ModalDoneVariant> AddOnDone(this ModalBuilder<ModalDoneVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.AddDoneListener(action));
}