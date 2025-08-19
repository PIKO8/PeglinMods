using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DevMod.Utils;

public static class ComponentExporter
{
  public static void ExportComponentsToFiles(GameObject[] gameObjects, string folderPath)
  {
    Directory.CreateDirectory(folderPath);

    foreach (GameObject gameObj in gameObjects)
    {
      ExportComponentToFile(gameObj, folderPath);
    }
  }

  private static void ExportComponentToFile(GameObject gameObj, string folderPath)
  {
    if (gameObj == null) return;

    Component[] components = gameObj.GetComponents<Component>();

    string filePath = Path.Combine(folderPath, $"{gameObj.name}.txt");

    using StreamWriter writer = new StreamWriter(filePath);
    foreach (Component component in components)
    {
      if (component == null) continue;

      string componentType = component.GetType().FullName;
      string state = GetComponentState(component);

      writer.WriteLine($"[{state}] {componentType}");
    }
  }

  private static string GetComponentState(Component component)
  {
    if (component is Behaviour behaviour)
    {
      return behaviour.enabled ? "Enabled" : "Disabled";
    }
    else if (component is Renderer renderer)
    {
      return renderer.enabled ? "Enabled" : "Disabled";
    }
    else if (component is Collider collider)
    {
      return collider.enabled ? "Enabled" : "Disabled";
    }
    
    return "Locked";
  }
}