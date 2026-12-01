using System.Collections.Generic;
using UnityEngine;

public enum EnemyKind { Bug, Trojan, Spam, Popup, Worm, Boss, Bomb, Glitch }

// Base class for all viruses.
public abstract class Enemy : MonoBehaviour
{
    public static readonly List<Enemy> All = new List<Enemy>();
    public float hp = 3f, maxHp = 3f, weight = 1f;
    public Transform model;
    public Color debrisColor = new Color(0.62f, 0.27f, 0.95f);
    public float dropChance = 0.15f;
    public bool aggro;

    protected Rigidbody rb;
    protected bool dead;
    protected float stun;
    protected virtual float StunTime { get { return 0.1f; } }
    public virtual Vector3 Center { get { return transform.position + Vector3.up * 0.6f; } }
    public bool IsDead { get { return dead; } }
    protected bool Ready { get { return spawnT >= SpawnDur; } }

    Renderer[] rends;
    MaterialPropertyBlock mpb;
    float flash, spawnT;
    const float SpawnDur = 0.45f;

    protected virtual void Awake() { }
    protected virtual void OnEnable() { All.Add(this); }
    protected virtual void OnDisable() { All.Remove(this); }

    public static readonly Color Rim = new Color(1f, 0.95f, 0.7f, 1.1f);
    bool marked;

    protected virtual Transform MarkerParent { get { return transform; } }
    protected virtual bool HasMarker { get { return true; } }

    // Bright floating marker above the enemy so it is visible on any background.
    void AddMarker()
    {
        marked = true;
        if (!HasMarker || rends == null) return;
        bool any = false;
        Bounds b = new Bounds();
        foreach (var r in rends)
        {
            if (r == null) continue;
            if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
        }
        if (!any) return;
        var g = new GameObject("Marker");
        g.transform.SetParent(MarkerParent, false);
        g.transform.position = new Vector3(transform.position.x, b.max.y + 0.55f, transform.position.z);
        if (MarkerParent != transform) g.transform.position = MarkerParent.position + Vector3.up * (b.extents.y * 0.3f + 1.2f);
        var m = Art.Mat(new Color(1f, 0.15f, 0.25f), 0.02f, 0.9f);
        Art.Box(g.transform, Vector3.zero, new Vector3(0.26f, 0.26f, 0.26f), m, new Vector3(45f, 0f, 45f));
        Art.NoShadows(g);
        g.AddComponent<Spinner>().speed = 180f;
        var bo = g.AddComponent<Bobber>();
        bo.amp = 0.12f;
        bo.freq = 4f;
    }

    public void Init()
    {
        rends = GetComponentsInChildren<Renderer>();
        mpb = new MaterialPropertyBlock();
        mpb.SetColor("_RimColor", Rim);
        mpb.SetFloat("_Flash", 0f);
        foreach (var r in rends) if (r != null) r.SetPropertyBlock(mpb);
        rb = GetComponent<Rigidbody>();
        if (model != null) model.localScale = Vector3.zero;
    }

    protected virtual void Update()
    {
        if (dead) return;
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        if (spawnT < SpawnDur)
        {
            spawnT += dt;
            if (model != null) model.localScale = Vector3.one * (spawnT >= SpawnDur ? 1f : Ease.OutBack(spawnT / SpawnDur));
        }
        if (flash > 0f) { flash = Mathf.Max(0f, flash - dt * 7f); SetFlash(flash); }
        if (Ready && !marked) AddMarker();
        var p = Player.I;
        if (p == null || !p.Alive || !Ready) { Idle(); return; }
        if (!aggro)
        {
            var lr = LevelRun.Current;
            Vector3 d = p.transform.position - transform.position;
            d.y = 0f;
            if ((lr != null && (lr.bossLevel || lr.Defending)) || d.magnitude < 13f) aggro = true;
            else { Idle(); return; }
        }
        if (stun > 0f) { stun -= dt; return; }
        Tick(p);
    }

    // Where to go: the player, or the problem being defended if it is closer.
    protected Vector3 Goal(Player p, out Objective core)
    {
        core = null;
        var lr = LevelRun.Current;
        Vector3 pp = p.transform.position;
        if (lr != null && lr.Defending && lr.objective != null)
        {
            Vector3 c = lr.objective.transform.position;
            Vector3 me = transform.position;
            float dp = new Vector2(pp.x - me.x, pp.z - me.z).magnitude;
            float dc = new Vector2(c.x - me.x, c.z - me.z).magnitude;
            if (dc < dp * 1.3f) { core = lr.objective; return c; }
        }
        return pp;
    }

    protected virtual void Idle()
    {
        if (rb != null && !rb.isKinematic) rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
    }

    protected abstract void Tick(Player p);

    protected void SetFlash(float f)
    {
        if (rends == null) return;
        mpb.SetFloat("_Flash", f);
        for (int i = 0; i < rends.Length; i++) if (rends[i] != null) rends[i].SetPropertyBlock(mpb);
    }

    public virtual void Hit(float dmg, Vector3 dir)
    {
        if (dead) return;
        hp -= dmg;
        aggro = true;
        flash = 1f;
        SetFlash(1f);
        stun = StunTime;
        Sfx.Play("hitbeep", 0.4f, 0.15f);
        if (Game.I != null) Game.I.ui.HitMarker();
        if (hp <= 0f) Die();
        else Knock(dir, 1.5f);
    }

    public void Stun(float t) { stun = Mathf.Max(stun, t); }

    public void Knock(Vector3 dir, float force)
    {
        if (rb == null || rb.isKinematic || dead) return;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;
        rb.AddForce(dir.normalized * force + Vector3.up * force * 0.25f, ForceMode.VelocityChange);
    }

    public virtual void Die()
    {
        if (dead) return;
        dead = true;
        bool big = this is TrojanEnemy || this is WormEnemy;
        Sfx.Play(big ? "killbig" : "kill", 0.8f, 0.15f);
        Fx.Burst(Center, debrisColor, 6, 4f, 0.12f);
        if (Game.I != null) Game.I.ui.Pow(Center + Vector3.up * 0.4f, UIKit.KillWords[Random.Range(0, UIKit.KillWords.Length)], debrisColor, big ? 66f : 52f);
        if (LevelRun.Current != null) LevelRun.Current.OnKill(this);
        if (Random.value < dropChance) Pickup.Spawn(Center);
        Vector3 away = Player.I != null ? Center - Player.I.transform.position : Random.onUnitSphere;
        if (model != null) FunnyDeath.Launch(model, Center, away, big ? 1.2f : 1f);
        Destroy(gameObject);
    }
}
