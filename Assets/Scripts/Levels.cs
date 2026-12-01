using System.Collections.Generic;
using UnityEngine;

// Locations inside the computer: three small open floating islands + the boss arena.
public static class Levels
{
    static readonly Color Cyan = new Color(0.3f, 0.9f, 1f);
    static readonly Color Pink = new Color(1f, 0.45f, 0.75f);
    static readonly Color Gold = new Color(1f, 0.8f, 0.3f);
    static readonly Color[] Candy =
    {
        new Color(1f, 0.55f, 0.65f), new Color(0.55f, 0.85f, 1f), new Color(1f, 0.85f, 0.4f),
        new Color(0.75f, 0.6f, 1f), new Color(0.5f, 0.95f, 0.7f), new Color(1f, 0.7f, 0.45f)
    };
    const EnemyKind B = EnemyKind.Bug, T = EnemyKind.Trojan, S = EnemyKind.Spam, P = EnemyKind.Popup, K = EnemyKind.Bomb, G = EnemyKind.Glitch;

    public static LevelRun Build(int i, Transform root)
    {
        Art.Muted = true;
        LevelRun lr;
        switch (i)
        {
            case 0: lr = Usb(root); break;
            case 1: lr = Ram(root); break;
            case 2: lr = Disk(root); break;
            default: lr = Cpu(root); break;
        }
        Art.Muted = false;
        return lr;
    }

    // ---------------- helpers ----------------
    static Vector3 Dir(float deg) { return Quaternion.Euler(0f, deg, 0f) * Vector3.forward; }

    static GameObject Solid(Transform root, Vector3 pos, Vector3 size, Material m, Vector3 euler = default(Vector3))
    {
        return Art.Box(root, pos, size, m, euler, true);
    }

    static bool Free(Vector3 p, List<Vector3> zones)
    {
        foreach (var z in zones)
            if (new Vector2(p.x - z.x, p.z - z.z).magnitude < z.y) return false;
        return true;
    }

    static bool RandPos(float maxR, List<Vector3> zones, out Vector3 p)
    {
        for (int i = 0; i < 30; i++)
        {
            Vector2 c = Random.insideUnitCircle * maxR;
            p = new Vector3(c.x, 0f, c.y);
            if (Free(p, zones)) return true;
        }
        p = Vector3.zero;
        return false;
    }

    static void Island(Transform root, float R, Color top, Color under, Color rim, float doorA)
    {
        var t = Art.Cyl(root, new Vector3(0f, -0.5f, 0f), new Vector3(2f * R, 0.5f, 2f * R), Art.Mat(top, 0.03f));
        var mc = t.AddComponent<MeshCollider>();
        mc.sharedMesh = t.GetComponent<MeshFilter>().sharedMesh;
        float[] ys = { -1.6f, -2.9f, -4.4f, -6.2f };
        float[] rs = { 0.92f, 0.72f, 0.48f, 0.22f };
        for (int i = 0; i < 4; i++)
            Art.Cyl(root, new Vector3(Random.Range(-1f, 1f), ys[i], Random.Range(-1f, 1f)), new Vector3(2f * R * rs[i], 0.75f, 2f * R * rs[i]), Art.Mat(Color.Lerp(under, under * 0.6f, i / 3f), 0.03f));
        var crystal = Art.Glow(rim, 0.8f);
        for (int i = 0; i < 12; i++)
        {
            Vector2 c = Random.insideUnitCircle * R * 0.6f;
            Art.Box(root, new Vector3(c.x, Random.Range(-7.5f, -3f), c.y), new Vector3(0.8f, Random.Range(1.5f, 3.5f), 0.8f), crystal, new Vector3(0f, Random.Range(0f, 90f), 0f));
        }
        var rimM = Art.Mat(rim, 0.02f);
        int n = Mathf.RoundToInt(2f * Mathf.PI * R / 1.6f);
        for (int i = 0; i < n; i++)
        {
            float a = i * 360f / n;
            if (Mathf.Abs(Mathf.DeltaAngle(a, doorA)) < 7f) continue;
            Art.Ball(root, Dir(a) * (R - 0.3f) + Vector3.up * 0.1f, new Vector3(1.2f, 0.7f, 1.2f), rimM);
        }
    }

    static void Boundary(Transform root, float R, float doorA)
    {
        const int seg = 72;
        float len = 2f * Mathf.PI * R / seg + 0.4f;
        for (int i = 0; i < seg; i++)
        {
            float a = i * 360f / seg;
            if (Mathf.Abs(Mathf.DeltaAngle(a, doorA)) < 6f) continue;
            var g = new GameObject("Edge");
            g.transform.SetParent(root, false);
            g.transform.localPosition = Dir(a) * (R + 0.2f) + Vector3.up * 3f;
            g.transform.localRotation = Quaternion.Euler(0f, a, 0f);
            g.AddComponent<BoxCollider>().size = new Vector3(len, 6f, 1f);
        }
    }

    static void Floaters(Transform root, int n, Color[] cols, float rMin, float rMax, float yMin, float yMax)
    {
        for (int i = 0; i < n; i++)
        {
            float a = Random.value * 360f;
            Vector3 pos = Dir(a) * Random.Range(rMin, rMax) + Vector3.up * Random.Range(yMin, yMax);
            var piv = new GameObject("Floater").transform;
            piv.SetParent(root, false);
            piv.localPosition = pos;
            var m = Art.Mat(cols[Random.Range(0, cols.Length)], 0.04f, Random.value < 0.3f ? 0.5f : 0f);
            float s = Random.Range(1.2f, 4f);
            int kind = Random.Range(0, 3);
            if (kind == 0) Art.Box(piv, Vector3.zero, Vector3.one * s, m);
            else if (kind == 1) Art.Ball(piv, Vector3.zero, Vector3.one * s, m);
            else
                for (int k = 0; k < 10; k++)
                {
                    float b = k * Mathf.PI * 2f / 10f;
                    Art.Box(piv, new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * s, Vector3.one * s * 0.3f, m, new Vector3(0f, 0f, b * Mathf.Rad2Deg));
                }
            var sp = piv.gameObject.AddComponent<Spinner>();
            sp.axis = Random.onUnitSphere;
            sp.speed = Random.Range(10f, 40f);
            var bo = piv.gameObject.AddComponent<Bobber>();
            bo.amp = Random.Range(0.3f, 1.2f);
            bo.freq = Random.Range(0.3f, 0.8f);
        }
    }

    static void Cable(Transform root, Vector3 a, Vector3 b, float h, Material m, float size)
    {
        Vector3 mid = (a + b) * 0.5f + Vector3.up * h * 2f;
        int n = Mathf.Max(8, Mathf.RoundToInt(Vector3.Distance(a, b) / (size * 0.7f)));
        for (int i = 0; i <= n; i++)
        {
            float t = i / (float)n;
            Vector3 p = (1 - t) * (1 - t) * a + 2 * (1 - t) * t * mid + t * t * b;
            Art.Ball(root, p, Vector3.one * size, m);
        }
    }

    static void DefenseSpawns(LevelRun lr, Vector3 c, float R)
    {
        for (int k = 0; k < 2; k++)
        {
            float rad = k == 0 ? 13f : 9f;
            for (int a = 0; a < 360; a += 30)
            {
                Vector3 p = c + Dir(a) * rad;
                p.y = 0.1f;
                if (new Vector2(p.x, p.z).magnitude < R - 3f) lr.spawns.Add(p);
            }
            if (lr.spawns.Count >= 5) break;
        }
    }

    // Floating binary and code snippets in the sky
    static Font codeFont;
    static Material codeMat;

    static Material CodeMat()
    {
        if (codeMat == null)
        {
            var sh = Shader.Find("Flashka/Text3D");
            if (sh == null) return codeFont.material;
            codeMat = new Material(sh);
            codeMat.mainTexture = codeFont.material.mainTexture;
            Font.textureRebuilt += f => { if (f == codeFont && codeMat != null) codeMat.mainTexture = codeFont.material.mainTexture; };
        }
        return codeMat;
    }
    static readonly string[] Code =
    {
        "if (pc.sick) heal();", "print('привет, мир')", "console.log(\"бип-буп\");", "while (true) { chill(); }",
        "SELECT * FROM вирусы;", "#include <флешка.h>", "def лечить(pc): return True", "<div>ой</div>",
        "fn main() { println!(\"ура\"); }", "x = x + 1  // логично", "10 GOTO 10", "sudo rm -rf /вирусы",
        "printf(\"%d\", 42);", "public static void Main()", "git commit -m \"вылечил\"", "ERROR 404: жук не найден",
        "null", "return 0;", "let флешка = 'бодрая';", "virus.delete()", "for (;;) { кашель++; }",
        "try { work(); } catch { cry(); }", "import antivirus as av", "body { color: hotpink; }", "PING 127.0.0.1",
        "0xDEADBEEF", "echo \"всё будет хорошо\"", "if (жук) { бах(); }", "<?php echo 'ой'; ?>", "mov ax, 1",
        "System.out.println(\"ку\");", "!important", "await coffee();", "segfault (core dumped)"
    };

    static string Binary()
    {
        var sb = new System.Text.StringBuilder();
        int groups = Random.Range(2, 5);
        for (int g = 0; g < groups; g++)
        {
            for (int b = 0; b < 8; b++) sb.Append(Random.value < 0.5f ? '0' : '1');
            if (g < groups - 1) sb.Append(' ');
        }
        return sb.ToString();
    }

    static void SkyCode(Transform root, float R, Color[] cols, int n)
    {
        if (codeFont == null) codeFont = Resources.Load<Font>("Fonts/CodeFont");
        if (codeFont == null) codeFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        for (int i = 0; i < n; i++)
        {
            float a = Random.value * 360f;
            Vector3 dir = Dir(a);
            Vector3 pos = dir * Random.Range(R + 8f, R + 32f) + Vector3.up * Random.Range(5f, 26f);
            var g = new GameObject("SkyCode");
            g.transform.SetParent(root, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, 0f, Random.Range(-8f, 8f));
            var tm = g.AddComponent<TextMesh>();
            tm.font = codeFont;
            tm.text = Random.value < 0.4f ? Binary() : Code[Random.Range(0, Code.Length)];
            tm.fontSize = 64;
            tm.characterSize = Random.Range(0.12f, 0.24f);
            tm.anchor = TextAnchor.MiddleCenter;
            Color c = cols[Random.Range(0, cols.Length)];
            c.a = 0.9f;
            tm.color = c;
            g.GetComponent<MeshRenderer>().sharedMaterial = CodeMat();
            var bo = g.AddComponent<Bobber>();
            bo.amp = Random.Range(0.3f, 0.9f);
            bo.freq = Random.Range(0.3f, 0.7f);
        }
        // falling binary rain columns
        for (int j = 0; j < 10; j++)
        {
            float a = Random.value * 360f;
            Vector3 dir = Dir(a);
            var g = new GameObject("BinaryRain");
            g.transform.SetParent(root, false);
            g.transform.localPosition = dir * Random.Range(R + 10f, R + 28f) + Vector3.up * 30f;
            g.transform.localRotation = Quaternion.LookRotation(dir);
            var tm = g.AddComponent<TextMesh>();
            tm.font = codeFont;
            var sb = new System.Text.StringBuilder();
            for (int k = 0; k < 14; k++) { sb.Append(Random.value < 0.5f ? '0' : '1'); if (k < 13) sb.Append('\n'); }
            tm.text = sb.ToString();
            tm.fontSize = 64;
            tm.characterSize = 0.18f;
            tm.anchor = TextAnchor.UpperCenter;
            Color c = cols[Random.Range(0, cols.Length)];
            c.a = 0.7f;
            tm.color = c;
            g.GetComponent<MeshRenderer>().sharedMaterial = CodeMat();
            var df = g.AddComponent<DataFlow>();
            df.dir = Vector3.down;
            df.speed = Random.Range(2f, 5f);
            df.length = 30f;
            df.offset = Random.value * 30f;
        }
    }

    // Cartoon banana peels lying around
    static void Bananas(Transform root, float R, List<Vector3> zones, int n)
    {
        var y = Art.Mat(new Color(1f, 0.88f, 0.3f), 0.025f);
        var br = Art.Mat(new Color(0.45f, 0.3f, 0.15f), 0f);
        for (int i = 0; i < n; i++)
        {
            Vector3 p;
            if (!RandPos(R - 4f, zones, out p)) continue;
            var b = new GameObject("BananaPeel").transform;
            b.SetParent(root, false);
            b.localPosition = p;
            b.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Art.Ball(b, new Vector3(0f, 0.18f, 0f), new Vector3(0.35f, 0.35f, 0.35f), y);
            Art.Cyl(b, new Vector3(0f, 0.42f, 0f), new Vector3(0.08f, 0.1f, 0.08f), br);
            for (int k = 0; k < 3; k++)
            {
                var piv = new GameObject("Petal").transform;
                piv.SetParent(b, false);
                piv.localRotation = Quaternion.Euler(0f, k * 120f, 0f);
                Art.Ball(piv, new Vector3(0f, 0.08f, 0.42f), new Vector3(0.3f, 0.12f, 0.75f), y, new Vector3(-12f, 0f, 0f));
            }
        }
    }

    static void Roam(LevelRun lr, EnemyKind k, Vector3 p)
    {
        lr.roamKinds.Add(k);
        lr.roamPos.Add(new Vector3(p.x, 0.1f, p.z));
    }

    // ---------------- 1. USB: pastel plug garden ----------------
    static LevelRun Usb(Transform root)
    {
        const float R = 24f, doorA = 90f;
        Game.I.SetEnv(new Color(0.32f, 0.42f, 1f), new Color(1f, 0.68f, 0.88f), new Color(0.3f, 0.18f, 0.55f), 0.010f,
            new Color(1f, 0.96f, 0.9f), 1.05f, new Vector3(50f, -30f, 0f), new Color(0.42f, 0.4f, 0.58f));
        var lr = root.gameObject.AddComponent<LevelRun>();
        Island(root, R, new Color(0.62f, 0.88f, 1f), new Color(0.45f, 0.35f, 0.75f), new Color(0.88f, 0.95f, 1f), doorA);
        Boundary(root, R, doorA);

        Color[] dots = { new Color(1f, 0.7f, 0.85f), new Color(0.8f, 0.7f, 1f), new Color(1f, 0.92f, 0.55f), new Color(0.65f, 1f, 0.85f) };
        for (int i = 0; i < 26; i++)
        {
            Vector2 c = Random.insideUnitCircle * (R - 3f);
            float r = Random.Range(1.2f, 3f);
            Art.Cyl(root, new Vector3(c.x, 0.004f + i * 0.0006f, c.y), new Vector3(r * 2f, 0.004f, r * 2f), Art.Mat(dots[i % dots.Length], 0f));
        }

        Vector3 problem = new Vector3(5f, 0f, 14f);
        Vector3 start = new Vector3(0f, 0f, -18f);
        Vector3 doorP = Dir(doorA) * R;
        var zones = new List<Vector3> { new Vector3(start.x, 5f, start.z), new Vector3(problem.x, 7f, problem.z), new Vector3(doorP.x, 6f, doorP.z) };

        var metal = Art.Mat(new Color(0.86f, 0.88f, 0.96f), 0.03f);
        var hole = Art.Mat(new Color(0.15f, 0.15f, 0.25f), 0f);
        Vector3 p;
        for (int i = 0; i < 6; i++)
        {
            if (!RandPos(R - 5f, zones, out p)) continue;
            zones.Add(new Vector3(p.x, 4.5f, p.z));
            var g = new GameObject("Plug").transform;
            g.SetParent(root, false);
            g.localPosition = p;
            g.localRotation = Quaternion.Euler(Random.Range(-8f, 8f), Random.Range(0f, 360f), Random.Range(-8f, 8f));
            var col = Art.Mat(Candy[i % Candy.Length], 0.04f);
            Solid(g, new Vector3(0f, 2.5f, 0f), new Vector3(3f, 5f, 1.6f), col);
            Solid(g, new Vector3(0f, 6f, 0f), new Vector3(2.2f, 2f, 1.3f), metal);
            Art.Box(g, new Vector3(-0.5f, 6.2f, 0f), new Vector3(0.45f, 0.45f, 1.32f), hole);
            Art.Box(g, new Vector3(0.5f, 6.2f, 0f), new Vector3(0.45f, 0.45f, 1.32f), hole);
            Art.Box(g, new Vector3(0f, 4.6f, 0f), new Vector3(3.05f, 0.3f, 1.65f), Art.Glow(Cyan, 0.9f));
        }
        Color[] caps = { Pink, Gold, new Color(0.6f, 1f, 0.6f) };
        var white = Art.Mat(Color.white, 0.03f);
        for (int i = 0; i < 7; i++)
        {
            if (!RandPos(R - 4f, zones, out p)) continue;
            zones.Add(new Vector3(p.x, 3f, p.z));
            Art.Cyl(root, p + Vector3.up * 0.9f, new Vector3(0.5f, 0.9f, 0.5f), white, default(Vector3), true);
            float s = Random.Range(0.8f, 1.3f);
            Art.Ball(root, p + Vector3.up * 2f, new Vector3(3f, 1.3f, 3f) * s, Art.Mat(caps[i % caps.Length], 0.04f, 0.25f));
            for (int k = 0; k < 4; k++)
                Art.Ball(root, p + Vector3.up * (2f + 0.5f * s) + new Vector3(Mathf.Cos(k * 1.6f), 0f, Mathf.Sin(k * 1.6f)) * 0.7f * s, Vector3.one * 0.35f, white);
        }
        Color[] cab = { new Color(1f, 0.5f, 0.7f), new Color(0.5f, 0.75f, 1f), new Color(1f, 0.85f, 0.4f), new Color(0.6f, 1f, 0.7f), new Color(0.8f, 0.6f, 1f) };
        for (int i = 0; i < 5; i++)
        {
            Vector3 a, b;
            if (!RandPos(R - 4f, zones, out a) || !RandPos(R - 4f, zones, out b)) continue;
            if (Vector3.Distance(a, b) < 8f) continue;
            Cable(root, a, b, Random.Range(3f, 6f), Art.Mat(cab[i], 0.03f), 0.7f);
        }
        Color[] fl = { Pink, Cyan, Gold, new Color(0.8f, 0.6f, 1f), Color.white };
        Floaters(root, 26, fl, R + 6f, R + 34f, 3f, 24f);
        Floaters(root, 6, fl, 4f, R - 6f, 12f, 18f);

        Bananas(root, R, zones, 4);
        SkyCode(root, R, new[] { Color.white, Cyan, Pink, Gold, new Color(0.6f, 1f, 0.6f) }, 26);
        Art.Muted = false;
        lr.objective = Objective.Create(root, problem, 0, start - problem);
        lr.door = ExitDoor.Create(root, doorP, Dir(doorA), new Color(0.95f, 0.6f, 0.85f));
        DefenseSpawns(lr, problem, R);
        Roam(lr, B, new Vector3(-8f, 0f, 2f));
        Roam(lr, B, new Vector3(10f, 0f, -2f));
        Roam(lr, B, new Vector3(-3f, 0f, 9f));
        Roam(lr, S, new Vector3(4f, 0f, -6f));
        Roam(lr, K, new Vector3(-12f, 0f, -4f));
        lr.defendKinds = new[] { B, B, B, S, K };
        lr.spawnInterval = 1.7f;
        lr.maxAlive = 8;
        lr.playerStart = start + Vector3.up * 0.1f;
        lr.playerYaw = 0f;
        lr.circle = R - 2f;
        return lr;
    }

    // ---------------- 2. RAM: candy memory city ----------------
    static LevelRun Ram(Transform root)
    {
        const float R = 26f, doorA = 220f;
        Game.I.SetEnv(new Color(1f, 0.55f, 0.75f), new Color(1f, 0.88f, 0.7f), new Color(0.6f, 0.3f, 0.6f), 0.010f,
            new Color(1f, 0.95f, 0.88f), 1.05f, new Vector3(55f, 40f, 0f), new Color(0.48f, 0.4f, 0.48f));
        var lr = root.gameObject.AddComponent<LevelRun>();
        Island(root, R, new Color(0.62f, 0.95f, 0.8f), new Color(0.85f, 0.5f, 0.7f), new Color(1f, 0.78f, 0.88f), doorA);
        Boundary(root, R, doorA);

        Vector3 start = new Vector3(0f, 0f, -20f);
        Vector3 problem = new Vector3(9f, 0f, 10f);
        Vector3 doorP = Dir(doorA) * R;
        var zones = new List<Vector3>
        {
            new Vector3(start.x, 5f, start.z), new Vector3(problem.x, 7f, problem.z),
            new Vector3(doorP.x, 6f, doorP.z)
        };

        int ci = 0;
        for (float gx = -24f; gx <= 24f; gx += 5.4f)
            for (float gz = -24f; gz <= 24f; gz += 5.4f)
            {
                Vector3 c = new Vector3(gx + Random.Range(-0.8f, 0.8f), 0f, gz + Random.Range(-0.8f, 0.8f));
                if (c.magnitude > R - 3.5f || !Free(c, zones) || Random.value < 0.42f) continue;
                Stack(root, c, Random.Range(1, 5), ci++);
            }

        var stickM = Art.Mat(Color.white, 0.03f);
        Vector3 q;
        for (int i = 0; i < 6; i++)
        {
            if (!RandPos(R - 4f, zones, out q)) continue;
            zones.Add(new Vector3(q.x, 2f, q.z));
            Art.Cyl(root, q + Vector3.up * 1.6f, new Vector3(0.22f, 1.6f, 0.22f), stickM, default(Vector3), true);
            var candy = new GameObject("Lollipop").transform;
            candy.SetParent(root, false);
            candy.localPosition = q + Vector3.up * 3.7f;
            candy.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Art.Ball(candy, Vector3.zero, new Vector3(2f, 2f, 0.5f), Art.Mat(Candy[i % Candy.Length], 0.04f, 0.2f));
            Art.Ball(candy, Vector3.zero, new Vector3(1.2f, 1.2f, 0.55f), stickM);
            Art.Ball(candy, Vector3.zero, new Vector3(0.6f, 0.6f, 0.6f), Art.Mat(Candy[(i + 2) % Candy.Length], 0.03f));
            var sp = candy.gameObject.AddComponent<Spinner>();
            sp.axis = Vector3.forward;
            sp.speed = 30f;
        }
        Floaters(root, 30, Candy, R + 6f, R + 34f, 3f, 24f);
        Floaters(root, 10, Candy, 3f, R - 4f, 10f, 16f);

        Bananas(root, R, zones, 4);
        SkyCode(root, R, new[] { Color.white, Cyan, Pink, Gold, new Color(0.6f, 1f, 0.6f) }, 26);
        Art.Muted = false;
        lr.objective = Objective.Create(root, problem, 1, start - problem);
        lr.door = ExitDoor.Create(root, doorP, Dir(doorA), new Color(0.55f, 0.85f, 1f));
        DefenseSpawns(lr, problem, R);
        for (int i = 0; i < 4; i++) if (RandPos(R - 5f, zones, out q)) Roam(lr, B, q);
        if (RandPos(R - 6f, zones, out q)) Roam(lr, T, q);
        if (RandPos(R - 6f, zones, out q)) Roam(lr, P, q);
        if (RandPos(R - 6f, zones, out q)) Roam(lr, G, q);
        lr.defendKinds = new[] { B, B, B, B, T, P, S, K, G };
        lr.spawnInterval = 1.4f;
        lr.maxAlive = 11;
        lr.hpMul = 0.5f;
        lr.objective.hp = lr.objective.maxHp = 140f;
        lr.playerStart = start + Vector3.up * 0.1f;
        lr.circle = R - 2f;
        return lr;
    }

    static void Stack(Transform root, Vector3 p, int h, int colorIdx)
    {
        const float s = 2.5f;
        float y = 0f;
        for (int k = 0; k < h; k++)
        {
            float size = s * (1f - k * 0.07f);
            bool glowTop = k == h - 1 && Random.value < 0.35f;
            var m = Art.Mat(Candy[(colorIdx + k) % Candy.Length], 0.04f, glowTop ? 0.35f : 0f);
            Solid(root, p + new Vector3(Random.Range(-0.15f, 0.15f), y + size * 0.5f, Random.Range(-0.15f, 0.15f)), Vector3.one * size, m, new Vector3(0f, Random.Range(-12f, 12f), 0f));
            y += size;
        }
    }

    // ---------------- 3. Hard disk: neon vinyl ----------------
    static LevelRun Disk(Transform root)
    {
        const float R = 25f, doorA = 300f;
        Game.I.SetEnv(new Color(0.18f, 0.12f, 0.42f), new Color(0.95f, 0.45f, 0.62f), new Color(0.1f, 0.05f, 0.22f), 0.012f,
            new Color(1f, 0.9f, 1f), 1f, new Vector3(60f, 20f, 0f), new Color(0.4f, 0.34f, 0.52f));
        var lr = root.gameObject.AddComponent<LevelRun>();
        Island(root, R, new Color(0.2f, 0.18f, 0.3f), new Color(0.3f, 0.2f, 0.45f), new Color(1f, 0.5f, 0.75f), doorA);
        Boundary(root, R, doorA);

        var spin = new GameObject("Grooves").transform;
        spin.SetParent(root, false);
        spin.gameObject.AddComponent<Spinner>().speed = 12f;
        float[] radii = { 7f, 11f, 15f, 19f };
        for (int r = 0; r < radii.Length; r++)
        {
            var m = Art.Glow(r % 2 == 0 ? Pink : Cyan, 0.9f);
            int n = 60;
            float len = 2f * Mathf.PI * radii[r] / n * 0.7f;
            for (int i = 0; i < n; i++)
            {
                float a = i * 360f / n;
                Art.Box(spin, Dir(a) * radii[r] + Vector3.up * 0.02f, new Vector3(len, 0.04f, 0.15f), m, new Vector3(0f, a, 0f));
            }
        }
        var label = new GameObject("Label").transform;
        label.SetParent(root, false);
        label.gameObject.AddComponent<Spinner>().speed = 25f;
        Art.Cyl(label, new Vector3(0f, 0.025f, 0f), new Vector3(8f, 0.025f, 8f), Art.Mat(new Color(1f, 0.75f, 0.3f), 0.02f));
        Art.Cyl(label, new Vector3(0f, 0.03f, 0f), new Vector3(2.6f, 0.03f, 2.6f), Art.Mat(new Color(1f, 0.45f, 0.45f), 0.02f));
        Art.Box(label, new Vector3(2.2f, 0.06f, 0f), new Vector3(1.2f, 0.02f, 0.4f), Art.Mat(Color.white, 0f));
        Art.Cyl(label, new Vector3(0f, 0.05f, 0f), new Vector3(0.6f, 0.05f, 0.6f), Art.Mat(new Color(0.1f, 0.08f, 0.15f), 0f));

        Vector3 start = new Vector3(0f, 0f, -20f);
        Vector3 problem = new Vector3(11f, 0f, 7f);
        Vector3 stairs = new Vector3(-10f, 0f, -4f);
        Vector3 doorP = Dir(doorA) * R;
        var zones = new List<Vector3>
        {
            new Vector3(start.x, 5f, start.z), new Vector3(problem.x, 7f, problem.z),
            new Vector3(stairs.x, 4f, stairs.z), new Vector3(doorP.x, 6f, doorP.z), new Vector3(0f, 4.5f, 0f)
        };

        // Spiral staircase with a reward on top
        var white = Art.Mat(new Color(0.95f, 0.92f, 1f), 0.03f);
        Art.Cyl(root, stairs + Vector3.up * 5f, new Vector3(0.8f, 5f, 0.8f), white, default(Vector3), true);
        for (int i = 0; i < 18; i++)
        {
            float a = i * 26f;
            Solid(root, stairs + Dir(a) * 1.5f + Vector3.up * (0.45f * (i + 1)), new Vector3(1.0f, 0.3f, 2.4f), Art.Mat(i % 2 == 0 ? Pink : Cyan, 0.03f, 0.2f), new Vector3(0f, a, 0f));
        }
        Solid(root, stairs + Vector3.up * 8.6f, new Vector3(3.2f, 0.3f, 3.2f), white);
        var orb = Art.Ball(root, stairs + Vector3.up * 10.6f, Vector3.one * 1.2f, Art.Glow(Gold, 1f));
        orb.AddComponent<Pulse>().amp = 0.12f;

        // Orbiting giant files
        var orbit = new GameObject("Files").transform;
        orbit.SetParent(root, false);
        orbit.localPosition = new Vector3(0f, 14f, 0f);
        orbit.gameObject.AddComponent<Spinner>().speed = 10f;
        var folder = Art.Mat(new Color(1f, 0.82f, 0.3f), 0.05f);
        var doc = Art.Mat(new Color(0.96f, 0.96f, 1f), 0.05f);
        var lineM = Art.Mat(new Color(0.45f, 0.55f, 1f), 0f);
        for (int i = 0; i < 6; i++)
        {
            float a = i * 60f;
            var f = new GameObject("File").transform;
            f.SetParent(orbit, false);
            f.localPosition = Dir(a) * 19f + Vector3.up * Mathf.Sin(i) * 3f;
            f.localRotation = Quaternion.LookRotation(-Dir(a));
            f.gameObject.AddComponent<Bobber>().amp = 0.8f;
            if (i % 2 == 0)
            {
                Art.Box(f, Vector3.zero, new Vector3(5f, 3.6f, 0.6f), folder);
                Art.Box(f, new Vector3(-1.4f, 2.1f, 0f), new Vector3(2.2f, 0.6f, 0.6f), folder);
            }
            else
            {
                Art.Box(f, Vector3.zero, new Vector3(3.6f, 5f, 0.4f), doc);
                for (int j = 0; j < 4; j++) Art.Box(f, new Vector3(0f, 1.4f - j * 0.9f, -0.22f), new Vector3(2.4f, 0.22f, 0.05f), lineM);
            }
        }

        // Read/write arm on its own floating pillar
        var pm = Art.Mat(new Color(0.55f, 0.55f, 0.68f), 0.04f);
        Vector3 armBase = Dir(70f) * (R + 7f);
        Art.Cyl(root, armBase + Vector3.down * 2f, new Vector3(4f, 7f, 4f), pm);
        var arm = new GameObject("Arm").transform;
        arm.SetParent(root, false);
        arm.localPosition = armBase + Vector3.up * 6.5f;
        arm.localRotation = Quaternion.LookRotation(-armBase);
        Art.Box(arm, new Vector3(0f, 0f, 14f), new Vector3(1.4f, 0.6f, 28f), Art.Mat(new Color(0.85f, 0.87f, 0.95f), 0.04f));
        Art.Box(arm, new Vector3(0f, -0.5f, 28f), new Vector3(1.6f, 0.5f, 1.6f), Art.Glow(Cyan, 1f));
        var sw = arm.gameObject.AddComponent<Swing>();
        sw.amp = 16f;
        sw.freq = 0.3f;

        // Glowing data crystals
        Vector3 q;
        for (int i = 0; i < 7; i++)
        {
            if (!RandPos(R - 4f, zones, out q)) continue;
            zones.Add(new Vector3(q.x, 2.5f, q.z));
            float h = Random.Range(2.5f, 5f);
            Solid(root, q + Vector3.up * h * 0.5f, new Vector3(1.3f, h, 1.3f), Art.Mat(i % 2 == 0 ? Pink : Cyan, 0.04f, 0.45f), new Vector3(0f, 45f, 0f));
            Art.Box(root, q + Vector3.up * (h + 0.4f), Vector3.one * 0.9f, Art.Glow(Color.white, 0.6f), new Vector3(45f, 0f, 45f)).AddComponent<Spinner>().speed = 60f;
        }
        Color[] fl = { Pink, Cyan, new Color(0.7f, 0.5f, 1f), Gold };
        Floaters(root, 24, fl, R + 8f, R + 34f, 0f, 22f);

        Bananas(root, R, zones, 4);
        SkyCode(root, R, new[] { Color.white, Cyan, Pink, Gold, new Color(0.6f, 1f, 0.6f) }, 26);
        Art.Muted = false;
        lr.objective = Objective.Create(root, problem, 2, start - problem);
        lr.door = ExitDoor.Create(root, doorP, Dir(doorA), new Color(0.6f, 0.5f, 1f));
        DefenseSpawns(lr, problem, R);
        for (int i = 0; i < 3; i++) if (RandPos(R - 5f, zones, out q)) Roam(lr, B, q);
        if (RandPos(R - 6f, zones, out q)) Roam(lr, S, q);
        if (RandPos(R - 6f, zones, out q)) Roam(lr, K, q);
        lr.defendKinds = new[] { B, B, B, S, K, P, T };
        lr.spawnInterval = 1.9f;
        lr.maxAlive = 8;
        lr.wormAt = 15f;
        lr.objective.hp = lr.objective.maxHp = 130f;
        lr.playerStart = start + Vector3.up * 0.1f;
        lr.circle = R - 2f;
        return lr;
    }

    // ---------------- 4. Processor: boss arena under the cooler fan ----------------
    static LevelRun Cpu(Transform root)
    {
        Game.I.SetEnv(new Color(0.06f, 0.05f, 0.18f), new Color(0.25f, 0.18f, 0.4f), new Color(0.03f, 0.02f, 0.08f), 0.008f,
            new Color(0.9f, 0.9f, 1f), 1f, new Vector3(72f, 20f, 0f), new Color(0.3f, 0.3f, 0.42f));
        var lr = root.gameObject.AddComponent<LevelRun>();
        var orange = new Color(1f, 0.5f, 0.15f);
        Solid(root, new Vector3(0f, -0.5f, 0f), new Vector3(46f, 1f, 46f), Art.Mat(new Color(0.12f, 0.16f, 0.24f), 0.03f));
        for (int i = 0; i < 3; i++)
            Art.Box(root, new Vector3(0f, -1.6f - i * 1.3f, 0f), new Vector3(40f - i * 10f, 1.2f, 40f - i * 10f), Art.Mat(new Color(0.25f, 0.12f, 0.2f), 0.04f), new Vector3(0f, i * 15f, 0f));
        Solid(root, new Vector3(0f, 0.05f, 0f), new Vector3(30f, 0.1f, 30f), Art.Mat(new Color(0.35f, 0.38f, 0.48f), 0.02f));
        var pinM = Art.Glow(Gold, 0.5f);
        for (int i = 0; i < 12; i++)
        {
            float o = -13.2f + i * 2.4f;
            Art.Box(root, new Vector3(o, 0.13f, 13.6f), new Vector3(0.5f, 0.06f, 0.8f), pinM);
            Art.Box(root, new Vector3(o, 0.13f, -13.6f), new Vector3(0.5f, 0.06f, 0.8f), pinM);
            Art.Box(root, new Vector3(13.6f, 0.13f, o), new Vector3(0.8f, 0.06f, 0.5f), pinM);
            Art.Box(root, new Vector3(-13.6f, 0.13f, o), new Vector3(0.8f, 0.06f, 0.5f), pinM);
        }
        Solid(root, new Vector3(0f, 0.2f, 0f), new Vector3(24f, 0.2f, 24f), Art.Mat(new Color(0.2f, 0.18f, 0.28f), 0.02f));
        Solid(root, new Vector3(0f, 0.4f, 0f), new Vector3(12f, 0.2f, 12f), Art.Mat(new Color(0.78f, 0.8f, 0.9f), 0.03f));
        var hot = Art.Glow(orange, 1f);
        for (int i = 0; i < 5; i++)
        {
            Art.Box(root, new Vector3(-4f + i * 2f, 0.51f, 0f), new Vector3(0.12f, 0.02f, 10f), hot);
            Art.Box(root, new Vector3(0f, 0.515f, -4f + i * 2f), new Vector3(10f, 0.02f, 0.12f), hot);
        }
        var hl = new GameObject("Heat");
        hl.transform.SetParent(root, false);
        hl.transform.localPosition = new Vector3(0f, 1.5f, 0f);
        var heat = hl.AddComponent<Light>();
        heat.type = LightType.Point; heat.color = orange; heat.range = 14f; heat.intensity = 1.6f;

        var capM = Art.Mat(new Color(0.35f, 0.3f, 0.55f), 0.03f);
        for (int i = 0; i < 8; i++)
        {
            Vector3 d = Dir(i * 45f + 22.5f) * 13f;
            Art.Cyl(root, new Vector3(d.x, 1.8f, d.z), new Vector3(1.6f, 1.8f, 1.6f), capM, default(Vector3), true);
            Art.Cyl(root, new Vector3(d.x, 3.62f, d.z), new Vector3(1.62f, 0.03f, 1.62f), Art.Mat(new Color(0.85f, 0.87f, 0.95f), 0.02f));
            Art.Cyl(root, new Vector3(d.x, 2.6f, d.z), new Vector3(1.64f, 0.06f, 1.64f), Art.Glow(orange, 0.9f));
        }
        var wallM = Art.Mat(new Color(0.16f, 0.14f, 0.26f), 0.03f);
        Solid(root, new Vector3(0f, 1.5f, 21.5f), new Vector3(44f, 3f, 1f), wallM);
        Solid(root, new Vector3(0f, 1.5f, -21.5f), new Vector3(44f, 3f, 1f), wallM);
        Solid(root, new Vector3(21.5f, 1.5f, 0f), new Vector3(1f, 3f, 44f), wallM);
        Solid(root, new Vector3(-21.5f, 1.5f, 0f), new Vector3(1f, 3f, 44f), wallM);
        for (int i = 0; i < 4; i++)
            Art.Box(root, Dir(i * 90f) * 21.5f + Vector3.up * 3.02f, new Vector3(i % 2 == 0 ? 44f : 0.3f, 0.06f, i % 2 == 0 ? 0.3f : 44f), Art.Glow(orange, 1f));

        var frameM = Art.Mat(new Color(0.4f, 0.38f, 0.5f), 0.04f);
        Art.Box(root, new Vector3(0f, 16f, 19f), new Vector3(40f, 1f, 2f), frameM);
        Art.Box(root, new Vector3(0f, 16f, -19f), new Vector3(40f, 1f, 2f), frameM);
        Art.Box(root, new Vector3(19f, 16f, 0f), new Vector3(2f, 1f, 40f), frameM);
        Art.Box(root, new Vector3(-19f, 16f, 0f), new Vector3(2f, 1f, 40f), frameM);
        var fanT = new GameObject("Fan").transform;
        fanT.SetParent(root, false);
        fanT.localPosition = new Vector3(0f, 15f, 0f);
        Art.Cyl(fanT, Vector3.zero, new Vector3(6f, 0.5f, 6f), Art.Mat(new Color(0.55f, 0.55f, 0.65f), 0.04f));
        for (int i = 0; i < 7; i++)
        {
            var bp = new GameObject("Blade").transform;
            bp.SetParent(fanT, false);
            bp.localRotation = Quaternion.Euler(0f, i * 360f / 7f, 0f);
            Art.Box(bp, new Vector3(9f, 0f, 0f), new Vector3(12f, 0.2f, 3.5f), Art.Mat(new Color(0.85f, 0.87f, 0.95f), 0.04f), new Vector3(20f, 0f, 0f));
        }
        var fan = fanT.gameObject.AddComponent<Spinner>();
        fan.speed = 120f;
        Color[] fl = { orange, Pink, Gold, new Color(0.6f, 0.3f, 0.5f) };
        Floaters(root, 20, fl, 32f, 60f, -6f, 20f);

        SkyCode(root, 24f, new[] { orange, Gold, Color.white, Pink }, 26);
        for (int i = 0; i < 8; i++) lr.spawns.Add(Dir(i * 45f) * 16f + Vector3.up * 0.2f);
        lr.playerStart = new Vector3(0f, 0.6f, -17f);
        lr.area = new Rect(-19f, -19f, 38f, 38f);
        lr.bossLevel = true;
        Art.Muted = false;
        var boss = (BossEnemy)EnemyFactory.Spawn(EnemyKind.Boss, new Vector3(0f, 5f, 0f), root);
        boss.fan = fan;
        lr.boss = boss;
        return lr;
    }
}
