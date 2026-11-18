namespace ContentLib.Api;

public static class StyleApi
{
  #region Sprites

  public static string Sprite(string name) => $"<sprite name=\"{name}\">";

  public const string Bullet = "<sprite name=\"BULLET\">"; // Uses in descriptions orbs

  #region Pegs

  public const string Peg = "<sprite name=\"PEG\">";
  public const string PegCleared = "<sprite name=\"PEG_CLEARED\">";
  public const string PegShielded = "<sprite name=\"PEG_SHIELDED\">";
  public const string PegShield = "<sprite name=\"PEG_SHIELD\">"; // No background peg
  public const string PegCritActive = "<sprite name=\"PEG_CRIT_ACTIVE\">";
  public const string UnpopPeg = "<sprite name=\"UNPOP_PEG\">";
  public const string VinePeg = "<sprite name=\"VINE_PEG\">";
  public const string LongPeg = "<sprite name=\"LONG_PEG\">";

  #endregion Pegs

  #region Slime Pegs

  public const string SlimeDoubleDamage = $"{UpgradeSlimeConst}<sprite name=\"SLIME_DAMAGE\">";
  public const string SlimeHeal = $"{UpgradeSlimeConst}<sprite name=\"SLIME_HEAL\">";
  public const string SlimePoison = $"{UpgradeSlimeConst}<sprite name=\"SLIME_POISON\">";
  public const string SlimeRubber = $"{UpgradeSlimeConst}<sprite name=\"SLIME_RUBBER\">";
  public const string SlimeShield = $"{UpgradeSlimeConst}<sprite name=\"SLIME_SHIELD\">";
  public const string SlimeLightning = $"{UpgradeSlimeConst}<sprite name=\"SLIME_LIGHTNING\">";

  #endregion Slime Pegs

  #region Specific

  public const string BombRegular = "<sprite name=\"BOMB_REGULAR\">";
  public const string RiggedBomb = "<sprite name=\"RIGGED_BOMB\">";
  public const string Bomb = "<sprite name=\"BOMB\">";

  public const string Gold = "<sprite name=\"GOLD\">";
  public const string CoinOnly = "<sprite name=\"COIN_ONLY\">";
  public const string Coin = "<sprite name=\"COIN\">";
  public const string PegCoin = "<sprite name=\"PEG_COIN\">";
  public const string RefreshPeg = "<sprite name=\"REFRESH_PEG\">";
  public const string TempRefresh = "<sprite name=\"TEMP_REFRESH\">";
  public const string CritPeg = "<sprite name=\"CRIT_PEG\">";
  public const string TempCrit = "<sprite name=\"TEMP_CRIT\">";

  #endregion Specific

  #region Sprite Player/Enemy Effects

  public const string StunnedIcon = "<sprite name=\"STUNNED\">";
  public const string ReflectIcon = "<sprite name=\"REFLECT\">";
  public const string ShieldIcon = "<style=shield><sprite name=\"BALLWARK\"></style>";
  public const string ExploitaballIcon = "<style=exploitaball><sprite name=\"EXPLOITABALL\"></style>";
  public const string BlindIcon = "<style=blind><sprite name=\"BLIND\"></style>";
  public const string BrambleIcon = "<style=bramble><sprite name=\"THORNED\"></style>";
  public const string PoisonIcon = "<style=poison><sprite name=\"POISON\"></style>";
  public const string DodgeIcon = "<style=dodge><sprite name=\"BALLUSION\"></style>";
  public const string ConfuseIcon = "<style=confuse><sprite name=\"CONFUSION\"></style>";
  public const string DexterityIcon = "<style=dexterity><sprite name=\"DEXTERITY\"></style>";

  public const string StrengthIcon = "<style=strength><sprite name=\"STENGTH\"></style>";
  public const string FinesseIcon = "<style=finesse><sprite name=\"FINESSE\"></style>";
  public const string BalanceIcon = "<style=balance><sprite name=\"BALLANCE\"></style>";

  #endregion Sprite Player/Enemy Effects

  #endregion Sprites

  public static string Style(string style, string text) => $"<style={style}>{text}</style>";

  public static string Damage(string text) => Style("damage", text);
  public static string DamageBonus(string text) => Style("dmg_bonus", text);
  public static string DamageNegative(string text) => Style("dmg_negative", text);
  public static string DamageLimit(string text) => Style("dmg_limit", text);
  public static string Heal(string text) => Style("heal", text);


  public static string Hit(string text) => Style("hit", text);
  public static string Pop(string text) => Style("pop", text);
  public static string Activate(string text) => Style("activate", text);

  public const string UpgradeSlimeConst = "<style=upgr_slime></style>";
  public static string UpgradeSlime(string text) => Style("upgr_slime", text);
  public static string Durable(string text) => Style("durable", text);
  public static string Destroy(string text) => Style("destroy", text);


  #region Effects Orbs/Relics

  /// <summary>
  /// En: Overflow<br/>
  /// Ru: Перебор
  /// </summary>
  public static string Overflow(string text) => Style("overflow", text);

  /// <summary>
  /// En: Persist<br/>
  /// Ru: Упорство
  /// </summary>
  public static string Persist(string text) => Style("persist", text);

  /// <summary>
  /// En: Morbit<br/>
  /// Ru: Болезненный
  /// </summary>
  public static string Morbit(string text) => Style("morbit", text);

  /// <summary>
  /// En: Echo<br/>
  /// Ru: Эхо
  /// </summary>
  public static string Echo(string text) => Style("echo", text);

  #endregion

  #region Effects Player/Enemy

  /// <summary>
  /// En: Muscircle<br/>
  /// Ru: Круглипцис
  /// </summary>
  public static string Strength(string text) => Style("strength", text);

  /// <summary>
  /// En: Spinesse<br/>
  /// Ru: Кругловкость
  /// </summary>
  public static string Finesse(string text) => Style("finesse", text);

  /// <summary>
  /// En: Ballance<br/>
  /// Ru: Шаравновесие
  /// </summary>
  public static string Balance(string text) => Style("balance", text);

  /// <summary>
  /// En: Ballusion<br/>
  /// Ru: Стремячельность
  /// </summary>
  public static string Dodge(string text) => Style("dodge", text);

  /// <summary>
  /// En: Spinfection<br/>
  /// Ru: Заражарий
  /// </summary>
  public static string Poison(string text, bool isOnPlayer = false) => Style(isOnPlayer ? "poison_player" : "poison", text);

  /// <summary>
  /// En: Blind<br/>
  /// Ru: Слепота
  /// </summary>
  public static string Blind(string text) => Style("blind", text);

  /// <summary>
  /// En: Bramble<br/>
  /// Ru: Колючки
  /// </summary>
  public static string Bramble(string text) => Style("bramble", text);

  /// <summary>
  /// En: Ballwark<br/>
  /// Ru: Бронебублики
  /// </summary>
  public static string Shield(string text) => Style("shield", text);

  /// <summary>
  /// En: Exploitaball<br/>
  /// Ru: Уязвимяч/Ушаримость
  /// </summary>
  public static string Exploitaball(string text) => Style("exploitaball", text);

  /// <summary>
  /// En: Multiball<br/>
  /// Ru: Мультишар
  /// </summary>
  public static string Multiball(string text) => Style("multiball", text);

  /// <summary>
  /// En: Transpherency<br/>
  /// Ru: Прозмячность
  /// </summary>
  public static string Transpherency(string text) => Style("transpherency", text);

  /// <summary>
  /// En: Confusion<br/>
  /// Ru: Сотрясферение мозга
  /// </summary>
  public static string Confuse(string text) => Style("confuse", text);


  /// <summary>
  /// En: Dexterity; This effect is not used in the game, mechanics are also absent. <br/>
  /// Ru: Шароворство; Данный эффект не используется в игре, механика так же отсутствует.
  /// </summary>
  public static string Dexterity(string text) => Style("dexterity", text);

  #endregion
}