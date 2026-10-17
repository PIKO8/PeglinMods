using System;
using System.Collections.Generic;

namespace ContentLib.Custom;

public static class InternalRegistration
{
  public static readonly Dictionary<string, Registration> Registrations = new();
  internal static void Register(string mod, Registration registration)
  {
    if (!Registrations.TryAdd(mod, registration)) throw new Exception($"Mod {mod} already registered");
  }
}