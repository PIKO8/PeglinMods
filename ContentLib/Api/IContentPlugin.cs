using ContentLib.Custom;
using ProfileMod.Api.Info;

namespace ContentLib.Api;

public interface IContentPlugin : IModInfoHolder
{
  Registration Registration { get; }

  void ContentRegister();
}