using System.Collections.Generic;
using UnityEngine;

// Virus projectile (spam letter or pink orb).
public class EnemyShot : MonoBehaviour
{
    public static readonly List<EnemyShot> All = new List<EnemyShot>();
    Vector3 vel;
    float dmg;
    float life = 7f;
    bool letter;
    Color col;

    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    public static void Fire(Vector3 pos, Vector3 dir, float speed, float damage, bool isLetter)
    {
        var g = new GameObject("EnemyShot");
        if (Game.I != null) g.transform.SetParent(Game.I.World, false);
        g.transform.position = pos;
        g.transform.rotation = Quaternion.LookRotation(dir);
        Color c;
        if (isLetter)
        {
            c = Color.white;
            Art.Box(g.transform, Vector3.zero, new Vector3(0.38f, 0.24f, 0.04f), Art.Mat(Color.white, 0.01f, 0.35f));
            Art.Box(g.transform, new Vector3(0f, 0.04f, 0.025f), new Vector3(0.3f, 0.04f, 0.01f), Art.Mat(new Color(0.95f, 0.25f, 0.35f), 0f, 0.4f), new Vector3(0f, 0f, 20f));
            ShotFx.Halo(g.transform, new Color(1f, 0.5f, 0.7f), 1.1f);
        }
        else
        {
            c = new Color(1f, 0.25f, 0.7f);
            ShotFx.Energy(g.transform, c, 0.42f, 1.2f, 1.8f, 0.34f, 0.18f);
        }
        Art.NoShadows(g);
        if (isLetter)
        {
            var tr = g.AddComponent<TrailRenderer>();
            tr.time = 0.15f;
            tr.widthCurve = new AnimationCurve(new Keyframe(0f, 0.2f), new Keyframe(1f, 0f));
            tr.sharedMaterial = ShotFx.TrailMat(new Color(1f, 0.6f, 0.75f));
            tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        var s = g.AddComponent<EnemyShot>();
        s.vel = dir.normalized * speed;
        s.dmg = damage;
        s.letter = isLetter;
        s.col = c;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        life -= dt;
        if (life <= 0f) { ShotFx.Release(gameObject); Destroy(gameObject); return; }
        Vector3 step = vel * dt;
        RaycastHit hit;
        if (Physics.Raycast(transform.position, vel.normalized, out hit, step.magnitude, 1 << 0, QueryTriggerInteraction.Ignore))
        {
            ShotFx.Impact(hit.point - vel.normalized * 0.2f, col, letter ? 1.2f : 2f);
            ShotFx.Release(gameObject);
            Destroy(gameObject);
            return;
        }
        transform.position += step;
        if (letter) transform.Rotate(0f, 0f, 720f * dt, Space.Self);

        var p = Player.I;
        if (p != null && p.Alive)
        {
            Vector3 a = p.transform.position + Vector3.up * 0.4f;
            Vector3 b = p.transform.position + Vector3.up * 1.4f;
            Vector3 pos = transform.position;
            Vector3 ab = b - a;
            float k = Mathf.Clamp01(Vector3.Dot(pos - a, ab) / ab.sqrMagnitude);
            if ((a + ab * k - pos).sqrMagnitude < 0.65f * 0.65f)
            {
                p.Damage(dmg);
                ShotFx.Impact(pos, col, 1.6f);
                Destroy(gameObject);
            }
        }
    }
}
