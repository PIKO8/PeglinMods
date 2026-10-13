using UnityEngine;

namespace ProfileMod.Utils;

public static class UnityExtensions
{
  public static T GetOrAddComponent<T>(this GameObject gameObject) where T : UnityEngine.Component 
   => gameObject.TryGetComponent<T>(out var component) ? component : gameObject.AddComponent<T>();
}