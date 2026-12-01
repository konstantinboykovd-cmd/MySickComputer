using System.Collections.Generic;
using UnityEngine;

// Runs a location: explore -> find the problem -> press E -> defend 30 s -> door opens.
// The boss level only tracks the boss.
public class LevelRun : MonoBehaviour
{
    public enum Phase { Explore, Defend, Done }
    public static LevelRun Current;

    public Vector3 playerStart;
    public float playerYaw;
    public readonly List<Vector3> spawns = new List<Vector3>();
    public readonly List<EnemyKind> roamKinds = new List<EnemyKind>();
    public readonly List<Vector3> roamPos = new List<Vector3>();
    public EnemyKind[] defendKinds = { EnemyKind.Bug };
    public float spawnInterval = 1.8f;
    public int maxAlive = 9;
    public float defendTime = 30f;
    public float wormAt = -1f;
    public float hpMul = 1f;
    public Objective objective;
    public ExitDoor door;
    public Rect area = new Rect(-20f, -20f, 40f, 40f);
    public float circle;
    public bool bossLevel;
    public BossEnemy boss;

    public Phase phase = Phase.Explore;
    public float timer;
    public bool Defending { get { return phase == Phase.Defend; } }
    public bool PromptVisible { get; private set; }

    float spawnT = 1f;
    int lastSec = -1;
    bool wormDone;

    void Awake() { Current = this; }
    void OnDestroy() { if (Current == this) Current = null; }

    void Start()
    {
        for (int i = 0; i < roamKinds.Count && i < roamPos.Count; i++)
            EnemyFactory.Spawn(roamKinds[i], roamPos[i], transform);
    }

    public static float Weight(EnemyKind k)
    {
        switch (k)
        {
            case EnemyKind.Bug: return 1f;
            case EnemyKind.Trojan: return 2f;
            case EnemyKind.Spam: return 1.5f;
            case EnemyKind.Popup: return 1.5f;
            case EnemyKind.Worm: return 6f;
            case EnemyKind.Bomb: return 1.5f;
            case EnemyKind.Glitch: return 1.5f;
            default: return 10f;
        }
    }

    public float Progress
    {
        get
        {
            if (bossLevel) return boss != null ? 1f - Mathf.Clamp01(boss.hp / boss.maxHp) : 1f;
            if (phase == Phase.Explore) return 0f;
            if (phase == Phase.Done) return 1f;
            return 1f - Mathf.Clamp01(timer / defendTime);
        }
    }

    public void OnKill(Enemy e) { }

    void Update()
    {
        PromptVisible = false;
        if (bossLevel) return;
        var p = Player.I;
        if (p == null || !p.Alive) return;
        float dt = Time.deltaTime;
        if (phase == Phase.Explore)
        {
            if (objective != null)
            {
                Vector3 d = p.transform.position - objective.ButtonPos;
                d.y = 0f;
                if (d.magnitude < 3.2f)
                {
                    PromptVisible = true;
                    if (Input.GetKeyDown(KeyCode.E)) StartDefense();
                }
            }
        }
        else if (phase == Phase.Defend)
        {
            timer -= dt;
            int sec = Mathf.CeilToInt(timer);
            if (sec != lastSec)
            {
                lastSec = sec;
                if (sec <= 5 && sec > 0) Sfx.Play("click", 0.8f, 0f);
            }
            spawnT -= dt;
            if (spawnT <= 0f)
            {
                spawnT = spawnInterval * Random.Range(0.7f, 1.3f);
                if (Enemy.All.Count < maxAlive) SpawnNow(defendKinds[Random.Range(0, defendKinds.Length)], PickSpawn());
            }
            if (wormAt > 0f && !wormDone && timer <= wormAt)
            {
                wormDone = true;
                SpawnNow(EnemyKind.Worm, PickSpawn());
            }
            if (timer <= 0f) Finish();
        }
    }

    void StartDefense()
    {
        phase = Phase.Defend;
        timer = defendTime;
        lastSec = -1;
        spawnT = 0.8f;
        objective.Activate();
        foreach (var e in Enemy.All) if (e != null) e.aggro = true;
    }

    void Finish()
    {
        phase = Phase.Done;
        timer = 0f;
        var list = new List<Enemy>(Enemy.All);
        foreach (var e in list) if (e != null) e.Die();
        for (int i = EnemyShot.All.Count - 1; i >= 0; i--) if (EnemyShot.All[i] != null) Destroy(EnemyShot.All[i].gameObject);
        objective.Fix();
        if (door != null) door.Open();
        Sfx.Play("win", 1f, 0f);
    }

    public Vector3 PickSpawn()
    {
        Vector3 pp = Player.I != null ? Player.I.transform.position : playerStart;
        var good = new List<Vector3>();
        foreach (var s in spawns)
        {
            float d = new Vector2(s.x - pp.x, s.z - pp.z).magnitude;
            if (d > 7f && d < 40f) good.Add(s);
        }
        if (good.Count == 0) good.AddRange(spawns);
        if (good.Count == 0) return pp + Vector3.forward * 10f;
        var pt = good[Random.Range(0, good.Count)];
        return pt + new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-1.2f, 1.2f));
    }

    public Enemy SpawnNow(EnemyKind k, Vector3 pos)
    {
        Fx.SpawnRing(pos, new Color(0.8f, 0.3f, 1f));
        Sfx.Play("pop", 0.35f, 0.2f);
        var e = EnemyFactory.Spawn(k, pos, transform);
        e.aggro = true;
        return e;
    }

    public Vector3 Clamp(Vector3 p)
    {
        if (circle > 0f)
        {
            Vector2 f = new Vector2(p.x, p.z);
            if (f.magnitude > circle) { f = f.normalized * circle; p.x = f.x; p.z = f.y; }
            return p;
        }
        p.x = Mathf.Clamp(p.x, area.xMin, area.xMax);
        p.z = Mathf.Clamp(p.z, area.yMin, area.yMax);
        return p;
    }
}
