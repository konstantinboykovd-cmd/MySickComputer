using UnityEngine;

// Green "patch" that restores health.
public class Pickup : MonoBehaviour
{
    float t, life = 25f;
    Transform model;

    public static void Spawn(Vector3 pos)
    {
        RaycastHit h;
        if (Physics.Raycast(pos + Vector3.up * 0.5f, Vector3.down, out h, 30f, 1 << 0, QueryTriggerInteraction.Ignore)) pos = h.point;
        var g = new GameObject("Patch");
        if (Game.I != null) g.transform.SetParent(Game.I.World, false);
        g.transform.position = pos + Vector3.up * 0.8f;
        var m = new GameObject("M").transform;
        m.SetParent(g.transform, false);
        var green = Art.Mat(new Color(0.35f, 1f, 0.45f), 0.015f, 0.6f);
        Art.Box(m, Vector3.zero, new Vector3(0.5f, 0.16f, 0.16f), green);
        Art.Box(m, Vector3.zero, new Vector3(0.16f, 0.5f, 0.16f), green);
        Art.Box(m, Vector3.zero, new Vector3(0.2f, 0.2f, 0.2f), Art.Mat(Color.white, 0.01f, 0.4f));
        var beam = Art.Cyl(g.transform, Vector3.up * 2f, new Vector3(0.12f, 2.2f, 0.12f), Art.Glow(new Color(0.35f, 1f, 0.45f), 1.2f));
        Art.NoShadows(beam);
        ShotFx.Halo(g.transform, new Color(0.35f, 1f, 0.45f), 1.6f);
        m.gameObject.AddComponent<Pulse>().amp = 0.12f;
        var p = g.AddComponent<Pickup>();
        p.model = m;
    }

    void Update()
    {
        t += Time.deltaTime;
        if (model != null)
        {
            model.localRotation = Quaternion.Euler(0f, t * 120f, 0f);
            model.localPosition = Vector3.up * Mathf.Sin(t * 3f) * 0.12f;
        }
        var p = Player.I;
        if (p != null && p.Alive && p.hp < p.maxHp && (p.transform.position + Vector3.up * 0.8f - transform.position).sqrMagnitude < 1.5f * 1.5f)
        {
            p.Heal(30f);
            Sfx.Play("pickupbeep", 0.7f, 0f);
            if (Game.I != null) Game.I.ui.Pow(transform.position, "НЯМ!", new Color(0.35f, 1f, 0.45f), 50f);
            Fx.Burst(transform.position, new Color(0.35f, 1f, 0.45f), 8, 3f, 0.1f);
            Destroy(gameObject);
            return;
        }
        if (t > life) Destroy(gameObject);
    }
}
