using JetBrains.Annotations;
using UnityEngine;

namespace ProfileMod.Api.Profile;

public class Profile : IReadOnlyProfile
{
  public static Profile Vanilla { get; private set; }
  public string Id { get; set; }
  [CanBeNull] public Sprite Icon { get; set; }
  public string Name { get; set; }
  [CanBeNull] public string DirectoryPath { get; set; }
  public bool IsVanilla { get; set; }
  public bool CanUnlockAchievements { get; set; }

  public static Profile Create(string id, string name)
  {
    return new Profile { Id = id, Name = name, DirectoryPath = id };
  }

  public static Profile GetOrCreateVanilla(Sprite icon = null)
  {
    if (Vanilla == null)
    {
      Vanilla = new Profile
      {
        Id = "peglin:vanilla",
        Icon = icon,
        Name = "Vanilla",
        DirectoryPath = null,
        IsVanilla = true,
        CanUnlockAchievements = true,
      };
    }

    return Vanilla;
  }
}

