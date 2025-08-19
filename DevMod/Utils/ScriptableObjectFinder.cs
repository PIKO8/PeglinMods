using System.Collections.Generic;
using UnityEngine;

namespace DevMod.Utils;

public static class ScriptableObjectFinder
{
  public static List<T> FindAllScriptableObjects<T>() where T : ScriptableObject
  {
    List<T> result = new List<T>();

    foreach (var obj in Resources.FindObjectsOfTypeAll(typeof(T)))
    {
      if (obj is T tObj)
      {
        // Исключаем дефолтные объекты из Editor или временные копии
        if (!IsPartOfSceneOrAsset(tObj))
          continue;

        result.Add(tObj);
      }
    }

    return result;
  }

  private static bool IsPartOfSceneOrAsset(UnityEngine.Object obj)
  {
    return (obj.hideFlags & HideFlags.DontSave) == 0;
  }
}