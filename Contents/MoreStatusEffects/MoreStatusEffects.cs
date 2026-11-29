using ContentLib.Api;
using ContentLib.Api.StatusEffects;

namespace MoreStatusEffects;

public static class MoreStatusEffects
{
  public static StatusEffectEntry<CustomStatusEffect> DebuffStrength { get; private set; } = null!;
  public static StatusEffectEntry<CustomStatusEffect> DebuffCrit { get; private set; } = null!;
  public static StatusEffectEntry<CustomStatusEffect> DebuffBalance { get; private set; } = null!;
  public static StatusEffectEntry<CustomStatusEffect> Ballrenaline { get; private set; } = null!;
  public static StatusEffectEntry<CustomStatusEffect> Spinrush { get; private set; } = null!;
  public static StatusEffectEntry<CustomStatusEffect> Explosiballity { get; private set; } = null!;
  public static StatusEffectEntry<CustomStatusEffect> Bountiball { get; private set; } = null!;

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

    Ballrenaline = r.StatusEffect("ballrenaline")
      .WithIsBuff(true)
      .WithIcon("Ballrenaline")
      .WithStyle("#D875AC")
      .LocalizeName(Lang.English, "Ballrenaline")
      .LocalizePlayerDesc(Lang.English, s =>
        $"{s.Style("Ballrenaline X")} grants all orbs {StyleApi.DamageBonus("+X/+0")} damage. Wears off after the shot.")
      .LocalizeEnemyDesc(Lang.English, s =>
        $"{s.Style("Ballrenaline X")} increases damage by {StyleApi.DamageBonus("X")}.")
      .LocalizeName(Lang.Russian, "Шареналин")
      .LocalizePlayerDesc(Lang.Russian, s =>
        $"{s.Style("Шареналин X")} даёт всем шарам {StyleApi.DamageBonus("+X/+0")} урона. Исчезает после выстрела.")
      .LocalizeEnemyDesc(Lang.Russian, s =>
        $"{s.Style("Шареналин X")} увеличивает урон на {StyleApi.DamageBonus("X")}.")
      .Register();

    Spinrush = r.StatusEffect("spinrush")
      .WithIsBuff(true)
      .WithTargets(StatusEffectTarget.Player)
      .WithIcon("Spinrush")
      .WithStyle("#929BD9")
      .LocalizeName(Lang.English, "Spinrush")
      .LocalizePlayerDesc(Lang.English, s =>
        $"{s.Style("Spinrush X")} grants all orbs {StyleApi.DamageBonus("+0/+X")} damage. Wears off after the shot.")
      .LocalizeName(Lang.Russian, "Шарокураж")
      .LocalizePlayerDesc(Lang.Russian, s =>
        $"{s.Style("Шарокураж X")} даёт всем шарам {StyleApi.DamageBonus("+0/+X")} урона. Исчезает после выстрела.")
      .Register();

    Explosiballity = r.StatusEffect("explosiballity")
      .WithIsDebuff(true)
      .WithTargets(StatusEffectTarget.Enemy)
      .WithMaxStack(99000)
      .WithRandomEnemyDebuff(5, 100)
      .WithIcon("Explosiballity")
      .WithStyle("#FF8876")
      .LocalizeName(Lang.English, "Explosiballity")
      .LocalizeEnemyDesc(Lang.English, s =>
        $"{s.Style("Explosiballity X")} causes the enemy to take {StyleApi.DamageBonus("X")} additional damage from each bomb.")
      .LocalizeName(Lang.Russian, "Взрывоязвимость")
      .LocalizeEnemyDesc(Lang.Russian, s =>
        $"{s.Style("Взрывоязвимость X")} увеличивает получаемый врагом урон от каждой бомбы на {StyleApi.DamageBonus("X")}.")
      .Register();

    Bountiball = r.StatusEffect<CustomStatusEffect>("bountiball", properties => new BountiballEffect(properties))
      .WithIsDebuff(true)
      .WithTargets(StatusEffectTarget.Enemy)
      .WithMaxStack(10)
      .WithRandomEnemyDebuff(4, 100)
      .WithIcon("Bountiball")
      .WithStyle("#C18A24")
      .LocalizeName(Lang.English, "Bountiball")
      .LocalizeEnemyDesc(Lang.English, s =>
        $"Enemies with {s.Style("Bountiball X")} create X coins {StyleApi.CoinOnly} on the pegboard when defeated.")
      .LocalizeName(Lang.Russian, "Шаронаграда")
      .LocalizeEnemyDesc(Lang.Russian, s =>
        $"При гибели врага с {s.Style("Шаронаградой X")} на столе появляется X монет {StyleApi.CoinOnly}.")
      .Register();
  }
}
