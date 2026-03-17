namespace ProfileMod.Api.Info;

public class ModInfo(
  // string modId,
  // string modName,
  ModContentInfo contentInfo,
  // string version,
  string description = "",
  string[] authors = null,
  string[] dependencies = null,
  string[] optionalDependencies = null,
  string[] incompatibleWith = null,
  IModContentInterface contentInterface = null
)
{
  
  // public string ModId { get; } = modId;
  // public string ModName { get; } = modName;
  public ModContentInfo ContentInfo { get; } = contentInfo;
  // public string Version { get; } = version;
  public string Description { get; } = description;
  public string[] Authors { get; } = authors ?? [];
  public string[] Dependencies { get; } = dependencies ?? [];
  public string[] OptionalDependencies { get; } = optionalDependencies ?? [];
  public string[] IncompatibleWith { get; } = incompatibleWith ?? [];
  
  public IModContentInterface ContentInterface { get; } = contentInterface ?? EmptyContentInterface.Instance;
}