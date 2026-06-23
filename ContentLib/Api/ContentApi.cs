using System;
using Battle;
using ContentLib.Custom;
using Relics;

namespace ContentLib.Api;

public static class ContentApi
{
  public static event Action OnMainEnable;
  public static event Action OnGameEnable;
  public static event Action<RelicManager> OnRelicManagerInit;
  public static event Action<BattleController> OnBattleControllerEnable;
  public static event Action<BattleController> OnBattleControllerDisable;
  public static event Action<DeckManager> OnDeckManagerInit;

  public static RelicManager RelicManager { get; private set; }
  public static BattleController BattleController { get; private set; }
  public static DeckManager DeckManager { get; private set; }

  // public static void RegisterContent(this IContentPlugin plugin)
  // {
  //   StaticData.Register(plugin);
  // }


  public static RelicEffect RelicEffectFromInt(int relicEffect, IContentPlugin<ACustomContentObj> plugin)
  {
    return StaticData.RelicEffectFromInt(relicEffect, plugin.ModInfo.Id);
  }

  #region Internal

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

  internal static void InvokeBattleControllerEnable(BattleController controller)
  {
    BattleController = controller;
    OnBattleControllerEnable?.Invoke(controller);
  }

  internal static void InvokeBattleControllerDisable()
  {
    try
    {
      OnBattleControllerDisable?.Invoke(BattleController);
    }
    finally
    {
      BattleController = null;
    }
  }

  internal static void InvokeDeckManagerInit(DeckManager manager)
  {
    DeckManager = manager;
    OnDeckManagerInit?.Invoke(manager);
  }

  #endregion
}