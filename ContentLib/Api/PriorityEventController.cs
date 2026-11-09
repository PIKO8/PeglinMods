using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ContentLib.Api;

[Obsolete]
public interface IEventController<in TData>
{
  public void AddListener(Action listener, TData data);
  public void RemoveListener(Action listener);
  public void Call();
}
[Obsolete]
public interface IEventController<TEvent, in TData>
{
  public void AddListener(Action<TEvent> listener, TData data);
  public void RemoveListener(Action<TEvent> listener);
  public void Call(TEvent @event);
}

[Obsolete]
public static class EventControllerExtensions
{
  public static void Add<TEvent, TData>(
    this IEventController<TEvent, TData> controller, 
    Action<TEvent> listener,
    TData data
  ) => controller.AddListener(listener, data);
  
  public static void Remove<TEvent, TData>(this IEventController<TEvent, TData> controller, Action<TEvent> listener) 
    => controller.RemoveListener(listener);
  
}

[Obsolete]
public readonly record struct EventPriority(int Value)
{
  
  // int -> EventPriority
  public static implicit operator EventPriority(int value) => new(value);
  // EventPriority -> int
  public static implicit operator int(EventPriority priority) => priority.Value;
}

[Obsolete]
public class PriorityEventController : IEventController<EventPriority>
{
  private readonly Dictionary<EventPriority, List<Action>> _priorityToAction = new();
  private readonly Dictionary<Action, List<EventPriority>> _actionToPriority = new();

  private Action[] _cachedActions = [];
  private bool _isDirty = true;
  private Action[] RebuildCache()
  {
    _isDirty = false;
    return _cachedActions = _priorityToAction
      .OrderBy(kvp => kvp.Key.Value)   // Sort by priority
      .SelectMany(kvp => kvp.Value)   // Flatten the list of actions
      .ToArray();                    // Save as array for faster access
  }
  public void AddListener(Action listener, EventPriority data)
  {
    if (_actionToPriority.TryGetValue(listener, out var list1)) list1.Add(data);
    else _actionToPriority.Add(listener, [data]);
    if (_priorityToAction.TryGetValue(data, out var list2)) list2.Add(listener);
    else _priorityToAction.Add(data, [listener]);
    
    _isDirty = true;
  }

  public void RemoveListener(Action listener)
  {
    if (_actionToPriority.TryGetValue(listener, out var list))
    {
      foreach (var priority in list)
      {
        _priorityToAction[priority].Remove(listener);
        if (_priorityToAction[priority].Count == 0)
        {
          _priorityToAction.Remove(priority);
        }
      }
    }
    _actionToPriority.Remove(listener);
    
    _isDirty = true;
  }

  public void Call()
  {
    var actions = _isDirty ? RebuildCache() : _cachedActions;
    foreach (var action in actions)
      action();
  }
}

[Obsolete]
public class PriorityEventController<T> : IEventController<T, EventPriority>
{
  private readonly Dictionary<EventPriority, List<Action<T>>> _priorityToAction = new();
  private readonly Dictionary<Action<T>, List<EventPriority>> _actionToPriority = new();

  private Action<T>[] _cachedActions = [];
  private bool _isDirty = true;
  private Action<T>[] RebuildCache()
  {
    _isDirty = false;
    return _cachedActions = _priorityToAction
      .OrderBy(kvp => kvp.Key.Value)   // Sort by priority
      .SelectMany(kvp => kvp.Value)   // Flatten the list of actions
      .ToArray();                    // Save as array for faster access
  }
  public void AddListener(Action<T> listener, EventPriority data)
  {
    if (_actionToPriority.TryGetValue(listener, out var list1)) list1.Add(data);
    else _actionToPriority.Add(listener, [data]);
    if (_priorityToAction.TryGetValue(data, out var list2)) list2.Add(listener);
    else _priorityToAction.Add(data, [listener]);
    
    _isDirty = true;
  }

  public void RemoveListener(Action<T> listener)
  {
    if (_actionToPriority.TryGetValue(listener, out var list))
    {
      foreach (var priority in list)
      {
        _priorityToAction[priority].Remove(listener);
        if (_priorityToAction[priority].Count == 0)
        {
          _priorityToAction.Remove(priority);
        }
      }
    }
    _actionToPriority.Remove(listener);
    
    _isDirty = true;
  }

  public void Call(T @event)
  {
    var actions = _isDirty ? RebuildCache() : _cachedActions;
    foreach (var action in actions)
      action(@event);
  }
}