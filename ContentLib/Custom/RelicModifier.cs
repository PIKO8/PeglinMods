using System;
using JetBrains.Annotations;

namespace ContentLib.Custom;

public abstract class RelicModifier
{
  public abstract string Modifier { get; }
  public abstract object Data { get; }
  
  public static readonly Inner<object> None = new("none", null);

  public class Cooldown([NotNull] int cooldown) : Inner<int>("cooldown", cooldown);
  public class UsesPerBattle([NotNull] int usesPerBattle) : Inner<int>("usesPerBattle", usesPerBattle);
  public class UsesPerRun([NotNull] int usesPerRun) : Inner<int>("usesPerRun", usesPerRun);
  
  public class Inner<TData>(string modifier, TData data) : RelicModifier
  {
    public override string Modifier { get; } = modifier;
    public TData InnerData { get; } = data;
    public override object Data => InnerData;
  }
  
}