using System;

namespace ProfileMod.Api.Info;

/// <summary>
/// Describes how a mod impacts the integrity of game progression.
/// Aggregated across all loaded mods to compute the session's current
/// "balance level", which is shown to the player.
///
/// This type is descriptive only — it does not force a decision.
/// The player makes the final call on whether achievements/progression
/// stay enabled. Recommended policy: <see cref="OnUse"/> and
/// <see cref="Passive"/> imply "would block", <see cref="None"/> and
/// <see cref="Potential"/> imply "safe".
///
/// QoL mods, translations, UI tweaks must report <see cref="None"/>.
/// </summary>
public enum BalanceImpact
{
  /// <summary>Does not affect progression. Safe (QoL, localization, UI).</summary>
  None = 0,

  /// <summary>Could affect progression only if deliberately used
  /// (e.g. Unity Explorer, debug console). Safe by itself.</summary>
  Potential = 10,

  /// <summary>Affects progression when triggered by the player
  /// (e.g. a cheat menu the user opens and clicks). Implies "would block".</summary>
  OnUse = 20,

  /// <summary>Affects progression automatically, without player action
  /// (e.g. auto-farm, always-on modifiers). Implies "would block".</summary>
  Passive = 30
}

public static class CheatTypeExtensions
{
  /// <summary>Plain fallback name for logs and contexts without rich text.</summary>
  public static string ToDisplayName(this BalanceImpact balanceImpact) => balanceImpact switch
  {
    BalanceImpact.None      => "None",
    BalanceImpact.Potential => "Potential",
    BalanceImpact.OnUse     => "On use",
    BalanceImpact.Passive   => "Passive",
    _                       => $"Unknown ({(int)balanceImpact})"
  };

  /// <summary>Localizable name for in-game UI.</summary>
  public static string ToDisplayLocalizedName(this BalanceImpact balanceImpact) => balanceImpact switch
  {
    BalanceImpact.None      => "<noparse id=profilemod.modinfo.balance.none>None</noparse>",
    BalanceImpact.Potential => "<noparse id=profilemod.modinfo.balance.potential>Potential</noparse>",
    BalanceImpact.OnUse     => "<noparse id=profilemod.modinfo.balance.onuse>On use</noparse>",
    BalanceImpact.Passive   => "<noparse id=profilemod.modinfo.balance.passive>Passive</noparse>",
    _                       => $"<noparse id=profilemod.modinfo.balance.unknown>Unknown</noparse> ({(int)balanceImpact})"
  };
}