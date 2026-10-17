using ContentLib.Api;
using ContentLib.Custom;
using ContentLib.Custom.Status;

namespace TestLibMod.Index;

using static TestLibMod;

public static class ModStatusEffects
{
  public static readonly StatusEffectEntry<CustomStatusEffect> DebuffStrength = Reg.StatusEffect("debuff_strength")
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
    .Register();

  public static void Register()
  {
  }
}