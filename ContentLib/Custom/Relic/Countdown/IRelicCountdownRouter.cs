namespace ContentLib.Custom.Relic.Countdown;

public interface IRelicCountdownRouter
{
  RelicCountdownDriver? GetRoute(byte index);
}