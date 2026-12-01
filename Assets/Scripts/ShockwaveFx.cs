using UnityEngine;

// Shader-based shockwave: a refracting wall that expands outward + a ring running across the ground + dust.
public class ShockwaveFx : MonoBehaviour
{
    static Mesh band;
    static Shader bandShader, groundShader;

    Material bandMat, groundMat;
    Transform bandT, groundT;
    float t, dur, maxR, height;

    public static void Spawn(Vector3 pos, float radius, float h)
    {
        if (bandShader == null) bandShader = Shader.Find("Flashka/WaveBand");
        if (groundShader == null) groundShader = Shader.Find("Flashka/WaveGround");
        var g = new GameObject("Shockwave");
        if (Game.I != null) g.transform.SetParent(Game.I.World, false);
        g.transform.position = pos;
        var fx = g.AddComponent<ShockwaveFx>();
        fx.maxR = radius;
        fx.height = h;
        fx.dur = 0.35f + radius * 0.035f;

        if (bandShader != null)
        {
            var b = new GameObject("Band");
            b.transform.SetParent(g.transform, false);
            b.AddComponent<MeshFilter>().sharedMesh = BandMesh();
            var mr = b.AddComponent<MeshRenderer>();
            fx.bandMat = new Material(bandShader);
            mr.sharedMaterial = fx.bandMat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            fx.bandT = b.transform;
        }
        if (groundShader != null)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            var c = q.GetComponent<Collider>();
            if (c != null) { c.enabled = false; Destroy(c); }
            q.transform.SetParent(g.transform, false);
            q.transform.localPosition = Vector3.up * 0.04f;
            q.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            fx.groundMat = new Material(groundShader);
            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = fx.groundMat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            fx.groundT = q.transform;
        }

        // Dust kicked outward along the ground
        var dust = Art.Mat(new Color(0.92f, 0.95f, 1f), 0f, 0.25f);
        int n = Mathf.RoundToInt(10f + radius * 2.5f);
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2f / n + Random.Range(-0.1f, 0.1f);
            Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var p = Art.Ball(g.transform, Vector3.zero, Vector3.one * Random.Range(0.15f, 0.35f), dust);
            p.transform.position = pos + d * 0.8f + Vector3.up * 0.2f;
            p.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var db = p.AddComponent<Debris>();
            db.vel = d * Random.Range(radius * 1.1f, radius * 1.6f) + Vector3.up * Random.Range(0.5f, 2f);
            db.gravity = 3f;
            db.life = Random.Range(0.45f, 0.7f);
        }
    }

    static Mesh BandMesh()
    {
        if (band != null) return band;
        const int seg = 48;
        var v = new Vector3[(seg + 1) * 2];
        var nrm = new Vector3[v.Length];
        var uv = new Vector2[v.Length];
        var tri = new int[seg * 6];
        for (int i = 0; i <= seg; i++)
        {
            float a = i * Mathf.PI * 2f / seg;
            Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            v[i * 2] = d;
            v[i * 2 + 1] = d + Vector3.up;
            nrm[i * 2] = d;
            nrm[i * 2 + 1] = d;
            uv[i * 2] = new Vector2(i / (float)seg, 0f);
            uv[i * 2 + 1] = new Vector2(i / (float)seg, 1f);
        }
        for (int i = 0; i < seg; i++)
        {
            int k = i * 6, b = i * 2;
            tri[k] = b; tri[k + 1] = b + 1; tri[k + 2] = b + 2;
            tri[k + 3] = b + 2; tri[k + 4] = b + 1; tri[k + 5] = b + 3;
        }
        band = new Mesh();
        band.name = "WaveBand";
        band.vertices = v;
        band.normals = nrm;
        band.uv = uv;
        band.triangles = tri;
        band.RecalculateBounds();
        return band;
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / dur);
        float e = Ease.OutCubic(k);
        float fade = 1f - k * k;
        float r = Mathf.Lerp(0.6f, maxR, e);
        if (bandT != null)
        {
            bandT.localScale = new Vector3(r, height * (1f - 0.4f * k), r);
            bandMat.SetFloat("_Fade", fade);
        }
        if (groundT != null)
        {
            float s = r / 0.375f;
            groundT.localScale = new Vector3(s, s, 1f);
            groundMat.SetFloat("_Fade", fade);
        }
        if (k >= 1f)
        {
            if (bandMat != null) Destroy(bandMat);
            if (groundMat != null) Destroy(groundMat);
            Destroy(gameObject);
        }
    }
}
