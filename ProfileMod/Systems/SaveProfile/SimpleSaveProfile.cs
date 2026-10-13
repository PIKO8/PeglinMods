using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProfileMod.Api;
using ProfileMod.Api.Profile;
using ProfileMod.Utils;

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
    jo.Add(nameof(Version), Version.ToString());
    jo.Add(nameof(Profile), new JObject().Apply(Profile.WriteTo));
  }
  public static SimpleSaveProfile? Create(JObject data)
  {
    var version = data[nameof(Version)]?.ToObject<Version>() ?? new Version(1, 0);
    
    var pjo = data[nameof(Profile)]?.ToObject<JObject>();
    if (pjo == null) return null;
    var profile = Profile.ReadFrom(pjo);
    if (profile == null) return null;
    profile.Type = Key.ToString();

    return new SimpleSaveProfile(profile) { Version = version };
  }
}