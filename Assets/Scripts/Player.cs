using System.Collections.Generic;
using UnityEngine;

// First-person Flashka with the antivirus blaster.
public class Player : MonoBehaviour
{
    public static Player I;
    public float hp = 100f, maxHp = 100f;
    public bool controlsEnabled = true;
    public bool Alive { get { return hp > 0f; } }
    public const float WaveCooldown = 6f;
    public float WaveReady { get { return 1f - Mathf.Clamp01(waveCd / WaveCooldown); } }

    const float Speed = 7f, JumpV = 8.5f, Gravity = -24f, Sens = 2.2f;

    CharacterController cc;
    Transform head, gun, gunTip;
    GameObject muzzleFlash;
    Camera cam;
    float yaw, pitch, vy, fireCd, waveCd, recoil, bobT, shake, hurtCd, flashT, fovKick;
    Vector3 hvel, pull, spawnPos;
    readonly Vector3 gunRest = new Vector3(0.28f, -0.26f, 0.55f);

    public static Player Create(Vector3 pos, float yawDeg, Camera cam, Transform parent)
    {
        var g = new GameObject("Player");
        g.layer = Art.PlayerLayer;
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        var p = g.AddComponent<Player>();
        p.Setup(cam, yawDeg);
        return p;
    }

    void Setup(Camera c, float yawDeg)
    {
        I = this;
        cam = c;
        spawnPos = transform.position;
        yaw = yawDeg;
        cc = gameObject.AddComponent<CharacterController>();
        cc.height = 1.7f;
        cc.radius = 0.4f;
        cc.center = new Vector3(0f, 0.85f, 0f);
        cc.stepOffset = 0.4f;
        cc.slopeLimit = 50f;
        head = new GameObject("Head").transform;
        head.SetParent(transform, false);
        head.localPosition = new Vector3(0f, 1.5f, 0f);
        cam.transform.SetParent(head, false);
        cam.transform.localPosition = Vector3.zero;
        cam.transform.localRotation = Quaternion.identity;
        cam.fieldOfView = 75f;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        BuildGun();
    }

    void OnDestroy()
    {
        if (I == this) I = null;
    }

    void BuildGun()
    {
        gun = new GameObject("Gun").transform;
        gun.SetParent(head, false);
        gun.localPosition = gunRest;
        var blue = Art.Mat(new Color(0.2f, 0.55f, 1f), 0.006f);
        var dark = Art.Mat(new Color(0.1f, 0.3f, 0.78f), 0.006f);
        var glow = Art.Glow(new Color(0.3f, 1f, 0.5f), 1.2f);
        var metal = Art.Mat(new Color(0.82f, 0.84f, 0.9f), 0.006f);
        Art.Box(gun, Vector3.zero, new Vector3(0.14f, 0.14f, 0.42f), blue);
        Art.Box(gun, new Vector3(0f, -0.12f, -0.08f), new Vector3(0.1f, 0.18f, 0.1f), dark, new Vector3(15f, 0f, 0f));
        Art.Box(gun, new Vector3(0f, 0.09f, -0.02f), new Vector3(0.06f, 0.04f, 0.25f), dark);
        Art.Cyl(gun, new Vector3(0f, 0f, 0.25f), new Vector3(0.12f, 0.05f, 0.12f), dark, new Vector3(90f, 0f, 0f));
        Art.Cyl(gun, new Vector3(0f, 0f, 0.3f), new Vector3(0.07f, 0.03f, 0.07f), glow, new Vector3(90f, 0f, 0f));
        Art.Box(gun, new Vector3(0.072f, 0f, 0.03f), new Vector3(0.005f, 0.03f, 0.3f), glow);
        Art.Box(gun, new Vector3(-0.072f, 0f, 0.03f), new Vector3(0.005f, 0.03f, 0.3f), glow);
        Art.Box(gun, new Vector3(0f, 0f, -0.23f), new Vector3(0.09f, 0.07f, 0.06f), metal);
        gunTip = new GameObject("Tip").transform;
        gunTip.SetParent(gun, false);
        gunTip.localPosition = new Vector3(0f, 0f, 0.36f);
        muzzleFlash = new GameObject("Muzzle");
        muzzleFlash.transform.SetParent(gunTip, false);
        ShotFx.Halo(muzzleFlash.transform, new Color(0.45f, 1f, 0.6f), 0.7f);
        var mc = Art.Ball(muzzleFlash.transform, Vector3.forward * 0.05f, new Vector3(0.1f, 0.1f, 0.3f), Art.Glow(Color.white, 1.5f));
        var ml = new GameObject("MuzzleLight").AddComponent<Light>();
        ml.transform.SetParent(muzzleFlash.transform, false);
        ml.type = LightType.Point;
        ml.color = new Color(0.45f, 1f, 0.6f);
        ml.range = 4f;
        ml.intensity = 2f;
        muzzleFlash.SetActive(false);
        Art.NoShadows(gun.gameObject);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f || !Alive) return;

        if (controlsEnabled)
        {
            yaw += Input.GetAxis("Mouse X") * Sens;
            pitch -= Input.GetAxis("Mouse Y") * Sens;
            pitch = Mathf.Clamp(pitch, -85f, 85f);
        }
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        head.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        Vector3 input = controlsEnabled ? new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")) : Vector3.zero;
        input = Vector3.ClampMagnitude(input, 1f);
        Vector3 want = transform.TransformDirection(input) * Speed;
        hvel = Vector3.Lerp(hvel, want, 1f - Mathf.Exp(-12f * dt));
        if (cc.isGrounded)
        {
            if (vy < 0f) vy = -2f;
            if (controlsEnabled && Input.GetButtonDown("Jump")) { vy = JumpV; Sfx.Play("jump", 0.35f); }
        }
        vy += Gravity * dt;
        cc.Move((hvel + pull + Vector3.up * vy) * dt);
        pull = Vector3.zero;

        if (transform.position.y < -15f)
        {
            cc.enabled = false;
            transform.position = spawnPos;
            cc.enabled = true;
            vy = 0f;
            Damage(15f);
        }

        fireCd -= dt; waveCd -= dt; hurtCd -= dt;
        if (controlsEnabled && Input.GetMouseButton(0) && fireCd <= 0f) Fire();
        if (controlsEnabled && Input.GetMouseButtonDown(1) && waveCd <= 0f) Wave();

        AnimateGun(dt, input.sqrMagnitude > 0.01f && cc.isGrounded);
        shake = Mathf.Max(0f, shake - dt * 2.5f);
        cam.transform.localPosition = Random.insideUnitSphere * shake * 0.12f;
        fovKick = Mathf.MoveTowards(fovKick, 0f, dt * 3f);
        cam.fieldOfView = 75f + Mathf.Sin(fovKick * Mathf.PI) * 7f;
    }

    void Fire()
    {
        fireCd = 0.13f;
        Ray r = new Ray(cam.transform.position, cam.transform.forward);
        Vector3 target = r.origin + r.direction * 120f;
        RaycastHit hit;
        recoil = 1f;
        flashT = 0.04f;
        shake = Mathf.Max(shake, 0.06f);
        Sfx.Play("shoot", 0.32f, 0.08f);
        if (Physics.Raycast(r, out hit, 120f, PlayerShot.Mask, QueryTriggerInteraction.Ignore))
        {
            target = hit.point;
            // Point-blank: hit instantly (the muzzle may already be inside the enemy).
            var e = hit.collider.GetComponentInParent<Enemy>();
            if (e != null && hit.distance < 3f)
            {
                e.Hit(1f, r.direction);
                ShotFx.Impact(hit.point - r.direction * 0.1f, new Color(0.4f, 1f, 0.55f), 1.3f);
                return;
            }
        }
        Vector3 muzzle = gunTip.position;
        Vector3 dir = (target - muzzle).normalized;
        if (Vector3.Dot(dir, cam.transform.forward) < 0.5f) dir = cam.transform.forward;
        PlayerShot.Fire(muzzle, dir, transform.parent);
    }

    void Wave()
    {
        waveCd = WaveCooldown;
        Vector3 c = transform.position + Vector3.up * 0.8f;
        var cols = Physics.OverlapSphere(c, 7f, 1 << Art.EnemyLayer, QueryTriggerInteraction.Ignore);
        var done = new HashSet<Enemy>();
        foreach (var col in cols)
        {
            var e = col.GetComponentInParent<Enemy>();
            if (e == null || !done.Add(e)) continue;
            Vector3 d = e.Center - transform.position;
            e.Knock(d, 9f);
            e.Hit(3f, d);
            if (!e.IsDead && !(e is BossEnemy)) { e.Stun(1.4f); Dizzy.Attach(e, 1.4f); }
        }
        for (int i = EnemyShot.All.Count - 1; i >= 0; i--)
        {
            var s = EnemyShot.All[i];
            if (s != null && (s.transform.position - c).sqrMagnitude < 64f) Destroy(s.gameObject);
        }
        ShockwaveFx.Spawn(transform.position, 7.5f, 3f);
        Sfx.Play("wave", 0.8f, 0f);
        shake = 0.45f;
        fovKick = 1f;
        if (Game.I != null) Game.I.ui.Pow(cam.transform.position + cam.transform.forward * 4f - Vector3.up * 0.8f, "ВЖУХ!", new Color(0.35f, 1f, 0.9f), 64f);
    }

    void AnimateGun(float dt, bool moving)
    {
        recoil = Mathf.MoveTowards(recoil, 0f, dt * 8f);
        if (moving) bobT += dt * 10f;
        float bx = moving ? Mathf.Sin(bobT) * 0.015f : 0f;
        float by = moving ? Mathf.Abs(Mathf.Cos(bobT)) * 0.012f : Mathf.Sin(Time.time * 2f) * 0.004f;
        gun.localPosition = gunRest + new Vector3(bx, by, -recoil * 0.08f);
        gun.localRotation = Quaternion.Euler(-recoil * 8f, 0f, 0f);
        flashT -= dt;
        muzzleFlash.SetActive(flashT > 0f);
    }

    public void Damage(float d)
    {
        if (!Alive || hurtCd > 0f) return;
        hp -= d;
        hurtCd = 0.25f;
        shake = 0.5f;
        Sfx.Play("hurt", 0.7f);
        if (Game.I != null) Game.I.ui.DamageFlash();
        if (hp <= 0f)
        {
            hp = 0f;
            if (Game.I != null) Game.I.OnPlayerDied();
        }
    }

    public void Heal(float a) { hp = Mathf.Min(maxHp, hp + a); }
    public void AddPull(Vector3 v) { pull += v; }
    public void Shake(float s) { shake = Mathf.Max(shake, s); }
}
