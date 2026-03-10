using System;

namespace ProfileMod.Api;

public class Key(string @namespace, string id)
{
  public string Namespace { get; } = @namespace;
  public string Id { get; } = id;
  
  public override string ToString() => $"{Namespace}:{Id}";
  public static Key FromString(string key)
  {
    var split = key.Split(':');
    return new Key(split[0], split[1]);
  }
  protected bool Equals(Key other)
  {
    return Namespace == other.Namespace && Id == other.Id;
  }

  public override bool Equals(object obj)
  {
    if (obj is null) return false;
    if (ReferenceEquals(this, obj)) return true;
    if (obj.GetType() != GetType()) return false;
    return Equals((Key)obj);
  }

  public override int GetHashCode()
  {
    return HashCode.Combine(Namespace, Id);
  }
}