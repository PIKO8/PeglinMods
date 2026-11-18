using ContentLib.Api.Relics;
using Relics;
using GameRelic = Relics.Relic;

namespace ContentLib.Internal;

internal static class RelicEvents
{

  public static void RegisterEvents()
  {
    RelicManager.OnRelicsReset += OnRelicReset;
    RelicManager.OnRelicAdded += OnRelicAdded;
    RelicManager.OnRelicRemoved += OnRelicRemoved;
    RelicManager.OnRelicUsed += OnRelicUsed;
    RelicManager.OnFlashRelic += OnFlashRelic;
    RelicManager.OnRelicEnabled += OnRelicEnabled;
    RelicManager.OnRelicDisabled += OnRelicDisabled;
    RelicManager.OnRelicPaused += OnRelicPaused;
    RelicManager.OnRelicUnpaused += OnRelicUnpaused;
  }

  public static void UnregisterEvents()
  {
    RelicManager.OnRelicsReset -= OnRelicReset;
    RelicManager.OnRelicAdded -= OnRelicAdded;
    RelicManager.OnRelicRemoved -= OnRelicRemoved;
    RelicManager.OnRelicUsed -= OnRelicUsed;
    RelicManager.OnFlashRelic -= OnFlashRelic;
    RelicManager.OnRelicEnabled -= OnRelicEnabled;
    RelicManager.OnRelicDisabled -= OnRelicDisabled;
    RelicManager.OnRelicPaused -= OnRelicPaused;
    RelicManager.OnRelicUnpaused -= OnRelicUnpaused;
  }

  private static void OnRelicReset(GameRelic relic)
  {
    if (relic is ModRelic modRelic) modRelic.Custom.OnReset();
  } 
  private static void OnRelicAdded(GameRelic relic)
  {
    if (relic is ModRelic modRelic)
    {
      CustomRelicManager.Instance.OnAddRelic(modRelic);
      modRelic.Custom.OnAdded();
    }
  }

  private static void OnRelicRemoved(GameRelic relic)
  {
    
    if (relic is ModRelic modRelic)
    {
      CustomRelicManager.Instance.OnRemoveRelic(modRelic);
      modRelic.Custom.OnRemoved();
    }
  }

  private static void OnRelicUsed(GameRelic relic)
  {
    if (relic is ModRelic modRelic) modRelic.Custom.OnUsed();
  }

  private static void OnFlashRelic(GameRelic relic)
  {
    if (relic is ModRelic modRelic) modRelic.Custom.OnFlash();
  }

  private static void OnRelicEnabled(GameRelic relic)
  {
    if (relic is ModRelic modRelic) modRelic.Custom.OnEnabled();
  }

  private static void OnRelicDisabled(GameRelic relic)
  {
    if (relic is ModRelic modRelic) modRelic.Custom.OnDisabled();
  }

  private static void OnRelicPaused(GameRelic relic)
  {
    if (relic is ModRelic modRelic) modRelic.Custom.OnPaused();
  }

  private static void OnRelicUnpaused(GameRelic relic)
  {
    if (relic is ModRelic modRelic) modRelic.Custom.OnUnpaused();
  }
  
}