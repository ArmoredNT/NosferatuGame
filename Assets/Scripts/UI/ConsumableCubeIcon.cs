using UnityEngine;
using UnityEngine.UI;

public class ConsumableCubeIcon : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect rect = GetPixelAdjustedRect();
        Vector2 top = new Vector2(rect.center.x, rect.yMax);
        Vector2 left = new Vector2(rect.xMin, rect.yMin + rect.height * 0.75f);
        Vector2 center = rect.center;
        Vector2 right = new Vector2(rect.xMax, left.y);
        Vector2 bottomLeft = new Vector2(rect.xMin, rect.yMin + rect.height * 0.25f);
        Vector2 bottom = new Vector2(rect.center.x, rect.yMin);
        Vector2 bottomRight = new Vector2(rect.xMax, bottomLeft.y);
        AddFace(mesh, top, right, center, left, color);
        AddFace(mesh, left, center, bottom, bottomLeft, color * new Color(0.75f, 0.75f, 0.75f, 1f));
        AddFace(mesh, center, right, bottomRight, bottom, color * new Color(0.5f, 0.5f, 0.5f, 1f));
    }

    private static void AddFace(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color)
    {
        int start = mesh.currentVertCount;
        mesh.AddVert(a, color, Vector2.zero);
        mesh.AddVert(b, color, Vector2.zero);
        mesh.AddVert(c, color, Vector2.zero);
        mesh.AddVert(d, color, Vector2.zero);
        mesh.AddTriangle(start, start + 1, start + 2);
        mesh.AddTriangle(start, start + 2, start + 3);
    }
}
