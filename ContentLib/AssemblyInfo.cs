using ContentLib.Api.Relics.Countdown;
using ContentLib.Api.Relics.Countdown.Driver;
using Peglin.OdinSerializer;
[assembly: RegisterFormatter(typeof(RelicCountdownResetScopeFormatter))]
[assembly: RegisterFormatter(typeof(RelicCountdownDisplayModeFormatter))]
[assembly: RegisterFormatter(typeof(AlwaysActiveRelicCountdownDriverFormatter))]
[assembly: RegisterFormatter(typeof(EmptyRelicCountdownDriverFormatter))]

// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices
{
  using System.ComponentModel;
  [EditorBrowsable(EditorBrowsableState.Never)]
  internal static class IsExternalInit { }
}