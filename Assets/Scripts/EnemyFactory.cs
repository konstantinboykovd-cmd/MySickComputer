using UnityEngine;

// Builds every virus out of simple cartoon shapes. Enemies face +Z.
public static class EnemyFactory
{
    static readonly Color Purple = new Color(0.62f, 0.27f, 0.95f);

    public static Enemy Spawn(EnemyKind k, Vector3 pos, Transform parent)
    {
        if (k == EnemyKind.Spam || k == EnemyKind.Popup) pos.y += 3f;
        if (k == EnemyKind.Glitch) pos.y += 2.4f;
        Enemy e;
        switch (k)
        {
            case EnemyKind.Bug: e = Bug(pos, parent); break;
            case EnemyKind.Trojan: e = Trojan(pos, parent); break;
            case EnemyKind.Spam: e = Spam(pos, parent); break;
            case EnemyKind.Popup: e = Popup(pos, parent); break;
            case EnemyKind.Worm: e = Worm(pos, parent); break;
            case EnemyKind.Bomb: e = Bomb(pos, parent); break;
            case EnemyKind.Glitch: e = Glitch(pos, parent); break;
            default: e = Boss(pos, parent); break;
        }
        e.weight = LevelRun.Weight(k);
        if (k != EnemyKind.Boss && LevelRun.Current != null && LevelRun.Current.hpMul != 1f)
            e.hp = e.maxHp = Mathf.Max(1f, Mathf.Round(e.maxHp * LevelRun.Current.hpMul));
        Art.SetLayer(e.gameObject, Art.EnemyLayer);
        e.Init();
        var w = e as WormEnemy;
        if (w != null) w.InitTrail();
        return e;
    }

    static GameObject Root(string name, Vector3 pos, Transform parent, out Transform model)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        if (Player.I != null)
        {
            Vector3 d = Player.I.transform.position - pos;
            d.y = 0f;
            if (d.sqrMagnitude > 0.01f) g.transform.rotation = Quaternion.LookRotation(d);
        }
        model = new GameObject("Model").transform;
        model.SetParent(g.transform, false);
        return g;
    }

    static void Eyes(Transform p, float x, float y, float z, float size, bool angry)
    {
        var white = Art.Mat(Color.white, 0.01f);
        var black = Art.Mat(new Color(0.05f, 0.05f, 0.08f), 0f);
        var brow = Art.Mat(new Color(0.12f, 0.06f, 0.18f), 0f);
        for (int s = -1; s <= 1; s += 2)
        {
            Art.Ball(p, new Vector3(s * x, y, z), new Vector3(size, size * 1.1f, size * 0.6f), white);
            Art.Ball(p, new Vector3(s * x, y - size * 0.05f, z + size * 0.25f), new Vector3(size * 0.5f, size * 0.55f, size * 0.25f), black);
            Art.Ball(p, new Vector3(s * x + size * 0.1f, y + size * 0.15f, z + size * 0.33f), Vector3.one * size * 0.15f, white);
            if (angry)
                Art.Box(p, new Vector3(s * x, y + size * 0.62f, z + size * 0.15f), new Vector3(size * 1.1f, size * 0.2f, size * 0.25f), brow, new Vector3(0f, 0f, s * 20f));
        }
    }

    static readonly Color[] BugColors =
    {
        new Color(0.62f, 0.27f, 0.95f), new Color(0.45f, 0.9f, 0.3f), new Color(1f, 0.55f, 0.2f),
        new Color(0.3f, 0.6f, 1f), new Color(1f, 0.3f, 0.5f), new Color(1f, 0.85f, 0.25f)
    };

    // Bug flavours: 0 classic, 1 tiny cyclops, 2 fat horned, 3 springy hopper, 4 spiky, 5 cool in sunglasses
    static Enemy Bug(Vector3 pos, Transform parent)
    {
        int v = Random.Range(0, 6);
        Transform model;
        var g = Root("Bug", pos, parent, out model);
        var body = new GameObject("Body").transform;
        body.SetParent(model, false);
        Color c = BugColors[v];
        var fur = Art.Mat(c, 0.025f);
        var fur2 = Art.Mat(c * 0.72f, 0.02f);
        var dark = Art.Mat(new Color(0.15f, 0.08f, 0.22f), 0.01f);
        var white = Art.Mat(Color.white, 0.01f);
        var lime = Art.Glow(new Color(0.7f, 1f, 0.3f), 1f);
        var black = Art.Mat(new Color(0.05f, 0.05f, 0.08f), 0.01f);

        Art.Ball(body, new Vector3(0f, 0.55f, 0f), new Vector3(0.95f, 0.85f, 0.95f), fur);
        // legs
        for (int s = -1; s <= 1; s += 2)
            for (int j = 0; j < 3; j++)
            {
                if (v == 3) continue;
                Art.Box(body, new Vector3(s * 0.42f, 0.17f, -0.25f + j * 0.25f), new Vector3(0.35f, 0.06f, 0.06f), dark, new Vector3(0f, 0f, s * -25f));
            }

        switch (v)
        {
            case 1: // tiny cyclops
                Art.Ball(body, new Vector3(0f, 0.68f, 0.36f), new Vector3(0.48f, 0.5f, 0.3f), white);
                Art.Ball(body, new Vector3(0f, 0.66f, 0.5f), new Vector3(0.24f, 0.26f, 0.1f), black);
                Art.Ball(body, new Vector3(0.06f, 0.73f, 0.54f), Vector3.one * 0.07f, white);
                Art.Box(body, new Vector3(0f, 0.4f, 0.44f), new Vector3(0.2f, 0.06f, 0.05f), dark);
                Art.Cyl(body, new Vector3(0f, 1.05f, 0.05f), new Vector3(0.03f, 0.16f, 0.03f), dark);
                Art.Ball(body, new Vector3(0f, 1.22f, 0.05f), Vector3.one * 0.13f, lime);
                break;
            case 2: // fat with horns and a belly
                Eyes(body, 0.2f, 0.7f, 0.38f, 0.26f, true);
                Art.Ball(body, new Vector3(0f, 0.42f, 0.25f), new Vector3(0.6f, 0.45f, 0.5f), Art.Mat(new Color(1f, 0.85f, 0.6f), 0.015f));
                Art.Box(body, new Vector3(0f, 0.5f, 0.47f), new Vector3(0.34f, 0.08f, 0.05f), dark);
                for (int s = -1; s <= 1; s += 2)
                {
                    Art.Box(body, new Vector3(s * 0.28f, 1.0f, 0.05f), new Vector3(0.12f, 0.3f, 0.12f), white, new Vector3(0f, 0f, s * -25f));
                    Art.Box(body, new Vector3(s * 0.36f, 1.16f, 0.05f), new Vector3(0.08f, 0.18f, 0.08f), white, new Vector3(0f, 0f, s * -45f));
                }
                break;
            case 3: // springy hopper with goofy eyes and tongue
                Eyes(body, 0.2f, 0.72f, 0.33f, 0.34f, false);
                Art.Box(body, new Vector3(0f, 0.38f, 0.44f), new Vector3(0.3f, 0.08f, 0.05f), dark);
                Art.Box(body, new Vector3(0.05f, 0.31f, 0.47f), new Vector3(0.13f, 0.12f, 0.04f), Art.Mat(new Color(1f, 0.45f, 0.55f), 0f), new Vector3(15f, 0f, 0f));
                for (int s = -1; s <= 1; s += 2)
                    for (int k = 0; k < 4; k++)
                        Art.Cyl(body, new Vector3(s * 0.22f, 0.04f + k * 0.07f, 0f), new Vector3(0.18f, 0.02f, 0.18f), Art.Mat(new Color(0.85f, 0.87f, 0.95f), 0.01f));
                break;
            case 4: // spiky
                Eyes(body, 0.19f, 0.66f, 0.36f, 0.28f, true);
                Art.Box(body, new Vector3(0f, 0.4f, 0.43f), new Vector3(0.4f, 0.12f, 0.06f), dark);
                for (int i = 0; i < 4; i++)
                    Art.Box(body, new Vector3(-0.15f + i * 0.1f, 0.35f, 0.46f), new Vector3(0.06f, 0.08f, 0.04f), white, new Vector3(0f, 0f, 45f));
                for (int i = 0; i < 12; i++)
                {
                    Vector3 d = Random.onUnitSphere;
                    if (d.z > 0.45f) d.z = -d.z;
                    if (d.y < -0.2f) d.y = -d.y;
                    var sp = Art.Box(body, new Vector3(0f, 0.55f, 0f) + d * 0.46f, new Vector3(0.12f, 0.12f, 0.12f), fur2);
                    sp.transform.localRotation = Quaternion.LookRotation(d) * Quaternion.Euler(45f, 45f, 0f);
                }
                break;
            case 5: // cool guy with sunglasses and a moustache
                Art.Box(body, new Vector3(0f, 0.68f, 0.43f), new Vector3(0.58f, 0.14f, 0.05f), black);
                Art.Box(body, new Vector3(-0.15f, 0.66f, 0.45f), new Vector3(0.22f, 0.16f, 0.04f), black);
                Art.Box(body, new Vector3(0.15f, 0.66f, 0.45f), new Vector3(0.22f, 0.16f, 0.04f), black);
                Art.Box(body, new Vector3(-0.2f, 0.7f, 0.475f), new Vector3(0.07f, 0.03f, 0.01f), white);
                Art.Box(body, new Vector3(-0.07f, 0.45f, 0.45f), new Vector3(0.16f, 0.06f, 0.05f), dark, new Vector3(0f, 0f, 15f));
                Art.Box(body, new Vector3(0.07f, 0.45f, 0.45f), new Vector3(0.16f, 0.06f, 0.05f), dark, new Vector3(0f, 0f, -15f));
                Art.Cyl(body, new Vector3(0f, 0.98f, 0f), new Vector3(0.55f, 0.03f, 0.55f), Art.Mat(new Color(0.9f, 0.3f, 0.35f), 0.015f));
                Art.Cyl(body, new Vector3(0f, 1.1f, 0f), new Vector3(0.36f, 0.12f, 0.36f), Art.Mat(new Color(0.9f, 0.3f, 0.35f), 0.015f));
                break;
            default: // classic fuzzy
                for (int i = 0; i < 7; i++)
                {
                    float a = i * Mathf.PI * 2f / 7f;
                    Art.Box(body, new Vector3(Mathf.Cos(a) * 0.28f, 0.92f, Mathf.Sin(a) * 0.28f - 0.05f), new Vector3(0.14f, 0.18f, 0.14f), fur2, new Vector3(Random.Range(-30f, 30f), a * 50f, Random.Range(-30f, 30f)));
                }
                Eyes(body, 0.19f, 0.66f, 0.36f, 0.3f, true);
                Art.Box(body, new Vector3(0f, 0.4f, 0.43f), new Vector3(0.36f, 0.1f, 0.06f), dark);
                Art.Box(body, new Vector3(-0.09f, 0.35f, 0.45f), new Vector3(0.06f, 0.08f, 0.04f), white);
                Art.Box(body, new Vector3(0.09f, 0.35f, 0.45f), new Vector3(0.06f, 0.08f, 0.04f), white);
                for (int s = -1; s <= 1; s += 2)
                {
                    Art.Cyl(body, new Vector3(s * 0.15f, 1.05f, 0.15f), new Vector3(0.03f, 0.16f, 0.03f), dark, new Vector3(20f, 0f, s * -15f));
                    Art.Ball(body, new Vector3(s * 0.2f, 1.2f, 0.21f), Vector3.one * 0.1f, lime);
                }
                break;
        }

        float scale = v == 1 ? 0.65f : (v == 2 ? 1.45f : 1f);
        body.localScale = Vector3.one * scale;
        var col = g.AddComponent<SphereCollider>();
        col.center = new Vector3(0f, 0.5f * scale, 0f);
        col.radius = 0.45f * scale;
        col.sharedMaterial = Art.Slick;
        var rb = g.AddComponent<Rigidbody>();
        rb.mass = scale;
        rb.freezeRotation = true;
        var e = g.AddComponent<BugEnemy>();
        e.model = model;
        e.body = body;
        e.bodyScale = scale;
        e.debrisColor = c;
        switch (v)
        {
            case 1: e.hp = 1f; e.speedMul = 1.5f; e.damage = 5f; break;
            case 2: e.hp = 7f; e.speedMul = 0.6f; e.damage = 13f; e.dropChance = 0.4f; break;
            case 3: e.hp = 3f; e.hopper = true; break;
            case 4: e.hp = 4f; e.speedMul = 1.1f; e.damage = 10f; break;
            case 5: e.hp = 3f; e.speedMul = 1.25f; break;
            default: e.hp = 3f; break;
        }
        e.maxHp = e.hp;
        return e;
    }

    static Enemy Bomb(Vector3 pos, Transform parent)
    {
        Transform model;
        var g = Root("Bomb", pos, parent, out model);
        var body = new GameObject("Body").transform;
        body.SetParent(model, false);
        var shell = Art.Mat(new Color(0.18f, 0.18f, 0.26f), 0.03f);
        Art.Ball(body, new Vector3(0f, 0.55f, 0f), Vector3.one * 0.95f, shell);
        Art.Ball(body, new Vector3(-0.2f, 0.78f, 0.3f), Vector3.one * 0.18f, Art.Mat(new Color(0.6f, 0.6f, 0.75f), 0f));
        Art.Cyl(body, new Vector3(0f, 0.55f, 0f), new Vector3(0.97f, 0.06f, 0.97f), Art.Mat(new Color(0.95f, 0.25f, 0.3f), 0.01f));
        Art.Cyl(body, new Vector3(0f, 1.05f, 0f), new Vector3(0.25f, 0.06f, 0.25f), Art.Mat(new Color(0.6f, 0.6f, 0.7f), 0.01f));
        Art.Cyl(body, new Vector3(0.05f, 1.2f, 0f), new Vector3(0.04f, 0.12f, 0.04f), Art.Mat(new Color(0.85f, 0.75f, 0.55f), 0f), new Vector3(0f, 0f, -20f));
        var spark = Art.Ball(body, new Vector3(0.1f, 1.35f, 0f), Vector3.one * 0.18f, Art.Glow(new Color(1f, 0.8f, 0.2f), 1.5f));
        spark.AddComponent<Pulse>().amp = 0.35f;
        Eyes(body, 0.18f, 0.66f, 0.38f, 0.26f, true);
        Art.Box(body, new Vector3(0f, 0.38f, 0.45f), new Vector3(0.3f, 0.07f, 0.05f), Art.Mat(Color.white, 0f));
        for (int s = -1; s <= 1; s += 2)
            Art.Ball(body, new Vector3(s * 0.22f, 0.08f, 0.05f), new Vector3(0.22f, 0.14f, 0.32f), Art.Mat(new Color(0.95f, 0.25f, 0.3f), 0.02f));
        var col = g.AddComponent<SphereCollider>();
        col.center = new Vector3(0f, 0.5f, 0f);
        col.radius = 0.45f;
        col.sharedMaterial = Art.Slick;
        var rb = g.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.freezeRotation = true;
        var e = g.AddComponent<BombEnemy>();
        e.model = model;
        e.body = body;
        e.hp = e.maxHp = 2f;
        e.debrisColor = new Color(0.3f, 0.3f, 0.4f);
        e.dropChance = 0.1f;
        return e;
    }

    static Enemy Glitch(Vector3 pos, Transform parent)
    {
        Transform model;
        var g = Root("Glitch", pos, parent, out model);
        Color[] cols = { new Color(0.3f, 1f, 0.9f), new Color(1f, 0.3f, 0.9f), new Color(0.7f, 1f, 0.3f), new Color(0.5f, 0.4f, 1f) };
        var cubes = new Transform[7];
        for (int i = 0; i < cubes.Length; i++)
        {
            Vector3 p = i == 0 ? Vector3.zero : Random.insideUnitSphere * 0.55f;
            float s = i == 0 ? 0.8f : Random.Range(0.3f, 0.5f);
            cubes[i] = Art.Box(model, p, Vector3.one * s, Art.Mat(cols[i % cols.Length], 0.02f, 0.5f), new Vector3(0f, Random.Range(0f, 90f), 0f)).transform;
        }
        Art.Ball(model, new Vector3(0f, 0.05f, 0.42f), new Vector3(0.42f, 0.42f, 0.15f), Art.Mat(Color.white, 0.01f));
        Art.Box(model, new Vector3(0f, 0.05f, 0.5f), new Vector3(0.16f, 0.16f, 0.05f), Art.Mat(new Color(0.05f, 0.05f, 0.08f), 0f));
        var col = g.AddComponent<BoxCollider>();
        col.size = new Vector3(1.3f, 1.3f, 1.3f);
        var rb = g.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        var e = g.AddComponent<GlitchEnemy>();
        e.model = model;
        e.cubes = cubes;
        e.hp = e.maxHp = 3f;
        e.debrisColor = new Color(0.3f, 1f, 0.9f);
        return e;
    }

    static Enemy Trojan(Vector3 pos, Transform parent)
    {
        Transform model;
        var g = Root("Trojan", pos, parent, out model);
        Color[] woods = { new Color(0.78f, 0.52f, 0.3f), new Color(0.95f, 0.45f, 0.5f), new Color(0.45f, 0.65f, 0.95f), new Color(0.6f, 0.85f, 0.5f) };
        Color[] wheelsC = { new Color(0.9f, 0.25f, 0.3f), new Color(1f, 0.85f, 0.3f), new Color(0.3f, 0.3f, 0.4f), new Color(0.6f, 0.4f, 1f) };
        int tv = Random.Range(0, woods.Length);
        var woodM = Art.Mat(woods[tv], 0.025f);
        var wood2 = Art.Mat(woods[tv] * 0.7f, 0.025f);
        var red = Art.Mat(wheelsC[Random.Range(0, wheelsC.Length)], 0.02f);
        var dark = Art.Mat(new Color(0.2f, 0.12f, 0.1f), 0.01f);

        Art.Box(model, new Vector3(0f, 0.3f, 0f), new Vector3(1.2f, 0.12f, 2.0f), wood2);
        var wheels = new Transform[4];
        int wi = 0;
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                var wh = Art.Cyl(model, new Vector3(sx * 0.65f, 0.24f, sz * 0.7f), new Vector3(0.45f, 0.06f, 0.45f), red, new Vector3(0f, 0f, 90f));
                Art.Box(wh.transform, Vector3.zero, new Vector3(0.9f, 1.2f, 0.15f), Art.Mat(Color.white, 0f));
                wheels[wi++] = wh.transform;
            }
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
                Art.Box(model, new Vector3(sx * 0.3f, 0.46f, sz * 0.5f), new Vector3(0.18f, 0.24f, 0.18f), wood2);
        Art.Box(model, new Vector3(0f, 0.95f, 0f), new Vector3(0.9f, 0.8f, 1.5f), woodM);
        Art.Box(model, new Vector3(0f, 1.55f, 0.6f), new Vector3(0.45f, 0.9f, 0.45f), woodM, new Vector3(-20f, 0f, 0f));
        Art.Box(model, new Vector3(0f, 2.0f, 0.95f), new Vector3(0.5f, 0.45f, 0.85f), woodM);
        Art.Box(model, new Vector3(0f, 1.85f, 0.38f), new Vector3(0.12f, 0.9f, 0.3f), dark, new Vector3(-20f, 0f, 0f));
        Art.Box(model, new Vector3(-0.15f, 2.3f, 0.75f), new Vector3(0.1f, 0.2f, 0.1f), woodM);
        Art.Box(model, new Vector3(0.15f, 2.3f, 0.75f), new Vector3(0.1f, 0.2f, 0.1f), woodM);
        var eye = Art.Glow(new Color(1f, 0.2f, 0.25f), 1.2f);
        Art.Ball(model, new Vector3(-0.2f, 2.08f, 1.3f), Vector3.one * 0.14f, eye);
        Art.Ball(model, new Vector3(0.2f, 2.08f, 1.3f), Vector3.one * 0.14f, eye);
        Art.Box(model, new Vector3(0f, 1.9f, 1.38f), new Vector3(0.3f, 0.06f, 0.02f), dark);
        Art.Cyl(model, new Vector3(0f, 1.0f, -0.85f), new Vector3(0.1f, 0.3f, 0.1f), dark, new Vector3(-40f, 0f, 0f));
        var door = new GameObject("Door").transform;
        door.SetParent(model, false);
        door.localPosition = new Vector3(0.46f, 0.95f, -0.35f);
        Art.Box(door, new Vector3(0f, 0f, 0.35f), new Vector3(0.05f, 0.5f, 0.7f), wood2);
        Art.Box(door, new Vector3(0.03f, 0f, 0.6f), new Vector3(0.03f, 0.08f, 0.08f), Art.Mat(new Color(1f, 0.85f, 0.3f), 0f));

        var col = g.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 1.0f, 0.2f);
        col.size = new Vector3(1.0f, 2.0f, 2.0f);
        col.sharedMaterial = Art.Slick;
        var rb = g.AddComponent<Rigidbody>();
        rb.mass = 3f;
        rb.freezeRotation = true;
        var e = g.AddComponent<TrojanEnemy>();
        e.model = model;
        e.door = door;
        e.wheels = wheels;
        e.hp = e.maxHp = 8f;
        e.debrisColor = new Color(0.78f, 0.52f, 0.3f);
        e.dropChance = 0.5f;
        return e;
    }

    static Enemy Spam(Vector3 pos, Transform parent)
    {
        Transform model;
        var g = Root("Spam", pos, parent, out model);
        Color[] papers = { new Color(0.97f, 0.97f, 0.92f), new Color(1f, 0.9f, 0.55f), new Color(1f, 0.75f, 0.85f), new Color(0.7f, 1f, 0.85f) };
        Color[] flaps = { new Color(0.92f, 0.22f, 0.32f), new Color(0.3f, 0.45f, 1f), new Color(0.6f, 0.3f, 0.9f) };
        Color[] wingsC = { new Color(0.6f, 0.85f, 1f), new Color(1f, 1f, 1f), new Color(1f, 0.7f, 0.4f) };
        var paper = Art.Mat(papers[Random.Range(0, papers.Length)], 0.02f);
        var red = Art.Mat(flaps[Random.Range(0, flaps.Length)], 0.01f);
        var wingM = Art.Mat(wingsC[Random.Range(0, wingsC.Length)], 0.015f);
        Art.Box(model, Vector3.zero, new Vector3(1.1f, 0.7f, 0.1f), paper);
        Art.Box(model, new Vector3(-0.25f, 0.15f, 0.06f), new Vector3(0.65f, 0.06f, 0.02f), red, new Vector3(0f, 0f, -32f));
        Art.Box(model, new Vector3(0.25f, 0.15f, 0.06f), new Vector3(0.65f, 0.06f, 0.02f), red, new Vector3(0f, 0f, 32f));
        Art.Box(model, new Vector3(0.38f, -0.2f, 0.06f), new Vector3(0.18f, 0.18f, 0.02f), red);
        Eyes(model, 0.2f, -0.08f, 0.06f, 0.2f, true);
        var wl = new GameObject("WingL").transform;
        wl.SetParent(model, false);
        wl.localPosition = new Vector3(-0.55f, 0.05f, 0f);
        Art.Box(wl, new Vector3(-0.25f, 0f, 0f), new Vector3(0.5f, 0.05f, 0.3f), wingM);
        var wr = new GameObject("WingR").transform;
        wr.SetParent(model, false);
        wr.localPosition = new Vector3(0.55f, 0.05f, 0f);
        Art.Box(wr, new Vector3(0.25f, 0f, 0f), new Vector3(0.5f, 0.05f, 0.3f), wingM);
        var col = g.AddComponent<BoxCollider>();
        col.size = new Vector3(1.2f, 0.85f, 0.5f);
        var rb = g.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        var e = g.AddComponent<SpamEnemy>();
        e.model = model;
        e.wingL = wl;
        e.wingR = wr;
        e.hp = e.maxHp = 3f;
        e.debrisColor = Color.white;
        return e;
    }

    static Enemy Popup(Vector3 pos, Transform parent)
    {
        Transform model;
        var g = Root("Popup", pos, parent, out model);
        Art.Box(model, Vector3.zero, new Vector3(1.8f, 1.2f, 0.1f), Art.Mat(Color.white, 0.025f));
        Color[] heads = { new Color(0.2f, 0.45f, 0.95f), new Color(0.95f, 0.35f, 0.6f), new Color(0.3f, 0.75f, 0.4f), new Color(0.6f, 0.35f, 0.95f) };
        Art.Box(model, new Vector3(0f, 0.5f, 0.01f), new Vector3(1.8f, 0.22f, 0.12f), Art.Mat(heads[Random.Range(0, heads.Length)], 0.01f));
        Art.Box(model, new Vector3(0.78f, 0.5f, 0.02f), new Vector3(0.18f, 0.16f, 0.14f), Art.Glow(new Color(1f, 0.25f, 0.3f), 0.6f));
        Art.Box(model, new Vector3(-0.45f, -0.05f, 0.06f), new Vector3(0.7f, 0.55f, 0.02f), Art.Glow(new Color(1f, 0.85f, 0.2f), 0.4f));
        Art.Box(model, new Vector3(0.4f, 0.15f, 0.06f), new Vector3(0.7f, 0.08f, 0.02f), Art.Mat(new Color(1f, 0.4f, 0.75f), 0f));
        Art.Box(model, new Vector3(0.4f, -0.02f, 0.06f), new Vector3(0.6f, 0.08f, 0.02f), Art.Mat(new Color(1f, 0.4f, 0.75f), 0f));
        Art.Box(model, new Vector3(0.35f, -0.38f, 0.06f), new Vector3(0.6f, 0.18f, 0.02f), Art.Glow(new Color(0.3f, 1f, 0.45f), 0.7f));
        var faceT = new GameObject("Face").transform;
        faceT.SetParent(model, false);
        faceT.localPosition = new Vector3(-0.45f, -0.02f, 0f);
        Eyes(faceT, 0.15f, 0f, 0.08f, 0.17f, true);
        var col = g.AddComponent<BoxCollider>();
        col.size = new Vector3(1.9f, 1.3f, 0.5f);
        var rb = g.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        var e = g.AddComponent<PopupEnemy>();
        e.model = model;
        e.hp = e.maxHp = 2f;
        e.debrisColor = new Color(0.3f, 0.6f, 1f);
        return e;
    }

    static Enemy Worm(Vector3 pos, Transform parent)
    {
        Transform model;
        var g = Root("Worm", pos, parent, out model);
        var green = Art.Mat(new Color(0.45f, 0.9f, 0.35f), 0.03f);
        var purple = Art.Mat(Purple, 0.03f);
        var headT = new GameObject("Head").transform;
        headT.SetParent(model, false);
        headT.position = pos + Vector3.up * 0.8f;
        headT.rotation = g.transform.rotation;
        Art.Ball(headT, Vector3.zero, Vector3.one * 1.4f, green, default(Vector3), true);
        Eyes(headT, 0.28f, 0.25f, 0.55f, 0.4f, true);
        Art.Box(headT, new Vector3(0f, -0.25f, 0.62f), new Vector3(0.6f, 0.14f, 0.1f), Art.Mat(new Color(0.15f, 0.05f, 0.2f), 0f));
        Art.Cyl(headT, new Vector3(0f, 0.8f, 0f), new Vector3(0.05f, 0.2f, 0.05f), purple);
        Art.Ball(headT, new Vector3(0f, 1.02f, 0f), Vector3.one * 0.18f, Art.Glow(new Color(1f, 0.3f, 0.8f), 1f));
        var e = g.AddComponent<WormEnemy>();
        e.head = headT;
        int n = 10;
        for (int i = 0; i < n; i++)
        {
            float s = Mathf.Lerp(1.2f, 0.55f, i / (float)(n - 1));
            var seg = Art.Ball(model, Vector3.zero, Vector3.one * s, i % 2 == 0 ? purple : green, default(Vector3), true);
            seg.transform.position = headT.position;
            e.segs.Add(seg.transform);
        }
        e.model = null; // no pop-in scaling for the worm (segments are placed in world space)
        e.hp = e.maxHp = 14f;
        e.debrisColor = new Color(0.45f, 0.9f, 0.35f);
        e.dropChance = 1f;
        Fx.SpawnRing(pos, new Color(0.45f, 0.9f, 0.35f));
        return e;
    }

    static Enemy Boss(Vector3 pos, Transform parent)
    {
        Transform model;
        var g = Root("MegaVirus", pos, parent, out model);
        var body = new GameObject("Body").transform;
        body.SetParent(model, false);
        var bodyM = Art.Mat(new Color(0.85f, 0.2f, 0.6f), 0.03f, 0.08f);
        var spot = Art.Mat(new Color(0.6f, 0.1f, 0.45f), 0.02f);
        var dark = Art.Mat(new Color(0.12f, 0.04f, 0.15f), 0f);
        var white = Art.Mat(Color.white, 0.01f);
        var bodyBall = Art.Ball(body, Vector3.zero, Vector3.one * 4.4f, bodyM);
        for (int i = 0; i < 9; i++)
        {
            Vector3 d = Random.onUnitSphere;
            if (d.z > 0.4f) d.z = -d.z;
            Art.Ball(body, d * 2.05f, Vector3.one * Random.Range(0.5f, 0.9f), spot);
        }
        for (int s = -1; s <= 1; s += 2)
        {
            Art.Ball(body, new Vector3(s * 0.75f, 0.5f, 1.75f), new Vector3(1.1f, 1.2f, 0.7f), white);
            Art.Ball(body, new Vector3(s * 0.7f, 0.42f, 2.08f), new Vector3(0.5f, 0.55f, 0.2f), Art.Glow(new Color(1f, 0.25f, 0.2f), 0.8f));
            Art.Ball(body, new Vector3(s * 0.7f, 0.42f, 2.16f), new Vector3(0.25f, 0.3f, 0.1f), dark);
            Art.Box(body, new Vector3(s * 0.75f, 1.2f, 1.85f), new Vector3(1.1f, 0.2f, 0.25f), dark, new Vector3(0f, 0f, s * 22f));
        }
        Art.Box(body, new Vector3(0f, -0.65f, 1.95f), new Vector3(1.6f, 0.4f, 0.35f), dark);
        for (int i = 0; i < 5; i++)
        {
            float x = -0.6f + i * 0.3f;
            Art.Box(body, new Vector3(x, -0.5f, 2.1f), new Vector3(0.14f, 0.16f, 0.08f), white, new Vector3(0f, 0f, 45f));
        }
        var crown = Art.Glow(new Color(1f, 0.85f, 0.3f), 1f);
        var wire = Art.Mat(new Color(0.25f, 0.25f, 0.3f), 0.015f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * 45f;
            var piv = new GameObject("Wire").transform;
            piv.SetParent(body, false);
            piv.localRotation = Quaternion.Euler(0f, a, 0f);
            Art.Cyl(piv, new Vector3(0f, 2.35f, 1.1f), new Vector3(0.15f, 0.5f, 0.15f), wire, new Vector3(25f, 0f, 0f));
            Art.Ball(piv, new Vector3(0f, 2.85f, 1.35f), Vector3.one * 0.32f, crown);
        }
        var orbit = new GameObject("Orbit").transform;
        orbit.SetParent(model, false);
        orbit.gameObject.AddComponent<Spinner>().speed = 80f;
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.PI * 2f / 3f;
            Art.Ball(orbit, new Vector3(Mathf.Cos(a) * 3.3f, 0.3f, Mathf.Sin(a) * 3.3f), Vector3.one * 0.5f, Art.Glow(new Color(0.6f, 0.3f, 1f), 0.8f));
        }
        var col = g.AddComponent<SphereCollider>();
        col.radius = 2.2f;
        var rb = g.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        var e = g.AddComponent<BossEnemy>();
        e.model = model;
        e.body = body;
        e.bodyRend = bodyBall.GetComponent<Renderer>();
        e.home = pos;
        e.hp = e.maxHp = 240f;
        e.debrisColor = new Color(0.85f, 0.2f, 0.6f);
        e.dropChance = 0f;
        return e;
    }
}
