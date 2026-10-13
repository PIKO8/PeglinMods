using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Api.Profile;

public interface IReadOnlyProfile
{
  public string? Type { get; }
  public string Id { get; }
  public IRefResource<Sprite>? RefIcon { get; }
  public string Name { get; }
  public string? DirectoryPath { get; }
  public bool IsVanilla { get; }
  bool CanUnlockAchievements { get; }
}