# ContentApi

`ContentLib.Api.ContentApi` exposes Peglin managers and scene lifecycle hooks.

| Event | When it runs |
| --- | --- |
| `OnMainEnable` | Before `PeglinSceneLoader.LoadScene` crosses into the main-menu scene range |
| `OnGameEnable` | Before that loader crosses from the menu range into a game scene |
| `OnRelicManagerInit` | On the first patched `LoadoutManager.Awake`, before its original method runs |
| `OnDeckManagerInit` | After `GameInit.Start`, if it has a deck manager |
| `OnBattleControllerEnable` | After `BattleController.OnEnable` |
| `OnBattleControllerDisable` | After `BattleController.OnDisable`. The API then clears the reference |

The corresponding `RelicManager`, `DeckManager` and `BattleController` references depend on these hooks and can be null at runtime before initialization. `CustomRelicManager` exposes the library's relic manager. Subscribe and unsubscribe with the same delegate.

For combat timing, Peglin exposes `BattleController.OnBattleStarted` and `BattleController.OnBattleEnded`. A scene transition or Unity component enable callback can occur at a different point from either combat event. Use the native events `Enemy.OnEnemyKilled` and `Enemy.OnEnemyDestroyed` for enemy lifecycle hooks, and `BattleController.OnPreRefreshActivated` and `BattleController.onRefreshPotionActivated` for refresh hooks.
