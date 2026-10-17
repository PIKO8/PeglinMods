using System;
using System.Collections.Generic;

namespace ProfileMod.Api.Info;

public readonly struct ModContentInfo(
  bool content = false,
  bool util = false, // utility
  bool lib = false, // library
  bool dev = false, // development
  bool qol = false, // QoL = Quality of Life
  BalanceImpact balance = BalanceImpact.None
) 
{
  public bool Content { get; } = content;
  public bool Util { get; } = util;
  public bool Lib { get; } = lib;
  public bool Dev { get; } = dev;
  public bool QoL { get; } = qol;
  public BalanceImpact Balance { get; } = balance;

  public string[] ToStringArray()
  {
    var list = new List<string>();
    if (Content) list.Add("Content");
    if (Util) list.Add("Util");
    if (Lib) list.Add("Lib");
    if (Dev) list.Add("Dev");
    if (QoL) list.Add("QoL");
    // if (Cheat != CheatType.None) list.Add($"Cheat: {Cheat.ToDisplayName()}");
    return list.ToArray();
  }

  public string[] ToStringArrayLocalized()
  {
    var list = new List<string>();
    if (Content) list.Add("<noparse id=profilemod.modinfo.tag.content>Content</noparse>");
    if (Util) list.Add("<noparse id=profilemod.modinfo.tag.util>Util</noparse>");
    if (Lib) list.Add("<noparse id=profilemod.modinfo.tag.lib>Lib</noparse>");
    if (Dev) list.Add("<noparse id=profilemod.modinfo.tag.dev>Dev</noparse>");
    if (QoL) list.Add("<noparse id=profilemod.modinfo.tag.qol>QoL</noparse>");
    // if (Cheat != CheatType.None) list.Add($"<noparse id=profilemod.modinfo.cheat.label>Cheat</noparse>: {Cheat.ToDisplayLocalizedName()}");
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
      (BalanceImpact) Math.Max((int) Balance, (int) other.Balance)
    );
  }
}