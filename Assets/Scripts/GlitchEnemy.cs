using System.Collections;
using UnityEngine;

// Glitch: a flickering pixel cluster that teleports around you and fires quick bursts.
public class GlitchEnemy : Enemy
{
    public Transform[] cubes;
    Vector3[] home;
    float tpT = 2.5f, shootT = 1.4f, t;

    public override Vector3 Center { get { return transform.position; } }
    protected override void Idle() { }

    protected override void Tick(Player p)
    {
        float dt = Time.deltaTime;
        t += dt;
        if (home == null && cubes != null)
        {
            home = new Vector3[cubes.Length];
            for (int i = 0; i < cubes.Length; i++) home[i] = cubes[i].localPosition;
        }
        if (cubes != null && Random.value < 0.3f)
            for (int i = 0; i < cubes.Length; i++)
                if (cubes[i] != null) cubes[i].localPosition = home[i] + Random.insideUnitSphere * 0.12f;
        Vector3 aim = p.transform.position + Vector3.up * 1.2f - transform.position;
        if (aim.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(aim), 1f - Mathf.Exp(-8f * dt));
        transform.position += Vector3.up * Mathf.Sin(t * 3f) * 0.3f * dt;

        tpT -= dt;
        if (tpT <= 0f)
        {
            tpT = Random.Range(2.5f, 3.6f);
            Fx.Burst(transform.position, new Color(0.3f, 1f, 0.9f), 8, 4f, 0.15f);
            Vector2 r = Random.insideUnitCircle.normalized * Random.Range(6f, 10f);
            Vector3 np = p.transform.position + new Vector3(r.x, 2.4f, r.y);
            if (LevelRun.Current != null) np = LevelRun.Current.Clamp(np);
            transform.position = np;
            Fx.Burst(np, new Color(1f, 0.3f, 0.9f), 8, 4f, 0.15f);
            Sfx.Play("glitch", 0.35f, 0.2f);
        }
        shootT -= dt;
        if (shootT <= 0f)
        {
            shootT = Random.Range(1.8f, 2.6f);
            StartCoroutine(Burst3());
        }
    }

    IEnumerator Burst3()
    {
        for (int i = 0; i < 3; i++)
        {
            var p = Player.I;
            if (dead || p == null) yield break;
            Vector3 aim = p.transform.position + Vector3.up * 1.2f - transform.position;
            EnemyShot.Fire(transform.position + aim.normalized * 0.8f, aim, 14f, 5f, false);
            Sfx.Play("click", 0.4f, 0.2f);
            yield return new WaitForSeconds(0.13f);
        }
    }
}
