using System;
using System.Collections.Generic;
using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown;

public readonly record struct RelicCountdownDisplayInput(
  byte? Index,
  RelicCountdownDisplayMode Mode
);

public sealed class RelicCountdownDisplayMode
{
  private static readonly Dictionary<string, RelicCountdownDisplayMode> Registry
    = new(StringComparer.Ordinal);
  
  public static readonly RelicCountdownDisplayMode Default = GetOrRegister("Default");
  public static readonly RelicCountdownDisplayMode Remaining = GetOrRegister("Remaining");
  public static readonly RelicCountdownDisplayMode Used = GetOrRegister("Used");
  public static readonly RelicCountdownDisplayMode Limit = GetOrRegister("Limit");
  public static readonly RelicCountdownDisplayMode Fraction = GetOrRegister("Fraction");

  public string Name { get; }

  private RelicCountdownDisplayMode(string name)
  {
    Name = name;
  }
  
  public static RelicCountdownDisplayMode GetOrRegister(string name)
  {
    if (string.IsNullOrEmpty(name))
      throw new ArgumentException("Name must not be null or empty", nameof(name));
    
    if (Registry.TryGetValue(name, out var existing))
      return existing;

    var scope = new RelicCountdownDisplayMode(name);
    Registry[name] = scope;
    return scope;
  }
  
  public override string ToString() => Name;
}

public class RelicCountdownDisplayModeFormatter
  : MinimalBaseFormatter<RelicCountdownDisplayMode>
{
  private static readonly Serializer<string> StringSerializer = Serializer.Get<string>();

  protected override void Read(
    ref RelicCountdownDisplayMode value, IDataReader reader)
  {
    string name = StringSerializer.ReadValue(reader);
    value = RelicCountdownDisplayMode.GetOrRegister(name);
  }

  protected override void Write(
    ref RelicCountdownDisplayMode value, IDataWriter writer)
  {
    StringSerializer.WriteValue(value.Name, writer);
  }
}