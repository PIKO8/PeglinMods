using System;
using System.Collections.Generic;
using Peglin.OdinSerializer;

namespace ContentLib.Custom.Relic.Countdown;

[Serializable]
public sealed class RelicCountdownResetScope
{
    private static readonly Dictionary<string, RelicCountdownResetScope> Registry
        = new(StringComparer.Ordinal);

    public static readonly RelicCountdownResetScope Battle = GetOrRegister("Battle");
    public static readonly RelicCountdownResetScope Shot   = GetOrRegister("Shot");
    public static readonly RelicCountdownResetScope Run    = GetOrRegister("Run");

    public string Name { get; }

    private RelicCountdownResetScope(string name) => Name = name;

    internal static RelicCountdownResetScope GetOrRegister(string name)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Name must not be null or empty", nameof(name));
        
        if (Registry.TryGetValue(name, out var existing))
            return existing;
        
        var scope = new RelicCountdownResetScope(name);
        Registry[name] = scope;
        return scope;
    }

    public override string ToString() => Name;
}

public class RelicCountdownResetScopeFormatter
    : MinimalBaseFormatter<RelicCountdownResetScope>
{
    private static readonly Serializer<string> StringSerializer = Serializer.Get<string>();

    protected override void Read(
        ref RelicCountdownResetScope value, IDataReader reader)
    {
        string name = StringSerializer.ReadValue(reader);
        value = RelicCountdownResetScope.GetOrRegister(name);
    }

    protected override void Write(
        ref RelicCountdownResetScope value, IDataWriter writer)
    {
        StringSerializer.WriteValue(value.Name, writer);
    }
}