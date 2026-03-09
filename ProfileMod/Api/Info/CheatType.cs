namespace ProfileMod.Api;

public enum CheatType
{
  /// <summary>Not a cheat</summary>
  None,
  /// <summary>
  /// Can be used as a cheat (Unity Explorer)
  /// </summary>
  CanBeUsed,
  /// <summary>Requires player action to activate</summary>
  Active,
  /// <summary>Works automatically without player action</summary>
  Passive
}