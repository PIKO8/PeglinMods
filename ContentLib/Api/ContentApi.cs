using System;
using ContentLib.Custom;
using Relics;

namespace ContentLib.Api;

public static class ContentApi
{
  public static event Action OnMainEnable;
  public static event Action OnGameEnable;
  public static event ContentDelegates.RelicManagerInit OnRelicManagerInit;
  
  
  public static RelicManager RelicManager { get; private set; }
  
  public static void RegisterContent(this IContentPlugin plugin)
  {
    StaticData.Register(plugin);
  }
  

  public static RelicEffect RelicEffectFromInt(int relicEffect, IContentPlugin plugin)
  {
    return StaticData.RelicEffectFromInt(relicEffect, plugin.GetPluginId());
  }

  internal static void InvokeMainEnable()
  {
    OnMainEnable?.Invoke();
  }

  internal static void InvokeGameEnable()
  {
    OnGameEnable?.Invoke();
  }

  internal static void InvokeRelicManagerInit(RelicManager manager)
  {
    RelicManager = manager;
    try
    {
      OnRelicManagerInit?.Invoke(manager);
    }
    catch (Exception e)
    {
      ContentLib.Logger.LogError("Error initializing relic manager in ContentLib");
      ContentLib.Logger.LogError(e);
    }
  }
  
}

public static class ContentDelegates
{
  public delegate void RelicManagerInit(RelicManager manager);
}