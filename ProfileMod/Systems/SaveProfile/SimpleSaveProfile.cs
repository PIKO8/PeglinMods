using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProfileMod.Api;
using ProfileMod.Api.Profile;

namespace ProfileMod.Systems.SaveProfile;

public class SimpleSaveProfile(Profile profile) : AbstractSaveProfile(Key)
{
  public static readonly Key Key = new Key("profilemod", "simple");
    
  public Profile Profile { get; } = profile;
  public Version Version { get; private set; } = new(1, 0);
  
  public override Profile LoadProfile() => Profile;
  public override void WriteTo(JObject jo)
  {
    base.WriteTo(jo);
    jo.Add("Version", Version.ToString());
    jo.Add("Profile", new JObject
    {
      ["Id"] = Profile.Id,
      ["Name"] = Profile.Name,
      ["CanUnlockAchievements"] = Profile.CanUnlockAchievements
    });
  }
  public static SimpleSaveProfile Create(JObject data)
  {
    var version = data["Version"]?.ToObject<Version>() ?? new Version(1, 0);
    
    var pData = data["Profile"];
    var profile = Profile.Create(
      pData["Id"]?.Value<string>() ?? throw new JsonSerializationException("Profile id is null"), 
      pData["Name"]?.Value<string>() ?? throw new JsonSerializationException("Profile name is null")
    );
    profile.CanUnlockAchievements = pData["CanUnlockAchievements"]?.Value<bool>() ?? false;

    return new SimpleSaveProfile(profile) { Version = version };
  }
}