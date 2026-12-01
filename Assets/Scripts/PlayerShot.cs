using UnityEngine;

// Green antivirus pill.
public class PlayerShot : MonoBehaviour
{
    public static readonly int Mask = (1 << 0) | (1 << Art.EnemyLayer);
    const float SpeedV = 42f;
    Vector3 dir;
    float life = 1.6f;

    public static void Fire(Vector3 pos, Vector3 dir, Transform parent)
    {
        var g = new GameObject("PlayerShot");
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        g.transform.rotation = Quaternion.LookRotation(dir);
        ShotFx.Energy(g.transform, new Color(0.35f, 1f, 0.5f), 0.14f, 3f, 0.9f, 0.13f, 0.09f);
        var s = g.AddComponent<PlayerShot>();
        s.dir = dir.normalized;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        life -= dt;
        if (life <= 0f) { ShotFx.Release(gameObject); Destroy(gameObject); return; }
        float dist = SpeedV * dt;
        RaycastHit hit;
        if (Physics.SphereCast(transform.position, 0.12f, dir, out hit, dist, Mask, QueryTriggerInteraction.Ignore))
        {
            var e = hit.collider.GetComponentInParent<Enemy>();
            if (e != null) e.Hit(1f, dir);
            ShotFx.Impact(hit.point - dir * 0.1f, new Color(0.4f, 1f, 0.55f), 1.3f);
            ShotFx.Release(gameObject);
            Destroy(gameObject);
            return;
        }
        transform.position += dir * dist;
    }
}
