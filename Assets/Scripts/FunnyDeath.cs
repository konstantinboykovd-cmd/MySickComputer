using UnityEngine;

// Defeated virus flies off spinning like in a cartoon, bounces once, then shrinks away with a poof.
public class FunnyDeath : MonoBehaviour
{
    public Vector3 vel;
    public Vector3 spin;
    public float groundY;
    public float life = 1.5f;
    float t;
    int bounces;
    Vector3 s0;

    public static void Launch(Transform visual, Vector3 center, Vector3 away, float power)
    {
        if (visual == null) return;
        var g = new GameObject("Bye");
        if (Game.I != null) g.transform.SetParent(Game.I.World, false);
        g.transform.position = center;
        visual.SetParent(g.transform, true);
        foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
        var mpb = new MaterialPropertyBlock();
        foreach (var r in g.GetComponentsInChildren<Renderer>()) r.SetPropertyBlock(mpb);
        var f = g.AddComponent<FunnyDeath>();
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = Random.onUnitSphere;
        away.y = 0f;
        away = (away.normalized + new Vector3(Random.Range(-0.6f, 0.6f), 0f, Random.Range(-0.6f, 0.6f))).normalized;
        f.vel = away * Random.Range(4f, 8f) * power + Vector3.up * Random.Range(6f, 10f) * power;
        f.spin = Random.onUnitSphere * Random.Range(400f, 900f);
        RaycastHit h;
        f.groundY = Physics.Raycast(center + Vector3.up * 0.2f, Vector3.down, out h, 30f, 1 << 0, QueryTriggerInteraction.Ignore) ? h.point.y + 0.3f : center.y - 3f;
        f.life = 1.3f + power * 0.3f;
    }

    void Start() { s0 = transform.localScale; }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        t += dt;
        vel.y -= 20f * dt;
        transform.position += vel * dt;
        transform.Rotate(spin * dt, Space.World);
        if (transform.position.y < groundY && vel.y < 0f && bounces < 2)
        {
            bounces++;
            vel.y = -vel.y * 0.45f;
            vel.x *= 0.6f;
            vel.z *= 0.6f;
            spin *= 0.6f;
            Vector3 p = transform.position;
            p.y = groundY;
            transform.position = p;
            Sfx.Play("pop", 0.3f, 0.3f);
        }
        float fadeStart = life - 0.45f;
        if (t > fadeStart)
        {
            float k = Mathf.Clamp01((t - fadeStart) / 0.45f);
            float wob = 1f + Mathf.Sin(k * Mathf.PI * 3f) * 0.15f * (1f - k);
            transform.localScale = s0 * Mathf.Max(0f, (1f - k * k)) * wob;
        }
        if (t >= life)
        {
            for (int i = 0; i < 3; i++) Fx.Smoke(transform.position);
            Destroy(gameObject);
        }
    }
}
