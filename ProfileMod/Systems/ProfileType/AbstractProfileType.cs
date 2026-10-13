using System;
using ProfileMod.Api.Profile;

namespace ProfileMod.Systems.ProfileType;

public abstract class AbstractProfileType(string id)
{
  public string Id { get; } = id;
  public abstract string ProfileMonoCreateName { get; }
  public abstract Type ProfileMonoCreateType { get; }
  public abstract void OnInfoButtonClicked(IReadOnlyProfile profile);
}