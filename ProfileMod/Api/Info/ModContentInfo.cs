using System;
using System.Collections.Generic;

namespace ProfileMod.Api.Info;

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

  public string[] ToStringArray()
  {
    var list = new List<string>();
    if (Content) list.Add("Content");
    if (Util) list.Add("Util");
    if (Lib) list.Add("Lib");
    if (Dev) list.Add("Dev");
    if (QoL) list.Add("QoL");
    if (Cheat != CheatType.None) list.Add($"Cheat: {Cheat.ToString()}");
    return list.ToArray();
  }

  public ModContentInfo Merge(ModContentInfo other)
  {
    return new ModContentInfo(
      Content || other.Content,
      Util || other.Util, 
      Lib || other.Lib, 
      Dev || other.Dev, 
      QoL || other.QoL, 
      (CheatType) Math.Max((int) Cheat, (int) other.Cheat)
    );
  }
}