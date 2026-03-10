using ProfileMod.Systems.SaveProfile;

namespace ProfileMod.Api.Profile;

public abstract class ProfileCreateHolder(Key holderType, Profile profile)
{
  public Key HolderType { get; } = holderType;
  protected Profile Profile { get; } = profile;
  public IReadOnlyProfile ReadProfile => Profile;

  public abstract AbstractSaveProfile SaveData();
}

public interface IProfileCopySave
{
  public bool IsCopySave { get; }
}

public class SimpleProfileCreateHolder(Profile profile, bool isCopySave) : ProfileCreateHolder(SimpleSaveProfile.Key, profile), IProfileCopySave
{
  public bool IsCopySave => isCopySave;
  public override AbstractSaveProfile SaveData() => new SimpleSaveProfile(Profile);
}