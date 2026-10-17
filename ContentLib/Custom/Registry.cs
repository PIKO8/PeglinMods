using System;
using System.Collections.Generic;

namespace ContentLib.Custom;

public class Registry<T> where T : class
{
  protected readonly Dictionary<string, T> _values = [];
  protected bool _frozen;

  public IReadOnlyDictionary<string, T> Values => _values;
  
  public void Frozen()
  {
    _frozen = true;
  }

  public void Add(string key, T value)
  {
    if (_frozen) throw new Exception("Registry is frozen");
    _values.Add(key, value);
  }
  
  public T? Get(string key) => _values.GetValueOrDefault(key);
}

public class EnumRegistry<T, TEnum> : Registry<T> where TEnum : Enum where T : class
{
  protected readonly Dictionary<TEnum, T> _enumValues = [];
  
  public IReadOnlyDictionary<TEnum, T> EnumValues => _enumValues;

  public void Add(TEnum enumKey, T value)
  {
    if (_frozen) throw new Exception("Registry is frozen");
    _enumValues.Add(enumKey, value);
  }
  public void Add(string key, TEnum enumKey, T value)
  {
    if (_frozen) throw new Exception("Registry is frozen");
    _values.Add(key, value);
    _enumValues.Add(enumKey, value);
  }
  
  public T Get(TEnum enumKey) => _enumValues[enumKey];
}