using UnityEngine;

// Small visual effects built from primitives.
public static class Fx
{
    static Transform Parent { get { return Game.I != null ? Game.I.World : null; } }

    public static void Burst(Vector3 pos, Color c, int n, float speed, float size = 0.16f, float gravity = 14f)
    {
        var m = Art.Mat(c, 0f, 0.35f);
        for (int i = 0; i < n; i++)
        {
            var g = Art.Box(Parent, Vector3.zero, Vector3.one * size * Random.Range(0.6f, 1.4f), m);
            g.transform.position = pos;
            g.transform.rotation = Random.rotation;
            g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var d = g.AddComponent<Debris>();
            d.vel = Random.insideUnitSphere * speed + Vector3.up * speed * 0.6f;
            d.life = Random.Range(0.45f, 0.9f);
            d.gravity = gravity;
        }
    }

    public static void Hearts(Vector3 pos)
    {
        var m = Art.Glow(new Color(1f, 0.45f, 0.65f), 0.8f);
        for (int i = 0; i < 5; i++)
        {
            var g = Art.Ball(Parent, Vector3.zero, Vector3.one * Random.Range(0.06f, 0.1f), m);
            g.transform.position = pos + Random.insideUnitSphere * 0.15f;
            var d = g.AddComponent<Debris>();
            d.vel = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(0.6f, 1.1f), Random.Range(-0.3f, 0.3f));
            d.gravity = 0f;
            d.life = Random.Range(0.9f, 1.4f);
        }
    }

    public static void Shockwave(Vector3 pos)
    {
        var g = Art.Cyl(Parent, Vector3.zero, new Vector3(1f, 0.04f, 1f), Art.Glow(new Color(0.35f, 1f, 0.9f), 1.2f));
        g.transform.position = pos;
        Art.NoShadows(g);
        g.AddComponent<Grow>().Set(15f, 0.4f);
    }

    public static void SpawnRing(Vector3 pos, Color c)
    {
        var g = Art.Cyl(Parent, Vector3.zero, new Vector3(0.3f, 0.03f, 0.3f), Art.Glow(c, 1.2f));
        g.transform.position = new Vector3(pos.x, pos.y + 0.05f, pos.z);
        Art.NoShadows(g);
        g.AddComponent<Grow>().Set(3f, 0.45f);
    }

    public static void Smoke(Vector3 pos)
    {
        var g = Art.Ball(Parent, Vector3.zero, Vector3.one * 0.08f, Art.Mat(new Color(0.55f, 0.55f, 0.62f), 0.01f));
        g.transform.position = pos + Random.insideUnitSphere * 0.08f;
        g.AddComponent<Smoke>();
    }
}
