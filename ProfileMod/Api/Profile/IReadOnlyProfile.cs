using UnityEngine;

namespace ProfileMod.Api.Profile;

public interface IReadOnlyProfile
{
  public string Id { get; }
  public Sprite Icon { get; }
  public string Name { get; }
  public string DirectoryPath { get; }
  public bool IsVanilla { get; }
  bool CanUnlockAchievements { get; }
}