using System;
using System.Collections.Generic;
using System.Linq;

namespace ProfileMod.Data;

[Serializable]
public class AdvVersion(int major, int minor, int patch, AdvVersion.SuffixValue suffix)
  : IComparable<AdvVersion>, IEquatable<AdvVersion>
{
  public class SuffixValue(int value) : IComparable<SuffixValue>, IEquatable<SuffixValue>
  {
    private readonly int _value = value;
    public static readonly SuffixValue Snapshot = new(0);
    public static readonly SuffixValue Alpha = new(10);
    public static readonly SuffixValue Beta = new(20);
    public static readonly SuffixValue Release = new(30);
    public static readonly SuffixValue Unknown = new(-10);

    public int CompareTo(SuffixValue other)
    {
      if (ReferenceEquals(this, other)) return 0;
      if (other is null) return 1;
      return _value.CompareTo(other._value);
    }
    public bool Equals(SuffixValue other)
    {
      if (other is null) return false;
      if (ReferenceEquals(this, other)) return true;
      return _value == other._value;
    }

    public override bool Equals(object obj)
    {
      if (obj is null) return false;
      if (ReferenceEquals(this, obj)) return true;
      if (obj.GetType() != GetType()) return false;
      return Equals((SuffixValue)obj);
    }

    public override int GetHashCode()
    {
      return _value;
    }
    
    public static SuffixValue FromString(string str)
    {
      return str.ToLower() switch
      {
        "snapshot" => SuffixValue.Snapshot,
        "alpha" => SuffixValue.Alpha,
        "beta" => SuffixValue.Beta,
        "release" => SuffixValue.Release,
        _ => SuffixValue.Unknown
      };
    }
  }

  // public Version(int major, int minor = 0, int patch = 0) : this(major, minor, patch, SuffixValue.Release) {}
  // public Version(int major, int minor, SuffixValue suffix) : this(major, minor, 0, suffix) {}
  // public Version(int major, SuffixValue suffix) : this(major, 0, 0, suffix) {}
  // public Version(SuffixValue suffix) : this(0, 0, 0, suffix) {}

  public int Major { get; } = major;
  public int Minor { get; } = minor;
  public int Patch { get; } = patch;
  public SuffixValue Suffix { get; } = suffix;


  public int CompareTo(AdvVersion other)
  {
    if (ReferenceEquals(this, other)) return 0;
    if (other is null) return 1;
    var majorComparison = Major.CompareTo(other.Major);
    if (majorComparison != 0) return majorComparison;
    var minorComparison = Minor.CompareTo(other.Minor);
    if (minorComparison != 0) return minorComparison;
    var patchComparison = Patch.CompareTo(other.Patch);
    if (patchComparison != 0) return patchComparison;
    return Comparer<SuffixValue>.Default.Compare(Suffix, other.Suffix);
  }


  public bool Equals(AdvVersion other)
  {
    if (other is null) return false;
    if (ReferenceEquals(this, other)) return true;
    return Major == other.Major && Minor == other.Minor && Patch == other.Patch && Equals(Suffix, other.Suffix);
  }

  public override bool Equals(object obj)
  {
    if (obj is null) return false;
    if (ReferenceEquals(this, obj)) return true;
    if (obj.GetType() != GetType()) return false;
    return Equals((AdvVersion)obj);
  }

  public override int GetHashCode()
  {
    return HashCode.Combine(Major, Minor, Patch, Suffix);
  }
}

[Serializable]
public abstract class VersionMask
{
  public abstract bool Matches(AdvVersion other);
  public enum ComparableOperator
  {
    Equal,
    Greater,
    GreaterOrEqual,
    Less,
    LessOrEqual,
    NotEqual
  }
  
  public enum PredicateOperator
  {
    And, Or, Xor
  }

  private VersionMask() {}
  
  public sealed class Universe(
    IComparableValue<int> major, 
    IComparableValue<int> minor, 
    IComparableValue<int> patch, 
    IComparableValue<AdvVersion.SuffixValue> suffix) : VersionMask, IComparableValue<AdvVersion>
  {
    public override bool Matches(AdvVersion other)
    {
      if (other is null) return false;
      return major.CompareTo(other.Major) == 0 &&
             minor.CompareTo(other.Minor) == 0 &&
             patch.CompareTo(other.Patch) == 0 &&
             suffix.CompareTo(other.Suffix) == 0;
    }

    public int CompareTo(AdvVersion other)
    {
      if (other is null) return 1;
        
      var majorCmp = major.CompareTo(other.Major);
      if (majorCmp != 0) return majorCmp;
        
      var minorCmp = minor.CompareTo(other.Minor);
      if (minorCmp != 0) return minorCmp;
        
      var patchCmp = patch.CompareTo(other.Patch);
      if (patchCmp != 0) return patchCmp;
        
      return suffix.CompareTo(other.Suffix);
    }
  }
  
  public sealed class WithOperator(ComparableOperator @operator, IComparable<AdvVersion> version) : VersionMask
  {
    public override bool Matches(AdvVersion other)
    {
      if (other is null) return false;
      // version.CompareTo(other) возвращает:
      // < 0 если version < other
      // = 0 если version == other
      // > 0 если version > other
      var cmp = version.CompareTo(other);
    
      return @operator switch
      {
        ComparableOperator.Equal => cmp == 0,
        ComparableOperator.NotEqual => cmp != 0,
        ComparableOperator.Greater => cmp < 0,      // other > version (version < other)
        ComparableOperator.Less => cmp > 0,         // other < version (version > other)
        ComparableOperator.GreaterOrEqual => cmp <= 0, // other >= version
        ComparableOperator.LessOrEqual => cmp >= 0,    // other <= version
        _ => false
      };
    }
  }
  
  public sealed class Not(VersionMask mask) : VersionMask
  {
    public override bool Matches(AdvVersion other)
    {
      if (other is null) return false;
      return !mask.Matches(other);
    }
  }
  
  public sealed class Multiple : VersionMask
  {
    public VersionMask[] Masks { get; }
    public PredicateOperator Operator { get; }
    
    public Multiple(PredicateOperator @operator, params VersionMask[] masks)
    {
      Operator = @operator;
      Masks = masks ?? throw new ArgumentNullException(nameof(masks));
      if (masks.Length == 0) throw new ArgumentException("Masks can't be empty");
      if (masks.Any(m => m is null)) throw new ArgumentException("Masks can't be null");
    }

    public override bool Matches(AdvVersion other)
    {
      if (other is null) return false;
        
      var results = Masks.Select(m => m.Matches(other));
        
      return Operator switch
      {
        PredicateOperator.And => results.All(r => r),
        PredicateOperator.Or => results.Any(r => r),
        PredicateOperator.Xor => results.Count(r => r) == 1,
        _ => false
      };
    }
  }

  public sealed class Range(IComparable<AdvVersion> min, IComparable<AdvVersion> max) : VersionMask
  {
    public override bool Matches(AdvVersion other)
    {
      if (other is null) return false;
      return min.CompareTo(other) <= 0 && max.CompareTo(other) >= 0;
    }
  }
}