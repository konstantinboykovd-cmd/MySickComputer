using System.Collections;
using UnityEngine;

// Wooden horse on wheels: opens up and releases bugs, then charges.
public class TrojanEnemy : Enemy
{
    public Transform door;
    public Transform[] wheels;
    bool opened, opening;
    float atkCd, t;

    protected override float StunTime { get { return 0f; } }
    public override Vector3 Center { get { return transform.position + Vector3.up * 1.1f; } }

    protected override void Tick(Player p)
    {
        float dt = Time.deltaTime;
        t += dt;
        Objective core;
        Vector3 to = Goal(p, out core) - transform.position;
        to.y = 0f;
        float d = to.magnitude;
        Vector3 dir = d > 0.01f ? to / d : transform.forward;
        if (!opened && d < 11f) { opened = true; StartCoroutine(Open()); }
        float speed = opening ? 0f : (opened ? 4.2f : 2.6f);
        Vector3 v = rb.velocity;
        float stop = core != null ? 2.6f : 1.8f;
        Vector3 want = d > stop ? dir * speed : Vector3.zero;
        float k = 1f - Mathf.Exp(-5f * dt);
        rb.velocity = new Vector3(Mathf.Lerp(v.x, want.x, k), v.y, Mathf.Lerp(v.z, want.z, k));
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-4f * dt));
        float sp = new Vector2(rb.velocity.x, rb.velocity.z).magnitude;
        if (wheels != null)
            foreach (var w in wheels) if (w != null) w.Rotate(Vector3.up, sp * 200f * dt, Space.Self);
        if (model != null) model.localRotation = Quaternion.Euler(Mathf.Sin(t * 9f) * 3f * Mathf.Min(1f, sp), 0f, 0f);
        atkCd -= dt;
        if (d < stop + 0.4f && atkCd <= 0f)
        {
            atkCd = 1.1f;
            if (core != null) core.Damage(7f); else p.Damage(12f);
        }
    }

    IEnumerator Open()
    {
        opening = true;
        Sfx.Play("trojan", 0.8f);
        Quaternion r0 = door != null ? door.localRotation : Quaternion.identity;
        Quaternion r1 = r0 * Quaternion.Euler(0f, -110f, 0f);
        for (float e = 0f; e < 0.35f; e += Time.deltaTime)
        {
            if (door != null) door.localRotation = Quaternion.Slerp(r0, r1, e / 0.35f);
            yield return null;
        }
        for (int i = 0; i < 3; i++)
        {
            if (dead || LevelRun.Current == null) break;
            Vector3 pos = transform.position + transform.right * ((i - 1) * 1.3f) + transform.forward * 1.9f;
            pos.y = transform.position.y + 0.2f;
            LevelRun.Current.SpawnNow(EnemyKind.Bug, pos);
            yield return new WaitForSeconds(0.15f);
        }
        yield return new WaitForSeconds(0.4f);
        opening = false;
    }
}
