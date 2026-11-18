using ContentLib.Api.Relics.Countdown.Driver;

namespace ContentLib.Api.Relics.Countdown;

public static class RelicCountdownDrivers
{
  public static RelicCountdownDriver Countdown(int count) => new UsedRelicCountdownDriver(count);

  public static RelicCountdownDriver PerBattle(int usesPerBattle) =>
    new ActivationLimitDriver(
      AlwaysActiveRelicCountdownDriver.Instance,
      usesPerBattle,
      RelicCountdownResetScope.Battle
    );

  public static RelicCountdownDriver PerRun(int usesPerRun) =>
    new ActivationLimitDriver(
      AlwaysActiveRelicCountdownDriver.Instance,
      usesPerRun,
      RelicCountdownResetScope.Run
    );
}