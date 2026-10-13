using System;
using ProfileMod.Api.Profile;
using ProfileMod.Component.Modal;
using ProfileMod.Systems.ProfileCreateType;

namespace ProfileMod.Systems.ProfileType;

public class SimpleProfileType : AbstractProfileType
{
  public static readonly SimpleProfileType Instance = new();
  private SimpleProfileType() : base("profilemod:simple") {}
  public override Type ProfileMonoCreateType { get; } = typeof(SimpleProfileCreateType);
  public override string ProfileMonoCreateName => "Simple";

  public override void OnInfoButtonClicked(IReadOnlyProfile profile)
  {
    ModalManager.Instance
      .BuilderDone()
      .Heading(profile.Name)
      
      .OnDone(() =>
      {
        ModalManager.Instance.Hide();
      })
      .Show();
  }
}