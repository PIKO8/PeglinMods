namespace ProfileMod.Api;

public readonly struct ModContentInfo(
  bool content = false,
  bool util = false,
  bool lib = false,
  bool dev = false,
  bool qol = false, // QoL = Quality of Life
  CheatType cheat = CheatType.None
) 
{
  public bool Content { get; } = content;
  public bool Util { get; } = util;
  public bool Lib { get; } = lib;
  public bool Dev { get; } = dev;
  public bool QoL { get; } = qol;
  public CheatType Cheat { get; } = cheat;
}