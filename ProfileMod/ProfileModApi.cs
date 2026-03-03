using System;
using JetBrains.Annotations;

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
    try
    {
      OnProfileLoaded?.Invoke(profile);
    }
    catch (Exception e)
    {
      ProfileMod.Logger.LogError(e);
    }

    CurrentProfile = profile;
    IsLoadingProfile = true;
  }

  #endregion
}