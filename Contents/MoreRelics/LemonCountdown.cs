using ContentLib.Api.Relics.Countdown;
using ContentLib.Api.Relics.Countdown.Driver;
using ContentLib.Api.Relics.Countdown.Formatter;

namespace MoreRelics;

internal sealed class LemonCountdown() : RelicCountdownDecorator(new RelicCountdownRouter(
  (Crits, new LemonRoute()), (Refreshes, new LemonRoute())))
{
  internal const byte Crits = 0;
  internal const byte Refreshes = 1;

  private static readonly RelicCountdownResetScope Cycle = RelicCountdownResetScope.GetOrRegister("morerelics:lemon_cycle");
  private static readonly MultiRouteFormatter Formatter = new("/", Crits, Refreshes);

  public override RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
  {
    Inner.Used(in input);
    var router = (IRelicCountdownRouter)Inner;
    if (router.GetRoute(Crits)!.IsActive || router.GetRoute(Refreshes)!.IsActive)
      return RelicCountdownUsedOutput.Empty;

    Inner.Reset(Cycle);
    return new RelicCountdownUsedOutput(1);
  }

  public override string? DisplayText(RelicCountdownDisplayInput input) => Formatter.Format(Inner, input);

  private sealed class LemonRoute() : RelicCountdownDecorator(new ActivationLimitDriver(
    AlwaysActiveRelicCountdownDriver.Instance, 4, Cycle))
  {
    public override string? DisplayText(RelicCountdownDisplayInput input) => IsActive ? base.DisplayText(input) : "0";
  }
}
