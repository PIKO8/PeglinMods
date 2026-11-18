using System;
using ContentLib.Api;
using ContentLib.Custom;
using ContentLib.Custom.Status;

namespace TestLibMod.Index;

public static class ModStatusEffects
{
  public static StatusEffectEntry<CustomStatusEffect>? DebuffStrength
  {
    get
    {
      try
      {
        return MoreStatusEffects.MoreStatusEffects.DebuffStrength;
      }
      catch (Exception e)
      {
        TestLibMod.Logger.LogError("Mod MoreStatusEffects not install?");
        TestLibMod.Logger.LogError(e);
        return null;
      }
    }
  }
  
  public static StatusEffectEntry<CustomStatusEffect>? DebuffCrit
  {
    get
    {
      try
      {
        return MoreStatusEffects.MoreStatusEffects.DebuffCrit;
      }
      catch (Exception e)
      {
        TestLibMod.Logger.LogError("Mod MoreStatusEffects not install?");
        TestLibMod.Logger.LogError(e);
        return null;
      }
    }
  }
  
  public static StatusEffectEntry<CustomStatusEffect>? DebuffBalance
  {
    get
    {
      try
      {
        return MoreStatusEffects.MoreStatusEffects.DebuffBalance;
      }
      catch (Exception e)
      {
        TestLibMod.Logger.LogError("Mod MoreStatusEffects not install?");
        TestLibMod.Logger.LogError(e);
        return null;
      }
    }
  }
  // Move to Mod MoreStatusEffects
  /*
   Reg.StatusEffect("debuff_strength")
    .WithIsDebuff(true)
    .WithIsNegative(true)
    .WithCanApplyToPlayer(false)
    .WithCanApplyToEnemy(true)
    .WithMaxStack(999)
    .WithRandomEnemyDebuff(1, 20)
    .WithIcon("DebuffStrength")
    .WithStyle("#8743b7")
    .LocalizeName(Lang.English, "Cubicep X")
    .LocalizePlayerDesc(Lang.English, s =>
      $"{s.Style("Cubiceps X")} grants all orbs {StyleApi.DamageNegative("-X/-0")}.")
    .LocalizeEnemyDesc(Lang.English, s =>
      $"{s.Style("Cubiceps X")} reduce damage by {StyleApi.DamageNegative("X")}")
    .LocalizeName(Lang.Russian, "Кубицепс X")
    .LocalizePlayerDesc(Lang.Russian, s =>
      $"{s.Style("Кубицепсы X")} дают всем шарам {StyleApi.DamageNegative("-X/-0")} урона.")
    .LocalizeEnemyDesc(Lang.Russian, s =>
      $"{s.Style("Кубицепсы X")} уменьшают урон на {StyleApi.DamageNegative("X")}")
    .Register();*/

  public static void Register()
  {
  }
}