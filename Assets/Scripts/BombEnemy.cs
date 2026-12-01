using UnityEngine;

// Walking bomb virus: runs up, lights its fuse and goes BOOM. Shoot it from afar - it blows up its friends.
public class BombEnemy : Enemy
{
    public Transform body;
    float fuseT = -1f, t;
    bool exploded;
    const float Radius = 3.6f;

    protected override float StunTime { get { return 0.05f; } }

    protected override void Tick(Player p)
    {
        float dt = Time.deltaTime;
        t += dt;
        Objective core;
        Vector3 goal = Goal(p, out core);
        Vector3 to = goal - transform.position;
        to.y = 0f;
        float d = to.magnitude;
        Vector3 dir = d > 0.01f ? to / d : transform.forward;
        Vector3 v = rb.velocity;

        if (fuseT >= 0f)
        {
            fuseT -= dt;
            rb.velocity = new Vector3(v.x * 0.8f, v.y, v.z * 0.8f);
            float blink = Mathf.Repeat(t * 10f, 1f) < 0.5f ? 1f : 0f;
            SetFlash(blink);
            if (body != null) body.localScale = Vector3.one * (1f + (0.8f - fuseT) * 0.5f);
            if (fuseT <= 0f) Explode();
            return;
        }

        float stop = core != null ? 2.4f : 1.6f;
        Vector3 want = dir * 5.6f;
        float k = 1f - Mathf.Exp(-5f * dt);
        rb.velocity = new Vector3(Mathf.Lerp(v.x, want.x, k), v.y, Mathf.Lerp(v.z, want.z, k));
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-8f * dt));
        if (body != null) body.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(t * 14f)) * 0.12f, 0f);
        if (d < stop + 0.6f)
        {
            fuseT = 0.8f;
            Sfx.Play("popup", 0.6f, 0.1f);
        }
    }

    void Explode()
    {
        if (exploded) return;
        exploded = true;
        Vector3 c = Center;
        ShockwaveFx.Spawn(transform.position, Radius + 1f, 2f);
        Fx.Burst(c, new Color(1f, 0.6f, 0.2f), 18, 8f, 0.25f);
        Fx.Burst(c, new Color(1f, 0.9f, 0.3f), 10, 6f, 0.2f);
        for (int i = 0; i < 5; i++) Fx.Smoke(c);
        Sfx.Play("bossdie", 0.6f, 0.2f);
        if (Game.I != null) Game.I.ui.Pow(c + Vector3.up * 0.6f, "БАБАХ!", new Color(1f, 0.55f, 0.2f), 72f);
        var p = Player.I;
        if (p != null && (p.transform.position + Vector3.up * 0.8f - c).magnitude < Radius) { p.Damage(16f); p.Shake(0.6f); }
        var lr = LevelRun.Current;
        if (lr != null && lr.objective != null && (lr.objective.transform.position - transform.position).magnitude < Radius + 1.3f)
            lr.objective.Damage(8f);
        var cols = Physics.OverlapSphere(c, Radius, 1 << Art.EnemyLayer, QueryTriggerInteraction.Ignore);
        foreach (var col in cols)
        {
            var e = col.GetComponentInParent<Enemy>();
            if (e != null && e != this) { e.Knock(e.Center - c, 8f); e.Hit(4f, e.Center - c); }
        }
        Die();
    }

    public override void Die()
    {
        if (dead) return;
        if (!exploded) { Explode(); return; }
        SetFlash(0f);
        base.Die();
    }
}
