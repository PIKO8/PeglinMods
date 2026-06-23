using ContentLib.Custom;
using ProfileMod.Api.Info;

namespace ContentLib.Api;

public interface IContentPlugin<out T> : IModInfoHolder where T : ACustomContentObj
{
  T Content { get; }
}