using System;
using System.Runtime.CompilerServices;

namespace ProfileMod.Utils;

/// <summary>
/// Kotlin-like extension methods for objects.
/// </summary>
public static class ObjectExtensions
{
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static TResult Let<T, TResult>(this T value, Func<T, TResult> func)
  {
    return func(value);
  }
  
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static TInput Apply<TInput>(this TInput value, Action<TInput> action)
  {
    action(value);
    return value;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static void Run(Action action) => action();
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static TResult Run<TResult>(Func<TResult> action) => action();
  [MethodImpl(MethodImplOptions.AggressiveInlining)] 
  public static TResult Run<TInput, TResult>(this TInput input, Func<TInput, TResult> action) => action(input);
}