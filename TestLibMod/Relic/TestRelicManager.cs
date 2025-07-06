using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Battle.PegBehaviour;
using ContentLib.Api;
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
    Instance = this;
  }

  public void Start()
  {
    ContentApi.OnGameEnable += GameStart;
    ContentApi.OnMainEnable += GameEnd;
  }

  public void OnDisable()
  {
    ContentApi.OnGameEnable -= GameStart;
    ContentApi.OnMainEnable -= GameEnd;
  }

  public void GameStart()
  {
    Peg.OnPegHit += OnPegHit;
  }

  public void GameEnd()
  {
    Peg.OnPegHit -= OnPegHit;
  }

  #endregion


  private readonly ConditionalWeakTable<Peg, LineRenderer> _lightningLineRendererTable = new();

  [NotNull]
  private LineRenderer GetLightningOrCreate(Peg peg)
  {
    if (!_lightningLineRendererTable.TryGetValue(peg, out var lineRenderer))
    {
      GameObject gameObject = Instantiate(
        ContentApi.RelicManager.lightningSlimeLineRendererObject,
        Vector3.zero,
        Quaternion.identity
      );
      gameObject.transform.parent = base.transform;
      lineRenderer = gameObject.GetComponent<LineRenderer>();

      _lightningLineRendererTable.Add(peg, lineRenderer);
    }

    return lineRenderer;
  }

  private void DisableLightning(Peg peg)
  {
    if (_lightningLineRendererTable.TryGetValue(peg, out var lineRenderer))
    {
      lineRenderer.enabled = false;
    }
  }

  private void OnPegHit(Peg.PegType pegType, Peg peg)
  {
    if (ContentApi.RelicManager.AttemptUseRelic(TestRelicEffect.LightningOnHit))
    {
      LightningOnHit(peg);
    }
  }

  private static TestEffectData.LightningOnHitData _lightningOnHitData { get; } = TestRelicEffect.LightningOnHit.Data;

  private void LightningOnHit(Peg peg)
  {
    var lineRenderer = GetLightningOrCreate(peg);
    lineRenderer.enabled = true;

    List<Peg> hitPegs = new List<Peg>();
    List<Vector3> positions = new List<Vector3>();

    Peg currentPeg = peg;
    hitPegs.Add(currentPeg);

    for (int i = 0; i < _lightningOnHitData.CountZip; i++)
    {
      // Ищем ближайший пег в радиусе
      Collider2D[] colliders = Physics2D.OverlapCircleAll(currentPeg.GetCenterOfPeg(), _lightningOnHitData.Radius);
      float minDistance = float.PositiveInfinity;
      Peg nextPeg = null;

      foreach (var collider in colliders)
      {
        if (collider.TryGetComponent<Peg>(out var potentialPeg) &&
            !hitPegs.Contains(potentialPeg) &&
            (!(potentialPeg is LongPeg) || !(potentialPeg as LongPeg).hit))
        {
          PegGridObscurer obscurer = potentialPeg.GetComponentInParent<PegGridObscurer>();
          if ((obscurer == null || obscurer.isRevealed) &&
              potentialPeg != peg &&
              !potentialPeg.IsDisabled() &&
              (!potentialPeg.IsDelayedDeath() || !potentialPeg.IsWaitingForDeath()))
          {
            float distance = Vector2.Distance(potentialPeg.GetCenterOfPeg(), currentPeg.GetCenterOfPeg());
            if (distance < minDistance)
            {
              nextPeg = potentialPeg;
              minDistance = distance;
            }
          }
        }
      }

      if (nextPeg == null)
        break;

      // Активируем найденный пег
      nextPeg.PegActivated(true, false);

      // Добавляем точки для линии
      positions.Add(currentPeg.GetCenterOfPeg());
      positions.Add(nextPeg.GetCenterOfPeg());

      hitPegs.Add(nextPeg);
      currentPeg = nextPeg;
    }

    if (positions.Count > 0)
    {
      lineRenderer.positionCount = positions.Count;
      lineRenderer.SetPositions(positions.ToArray());

      // Анимация исчезновения линии
      lineRenderer.material.DOKill(false);
      TweenerCore<Color, Color, ColorOptions> tween = lineRenderer.material.DOFade(0f, _lightningOnHitData.Duration)
        .From(1f, true, false);
      tween.onComplete = () => DisableLightning(peg);
    }
    else
    {
      DisableLightning(peg);
    }
  }
}