using System;

namespace DevMod.Helpers;

/// <summary>
/// Проверяет, загружен ли ProfileMod. Никакой рефлексии по членам — 
/// только факт наличия типа-маркера.
/// </summary>
public static class ProfileModHelper
{
  // Любой тип, который гарантированно есть в ProfileMod.dll.
  // Если ProfileMod.ProfileMod — это не тот класс, замени на ProfileMod.ProfileModApi.
  private const string MarkerTypeName = "ProfileMod.ProfileMod";

  private static int _state; // 0 = unknown, 1 = loaded, -1 = not loaded

  public static bool IsLoaded
  {
    get
    {
      var s = System.Threading.Volatile.Read(ref _state);
      if (s != 0) return s > 0;

      var loaded = CheckType();
      System.Threading.Interlocked.CompareExchange(ref _state, loaded ? 1 : -1, 0);
      return loaded;
    }
  }

  /// <summary>Сбросить кэш — если ProfileMod грузится позже DevMod.</summary>
  public static void Reset() => System.Threading.Volatile.Write(ref _state, 0);

  private static bool CheckType()
  {
    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
    {
      try
      {
        if (asm.GetType(MarkerTypeName, throwOnError: false) != null)
          return true;
      }
      catch { /* некоторые динамические сборки кидают при GetType */ }
    }
    return false;
  }
}