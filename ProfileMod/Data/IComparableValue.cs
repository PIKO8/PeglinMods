using System;

namespace ProfileMod.Data;

public interface IComparableValue<in T> : IComparable<T> where T : IComparable<T>;

public interface IEqualsValue<T> : IEquatable<T> where T : IEquatable<T>;

public static class Comparers<T> where T : IComparable<T>
{ 
  public class AlwaysEquals : IComparableValue<T>
  {
    public static readonly AlwaysEquals Instance = new();
    private AlwaysEquals() {}
    public int CompareTo(T other) { return 0; }
  }
    
  public class AlwaysGreater : IComparableValue<T>
  {
    public static readonly AlwaysGreater Instance = new();
    private AlwaysGreater() {}
    public int CompareTo(T other) { return 1; }
  }
    
  public class AlwaysLess : IComparableValue<T>
  {
    public static readonly AlwaysLess Instance = new();
    private AlwaysLess() {}
    public int CompareTo(T other) { return -1; }
  }
  
}

public static class Predicates<T> where T : IEquatable<T>
{
  public class AlwaysEquals : IEqualsValue<T>
  {
    public static readonly AlwaysEquals Instance = new();
    private AlwaysEquals() {}
    public bool Equals(T other) { return true; }
  }
  
  public class AlwaysNotEquals : IEqualsValue<T>
  {
    public static readonly AlwaysNotEquals Instance = new();
    private AlwaysNotEquals() {}
    public bool Equals(T other) { return false; }
  }
}