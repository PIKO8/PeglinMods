using System;
using JetBrains.Annotations;
using ProfileMod.Api.Profile;

namespace ProfileMod;

public class ProfileModApi
{
  #region Public

  public static ProfileModApi Instance { get; } = new();

  public bool IsLoadingProfile { get; private set; }
  [CanBeNull] public Profile CurrentProfile { get; set; }
  public event Action<Profile> OnProfileLoaded;

  #endregion

  #region Internal

  private ProfileModApi()
  {
  }

  internal void LoadProfile(Profile profile)
  {
    IsLoadingProfile = true;
    CurrentProfile = profile;
    try
    {
      OnProfileLoaded?.Invoke(profile);
    }
    catch (Exception e)
    {
      ProfileMod.Logger.LogError(e);
    }
  }
  
  internal static void NewProfile(ProfileCreateHolder profile)
  {
    throw new NotImplementedException();
  }
  
  
  #endregion

}