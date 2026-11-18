using System.Collections.Generic;
using global::Relics;
using UnityEngine;

namespace ContentLib.Api.Relics;

public class ModRelic : global::Relics.Relic
{
  public CustomRelic Custom { get; private set; } = null!;

  internal static ModRelic Create(CustomRelic custom)
  {
    if (custom.ModRelic is not null) throw new System.Exception("ModRelic already created");
    var instance = ScriptableObject.CreateInstance<ModRelic>();
    instance.Custom = custom;
    
    instance.locKey = custom.LocKeyRaw;
    instance.sprite = custom.GetIcon();
    instance.effect = custom.Type;
    instance.globalRarity = custom.GetGlobalRarity();
    
    instance.englishDisplayName = custom.GetEnglishName() ?? custom.Id;
    instance.englishDescription = custom.GetEnglishDescription() ?? "";
    instance.englishLockedDescription = custom.GetEnglishLockedInfo() ?? "";
    return instance;
  }
  
  public override bool Equals(object? obj) => obj is ModRelic relic && ReferenceEquals(this.Custom, relic.Custom);

  // ReSharper disable once NonReadonlyMemberInGetHashCode
  public override int GetHashCode() => Custom is null 
    ? throw new System.Exception("ModRelic not created") 
    // ReSharper disable once NonReadonlyMemberInGetHashCode
    : Custom.GetHashCode();

  public override string ToString() => $"ModRelic({Custom})";
}