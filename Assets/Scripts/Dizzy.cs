using UnityEngine;

// Cartoon stars circling above a stunned enemy's head.
public class Dizzy : MonoBehaviour
{
    float life;

    public static void Attach(Enemy e, float duration)
    {
        if (e == null || e.IsDead) return;
        Transform anchor = e.model != null ? e.model : e.transform;
        var old = anchor.GetComponentInChildren<Dizzy>();
        if (old != null) { old.life = Mathf.Max(old.life, duration); return; }
        var g = new GameObject("Dizzy");
        g.transform.SetParent(anchor, false);
        g.transform.position = e.Center + Vector3.up * 0.9f;
        var m = Art.Glow(new Color(1f, 0.9f, 0.3f), 1.2f);
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.PI * 2f / 3f;
            var s = new GameObject("Star").transform;
            s.SetParent(g.transform, false);
            s.localPosition = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.45f;
            Art.Box(s, Vector3.zero, new Vector3(0.18f, 0.18f, 0.05f), m, new Vector3(0f, 0f, 45f));
            Art.Box(s, Vector3.zero, new Vector3(0.18f, 0.18f, 0.05f), m);
            s.gameObject.AddComponent<Spinner>().axis = Vector3.forward;
        }
        Art.NoShadows(g);
        var sp = g.AddComponent<Spinner>();
        sp.speed = 300f;
        var d = g.AddComponent<Dizzy>();
        d.life = duration;
    }

    void Update()
    {
        life -= Time.deltaTime;
        transform.localPosition += Vector3.up * Mathf.Sin(Time.time * 6f) * 0.002f;
        if (life <= 0f) Destroy(gameObject);
    }
}
