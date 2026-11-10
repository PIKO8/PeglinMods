using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProfileMod.Api;
using ProfileMod.Api.Profile;
using ProfileMod.Utils;

namespace ProfileMod.Systems.SaveProfile;

[JsonConverter(typeof(ProfileConverter))]
public abstract class AbstractSaveProfile(Key typeKey): IJsonWriter<AbstractSaveProfile>
{
  public Key TypeKey { get; } = typeKey;

  public abstract Profile LoadProfile();
  
  public virtual void WriteTo(JObject jo)
  {
    jo.Add("Type", TypeKey.ToString());
  }

  public static AbstractSaveProfile? ReadFrom(JObject jo)
  {
    var keyStr = jo["Type"]?.Value<string>();

    if (keyStr == "empty")
      return null;
    
    if (keyStr != null && Types.TryGetValue(Key.FromString(keyStr), out var factory))
    {
      var profile = factory(jo);
      if (profile == null) ProfileModPlugin.Logger.LogError($"Failed to parse profile type: {keyStr}");
      return profile;
    }
    // throw new JsonSerializationException($"Unknown profile type: {keyStr}");
    ProfileModPlugin.Logger.LogWarning($"Unknown profile type: {keyStr}");
    return null;
  }

  public static readonly Dictionary<Key, Func<JObject, AbstractSaveProfile?>> Types = new();
  
  /// <summary>
  /// Example:
  /// <code>
  /// AbstractSaveProfile.OnBootstrap += (set) => set(SimpleSaveProfile.Key, SimpleSaveProfile.Create);
  /// AbstractSaveProfile.OnBootstrap += (set) => set(Key("example", "foo"), (jo) => /* Custom Parse JSON to Instance */);
  /// </code>
  /// </summary>
  public static event 
    Action< // Default Event Action
      Action< // Event Returned Method "Set"
        Key, // First Parameter
        Func<JObject, AbstractSaveProfile> // Second Parameter
      >>? OnBootstrap; // Event Name
  
  internal static void Bootstrap()
  {
    Types[SimpleSaveProfile.Key] = SimpleSaveProfile.Create;

    OnBootstrap?.Invoke((key, func) =>
    {
      if (Types.ContainsKey(key))
      {
        ProfileModPlugin.Logger.LogWarning($"Overriding profile type {key}");
      }
      Types[key] = func;
    });
    OnBootstrap = null;
  }
}

public class ProfileConverter : JsonConverter<AbstractSaveProfile>
{
  public override void WriteJson(JsonWriter writer, AbstractSaveProfile? value, JsonSerializer serializer)
  {
    JObject jo = new JObject();
    if (value != null) 
      value.WriteTo(jo);
    else jo.Add("Type", "empty");
    jo.WriteTo(writer);
  }

  public override AbstractSaveProfile? ReadJson(JsonReader reader, Type objectType, AbstractSaveProfile? existingValue, bool hasExistingValue, JsonSerializer serializer)
  {
    JObject jo = JObject.Load(reader);
    return AbstractSaveProfile.ReadFrom(jo);
  }
}