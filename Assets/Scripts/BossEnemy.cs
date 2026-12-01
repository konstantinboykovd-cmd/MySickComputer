using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Mega-Virus sitting on the processor. Three phases.
public class BossEnemy : Enemy
{
    public Transform body;
    public Renderer bodyRend;
    public Spinner fan;
    public Vector3 home;
    int phase = 1;
    float atk = 3f, atk2 = 4f, summon = 6f, t;

    protected override float StunTime { get { return 0f; } }
    protected override bool HasMarker { get { return false; } }
    public override Vector3 Center { get { return transform.position; } }
    protected override void Idle() { }

    protected override void Tick(Player p)
    {
        float dt = Time.deltaTime;
        t += dt;
        transform.position = home + Vector3.up * Mathf.Sin(t * 1.3f) * 0.5f;
        Vector3 to = p.transform.position - transform.position;
        to.y = 0f;
        if (to.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), 1f - Mathf.Exp(-2.5f * dt));
        if (body != null)
        {
            float w = Mathf.Sin(t * 3f) * 0.04f;
            body.localScale = new Vector3(1f + w, 1f - w, 1f + w);
        }

        float f = hp / maxHp;
        int np = f > 0.66f ? 1 : (f > 0.33f ? 2 : 3);
        if (np != phase) { phase = np; Rage(p); }

        Vector3 head = p.transform.position + Vector3.up * 1.1f;
        Vector3 mouth = transform.position + transform.forward * 2.1f - Vector3.up * 0.5f;
        atk -= dt; atk2 -= dt; summon -= dt;
        if (phase == 1)
        {
            if (atk <= 0f) { atk = 1.7f; Fan(mouth, head, 5, 12f, 11f); }
        }
        else if (phase == 2)
        {
            if (atk <= 0f) { atk = 2.3f; Ring(p, 14, 8.5f); }
            if (atk2 <= 0f) { atk2 = 3.1f; Fan(mouth, head, 3, 10f, 12f); }
            if (summon <= 0f) { summon = 9f; Summon(); }
        }
        else
        {
            Vector3 pull = home - p.transform.position;
            pull.y = 0f;
            if (pull.magnitude > 3f) p.AddPull(pull.normalized * 3.4f);
            if (atk <= 0f) { atk = 1.1f; Fan(mouth, head, 3, 9f, 13f); }
            if (atk2 <= 0f) { atk2 = 3.2f; Ring(p, 16, 9f); }
            if (summon <= 0f) { summon = 11f; Summon(); }
        }
    }

    void Fan(Vector3 from, Vector3 target, int n, float spread, float speed)
    {
        Vector3 dir = (target - from).normalized;
        for (int i = 0; i < n; i++)
        {
            float a = (i - (n - 1) * 0.5f) * spread;
            EnemyShot.Fire(from, Quaternion.AngleAxis(a, Vector3.up) * dir, speed, 10f, false);
        }
        Sfx.Play("spit", 0.8f, 0.1f);
    }

    void Ring(Player p, int n, float speed)
    {
        Vector3 c = new Vector3(transform.position.x, p.transform.position.y + 1.1f, transform.position.z);
        float off = t * 40f;
        for (int i = 0; i < n; i++)
        {
            Vector3 d = Quaternion.Euler(0f, off + i * 360f / n, 0f) * Vector3.forward;
            EnemyShot.Fire(c + d * 2.6f, d, speed, 10f, false);
        }
        Sfx.Play("wave", 0.6f, 0.1f);
    }

    void Summon()
    {
        var lr = LevelRun.Current;
        if (lr == null || Enemy.All.Count >= 9) return;
        for (int i = 0; i < 3; i++) lr.SpawnNow(EnemyKind.Bug, lr.PickSpawn());
        if (phase >= 2) lr.SpawnNow(Random.value < 0.5f ? EnemyKind.Popup : EnemyKind.Glitch, lr.PickSpawn());
        if (phase >= 3) lr.SpawnNow(EnemyKind.Bomb, lr.PickSpawn());
        Sfx.Play("popup", 0.8f, 0f);
    }

    void Rage(Player p)
    {
        Sfx.Play("roar", 1f, 0f);
        Sfx.Play("laugh", 0.9f, 0f);
        if (Game.I != null) Game.I.ui.Pow(transform.position + Vector3.up * 3f, "ГРРР!", new Color(1f, 0.3f, 0.4f), 80f);
        p.Shake(0.7f);
        if (bodyRend != null)
            bodyRend.sharedMaterial = phase == 2 ? Art.Mat(new Color(0.95f, 0.25f, 0.45f), 0.03f, 0.15f) : Art.Mat(new Color(1f, 0.15f, 0.2f), 0.03f, 0.35f);
        if (fan != null) fan.speed = phase == 3 ? 600f : 260f;
        ShockwaveFx.Spawn(new Vector3(home.x, p.transform.position.y, home.z), 14f, 5f);
        Summon();
    }

    public override void Die()
    {
        if (dead) return;
        dead = true;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
        StartCoroutine(DeathSeq());
    }

    IEnumerator DeathSeq()
    {
        // Classic cartoon finisher: an anvil from the sky
        var anvil = new GameObject("Anvil").transform;
        if (Game.I != null) anvil.SetParent(Game.I.World, false);
        var am = Art.Mat(new Color(0.35f, 0.36f, 0.42f), 0.04f);
        Art.Box(anvil, new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.5f, 1.1f), am);
        Art.Box(anvil, new Vector3(0f, 0.55f, 0f), new Vector3(0.7f, 0.6f, 0.7f), am);
        Art.Box(anvil, new Vector3(0f, 1.1f, 0f), new Vector3(2.8f, 0.55f, 1.2f), am);
        Art.Box(anvil, new Vector3(1.75f, 1.18f, 0f), new Vector3(0.9f, 0.35f, 0.7f), am, new Vector3(0f, 0f, -12f));
        Art.Box(anvil, new Vector3(0f, 0.65f, 0.36f), new Vector3(0.9f, 0.25f, 0.02f), Art.Mat(Color.white, 0f));
        anvil.localScale = Vector3.one * 1.5f;
        Vector3 top = transform.position + Vector3.up * 2.2f;
        Vector3 from = top + Vector3.up * 18f;
        for (float e = 0f; e < 0.55f; e += Time.deltaTime)
        {
            anvil.position = Vector3.Lerp(from, top, (e / 0.55f) * (e / 0.55f));
            yield return null;
        }
        anvil.position = top;
        Sfx.Play("kill", 1f, 0f);
        if (Game.I != null) Game.I.ui.Pow(top + Vector3.up * 1.5f, "БОНК!", new Color(1f, 0.85f, 0.3f), 90f);
        if (body != null) body.localScale = new Vector3(1.35f, 0.6f, 1.35f);
        if (Player.I != null) Player.I.Shake(0.8f);
        yield return new WaitForSeconds(0.35f);
        var adb = anvil.gameObject.AddComponent<Debris>();
        adb.vel = new Vector3(Random.Range(-3f, 3f), 6f, Random.Range(-3f, 3f));
        adb.life = 1.6f;
        adb.gravity = 18f;
        Sfx.Play("roar", 1f, 0f);
        var list = new List<Enemy>(Enemy.All);
        foreach (var e in list) if (e != null && e != this) e.Die();
        for (int i = EnemyShot.All.Count - 1; i >= 0; i--) if (EnemyShot.All[i] != null) Destroy(EnemyShot.All[i].gameObject);
        if (fan != null) fan.speed = 90f;
        for (int i = 0; i < 14; i++)
        {
            Fx.Burst(transform.position + Random.insideUnitSphere * 2.2f, i % 2 == 0 ? debrisColor : Color.white, 10, 7f, 0.3f);
            Sfx.Play("kill", 0.8f, 0.3f);
            if (body != null) body.localPosition = Random.insideUnitSphere * 0.3f;
            yield return new WaitForSeconds(0.12f);
        }
        Fx.Burst(transform.position, debrisColor, 30, 10f, 0.35f);
        Sfx.Play("bossdie", 1f, 0f);
        Sfx.Play("killbig", 1f, 0f);
        if (body != null) body.localPosition = Vector3.zero;
        Vector3 away = Player.I != null ? transform.position - Player.I.transform.position : Vector3.forward;
        if (model != null) FunnyDeath.Launch(model, transform.position, away, 1.6f);
        if (Game.I != null) Game.I.OnBossDefeated();
        Destroy(gameObject);
    }
}
