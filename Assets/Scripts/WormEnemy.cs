using System.Collections.Generic;
using UnityEngine;

// Big segmented worm (mini-boss of the hard disk).
public class WormEnemy : Enemy
{
    public Transform head;
    public List<Transform> segs = new List<Transform>();
    readonly List<Vector3> trail = new List<Vector3>();
    float t, atkCd;
    const float Spacing = 0.8f, SpeedV = 5.5f;

    protected override float StunTime { get { return 0f; } }
    protected override Transform MarkerParent { get { return head != null ? head : transform; } }
    public override Vector3 Center { get { return head != null ? head.position : transform.position; } }
    protected override void Idle() { }

    public void InitTrail()
    {
        trail.Clear();
        Vector3 back = -head.forward;
        for (int i = 0; i <= segs.Count + 2; i++) trail.Add(head.position + back * i * Spacing);
        Place();
    }

    protected override void Tick(Player p)
    {
        float dt = Time.deltaTime;
        t += dt;
        Vector3 h0 = head.position;
        Objective core;
        Vector3 goal = Goal(p, out core);
        Vector3 to = goal - h0;
        to.y = 0f;
        Vector3 dir = to.sqrMagnitude > 0.01f ? to.normalized : head.forward;
        Vector3 side = Vector3.Cross(Vector3.up, dir);
        Vector3 move = (dir + side * Mathf.Sin(t * 2.2f) * 0.9f).normalized;
        Vector3 np = h0 + move * SpeedV * dt;
        if (LevelRun.Current != null) np = LevelRun.Current.Clamp(np);
        np.y = p.transform.position.y + 0.8f + Mathf.Sin(t * 6f) * 0.12f;
        head.position = np;
        Vector3 fl = np - h0;
        fl.y = 0f;
        if (fl.sqrMagnitude > 0.000001f) head.rotation = Quaternion.LookRotation(fl);
        if (trail.Count == 0 || (trail[0] - np).sqrMagnitude > 0.04f)
        {
            trail.Insert(0, np);
            if (trail.Count > 400) trail.RemoveAt(trail.Count - 1);
        }
        Place();

        Vector3 pc = p.transform.position + Vector3.up * 0.8f;
        atkCd -= dt;
        if (atkCd <= 0f)
        {
            bool touch = (head.position - pc).sqrMagnitude < 1.5f * 1.5f;
            for (int i = 0; i < segs.Count && !touch; i++)
                if ((segs[i].position - pc).sqrMagnitude < 1.1f * 1.1f) touch = true;
            if (touch) { atkCd = 1f; p.Damage(12f); }
            else if (core != null && new Vector2(head.position.x - goal.x, head.position.z - goal.z).magnitude < 2.4f)
            {
                atkCd = 1f;
                core.Damage(8f);
            }
        }
    }

    void Place()
    {
        int si = 0;
        float need = Spacing, acc = 0f;
        Vector3 prev = head.position;
        for (int j = 0; j < trail.Count && si < segs.Count; j++)
        {
            Vector3 cur = trail[j];
            float len = Vector3.Distance(prev, cur);
            while (si < segs.Count && acc + len >= need)
            {
                float k = len > 0.0001f ? (need - acc) / len : 0f;
                Vector3 pos = Vector3.Lerp(prev, cur, k);
                pos.y -= 0.25f * si / segs.Count;
                segs[si].position = pos;
                si++;
                need += Spacing;
            }
            acc += len;
            prev = cur;
        }
        for (; si < segs.Count; si++) segs[si].position = prev;
    }

    public override void Die()
    {
        if (dead) return;
        Vector3 away = Player.I != null ? Center - Player.I.transform.position : Vector3.forward;
        foreach (var s in segs) if (s != null) FunnyDeath.Launch(s, s.position, away, 0.8f);
        if (head != null) FunnyDeath.Launch(head, head.position, away, 1.2f);
        base.Die();
    }
}
