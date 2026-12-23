namespace ProfileMod.Component;

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class ProceduralImage : MaskableGraphic
{
  [Range(0, 200)] public float borderRadius = 20f;
  [Range(4, 32)] public int cornerSegments = 10;
  [Range(0, 100)] public float borderWidth;
  public Color borderColor = Color.black;

  protected override void OnPopulateMesh(VertexHelper mesh)
  {
    mesh.Clear();
    var rect = GetPixelAdjustedRect();
    var half = rect.size * .5f;
    var limit = Mathf.Min(half.x, half.y);
    if (limit <= 0) return;

    var radius = Mathf.Clamp(borderRadius, 0, limit);
    var border = Mathf.Clamp(borderWidth, 0, limit);
    var edge = border > 0 ? borderColor : color;
    var transparent = edge;
    transparent.a = 0;
    var feather = Mathf.Min(limit, 1f / canvas.scaleFactor);
    var count = 4 * (cornerSegments + 1);
    mesh.AddVert(rect.center, color, Vector2.zero);

    // All rings share the same angular samples, including the one-pixel outer fade.
    void Ring(float inset, Color tint, bool fill = false)
    {
      var start = mesh.currentVertCount;
      var r = Mathf.Max(0, radius - inset);
      var extent = half - Vector2.one * (inset + r);
      for (int corner = 0; corner < 4; corner++)
      {
        var center = rect.center + new Vector2(corner is 0 or 3 ? extent.x : -extent.x,
          corner < 2 ? extent.y : -extent.y);
        for (int j = 0; j <= cornerSegments; j++)
        {
          var angle = (corner + (float)j / cornerSegments) * Mathf.PI * .5f;
          mesh.AddVert(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r, tint, Vector2.zero);
        }
      }
      for (int i = 0; i < count; i++)
      {
        int a = start + i, b = start + (i + 1) % count;
        if (fill) mesh.AddTriangle(0, a, b);
        else
        {
          mesh.AddTriangle(a - count, a, b);
          mesh.AddTriangle(a - count, b, b - count);
        }
      }
    }

    Ring(Mathf.Max(border, feather), color, true);
    if (border > 0) Ring(feather, edge);
    Ring(0, transparent);
  }
}
