using System;
using System.Collections.Generic;
using Battle;
using Battle.Enemies;

namespace ContentLib.Api;

[Obsolete]
public class Events
{
  public static readonly Events Instance = new();
  private Events() { }

  internal static readonly List<object> Handlers = new();
  
  internal static T Add<T>(T handler)
  {
    Handlers.Add(handler);
    return handler;
  }

  internal static T Pop<T>() where T : class
  {
    var handler = Handlers[^1];
    Handlers.RemoveAt(Handlers.Count - 1);
    return handler as T;
  }
  
  internal static void Enable()
  {
    Enemy.OnEnemyDestroyed += Add<Enemy.EnemyDestroyed>(enemy => Instance.OnEnemyDestroy.Call(enemy));
    Enemy.OnEnemyKilled += Add<Enemy.EnemyDataEvent>(locKey => Instance.OnEnemyKill.Call(locKey));
    
    BattleController.OnBattleStarted += Add<BattleController.BattleEvent>(() => Instance.OnBattleStart.Call());
    BattleController.OnBattleEnded += Add<BattleController.BattleEvent>(() => Instance.OnBattleEnd.Call());
    BattleController.OnPreRefreshActivated += Add<BattleController.PreRefreshActivated>(() => Instance.OnPreRefresh.Call());
    BattleController.onRefreshPotionActivated += Add<BattleController.RefreshPotionActivated>(() => Instance.OnRefresh.Call());
  }

  internal static void Disable()
  {
    Enemy.OnEnemyDestroyed -= Pop<Enemy.EnemyDestroyed>();
    Enemy.OnEnemyKilled -= Pop<Enemy.EnemyDataEvent>();
    
    BattleController.OnBattleStarted -= Pop<BattleController.BattleEvent>();
    BattleController.OnBattleEnded -= Pop<BattleController.BattleEvent>();
    BattleController.OnPreRefreshActivated -= Pop<BattleController.PreRefreshActivated>();
    BattleController.onRefreshPotionActivated -= Pop<BattleController.RefreshPotionActivated>();
  }
  
  public readonly PriorityEventController<Enemy> OnEnemyDestroy = new();
  public readonly PriorityEventController<string /* locKey */> OnEnemyKill = new();
  
  public readonly PriorityEventController OnBattleStart = new();
  public readonly PriorityEventController OnBattleEnd = new();
  public readonly PriorityEventController OnPreRefresh = new();
  public readonly PriorityEventController OnRefresh = new();
  
  
}