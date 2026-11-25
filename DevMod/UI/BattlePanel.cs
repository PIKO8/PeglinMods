using System;
using System.Linq;
using Battle;
using Battle.Enemies;
using Battle.StatusEffects;
using ContentLib.Api;
using DevMod.Helpers;
using UnityEngine;

namespace DevMod.UI;

internal sealed class BattlePanel
{
  private enum Target
  {
    Player,
    Enemy,
    AllEnemies
  }

  private static readonly string[] TargetOptions = ["Player", "One enemy", "All enemies"];
  private static readonly string[] SourceOptions = ["Player", "Enemy"];

  private BattleController? _battle;
  private Enemy? _enemy;
  private Target _target;
  private StatusEffectSource _source = StatusEffectSource.PLAYER;
  private StatusEffectType _effect;
  private string _search = "";
  private string _intensity = "1";
  private Vector2 _enemyScroll;
  private Vector2 _effectScroll;
  private GUIStyle? _choiceStyle;

  internal void Draw(Action<Func<string>> queue)
  {
    if (_battle != ContentApi.BattleController)
    {
      _battle = ContentApi.BattleController;
      _enemy = null;
    }

    var battle = BattleTools.ReadyBattle;
    if (battle == null)
    {
      GUILayout.Label("Status tools are available in battle while aiming the next shot.");
      GUILayout.FlexibleSpace();
      return;
    }

    var enemies = BattleTools.LivingEnemies(battle);
    _choiceStyle ??= new GUIStyle(GUI.skin.button)
    {
      alignment = TextAnchor.MiddleLeft,
      wordWrap = true
    };
    GUILayout.BeginHorizontal();
    GUILayout.BeginVertical(GUILayout.Width(174));

    GUILayout.Label("Target");
    var target = (Target)GUILayout.SelectionGrid((int)_target, TargetOptions, 1);
    if (target != _target)
    {
      _target = target;
      _effectScroll = Vector2.zero;
    }

    if (_target == Target.Enemy)
    {
      _enemyScroll = GUILayout.BeginScrollView(_enemyScroll, GUILayout.ExpandHeight(true));
      for (int i = 0; i < enemies.Length; i++)
      {
        var enemy = enemies[i];
        if (GUILayout.Toggle(_enemy == enemy, $"{i + 1}. {BattleTools.EnemyName(enemy)}", _choiceStyle,
              GUILayout.MinHeight(24)))
          _enemy = enemy;
      }
      GUILayout.EndScrollView();
    }
    else
    {
      if (_target == Target.AllEnemies)
        GUILayout.Label($"{enemies.Length} living enemies");
      GUILayout.FlexibleSpace();
    }

    GUILayout.Label("Effect source");
    _source = (StatusEffectSource)GUILayout.Toolbar((int)_source, SourceOptions);
    GUILayout.EndVertical();
    GUILayout.Space(12);

    GUILayout.BeginVertical();
    GUILayout.BeginHorizontal();
    GUILayout.Label("Find status", GUILayout.Width(76));
    string search = GUILayout.TextField(_search, 120);
    if (search != _search)
    {
      _search = search;
      _effectScroll = Vector2.zero;
    }
    GUILayout.EndHorizontal();

    bool forPlayer = _target == Target.Player;
    var effects = BattleTools.Effects(battle, forPlayer).Where(effect => effect.Matches(_search.Trim())).ToArray();
    BattleTools.StatusChoice? selected = null;
    _effectScroll = GUILayout.BeginScrollView(_effectScroll, GUILayout.ExpandHeight(true));
    foreach (var choice in effects)
    {
      if (GUILayout.Toggle(_effect == choice.Type, $"{choice.Name}\n{choice.Detail}", _choiceStyle,
            GUILayout.MinHeight(36)))
        _effect = choice.Type;
      if (_effect == choice.Type)
        selected = choice;
    }
    if (effects.Length == 0)
      GUILayout.Label("No matching statuses.");
    GUILayout.EndScrollView();

    GUILayout.BeginHorizontal();
    GUILayout.Label("Intensity", GUILayout.Width(58));
    _intensity = GUILayout.TextField(_intensity, 10, GUILayout.Width(82));
    bool validIntensity = int.TryParse(_intensity, out int intensity) && intensity > 0;
    bool hasTarget = forPlayer || (_target == Target.AllEnemies ? enemies.Length > 0 : Array.IndexOf(enemies, _enemy) >= 0);
    using (new GUIEnabledScope(validIntensity && selected != null && hasTarget))
    {
      if (GUILayout.Button("Apply status", GUILayout.ExpandWidth(true)))
      {
        var choice = selected!;
        var source = _source;
        var allEnemies = _target == Target.AllEnemies;
        var enemy = _enemy;
        queue(() => BattleTools.Apply(battle, choice, intensity, source, forPlayer, allEnemies, enemy));
      }
    }
    GUILayout.EndHorizontal();
    GUILayout.Label(validIntensity ? "Normal status rules and immunities apply." : "Enter a positive whole number.");
    GUILayout.EndVertical();
    GUILayout.EndHorizontal();
  }
}
