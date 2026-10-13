namespace ProfileMod.Component;

using UnityEngine;
using UnityEngine.UI;

public class ProceduralImage : MaskableGraphic
{
  [Header("Corners")] [Range(0, 200)] public float borderRadius = 20f;
  [Range(4, 32)] public int cornerSegments = 12;

  [Header("Border")] [Range(0, 100)] public float borderWidth = 5f;
  public Color borderColor = Color.black;

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    vh.Clear();

    Rect r = rectTransform.rect;
    float width = r.width;
    float height = r.height;

    // Radius correction so the corners don't invert if the rectangle is too small
    float maxRadius = Mathf.Min(width, height) * 0.5f;
    float radius = Mathf.Clamp(borderRadius, 0f, maxRadius);

    if (borderWidth > 0 && borderColor.a > 0)
    {
      // Generate the outer and inner boundaries for the border
      DrawRoundedFrame(vh, width, height, radius, borderWidth);
    }
    else
    {
      // If there is no border, just fill with a solid color with rounded corners
      DrawRoundedSolid(vh, width, height, radius, color);
    }
  }

  private void DrawRoundedSolid(VertexHelper vh, float w, float h, float r, Color fillC)
  {
    int centerIndex = vh.currentVertCount;
    vh.AddVert(new Vector3(0, 0, 0), fillC, Vector2.zero);

    // 4 corner rounding centers
    Vector2[] centers =
    [
      new(w * 0.5f - r, h * 0.5f - r), // Top Right
      new(-w * 0.5f + r, h * 0.5f - r), // Top Left
      new(-w * 0.5f + r, -h * 0.5f + r), // Bottom Left
      new(w * 0.5f - r, -h * 0.5f + r) // Bottom Right
    ];

    int firstOuterIndex = vh.currentVertCount;

    for (int i = 0; i < 4; i++)
    {
      float startAngle = i * Mathf.PI * 0.5f;
      for (int j = 0; j <= cornerSegments; j++)
      {
        float angle = startAngle + ((float)j / cornerSegments) * Mathf.PI * 0.5f;
        Vector3 pos = centers[i] + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
        vh.AddVert(pos, fillC, Vector2.zero);
      }
    }

    int vertexCount = vh.currentVertCount - firstOuterIndex;
    for (int i = 0; i < vertexCount - 1; i++)
    {
      vh.AddTriangle(centerIndex, firstOuterIndex + i, firstOuterIndex + i + 1);
    }

    vh.AddTriangle(centerIndex, vh.currentVertCount - 1, firstOuterIndex);
  }

  private void DrawRoundedFrame(VertexHelper vh, float w, float h, float r, float bWidth)
  {
    // 1. First draw the inner body (main color)
    float innerW = Mathf.Max(0, w - bWidth * 2);
    float innerH = Mathf.Max(0, h - bWidth * 2);
    float innerR = Mathf.Max(0, r - bWidth);

    if (innerW > 0 && innerH > 0 && color.a > 0)
    {
      DrawRoundedSolid(vh, innerW, innerH, innerR, color);
    }

    // 2. Draw the border (along the contour)
    int borderStartIdx = vh.currentVertCount;

    Vector2[] outerCenters =
    [
      new(w * 0.5f - r, h * 0.5f - r),
      new(-w * 0.5f + r, h * 0.5f - r),
      new(-w * 0.5f + r, -h * 0.5f + r),
      new(w * 0.5f - r, -h * 0.5f + r)
    ];

    Vector2[] innerCenters =
    [
      new(innerW * 0.5f - innerR, innerH * 0.5f - innerR), // Top Right
      new(-innerW * 0.5f + innerR, innerH * 0.5f - innerR), // Top Left
      new(-innerW * 0.5f + innerR, -innerH * 0.5f + innerR), // Bottom Left
      new(innerW * 0.5f - innerR, -innerH * 0.5f + innerR) // Bottom Right
    ];

    // Generate vertices for the outer and inner contours of the border
    for (int i = 0; i < 4; i++)
    {
      float startAngle = i * Mathf.PI * 0.5f;
      for (int j = 0; j <= cornerSegments; j++)
      {
        float angle = startAngle + ((float)j / cornerSegments) * Mathf.PI * 0.5f;
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        Vector3 outerPos = outerCenters[i] + dir * r;
        Vector3 innerPos = innerCenters[i] + dir * innerR;

        vh.AddVert(outerPos, borderColor, Vector2.zero);
        vh.AddVert(innerPos, borderColor, Vector2.zero);
      }
    }

    int totalBorderVerts = vh.currentVertCount - borderStartIdx;

    // Connect the vertices with triangles into a ring
    for (int i = 0; i < totalBorderVerts - 2; i += 2)
    {
      vh.AddTriangle(borderStartIdx + i, borderStartIdx + i + 1, borderStartIdx + i + 3);
      vh.AddTriangle(borderStartIdx + i, borderStartIdx + i + 3, borderStartIdx + i + 2);
    }

    // Closing seam of the border
    int last = totalBorderVerts - 2;
    vh.AddTriangle(borderStartIdx + last, borderStartIdx + last + 1, borderStartIdx + 1);
    vh.AddTriangle(borderStartIdx + last, borderStartIdx + 1, borderStartIdx);
  }
}