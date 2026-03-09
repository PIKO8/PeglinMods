namespace ProfileMod.Api;

public class EmptyContentInterface : IModContentInterface
{
  public static readonly EmptyContentInterface Instance = new();
  private EmptyContentInterface() {}
  
}