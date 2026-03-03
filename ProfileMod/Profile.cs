using JetBrains.Annotations;
using UnityEngine;

namespace ProfileMod;

interface IReadOnlyProfile
{
  public string Id { get; }
  public Sprite Icon { get; }
  public string Name { get; }
  public string DirectoryPath { get; }
  public bool IsVanilla { get; }
  bool CanUnlockAchievements { get; }
  bool IsAllUnlock { get; }
}

public class Profile : IReadOnlyProfile
{
  public static Profile Vanilla { get; private set; }
  public string Id { get; set; }
  [CanBeNull] public Sprite Icon { get; set; }
  public string Name { get; set; }
  [CanBeNull] public string DirectoryPath { get; set; }
  public bool IsVanilla { get; set; }
  public bool IsAllUnlock { get; set; }
  public bool CanUnlockAchievements { get; set; }

  public static Profile Create(string id, string name)
  {
    return new Profile { Id = id, Name = name, DirectoryPath = id };
  }

  public static Profile GetOrCreateVanilla(Sprite icon)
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
        IsAllUnlock = false,
        CanUnlockAchievements = true,
      };
    }

    return Vanilla;
  }
}