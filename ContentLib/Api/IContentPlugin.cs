namespace ContentLib.Api;

public interface IContentPlugin
{
  ACustomContentObj GetObj();
  string GetPluginId();
}