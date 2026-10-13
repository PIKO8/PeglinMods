using System;
using System.Collections.Generic;
using BepInEx;
using ProfileMod.Internal;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Api.Info;

public abstract class ModInfo(ModInfo.TypeInfo type)
{
  public TypeInfo Type { get; } = type;
  public enum TypeInfo : byte
  {
    Content, Unknown
  }
  
  public string Id { get; internal set; } = null!;
  public string Name { get; internal set; } = null!;
  public Version Version { get; internal set; } = null!;
  public abstract IRefResource<Sprite>? RefIcon { get; }
  
  public abstract ModContentInfo ContentInfo { get; }
  public abstract string Description { get; }

  
  internal void Init(PluginInfo pluginInfo)
  {
    Id = pluginInfo.Metadata.GUID;
    Name = pluginInfo.Metadata.Name;
    Version = pluginInfo.Metadata.Version;
  }
  
  public sealed class Content(
    ModContentInfo contentInfo,
    string description = "",
    string[]? authors = null,
    // string[]? dependencies = null,
    // string[]? optionalDependencies = null,
    // string[]? incompatibleWith = null,
    IModContentInterface? contentInterface = null,
    IRefResource<Sprite>? icon = null
  ) : ModInfo(TypeInfo.Content)
  {
    public override ModContentInfo ContentInfo { get; } = contentInfo;
    public override string Description { get; } = description;
    public override IRefResource<Sprite>? RefIcon => icon;
    public string[] Authors { get; } = authors ?? [];
    // public string[] Dependencies { get; } = dependencies ?? [];
    // public string[] OptionalDependencies { get; } = optionalDependencies ?? [];
    // public string[] IncompatibleWith { get; } = incompatibleWith ?? [];
  
    public IModContentInterface ContentInterface { get; } = contentInterface ?? EmptyContentInterface.Instance;
  }

  public sealed class Unknown(
    string description = "", 
    IRefResource<Sprite>? icon = null
  ) : ModInfo(TypeInfo.Unknown)
  {
    public static ModContentInfo UnknownContentInfo = new(true, true, true, true, true, BalanceImpact.Passive);
    public override ModContentInfo ContentInfo => UnknownContentInfo;
    public override string Description => description;
    public override IRefResource<Sprite>? RefIcon => icon;
  }

}