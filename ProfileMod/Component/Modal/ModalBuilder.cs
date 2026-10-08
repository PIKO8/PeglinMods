using System;
using UnityEngine.Events;

namespace ProfileMod.Component.Modal;

public sealed class ModalBuilder<TVariant> where TVariant : ModalVariant
{
  private readonly ModalManager _manager;
  private readonly string _id;
  private Action<TVariant>? _configure;
  private float? _width;
  private float? _height;

  internal ModalBuilder(ModalManager manager, string id)
  {
    _manager = manager;
    _id = id;
  }

  public ModalBuilder<TVariant> Configure(Action<TVariant> configure)
  {
    _configure += configure;
    return this;
  }

  public ModalBuilder<TVariant> SetWidth(float width)
  {
    _width = width;
    return this;
  }

  public ModalBuilder<TVariant> SetHeight(float height)
  {
    _height = height;
    return this;
  }

  public ModalBuilder<TVariant> SetSize(float width, float height)
  {
    _width = width;
    _height = height;
    return this;
  }

  public TVariant? Show()
  {
    _manager.Init();

    if (_width.HasValue)
      _manager.Width = _width.Value;

    if (_height.HasValue)
      _manager.Height = _height.Value;

    return _manager.Show(_id, _configure);
  }
}

public static class ModalBuilderExtensions
{
  public static ModalBuilder<ModalDoneVariant> Heading(this ModalBuilder<ModalDoneVariant> builder, string text)
    => builder.Configure(variant => variant.SetHeading(text));

  public static ModalBuilder<ModalDoneVariant> Message(this ModalBuilder<ModalDoneVariant> builder, string text)
    => builder.Configure(variant => variant.SetMessage(text));

  public static ModalBuilder<ModalDoneVariant> OnDone(this ModalBuilder<ModalDoneVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.SetDoneListener(action));

  public static ModalBuilder<ModalDoneVariant> AddOnDone(this ModalBuilder<ModalDoneVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.AddDoneListener(action));

  public static ModalBuilder<ModalChoiceVariant> Heading(this ModalBuilder<ModalChoiceVariant> builder, string text)
    => builder.Configure(variant => variant.SetHeading(text));

  public static ModalBuilder<ModalChoiceVariant> Message(this ModalBuilder<ModalChoiceVariant> builder, string text)
    => builder.Configure(variant => variant.SetMessage(text));

  public static ModalBuilder<ModalChoiceVariant> ConfirmLabel(this ModalBuilder<ModalChoiceVariant> builder, string text)
    => builder.Configure(variant => variant.SetConfirmLabel(text));

  public static ModalBuilder<ModalChoiceVariant> CancelLabel(this ModalBuilder<ModalChoiceVariant> builder, string text)
    => builder.Configure(variant => variant.SetCancelLabel(text));

  public static ModalBuilder<ModalChoiceVariant> OnConfirm(this ModalBuilder<ModalChoiceVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.SetConfirmListener(action));

  public static ModalBuilder<ModalChoiceVariant> AddOnConfirm(this ModalBuilder<ModalChoiceVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.AddConfirmListener(action));

  public static ModalBuilder<ModalChoiceVariant> OnCancel(this ModalBuilder<ModalChoiceVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.SetCancelListener(action));

  public static ModalBuilder<ModalChoiceVariant> AddOnCancel(this ModalBuilder<ModalChoiceVariant> builder, UnityAction action)
    => builder.Configure(variant => variant.AddCancelListener(action));
}