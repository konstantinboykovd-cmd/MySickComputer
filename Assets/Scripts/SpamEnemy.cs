using UnityEngine;

// Flying angry envelope that spits letters.
public class SpamEnemy : Enemy
{
    public Transform wingL, wingR;
    float ang, t, shootCd = 1.5f, dirSign = 1f;
    bool inited;
    Vector3 vel;

    protected override float StunTime { get { return 0.08f; } }
    public override Vector3 Center { get { return transform.position; } }
    protected override void Idle() { }

    protected override void Tick(Player p)
    {
        float dt = Time.deltaTime;
        t += dt;
        Vector3 pp = p.transform.position;
        if (!inited)
        {
            inited = true;
            Vector3 rel = transform.position - pp;
            ang = Mathf.Atan2(rel.z, rel.x);
            dirSign = Random.value < 0.5f ? -1f : 1f;
        }
        ang += dt * 0.45f * dirSign;
        Vector3 target = pp + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * 9f;
        target.y = pp.y + 3.2f + Mathf.Sin(t * 2f) * 0.5f;
        if (LevelRun.Current != null) target = LevelRun.Current.Clamp(target);
        Vector3 to = target - transform.position;
        vel = Vector3.Lerp(vel, Vector3.ClampMagnitude(to * 1.5f, 6f), 1f - Mathf.Exp(-3f * dt));
        transform.position += vel * dt;
        Vector3 aim = pp + Vector3.up * 1.3f - transform.position;
        if (aim.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(aim), 1f - Mathf.Exp(-6f * dt));
        float flap = Mathf.Sin(t * 22f) * 35f;
        if (wingL != null) wingL.localRotation = Quaternion.Euler(0f, 0f, flap);
        if (wingR != null) wingR.localRotation = Quaternion.Euler(0f, 0f, -flap);
        shootCd -= dt;
        if (shootCd <= 0f && aim.magnitude < 28f)
        {
            shootCd = Random.Range(1.8f, 2.6f);
            EnemyShot.Fire(transform.position + transform.forward * 0.5f, aim, 12f, 8f, true);
            Sfx.Play("spit", 0.6f);
        }
    }

    public override void Hit(float dmg, Vector3 dir)
    {
        base.Hit(dmg, dir);
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f) vel += dir.normalized * 3f;
    }
}
