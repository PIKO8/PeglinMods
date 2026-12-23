using ProfileMod.Api.Profile;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static ProfileMod.UI.Ui;

namespace ProfileMod.Component;

public class ProfileEntry : MonoBehaviour
{
  public IReadOnlyProfile Profile { get; private set; } = null!;
  private Graphic _background = null!;
  private Graphic _accent = null!;

  internal static string Caption(IReadOnlyProfile profile) =>
    profile.IsVanilla ? Loc("panel.vanillaprofilename", "Default save") : profile.Name;

  internal void Init(RectTransform row, IReadOnlyProfile profile, UnityAction select)
  {
    Profile = profile;
    var button = Click(row, Tile);
    button.onClick.AddListener(select);
    _background = button.targetGraphic;
    _accent = Round(Box(row, "Selection", 8, 15, 5, 40), Leaf, radius: 3);
    if (profile.RefIcon != null)
      Icon(Box(row, "Icon", 24, 19, 32, 32), profile.RefIcon);
    else
    {
      var peg = Center(Box(row, "Symbol", 24, 19, 32, 32), "Peg", 16, 16);
      Round(peg, Muted, radius: 8);
      Round(Box(peg, "Glint", 3, 3, 5, 5), Color.white, radius: 3);
    }
    Local(Label(Fill(row, "Name", 76, 0, 14), Caption(profile), 30));
    Highlight(false);
  }

  internal void Highlight(bool selected)
  {
    _accent.enabled = selected;
    if (selected && isActiveAndEnabled)
    {
      _accent.canvasRenderer.SetAlpha(0);
      _accent.CrossFadeAlpha(1, .14f, true);
    }
    _background.color = selected ? Active : Tile;
  }
}
