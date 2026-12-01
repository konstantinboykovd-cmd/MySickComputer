using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Thick, solid cartoon outline for UI text (Unity's Outline only makes 4 copies and looks dotted).
public class SolidOutline : BaseMeshEffect
{
    public Color color = new Color(0.05f, 0.03f, 0.12f, 1f);
    public float size = 4f;

    static readonly List<UIVertex> src = new List<UIVertex>();
    static readonly List<UIVertex> dst = new List<UIVertex>();

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || size <= 0f) return;
        src.Clear();
        vh.GetUIVertexStream(src);
        int n = src.Count;
        if (n == 0) return;
        int steps = Mathf.Clamp(Mathf.RoundToInt(size * 4f), 8, 24);
        dst.Clear();
        // Two rings (full size and half size) so the outline is filled, not dotted.
        for (int ring = 0; ring < 2; ring++)
        {
            float r = ring == 0 ? size : size * 0.5f;
            int st = ring == 0 ? steps : Mathf.Max(8, steps / 2);
            for (int s = 0; s < st; s++)
            {
                float a = s * Mathf.PI * 2f / st;
                Vector3 off = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * r;
                for (int i = 0; i < n; i++)
                {
                    var v = src[i];
                    v.position += off;
                    Color32 c = color;
                    c.a = (byte)(c.a * (src[i].color.a / 255f));
                    v.color = c;
                    dst.Add(v);
                }
            }
        }
        dst.AddRange(src);
        vh.Clear();
        vh.AddUIVertexTriangleStream(dst);
    }
}
