using UnityEngine;
using UnityEngine.UI;

namespace OrbGuide;

/// <summary>A pixel lock drawn without reading or tinting the undiscovered item's sprite.</summary>
internal sealed class LockIcon : MaskableGraphic
{
  protected override void OnPopulateMesh(VertexHelper mesh)
  {
    mesh.Clear();
    var bounds = GetPixelAdjustedRect();
    var unit = bounds.width / 14;
    void Block(int x, int y, int width, int height, Color tint)
    {
      var start = mesh.currentVertCount;
      var origin = new Vector3(bounds.xMin + x * unit, bounds.yMin + y * unit);
      var right = Vector3.right * (width * unit);
      var up = Vector3.up * (height * unit);
      mesh.AddVert(origin, tint, Vector2.zero);
      mesh.AddVert(origin + up, tint, Vector2.zero);
      mesh.AddVert(origin + up + right, tint, Vector2.zero);
      mesh.AddVert(origin + right, tint, Vector2.zero);
      mesh.AddTriangle(start, start + 1, start + 2);
      mesh.AddTriangle(start, start + 2, start + 3);
    }

    Block(3, 8, 2, 4, color);
    Block(9, 8, 2, 4, color);
    Block(4, 12, 6, 1, color);
    Block(5, 13, 4, 1, color);
    Block(1, 1, 12, 7, color);
    Block(2, 0, 10, 1, color);
    Block(2, 8, 10, 1, color);
    Block(5, 4, 4, 2, Widgets.Ink);
    Block(6, 2, 2, 2, Widgets.Ink);
  }
}
