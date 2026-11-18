namespace ContentLib.Api.Relics.Countdown;

public interface IRelicCountdownRouter
{
  RelicCountdownDriver? GetRoute(byte index);
}