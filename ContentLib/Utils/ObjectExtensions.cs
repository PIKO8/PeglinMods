using System;

namespace ContentLib.Utils;

public static class ObjectExtensions
{
  
  public static TResult Let<T, TResult>(this T value, Func<T, TResult> func)
  {
    return func(value);
  }
}