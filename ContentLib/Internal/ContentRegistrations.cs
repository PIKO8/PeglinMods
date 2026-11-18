using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using ContentLib.Api;
using ProfileMod.Api;
using ProfileMod.Api.Info;

namespace ContentLib.Internal;

internal static class ContentRegistrations
{
  private static readonly Dictionary<string, Registration> Registrations = new();
  private static bool TryGet(string mod, [NotNullWhen(true)] out Registration registration) => Registrations.TryGetValue(mod, out registration);

  public static ModInfo? GetInfoFromModContentId(string mod) => 
    TryGet(mod, out var registration) ? ModsApi.Get(registration.ModGuid) : null;

  internal static void Register(string mod, Registration registration)
  {
    if (!Registrations.TryAdd(mod, registration)) throw new Exception($"Mod {mod} already registered");
  }
}