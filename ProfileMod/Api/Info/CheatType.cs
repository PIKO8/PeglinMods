using System;

namespace ProfileMod.Api.Info;

public enum CheatType
{
  /// <summary>Not a cheat</summary>
  None = 0,
  /// <summary>Can be used as a cheat (for example Unity Explorer)</summary>
  CanBeUsed = 1,
  /// <summary>Requires player action to activate</summary>
  Active = 2,
  /// <summary>Works automatically without player action</summary>
  Passive = 3
}

public static class CheatTypeExtensions
{
  public static string ToDisplayName(this CheatType cheatType) => cheatType switch
  {
    CheatType.None => "None",
    CheatType.CanBeUsed => "Can be used",
    CheatType.Active => "Active",
    CheatType.Passive => "Passive",
    _ => $"Unknown ({(int)cheatType})"
  };
}