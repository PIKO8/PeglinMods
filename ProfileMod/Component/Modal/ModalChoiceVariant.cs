using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProfileMod.Component.Modal;

public class ModalChoiceVariant : ModalVariant<ModalChoiceVariant>
{
  private TextMeshProUGUI? _heading;
  private TextMeshProUGUI? _message;
  private Button? _confirm;
  private Button? _cancel;

  public ModalChoiceVariant SetHeading(string text)
  {
    if (_heading != null)
      _heading.text = text;
    return Self;
  }

  public ModalChoiceVariant SetMessage(string text)
  {
    if (_message != null)
      _message.text = text;
    return Self;
  }

  public ModalChoiceVariant SetConfirmLabel(string text)
  {
    SetButtonText(_confirm, text);
    return Self;
  }

  public ModalChoiceVariant SetCancelLabel(string text)
  {
    SetButtonText(_cancel, text);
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
    _heading = FindComponent<TextMeshProUGUI>("Heading");
    _message = FindComponent<TextMeshProUGUI>("Message");
    _confirm = FindComponent<Button>("Buttons/Ok");
    _cancel = FindComponent<Button>("Buttons/Cancel");
  }

  protected override void OnCleanup()
  {
    if (_heading != null)
      _heading.text = ModalManager.TextPlaceholder;

    if (_message != null)
      _message.text = ModalManager.TextPlaceholder;

    SetButtonText(_confirm, "Ok");
    SetButtonText(_cancel, "Cancel");

    ClearClickListener(_confirm);
    ClearClickListener(_cancel);
  }
}