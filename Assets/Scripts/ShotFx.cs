using System.Collections.Generic;
using UnityEngine;

// Glowing projectile look: white-hot core + soft halo + light streak, and impact flashes.
public static class ShotFx
{
    static Shader energy, glow, trail;
    static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

    static Material Get(string kind, Color c, float intensity)
    {
        string key = kind + c.ToString("F2") + intensity.ToString("F2");
        Material m;
        if (cache.TryGetValue(key, out m) && m != null) return m;
        if (energy == null) energy = Shader.Find("Flashka/Energy");
        if (glow == null) glow = Shader.Find("Flashka/Glow");
        if (trail == null) trail = Shader.Find("Flashka/Trail");
        Shader s = kind == "core" ? energy : (kind == "glow" ? glow : trail);
        if (s == null) return Art.Glow(c, 1.2f);
        m = new Material(s);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        m.SetFloat("_Intensity", intensity);
        cache[key] = m;
        return m;
    }

    public static Material TrailMat(Color c) { return Get("trail", c, 1.1f); }

    static GameObject Quad(Transform parent, float size, Material m)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        var col = q.GetComponent<Collider>();
        if (col != null) { col.enabled = false; Object.Destroy(col); }
        q.transform.SetParent(parent, false);
        q.transform.localScale = Vector3.one * size;
        var r = q.GetComponent<Renderer>();
        r.sharedMaterial = m;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        return q;
    }

    // core: size of the hot core; stretch: length along the flight direction
    public static void Energy(Transform t, Color c, float core, float stretch, float halo, float trailWidth, float trailTime)
    {
        var b = Art.Ball(t, Vector3.zero, new Vector3(core, core, core * stretch), Art.Mat(Color.Lerp(c, Color.white, 0.35f), 0.012f, 1.1f));
        Art.NoShadows(b);
        var shell = Art.Ball(t, Vector3.zero, new Vector3(core, core, core * stretch) * 1.45f, Get("core", c, 1.2f));
        Art.NoShadows(shell);
        if (halo > 0f)
        {
            var h = Quad(t, halo, Get("glow", c, 1.2f));
            // the halo must not inherit the stretched scale
            h.transform.localScale = Vector3.one * halo;
        }
        if (trailWidth > 0f)
        {
            var tr = t.gameObject.AddComponent<TrailRenderer>();
            tr.sharedMaterial = Get("trail", c, 1.3f);
            tr.time = trailTime;
            tr.minVertexDistance = 0.05f;
            tr.widthCurve = new AnimationCurve(new Keyframe(0f, trailWidth), new Keyframe(1f, 0f));
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.Lerp(c, Color.white, 0.4f), 0f), new GradientColorKey(c, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            tr.colorGradient = g;
            tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            tr.receiveShadows = false;
            tr.numCapVertices = 2;
        }
    }

    public static void Halo(Transform t, Color c, float size)
    {
        Quad(t, size, Get("glow", c, 1.2f));
    }

    // Leave the trail fading in the air when the projectile is destroyed.
    public static void Release(GameObject shot)
    {
        var tr = shot.GetComponent<TrailRenderer>();
        if (tr == null) return;
        var g = new GameObject("TrailFade");
        if (Game.I != null) g.transform.SetParent(Game.I.World, false);
        g.transform.position = shot.transform.position;
        var nt = g.AddComponent<TrailRenderer>();
        nt.sharedMaterial = tr.sharedMaterial;
        nt.time = tr.time;
        nt.widthCurve = tr.widthCurve;
        nt.colorGradient = tr.colorGradient;
        nt.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var pts = new Vector3[tr.positionCount];
        tr.GetPositions(pts);
        nt.AddPositions(pts);
        nt.emitting = false;
        nt.autodestruct = true;
        Object.Destroy(g, tr.time + 0.3f);
    }

    public static void Impact(Vector3 pos, Color c, float size)
    {
        var g = new GameObject("Impact");
        if (Game.I != null) g.transform.SetParent(Game.I.World, false);
        g.transform.position = pos;
        var q = Quad(g.transform, size, Get("glow", c, 2f));
        var f = g.AddComponent<FlashFade>();
        f.target = q.transform;
        f.size = size;
        for (int i = 0; i < 6; i++)
        {
            var s = Art.Ball(g.transform, Vector3.zero, Vector3.one * 0.07f, Get("core", c, 1.6f));
            s.transform.position = pos;
            Art.NoShadows(s);
            var d = s.AddComponent<Debris>();
            d.vel = Random.onUnitSphere * Random.Range(3f, 7f) + Vector3.up * 2f;
            d.life = Random.Range(0.2f, 0.4f);
            d.gravity = 12f;
            s.transform.localScale = new Vector3(0.06f, 0.06f, 0.22f);
            s.transform.rotation = Quaternion.LookRotation(d.vel);
        }
        Object.Destroy(g, 0.6f);
    }
}
