using UnityEngine;

// Bug virus: runs at you and bites. Comes in several flavours (set by EnemyFactory).
public class BugEnemy : Enemy
{
    public Transform body;
    public float speedMul = 1f;
    public float damage = 8f;
    public bool hopper;
    public float bodyScale = 1f;
    float speed, atkCd, t, hopT = 1.5f;

    protected override void Awake()
    {
        speed = Random.Range(3.8f, 5f);
        t = Random.value * 5f;
    }

    protected override void Tick(Player p)
    {
        float dt = Time.deltaTime;
        t += dt;
        Objective core;
        Vector3 to = Goal(p, out core) - transform.position;
        to.y = 0f;
        float d = to.magnitude;
        Vector3 dir = d > 0.01f ? to / d : transform.forward;
        Vector3 v = rb.velocity;
        float reachExtra = (bodyScale - 1f) * 0.5f;
        float stop = (core != null ? 2.2f : 1.2f) + reachExtra;
        bool airborne = hopper && Mathf.Abs(v.y) > 0.6f;
        if (!airborne)
        {
            Vector3 want = d > stop ? dir * speed * speedMul : Vector3.zero;
            float k = 1f - Mathf.Exp(-6f * dt);
            rb.velocity = new Vector3(Mathf.Lerp(v.x, want.x, k), v.y, Mathf.Lerp(v.z, want.z, k));
        }
        if (hopper)
        {
            hopT -= dt;
            if (hopT <= 0f && !airborne && d < 14f && d > 2.5f)
            {
                hopT = Random.Range(1.2f, 2.2f);
                rb.velocity = new Vector3(dir.x * 8f, 7.5f, dir.z * 8f);
                Sfx.Play("jump", 0.25f, 0.2f);
            }
        }
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-10f * dt));
        if (body != null)
        {
            float bob = Mathf.Abs(Mathf.Sin(t * 11f * speedMul)) * 0.14f * bodyScale;
            body.localPosition = new Vector3(0f, bob, 0f);
            float sq = airborne ? 1.15f : 1f + Mathf.Sin(t * 22f * speedMul) * 0.04f;
            body.localScale = new Vector3(bodyScale / Mathf.Sqrt(sq), bodyScale * sq, bodyScale / Mathf.Sqrt(sq));
        }
        atkCd -= dt;
        if (d < stop + 0.4f && atkCd <= 0f)
        {
            atkCd = 0.9f;
            if (core != null) core.Damage(damage * 0.5f); else p.Damage(damage);
            if (body != null) body.localPosition += Vector3.forward * 0.25f;
        }
    }
}
