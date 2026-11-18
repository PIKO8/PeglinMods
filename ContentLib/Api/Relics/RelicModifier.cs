using System;
using JetBrains.Annotations;

namespace ContentLib.Api.Relics;

[Obsolete]
public abstract class RelicModifier
{
  public abstract string Modifier { get; }
  public abstract object? Data { get; }

  public static readonly Typed<object?> None = new("none", null);

  public class Cooldown(int cooldown) : Typed<int>("cooldown", cooldown);

  public class UsesPerBattle(int usesPerBattle) : Typed<int>("usesPerBattle", usesPerBattle);

  public class UsesPerRun(int usesPerRun) : Typed<int>("usesPerRun", usesPerRun);

  public class Typed<TData>(string modifier, TData data) : RelicModifier
  {
    public override string Modifier { get; } = modifier;
    public TData InnerData { get; } = data;
    public override object? Data => InnerData;
  }
}