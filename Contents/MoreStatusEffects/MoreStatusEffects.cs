using ContentLib.Api;
using ContentLib.Custom;
using ContentLib.Custom.Status;

namespace MoreStatusEffects;

public static class MoreStatusEffects
{
  public static StatusEffectEntry<CustomStatusEffect> DebuffStrength { get; private set; } = null!;
  public static StatusEffectEntry<CustomStatusEffect> DebuffCrit { get; private set; } = null!;
  public static StatusEffectEntry<CustomStatusEffect> DebuffBalance { get; private set; } = null!;

  public static void Register(Registration r)
  {
    // Anti- En: Muscircle / Ru: Круглицепс
    DebuffStrength = r.StatusEffect("debuff_strength")
      .WithIsDebuff(true)
      .WithIsNegative(true)
      .WithCanApplyToPlayer(false)
      .WithCanApplyToEnemy(true)
      .WithMaxStack(999)
      .WithRandomEnemyDebuff(1, 20)
      .WithIcon("DebuffStrength")
      .WithStyle("#8743b7")
      // TODO: My English isn't great and this was AI-translated, so I can't tell if it actually works.
      // Need a native speaker (non-AI) to check if this wordplay lands :)
      .LocalizeName(Lang.English, "Deflataball")
      .LocalizePlayerDesc(Lang.English, s =>
        $"{s.Style("Deflataball X")} grants all orbs {StyleApi.DamageNegative("-X/-0")}.")
      .LocalizeEnemyDesc(Lang.English, s =>
        $"{s.Style("Deflataball X")} reduces damage by {StyleApi.DamageNegative("X")}.")
      .LocalizeName(Lang.Russian, "Сдутошарие")
      .LocalizePlayerDesc(Lang.Russian, s =>
        $"{s.Style("Сдутошарие X")} даёт всем шарам {StyleApi.DamageNegative("-X/-0")} урона.")
      .LocalizeEnemyDesc(Lang.Russian, s =>
        $"{s.Style("Сдутошарие X")} уменьшает урон на {StyleApi.DamageNegative("X")}.")
      .Register();

    // Anti- En: Spinesse / Ru: Кругловкость
    DebuffCrit = r.StatusEffect("debuff_crit")
      .WithIsDebuff(true)
      .WithIsNegative(true)
      .WithCanApplyToPlayer(true)
      .WithCanApplyToEnemy(false)
      .WithMaxStack(999)
      .WithIcon("DebuffCrit")
      .WithStyle("#FFF6DC")
      // TODO: My English isn't great and this was AI-translated, so I can't tell if it actually works.
      // Need a native speaker (non-AI) to check if this wordplay lands :)
      .LocalizeName(Lang.English, "Crookspin")
      .LocalizePlayerDesc(Lang.English, s =>
        $"{s.Style("Crookspin X")} grants all orbs {StyleApi.DamageNegative("-0/-X")}.")
      .LocalizeName(Lang.Russian, "Кривокрут")
      .LocalizePlayerDesc(Lang.Russian, s =>
        $"{s.Style("Кривокрут X")} даёт всем шарам {StyleApi.DamageNegative("-0/-X")} урона.")
      .Register();
    
    // Anti- En: Ballance / Ru: Шаравновесие
    DebuffBalance = r.StatusEffect("debuff_balance")
      .WithIsDebuff(true)
      .WithIsNegative(true)
      .WithCanApplyToPlayer(true)
      .WithCanApplyToEnemy(false)
      .WithMaxStack(999)
      .WithIcon("DebuffBalance")
      .WithStyle("#F29D38")
      // TODO: My English isn't great and this was AI-translated, so I can't tell if it actually works.
      // Need a native speaker (non-AI) to check if this wordplay lands :)
      .LocalizeName(Lang.English, "Wobblance")
      .LocalizePlayerDesc(Lang.English, s =>
        $"{s.Style("Wobblance X")} grants all orbs {StyleApi.DamageNegative("-X/-X")}.")
      .LocalizeName(Lang.Russian, "Шаткошарие")
      .LocalizePlayerDesc(Lang.Russian, s =>
        $"{s.Style("Шаткошарие X")} даёт всем шарам {StyleApi.DamageNegative("-X/-X")} урона.")
      .Register();
      
  }
}