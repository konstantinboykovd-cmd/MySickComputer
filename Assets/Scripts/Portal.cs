using UnityEngine;

// Exit portal that appears when a level is cleared.
public class Portal : MonoBehaviour
{
    bool used;
    float t;

    public static Portal Create(Vector3 pos, Transform parent)
    {
        var g = new GameObject("Portal");
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        var cyan = Art.Glow(new Color(0.3f, 0.95f, 1f), 1.2f);
        var ring = new GameObject("Ring").transform;
        ring.SetParent(g.transform, false);
        ring.localPosition = Vector3.up * 1.6f;
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.PI * 2f / 16f;
            Art.Box(ring, new Vector3(Mathf.Cos(a) * 1.4f, Mathf.Sin(a) * 1.4f, 0f), Vector3.one * 0.28f, i % 2 == 0 ? cyan : Art.Glow(new Color(0.5f, 1f, 0.6f), 1.2f), new Vector3(0f, 0f, a * Mathf.Rad2Deg + 45f));
        }
        var sp = ring.gameObject.AddComponent<Spinner>();
        sp.axis = Vector3.forward;
        sp.speed = 70f;
        var disc = Art.Cyl(g.transform, Vector3.up * 1.6f, new Vector3(2.4f, 0.02f, 2.4f), Art.Glow(new Color(0.6f, 1f, 1f), 0.9f), new Vector3(90f, 0f, 0f));
        disc.AddComponent<Pulse>().amp = 0.06f;
        Art.Cyl(g.transform, Vector3.up * 0.03f, new Vector3(3.2f, 0.03f, 3.2f), Art.Glow(new Color(0.2f, 0.6f, 0.8f), 0.8f));
        Art.Cyl(g.transform, Vector3.up * 20f, new Vector3(0.35f, 20f, 0.35f), cyan);
        Art.NoShadows(g);
        var lg = new GameObject("Light");
        lg.transform.SetParent(g.transform, false);
        lg.transform.localPosition = Vector3.up * 1.6f;
        var l = lg.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(0.4f, 1f, 1f);
        l.range = 9f;
        l.intensity = 2f;
        g.transform.localScale = Vector3.zero;
        Sfx.Play("portal", 0.9f, 0f);
        return g.AddComponent<Portal>();
    }

    void Update()
    {
        t += Time.deltaTime;
        transform.localScale = Vector3.one * Ease.OutBack(t / 0.6f);
        var p = Player.I;
        if (p == null) return;
        Vector3 d = p.transform.position - transform.position;
        Vector3 flat = new Vector3(d.x, 0f, d.z);
        if (flat.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(-flat), 1f - Mathf.Exp(-3f * Time.deltaTime));
        if (!used && p.Alive && flat.magnitude < 1.7f && Mathf.Abs(d.y) < 3f && t > 0.6f)
        {
            used = true;
            Sfx.Play("portal", 1f, 0f);
            if (Game.I != null) Game.I.NextLevel();
        }
    }
}
