namespace ProfileMod.Api.Profile;

public class ProfileCreateHolder(string id, Profile profile)
{
  public string Id { get; } = id;
  public Profile Profile { get; } = profile;
}

public interface IProfileCopySave
{
  public bool IsCopySave { get; }
}

public class SimpleProfileCreateHolder(string id, Profile profile, bool isCopySave) : ProfileCreateHolder(id, profile), IProfileCopySave
{
  public bool IsCopySave => isCopySave;
}