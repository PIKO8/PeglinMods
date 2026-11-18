using System;

namespace ContentLib.Api.StatusEffects;

[Flags]
public enum StatusEffectTarget
{
  None = 0,
  Player = 1,
  Enemy = 2,
  All = Player | Enemy
}