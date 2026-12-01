using UnityEngine;

// The "problem" in each location: a broken glitching thing with a button next to it.
// Press E at the button -> defend it for 30 seconds.
public class Objective : MonoBehaviour
{
    static readonly Color Red = new Color(1f, 0.25f, 0.35f);
    static readonly Color Yellow = new Color(1f, 0.85f, 0.3f);
    static readonly Color Green = new Color(0.35f, 1f, 0.5f);

    public float hp = 100f, maxHp = 100f;
    Transform broken, button, shield;
    GameObject beam;
    Renderer[] brokenR;
    Renderer ringR, buttonR;
    Vector3 buttonLocal;
    Color brokenColor;
    bool active, fixedDone;
    float t, sparkT;

    public Vector3 ButtonPos { get { return button != null ? button.position : transform.position; } }
    public bool IsFixed { get { return fixedDone; } }

    public static Objective Create(Transform parent, Vector3 pos, int style, Vector3 consoleDir)
    {
        var g = new GameObject("Problem");
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        var o = g.AddComponent<Objective>();
        var dark = Art.Mat(new Color(0.22f, 0.2f, 0.32f), 0.03f);
        var cream = Art.Mat(new Color(0.96f, 0.92f, 0.86f), 0.03f);

        Art.Cyl(g.transform, new Vector3(0f, 0.25f, 0f), new Vector3(3.2f, 0.25f, 3.2f), dark);
        o.ringR = Art.Cyl(g.transform, new Vector3(0f, 0.52f, 0f), new Vector3(3.3f, 0.03f, 3.3f), Art.Glow(Red, 1f)).GetComponent<Renderer>();
        var col = g.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 1.2f, 0f);
        col.size = new Vector3(2.6f, 2.4f, 2.6f);

        o.broken = new GameObject("Broken").transform;
        o.broken.SetParent(g.transform, false);
        o.broken.localPosition = new Vector3(0f, 2.4f, 0f);
        o.brokenColor = style == 0 ? new Color(1f, 0.3f, 0.55f) : (style == 1 ? new Color(0.85f, 0.3f, 1f) : new Color(0.55f, 0.35f, 1f));
        var bm = Art.Mat(o.brokenColor, 0.03f, 0.35f);
        var bm2 = Art.Mat(o.brokenColor * 0.7f, 0.03f, 0.2f);
        if (style == 0)
        {
            Art.Box(o.broken, Vector3.zero, Vector3.one * 1.5f, bm, new Vector3(45f, 0f, 45f));
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f;
                Art.Box(o.broken, new Vector3(Mathf.Cos(a) * 1.5f, Mathf.Sin(a * 2f) * 0.3f, Mathf.Sin(a) * 1.5f), Vector3.one * 0.4f, bm2, new Vector3(45f, a * 60f, 30f));
            }
        }
        else if (style == 1)
        {
            Art.Box(o.broken, new Vector3(0f, -0.6f, 0f), new Vector3(1.4f, 0.9f, 1.4f), bm, new Vector3(0f, 10f, 0f));
            Art.Box(o.broken, new Vector3(0.2f, 0.3f, 0.1f), new Vector3(1.2f, 0.9f, 1.2f), bm2, new Vector3(0f, 35f, 8f));
            Art.Box(o.broken, new Vector3(-0.15f, 1.1f, -0.1f), new Vector3(1f, 0.8f, 1f), bm, new Vector3(-6f, -20f, 0f));
            for (int i = 0; i < 6; i++)
            {
                var goo = Art.Ball(o.broken, new Vector3(Random.Range(-1.1f, 1.1f), Random.Range(-0.8f, 1.4f), Random.Range(-1.1f, 1.1f)), Vector3.one * Random.Range(0.25f, 0.45f), bm2);
                goo.AddComponent<Bobber>().amp = 0.15f;
            }
        }
        else
        {
            for (int i = 0; i < 9; i++)
                Art.Box(o.broken, Random.insideUnitSphere * 0.9f, Vector3.one * Random.Range(0.35f, 0.8f), i % 2 == 0 ? bm : bm2, new Vector3(Random.Range(0f, 90f), Random.Range(0f, 90f), 0f));
        }
        o.brokenR = o.broken.GetComponentsInChildren<Renderer>();

        var bp = new GameObject("Console").transform;
        bp.SetParent(g.transform, false);
        consoleDir.y = 0f;
        bp.localPosition = consoleDir.normalized * 2.9f;
        Art.Box(bp, new Vector3(0f, 0.55f, 0f), new Vector3(0.9f, 1.1f, 0.9f), cream, default(Vector3), true);
        Art.Box(bp, new Vector3(0f, 1.12f, 0f), new Vector3(1f, 0.06f, 1f), dark);
        Art.Cyl(bp, new Vector3(0f, 1.15f, 0f), new Vector3(0.7f, 0.04f, 0.7f), dark);
        var btn = Art.Cyl(bp, new Vector3(0f, 1.24f, 0f), new Vector3(0.55f, 0.1f, 0.55f), Art.Glow(Red, 0.8f));
        o.button = btn.transform;
        o.buttonR = btn.GetComponent<Renderer>();
        o.buttonLocal = btn.transform.localPosition;
        btn.AddComponent<Pulse>().amp = 0.08f;

        o.shield = new GameObject("Shield").transform;
        o.shield.SetParent(g.transform, false);
        var cyan = Art.Glow(new Color(0.35f, 1f, 0.95f), 1f);
        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.PI * 2f / 10f;
            Art.Box(o.shield, new Vector3(Mathf.Cos(a) * 2.1f, 1.4f, Mathf.Sin(a) * 2.1f), new Vector3(0.15f, 1.4f, 0.15f), cyan, new Vector3(0f, -a * Mathf.Rad2Deg, 0f));
        }
        o.shield.gameObject.AddComponent<Spinner>().speed = 50f;
        o.shield.gameObject.SetActive(false);

        o.beam = Art.Cyl(g.transform, new Vector3(0f, 27f, 0f), new Vector3(0.35f, 24f, 0.35f), Art.Glow(Red, 1.2f));
        Art.NoShadows(o.beam);
        return o;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        t += dt;
        if (!fixedDone)
        {
            float j = active ? 0.03f : 0.12f;
            broken.localPosition = new Vector3(0f, 2.4f + Mathf.Sin(t * 2f) * 0.15f, 0f) + Random.insideUnitSphere * j;
            broken.Rotate(new Vector3(30f, 70f, 20f) * dt * (active ? 1f : 3f));
            sparkT -= dt;
            if (sparkT <= 0f)
            {
                sparkT = active ? 0.9f : 0.35f;
                Fx.Burst(broken.position, brokenColor, 3, 3f, 0.1f);
            }
        }
        else
        {
            broken.localPosition = new Vector3(0f, 2.4f + Mathf.Sin(t * 2f) * 0.2f, 0f);
            broken.Rotate(0f, 40f * dt, 0f, Space.World);
        }
    }

    public void Activate()
    {
        active = true;
        button.localPosition = buttonLocal - Vector3.up * 0.07f;
        buttonR.sharedMaterial = Art.Glow(Yellow, 1f);
        shield.gameObject.SetActive(true);
        Sfx.Play("activate", 1f, 0f);
        Fx.Burst(button.position, Yellow, 8, 3f, 0.1f);
        ShockwaveFx.Spawn(transform.position, 5f, 2.5f);
        if (Game.I != null) Game.I.ui.Pow(transform.position + Vector3.up * 3.5f, "ПОЕХАЛИ!", new Color(1f, 0.85f, 0.3f), 64f);
    }

    public void Damage(float d)
    {
        if (!active || fixedDone || hp <= 0f) return;
        hp -= d;
        Sfx.Play("hurt", 0.35f, 0.25f);
        Fx.Burst(transform.position + Vector3.up * 1.5f, Red, 4, 3f, 0.1f);
        if (hp <= 0f)
        {
            hp = 0f;
            if (Game.I != null) Game.I.OnPlayerDied();
        }
    }

    public void Fix()
    {
        fixedDone = true;
        var gm = Art.Mat(Green, 0.03f, 0.5f);
        foreach (var r in brokenR) if (r != null) r.sharedMaterial = gm;
        ringR.sharedMaterial = Art.Glow(Green, 1f);
        buttonR.sharedMaterial = Art.Glow(Green, 1f);
        beam.SetActive(false);
        shield.gameObject.SetActive(false);
        Fx.Burst(broken.position, Green, 30, 7f, 0.2f);
        ShockwaveFx.Spawn(transform.position, 12f, 3.5f);
        if (Game.I != null) Game.I.ui.Pow(transform.position + Vector3.up * 3.5f, "УРА!", Green, 76f);
    }
}
