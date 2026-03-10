using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProfileMod.Api;
using ProfileMod.Api.Profile;

namespace ProfileMod.Systems.SaveProfile;

[JsonConverter(typeof(ProfileConverter))]
public abstract class AbstractSaveProfile(Key typeKey)
{
  public Key TypeKey { get; } = typeKey;

  public abstract Profile LoadProfile();
  
  public virtual void WriteTo(JObject jo)
  {
    jo.Add("Type", TypeKey.ToString());
  }

  public static readonly Dictionary<Key, Func<JObject, AbstractSaveProfile>> Types = new();

  internal static void Bootstrap()
  {
    Types[SimpleSaveProfile.Key] = SimpleSaveProfile.Create;
  }
}

public class ProfileConverter : JsonConverter<AbstractSaveProfile>
{
  public override void WriteJson(JsonWriter writer, AbstractSaveProfile value, JsonSerializer serializer)
  {
    JObject jo = new JObject();
    value.WriteTo(jo);
    jo.WriteTo(writer);
  }

  public override AbstractSaveProfile ReadJson(JsonReader reader, Type objectType, AbstractSaveProfile existingValue, bool hasExistingValue, JsonSerializer serializer)
  {
    JObject jo = JObject.Load(reader);
    var keyStr = jo["Type"]?.Value<string>();
        
    if (keyStr != null && AbstractSaveProfile.Types.TryGetValue(Key.FromString(keyStr), out var factory))
    {
      return factory(jo);
    }
    throw new JsonSerializationException($"Unknown profile type: {keyStr}");
  }
}