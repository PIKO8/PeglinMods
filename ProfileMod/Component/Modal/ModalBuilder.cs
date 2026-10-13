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