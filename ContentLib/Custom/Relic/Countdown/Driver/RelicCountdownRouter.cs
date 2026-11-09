using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown.Driver;

public sealed class RelicCountdownRouter : RelicCountdownDriver, IRelicCountdownRouter
{
  [OdinSerialize] private readonly RelicCountdownDriver?[] _drivers = new RelicCountdownDriver?[256];

  public RelicCountdownRouter() { }

  public RelicCountdownRouter(params (byte Index, RelicCountdownDriver Driver)[] bindings)
  {
    foreach (var (index, driver) in bindings)
    {
      _drivers[index] = driver;
    }
  }

  public void Bind(byte index, RelicCountdownDriver driver)
  {
    _drivers[index] = driver;
  }

  public void Unbind(byte index)
  {
    _drivers[index] = null;
  }
  
  public RelicCountdownDriver? GetRoute(byte index)
  {
    return _drivers[index];
  }

  public override RelicCountdownUsedOutput Used(in RelicCountdownUsedInput input)
  {
    var driver = _drivers[input.Index];

    if (driver is null || !driver.IsActive)
    {
      return RelicCountdownUsedOutput.Empty;
    }

    return driver.Used(in input);
  }

  public override void Reset(RelicCountdownResetScope scope)
  {
    foreach (var driver in _drivers) driver?.Reset(scope);
  }

  public override string? DisplayText(RelicCountdownDisplayInput input)
  {
    return null;
  }
}