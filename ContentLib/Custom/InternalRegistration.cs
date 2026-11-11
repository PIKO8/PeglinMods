using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using ProfileMod.Api;
using ProfileMod.Api.Info;

namespace ContentLib.Custom;

public static class InternalRegistration
{
  public static readonly Dictionary<string, Registration> Registrations = new();
  public static Registration? Get(string mod) => Registrations.GetValueOrDefault(mod);
  public static bool TryGet(string mod, [NotNullWhen(true)] out Registration registration) => Registrations.TryGetValue(mod, out registration);

  public static ModInfo? GetInfoFromModContentId(string mod) => 
    TryGet(mod, out var registration) ? ModsApi.Instance.ModsById.GetValueOrDefault(registration.ModGuid) : null;

  internal static void Register(string mod, Registration registration)
  {
    if (!Registrations.TryAdd(mod, registration)) throw new Exception($"Mod {mod} already registered");
  }
}