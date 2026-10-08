namespace ProfileMod.Api.Info;

public class EmptyContentInterface : IModContentInterface
{
  public static readonly EmptyContentInterface Instance = new();
  private EmptyContentInterface() {}
  
}