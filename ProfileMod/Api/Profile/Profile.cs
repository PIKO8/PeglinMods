using JetBrains.Annotations;
using Newtonsoft.Json.Linq;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Api.Profile;

public class Profile : IReadOnlyProfile, IJsonWriter<Profile>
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

  public void WriteTo(JObject jo)
  {
    jo[nameof(Id)] = Id;
    jo[nameof(Name)] = Name;
    jo[nameof(CanUnlockAchievements)] = CanUnlockAchievements;
  }

  public static Profile? ReadFrom(JObject jo)
  {
    if (jo[nameof(Id)] is not JValue jId) return null;
    var id = jId.ToObject<string>();
    if (id == null || jo[nameof(Name)] is not JValue jName) return null;
    var name = jName.ToObject<string>();
    if (name == null || jo[nameof(CanUnlockAchievements)] is not JValue jCanUnlockAchievements) return null;
    var canUnlockAchievements = jCanUnlockAchievements.ToObject<bool>();
    var profile = Create(id, name);
    profile.CanUnlockAchievements = canUnlockAchievements;
    return profile;
  }
}

