using System.Collections.Generic;
using UnityEngine;

// Materials, primitive shapes and pixel faces for the computer screen.
public static class Art
{
    public const int EnemyLayer = 1;   // TransparentFX
    public const int PlayerLayer = 2;  // Ignore Raycast
    public static readonly Color OutlineColor = new Color(0.12f, 0.07f, 0.2f, 1f);

    static Shader toon;
    static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
    static PhysicMaterial slick;

    public static Shader Toon
    {
        get
        {
            if (toon == null) toon = Shader.Find("Flashka/Toon");
            if (toon == null) toon = Shader.Find("Standard");
            return toon;
        }
    }

    // While true, new materials are toned down (used for level scenery so that enemies stand out).
    public static bool Muted;

    public static Material Mat(Color c, float outline = 0.02f, float glow = 0f)
    {
        if (Muted)
        {
            float g = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
            float k = glow > 0f ? 0.8f : 0.55f;
            c = Color.Lerp(new Color(g, g, g), c, k) * (glow > 0f ? 0.95f : 0.82f);
            c.a = 1f;
        }
        string key = c.r.ToString("F3") + "," + c.g.ToString("F3") + "," + c.b.ToString("F3") + "|" + outline.ToString("F3") + "|" + glow.ToString("F2");
        Material m;
        if (cache.TryGetValue(key, out m) && m != null) return m;
        m = new Material(Toon);
        m.SetColor("_Color", c);
        m.SetColor("_Emission", c * glow);
        m.SetFloat("_OutlineWidth", outline);
        m.SetColor("_OutlineColor", OutlineColor);
        cache[key] = m;
        return m;
    }

    public static Material Glow(Color c, float k = 1f) { return Mat(c, 0f, k); }

    public static PhysicMaterial Slick
    {
        get
        {
            if (slick == null)
            {
                slick = new PhysicMaterial("Slick");
                slick.dynamicFriction = 0f;
                slick.staticFriction = 0f;
                slick.bounciness = 0f;
                slick.frictionCombine = PhysicMaterialCombine.Minimum;
            }
            return slick;
        }
    }

    public static GameObject Prim(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material m, Vector3 euler, bool collider)
    {
        var g = GameObject.CreatePrimitive(type);
        if (parent != null) g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(euler);
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        if (!collider)
        {
            var c = g.GetComponent<Collider>();
            if (c != null) { c.enabled = false; Object.Destroy(c); }
        }
        return g;
    }

    public static GameObject Box(Transform parent, Vector3 pos, Vector3 size, Material m, Vector3 euler = default(Vector3), bool collider = false)
    { return Prim(PrimitiveType.Cube, parent, pos, size, m, euler, collider); }

    public static GameObject Ball(Transform parent, Vector3 pos, Vector3 size, Material m, Vector3 euler = default(Vector3), bool collider = false)
    { return Prim(PrimitiveType.Sphere, parent, pos, size, m, euler, collider); }

    // Note: Unity cylinder is 2 units tall at scale 1, so scale.y = half height.
    public static GameObject Cyl(Transform parent, Vector3 pos, Vector3 scale, Material m, Vector3 euler = default(Vector3), bool collider = false)
    { return Prim(PrimitiveType.Cylinder, parent, pos, scale, m, euler, collider); }

    public static void SetLayer(GameObject g, int layer)
    {
        g.layer = layer;
        foreach (Transform c in g.transform) SetLayer(c.gameObject, layer);
    }

    public static void NoShadows(GameObject g)
    {
        foreach (var r in g.GetComponentsInChildren<Renderer>(true))
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    // ---------------- Screen faces (pixel art) ----------------
    public enum Face { Sick, Bsod, Happy, Off, Load1, Load2, Load3, Load4, Noise }
    const int FW = 32, FH = 20;
    static Dictionary<Face, Texture2D> faces;

    public static Texture2D GetFace(Face f)
    {
        if (faces == null) BuildFaces();
        return faces[f];
    }

    public static Color FaceColor(Face f)
    {
        switch (f)
        {
            case Face.Sick: return new Color(0.5f, 1f, 0.45f);
            case Face.Bsod: return new Color(0.3f, 0.45f, 1f);
            case Face.Happy: return new Color(0.5f, 0.9f, 1f);
            case Face.Noise: return new Color(0.8f, 0.8f, 0.8f);
            case Face.Off: return Color.black;
            default: return new Color(0.4f, 0.8f, 1f);
        }
    }

    static Texture2D NewTex(Color bg)
    {
        var t = new Texture2D(FW, FH, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        t.wrapMode = TextureWrapMode.Clamp;
        var px = new Color[FW * FH];
        for (int i = 0; i < px.Length; i++) px[i] = bg;
        t.SetPixels(px);
        return t;
    }

    static void R(Texture2D t, int x, int y, int w, int h, Color c)
    {
        for (int j = y; j < y + h; j++)
            for (int i = x; i < x + w; i++)
                if (i >= 0 && i < FW && j >= 0 && j < FH) t.SetPixel(i, j, c);
    }

    static void BuildFaces()
    {
        faces = new Dictionary<Face, Texture2D>();
        Color dark = new Color(0.08f, 0.1f, 0.12f);
        Color white = Color.white;

        // Sick: pale green, droopy eyes, wavy mouth, thermometer, sweat drop
        var s = NewTex(new Color(0.62f, 0.82f, 0.55f));
        Color bag = new Color(0.42f, 0.6f, 0.38f);
        foreach (int ex in new[] { 8, 20 })
        {
            R(s, ex, 12, 5, 1, dark);
            R(s, ex + 1, 10, 3, 2, dark);
            R(s, ex, 9, 5, 1, bag);
        }
        for (int i = 0; i < 10; i++) R(s, 11 + i, (i % 2 == 0) ? 5 : 4, 1, 1, dark);
        R(s, 24, 4, 1, 7, white); R(s, 23, 2, 3, 2, new Color(1f, 0.25f, 0.25f)); R(s, 24, 4, 1, 3, new Color(1f, 0.25f, 0.25f));
        R(s, 5, 14, 2, 2, new Color(0.4f, 0.7f, 1f)); R(s, 5, 16, 1, 1, new Color(0.4f, 0.7f, 1f));
        s.Apply(); faces[Face.Sick] = s;

        // Blue screen with sad face
        var b = NewTex(new Color(0.12f, 0.28f, 0.88f));
        R(b, 10, 11, 3, 3, white); R(b, 19, 11, 3, 3, white);
        R(b, 12, 7, 8, 1, white); R(b, 11, 6, 1, 1, white); R(b, 20, 6, 1, 1, white); R(b, 10, 5, 1, 1, white); R(b, 21, 5, 1, 1, white);
        R(b, 3, 2, 14, 1, white); R(b, 3, 0, 9, 1, white); R(b, 19, 2, 8, 1, white);
        R(b, 3, 17, 6, 1, white);
        b.Apply(); faces[Face.Bsod] = b;

        // Happy: light cyan, big eyes, cheeks, smile
        var h = NewTex(new Color(0.6f, 0.92f, 1f));
        foreach (int ex in new[] { 9, 19 })
        {
            R(h, ex, 10, 4, 5, dark);
            R(h, ex + 1, 13, 1, 1, white);
        }
        Color pink = new Color(1f, 0.55f, 0.65f);
        R(h, 5, 8, 3, 2, pink); R(h, 24, 8, 3, 2, pink);
        R(h, 12, 5, 8, 1, dark); R(h, 11, 6, 1, 1, dark); R(h, 20, 6, 1, 1, dark); R(h, 10, 7, 1, 1, dark); R(h, 21, 7, 1, 1, dark);
        R(h, 13, 4, 6, 1, new Color(1f, 0.45f, 0.5f));
        h.Apply(); faces[Face.Happy] = h;

        faces[Face.Off] = NewTex(new Color(0.03f, 0.03f, 0.05f));
        faces[Face.Off].Apply();

        // Loading bars
        Face[] loads = { Face.Load1, Face.Load2, Face.Load3, Face.Load4 };
        for (int k = 0; k < 4; k++)
        {
            var l = NewTex(new Color(0.05f, 0.08f, 0.16f));
            R(l, 5, 8, 22, 1, white); R(l, 5, 12, 22, 1, white); R(l, 5, 8, 1, 5, white); R(l, 26, 8, 1, 5, white);
            R(l, 7, 10, (k + 1) * 5 - 1, 1, new Color(0.4f, 1f, 0.5f));
            R(l, 7, 9, (k + 1) * 5 - 1, 3, new Color(0.4f, 1f, 0.5f));
            l.Apply(); faces[loads[k]] = l;
        }

        var n = NewTex(Color.black);
        for (int y = 0; y < FH; y++)
            for (int x = 0; x < FW; x++)
            {
                float v = Random.value;
                n.SetPixel(x, y, v < 0.3f ? new Color(0.6f, 0.2f, 1f) : (v < 0.55f ? new Color(0.2f, 1f, 0.5f) : new Color(v, v, v)));
            }
        n.Apply(); faces[Face.Noise] = n;
    }
}

public static class Ease
{
    public static float OutBack(float t)
    {
        t = Mathf.Clamp01(t);
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }
    public static float OutCubic(float t) { t = Mathf.Clamp01(t); return 1f - Mathf.Pow(1f - t, 3f); }
    public static float InOutSine(float t) { t = Mathf.Clamp01(t); return -(Mathf.Cos(Mathf.PI * t) - 1f) / 2f; }
}
