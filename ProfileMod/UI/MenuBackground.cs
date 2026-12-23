using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.UI;

[RequireComponent(typeof(CanvasRenderer))]
internal sealed class MenuBackground : MaskableGraphic
{
  protected override void OnPopulateMesh(VertexHelper mesh)
  {
    mesh.Clear();
    var rect = rectTransform.rect;
    Color32 sky = new(19, 56, 88, 255);
    Color32 forest = new(9, 40, 48, 255);
    mesh.AddVert(rect.min, forest, Vector2.zero);
    mesh.AddVert(new Vector2(rect.xMin, rect.yMax), sky, Vector2.zero);
    mesh.AddVert(rect.max, sky, Vector2.zero);
    mesh.AddVert(new Vector2(rect.xMax, rect.yMin), forest, Vector2.zero);
    mesh.AddTriangle(0, 1, 2);
    mesh.AddTriangle(2, 3, 0);

    // Stagger the pegs in the margins and fade them towards the menu.
    for (int row = 0; row * 84 < rect.height; row++)
    {
      float y = rect.yMin + 42 + row * 84;
      for (int col = 0; col < 5; col++)
      {
        float offset = 36 + col * 96 + row % 2 * 48;
        if (offset > rect.width * .5f - 660) break;
        var tint = new Color(.52f, .84f, .78f, .11f - col * .02f);
        Peg(mesh, new Vector2(rect.xMin + offset, y), tint);
        Peg(mesh, new Vector2(rect.xMax - offset, y), tint);
      }
    }
  }

  private static void Peg(VertexHelper mesh, Vector2 center, Color tint)
  {
    int start = mesh.currentVertCount;
    mesh.AddVert(center, tint, Vector2.zero);
    const int steps = 16;
    for (int i = 0; i < steps; i++)
    {
      float angle = 2 * Mathf.PI * i / steps;
      mesh.AddVert(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 8, tint, Vector2.zero);
    }
    for (int i = 0; i < steps; i++)
      mesh.AddTriangle(start, start + 1 + i, start + 1 + (i + 1) % steps);
  }
}
