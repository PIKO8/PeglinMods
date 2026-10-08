using TMPro;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProfileMod.Component.Modal;

public class ModalDoneVariant : ModalVariant<ModalDoneVariant>
{
  private TextMeshProUGUI? _heading;
  private TextMeshProUGUI? _message;
  private Button? _done;

  public ModalDoneVariant SetHeading(string text)
  {
    if (_heading != null)
      _heading.text = text;
    return Self;
  }

  public ModalDoneVariant SetMessage(string text)
  {
    if (_message != null)
      _message.text = text;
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
    _heading = FindComponent<TextMeshProUGUI>("Heading");
    _message = FindComponent<TextMeshProUGUI>("Message");
    _done = FindComponent<Button>("Buttons/Done");
  }

  protected override void OnCleanup()
  {
    if (_heading != null)
      _heading.text = ModalManager.TextPlaceholder;

    if (_message != null)
      _message.text = ModalManager.TextPlaceholder;

    ClearClickListener(_done);
  }
}