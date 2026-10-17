using System;

namespace ContentLib.Custom.Status;

[Flags]
public enum StatusEffectTarget
{
  None = 0,
  Player = 1,
  Enemy = 2,
  All = Player | Enemy
}