using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Battle;
using Battle.PegBehaviour;
using ContentLib.Api;
using DevMod;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using JetBrains.Annotations;
using UnityEngine;

namespace TestLibMod.Relic;

public class TestRelicManager : MonoBehaviour
{
  public static TestRelicManager Instance { get; private set; }


  #region Inits

  public void Awake()
  {
    if (Instance != null) throw new Exception("TestRelicManager already exists");
    Instance = this;
  }


  public void Start()
  {
    ContentApi.OnGameEnable += GameStart;
    ContentApi.OnMainEnable += GameEnd;
    ContentApi.OnBattleControllerEnable += InitBattleController;
    LightingReflectionInit();
  }

  public void OnDisable()
  {
    ContentApi.OnGameEnable -= GameStart;
    ContentApi.OnMainEnable -= GameEnd;
    ContentApi.OnBattleControllerEnable -= InitBattleController;
  }

  public void GameStart()
  {
    Peg.OnPegActivated += OnPegActivated;
  }

  public void GameEnd()
  {
    Peg.OnPegActivated -= OnPegActivated;
  }

  #endregion

  private void OnPegActivated(Peg.PegType pegType, Peg peg)
  {
    if (DevModMono.IsTooltipDebug)
    {
      TestLibMod.Logger.LogInfo($"PegType: {pegType}, Peg.SlimeType: {peg.slimeType}");
    }

    bool isEnable = !peg.IsDisabled();
    if (isEnable && ContentApi.RelicManager.AttemptUseRelic(TestRelicEffect.LightningOnHit))
    {
      LightningOnHit(peg);
    }

    ExecuteSlimeUpDamage(pegType, peg);
  }


  #region SlimeUpDamage

  private readonly List<Peg> _lockedPegs = new(); // Softlock protection

  private delegate IEnumerator MultihitRoutineDelegate(Peg.PegType pegType, Peg peg, int multihitLevel);

  private static MultihitRoutineDelegate _multihitRoutine;

  private static void InitBattleController(BattleController battleController)
  {
    Type battleControllerType = typeof(BattleController);

    MethodInfo method = battleControllerType.GetMethod(
      "MultihitRoutine",
      BindingFlags.NonPublic | BindingFlags.Instance,
      null,
      new[] { typeof(Peg.PegType), typeof(Peg), typeof(int) },
      null
    );

    if (method != null)
    {
      // Создаём делегат, привязанный к конкретному экземпляру
      _multihitRoutine = (MultihitRoutineDelegate)Delegate.CreateDelegate(
        typeof(MultihitRoutineDelegate),
        battleController,
        method
      );
    }
    else
    {
      Debug.LogError("Метод MultihitRoutine не найден!");
    }
  }

  private void ExecuteSlimeUpDamage(Peg.PegType pegType, Peg peg)
  {
    if (ContentApi.RelicManager.RelicEffectActive(TestRelicEffect.SlimeUpDamage) &&
        !_lockedPegs.Contains(peg) &&
        (TestRelicEffect.SlimeUpDamage.Data.SlimeTypes.Contains(peg.slimeType) || pegType == Peg.PegType.SLIME_ONLY))
    {
      ContentApi.RelicManager.AttemptUseRelic(TestRelicEffect.SlimeUpDamage); // Used highlight

      _lockedPegs.Add(peg);

      if (_multihitRoutine != null)
      {
        StartCoroutine(WrapMultihitRoutine(pegType, peg, TestRelicEffect.SlimeUpDamage.Data.Mult - 1));
      }
      else
      {
        Debug.LogError("MultihitRoutine не найден!");
      }

      // _lockedPegs.Add(peg); // Add to softlock protection
      // for (int i = 1; i < TestRelicEffect.SlimeUpDamage.Data.Mult; i++) peg.PegActivated(true, false);
      // _lockedPegs.Remove(peg); // Remove from softlock protection
      // Peg.OnPegMultihit(pegType, peg, TestRelicEffect.SlimeUpDamage.Data.Mult - 1);
    }
  }

  private IEnumerator WrapMultihitRoutine(Peg.PegType pegType, Peg peg, int multihitLevel)
  {
    yield return ContentApi.BattleController.StartCoroutine(_multihitRoutine(pegType, peg, multihitLevel));

    // Теперь можно безопасно удалить
    _lockedPegs.Remove(peg);
  }

  #endregion

  #region Lightning

  // private readonly ConditionalWeakTable<Peg, LineRenderer> _lightningLineRendererTable = new();
  //
  // [NotNull]
  // private LineRenderer GetLightningOrCreate(Peg peg)
  // {
  //   if (!_lightningLineRendererTable.TryGetValue(peg, out var lineRenderer))
  //   {
  //     GameObject gameObject = Instantiate(
  //       ContentApi.RelicManager.lightningSlimeLineRendererObject,
  //       Vector3.zero,
  //       Quaternion.identity
  //     );
  //     gameObject.transform.parent = base.transform;
  //     lineRenderer = gameObject.GetComponent<LineRenderer>();
  //
  //     _lightningLineRendererTable.Add(peg, lineRenderer);
  //   }
  //
  //   return lineRenderer;
  // }
  //
  // private void DisableLightning(Peg peg)
  // {
  //   if (_lightningLineRendererTable.TryGetValue(peg, out var lineRenderer))
  //   {
  //     lineRenderer.enabled = false;
  //   }
  // }
  //
  //
  // private static TestEffectData.LightningOnHitData _lightningOnHitData { get; } = TestRelicEffect.LightningOnHit.Data;
  //
  // private void LightningOnHit(Peg peg)
  // {
  //   var lineRenderer = GetLightningOrCreate(peg);
  //   lineRenderer.enabled = true;
  //
  //   List<Peg> hitPegs = new List<Peg>();
  //   List<Vector3> positions = new List<Vector3>();
  //
  //   Peg currentPeg = peg;
  //   hitPegs.Add(currentPeg);
  //
  //   for (int i = 0; i < _lightningOnHitData.CountZip; i++)
  //   {
  //     // Ищем ближайший пег в радиусе
  //     Collider2D[] colliders = Physics2D.OverlapCircleAll(currentPeg.GetCenterOfPeg(), _lightningOnHitData.Radius);
  //     float minDistance = float.PositiveInfinity;
  //     Peg nextPeg = null;
  //
  //     foreach (var collider in colliders)
  //     {
  //       if (collider.TryGetComponent<Peg>(out var potentialPeg) &&
  //           !hitPegs.Contains(potentialPeg) &&
  //           (!(potentialPeg is LongPeg) || !(potentialPeg as LongPeg).hit))
  //       {
  //         PegGridObscurer obscurer = potentialPeg.GetComponentInParent<PegGridObscurer>();
  //         if ((obscurer == null || obscurer.isRevealed) &&
  //             potentialPeg != peg &&
  //             !potentialPeg.IsDisabled() &&
  //             (!potentialPeg.IsDelayedDeath() || !potentialPeg.IsWaitingForDeath()))
  //         {
  //           float distance = Vector2.Distance(potentialPeg.GetCenterOfPeg(), currentPeg.GetCenterOfPeg());
  //           if (distance < minDistance)
  //           {
  //             nextPeg = potentialPeg;
  //             minDistance = distance;
  //           }
  //         }
  //       }
  //     }
  //
  //     if (nextPeg == null)
  //       break;
  //
  //     // Активируем найденный пег
  //     nextPeg.PegActivated(true, false);
  //
  //     // Добавляем точки для линии
  //     positions.Add(currentPeg.GetCenterOfPeg());
  //     positions.Add(nextPeg.GetCenterOfPeg());
  //
  //     hitPegs.Add(nextPeg);
  //     currentPeg = nextPeg;
  //   }
  //
  //   if (positions.Count > 0)
  //   {
  //     lineRenderer.positionCount = positions.Count;
  //     lineRenderer.SetPositions(positions.ToArray());
  //
  //     // Анимация исчезновения линии
  //     lineRenderer.material.DOKill(false);
  //     TweenerCore<Color, Color, ColorOptions> tween = lineRenderer.material.DOFade(0f, _lightningOnHitData.Duration)
  //       .From(1f, true, false);
  //     tween.onComplete = () => DisableLightning(peg);
  //   }
  //   else
  //   {
  //     DisableLightning(peg);
  //   }
  // }

  #endregion

  #region Lightning New

  public MethodInfo pegMethodActivateLightningSlime;

  public void LightingReflectionInit()
  {
    Type type = typeof(Peg);
    pegMethodActivateLightningSlime = type.GetMethod("ActivateLightningSlime",
      System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
  }

  public void LightningOnHit(Peg peg)
  {
    IEnumerator enumerator = pegMethodActivateLightningSlime.Invoke(peg, null) as IEnumerator;
    peg.StartCoroutine(enumerator);
  }

  #endregion
}