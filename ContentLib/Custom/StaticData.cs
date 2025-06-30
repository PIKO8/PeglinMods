using System.Collections.Generic;
using ContentLib.Api;

namespace ContentLib.Custom;

internal static class StaticData
{
  private static Dictionary<string, ACustomContentObj> _contents = new();

  internal static void Register(IContentPlugin plugin)
  {
    _contents.Add(plugin.GetPluginId(), plugin.GetObj());
  }
  
}