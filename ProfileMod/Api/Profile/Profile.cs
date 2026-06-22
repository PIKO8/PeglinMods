using JetBrains.Annotations;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Api.Profile;

public class Profile : IReadOnlyProfile
{
  public static Profile? Vanilla { get; private set; }
  public string Id { get; set; } = null!;
  public IRefResource<Sprite>? RefIcon { get; set; }
  public string Name { get; set; } = null!;
  public string? DirectoryPath { get; set; }
  public bool IsVanilla { get; set; }
  public bool CanUnlockAchievements { get; set; }

  public static Profile Create(string id, string name)
  {
    return new Profile { Id = id, Name = name, DirectoryPath = id };
  }

  public static Profile GetOrCreateVanilla(IRefResource<Sprite>? icon = null)
  {
    return Vanilla ??= new Profile
    {
      Id = "peglin:vanilla",
      RefIcon = icon,
      Name = "Vanilla",
      DirectoryPath = null,
      IsVanilla = true,
      CanUnlockAchievements = true,
    };
  }
}

