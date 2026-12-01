using UnityEngine;

// Builds Flashka, the Computer and the cozy room for cutscenes and menu.
public static class Characters
{
    public class FlashRig { public Transform root, model, cap; public Transform[] eyes; }
    public class CompRig { public Transform root, monitor, tower, usb, smoke; public ScreenFace face; public Cougher cougher; }
    public class RoomRig { public CompRig comp; public FlashRig flash; }

    public static FlashRig BuildFlashka(Transform parent)
    {
        var rig = new FlashRig();
        var root = new GameObject("Flashka").transform;
        root.SetParent(parent, false);
        var model = new GameObject("Model").transform;
        model.SetParent(root, false);
        rig.root = root; rig.model = model;

        var blue = Art.Mat(new Color(0.2f, 0.55f, 1f), 0.012f);
        var dark = Art.Mat(new Color(0.1f, 0.3f, 0.78f), 0.012f);
        var metal = Art.Mat(new Color(0.82f, 0.84f, 0.9f), 0.01f);
        var black = Art.Mat(new Color(0.06f, 0.06f, 0.1f), 0f);
        var white = Art.Mat(Color.white, 0.006f);

        Art.Box(model, Vector3.zero, new Vector3(0.2f, 0.32f, 0.09f), blue);
        Art.Box(model, new Vector3(0f, -0.22f, 0f), new Vector3(0.13f, 0.12f, 0.06f), metal);
        Art.Box(model, new Vector3(-0.03f, -0.22f, -0.031f), new Vector3(0.025f, 0.025f, 0.005f), black);
        Art.Box(model, new Vector3(0.03f, -0.22f, -0.031f), new Vector3(0.025f, 0.025f, 0.005f), black);

        var cap = new GameObject("Cap").transform;
        cap.SetParent(model, false);
        cap.localPosition = new Vector3(0f, 0.16f, 0f);
        Art.Box(cap, new Vector3(0f, 0.05f, 0f), new Vector3(0.22f, 0.1f, 0.11f), dark);
        Art.Box(cap, new Vector3(0f, 0.005f, -0.08f), new Vector3(0.22f, 0.015f, 0.08f), dark);
        Art.Box(cap, new Vector3(0f, 0.06f, -0.056f), new Vector3(0.06f, 0.04f, 0.005f), Art.Glow(new Color(0.4f, 1f, 0.6f), 0.8f));
        rig.cap = cap;

        rig.eyes = new Transform[2];
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? -0.048f : 0.048f;
            var eye = new GameObject("Eye").transform;
            eye.SetParent(model, false);
            eye.localPosition = new Vector3(x, 0.04f, -0.045f);
            Art.Ball(eye, Vector3.zero, new Vector3(0.075f, 0.085f, 0.04f), white);
            Art.Ball(eye, new Vector3(0f, -0.005f, -0.017f), new Vector3(0.038f, 0.045f, 0.015f), black);
            Art.Ball(eye, new Vector3(0.008f, 0.01f, -0.025f), Vector3.one * 0.012f, white);
            rig.eyes[s] = eye;
        }
        Art.Box(model, new Vector3(0f, -0.05f, -0.046f), new Vector3(0.04f, 0.01f, 0.005f), black);
        Art.Box(model, new Vector3(-0.07f, -0.035f, -0.046f), new Vector3(0.025f, 0.012f, 0.004f), Art.Mat(new Color(1f, 0.6f, 0.7f), 0f));
        Art.Box(model, new Vector3(0.07f, -0.035f, -0.046f), new Vector3(0.025f, 0.012f, 0.004f), Art.Mat(new Color(1f, 0.6f, 0.7f), 0f));
        root.gameObject.AddComponent<Blinker>().eyes = rig.eyes;
        return rig;
    }

    public static CompRig BuildComputer(Transform parent, Vector3 basePos)
    {
        var rig = new CompRig();
        var root = new GameObject("Computer").transform;
        root.SetParent(parent, false);
        root.localPosition = basePos;
        rig.root = root;

        var beige = Art.Mat(new Color(0.94f, 0.88f, 0.76f), 0.015f);
        var beige2 = Art.Mat(new Color(0.8f, 0.74f, 0.62f), 0.012f);
        var dark = Art.Mat(new Color(0.12f, 0.12f, 0.16f), 0.01f);
        var metal = Art.Mat(new Color(0.75f, 0.78f, 0.82f), 0.008f);

        // Monitor
        var mon = new GameObject("Monitor").transform;
        mon.SetParent(root, false);
        mon.localPosition = new Vector3(-0.3f, 0f, 0.3f);
        Art.Box(mon, new Vector3(0f, 0.025f, 0f), new Vector3(0.6f, 0.05f, 0.4f), beige);
        Art.Box(mon, new Vector3(0f, 0.15f, 0.02f), new Vector3(0.16f, 0.22f, 0.14f), beige2);
        Art.Box(mon, new Vector3(0f, 0.75f, 0f), new Vector3(1.4f, 1.0f, 0.5f), beige);
        Art.Box(mon, new Vector3(0f, 0.75f, 0.4f), new Vector3(1.0f, 0.72f, 0.4f), beige2);
        Art.Box(mon, new Vector3(0f, 0.75f, -0.252f), new Vector3(1.26f, 0.86f, 0.01f), dark);
        Art.Box(mon, new Vector3(0.6f, 0.31f, -0.255f), new Vector3(0.04f, 0.04f, 0.01f), Art.Glow(new Color(0.3f, 1f, 0.4f)));
        Art.Box(mon, new Vector3(0.45f, 0.31f, -0.255f), new Vector3(0.08f, 0.03f, 0.01f), beige2);
        Art.Box(mon, new Vector3(0.33f, 0.31f, -0.255f), new Vector3(0.08f, 0.03f, 0.01f), beige2);

        var scr = GameObject.CreatePrimitive(PrimitiveType.Quad);
        var sc = scr.GetComponent<Collider>();
        if (sc != null) { sc.enabled = false; Object.Destroy(sc); }
        scr.transform.SetParent(mon, false);
        scr.transform.localPosition = new Vector3(0f, 0.75f, -0.26f);
        scr.transform.localScale = new Vector3(1.18f, 0.78f, 1f);
        var sm = new Material(Art.Toon);
        sm.SetColor("_Color", Color.white);
        sm.SetColor("_Emission", new Color(0.9f, 0.9f, 0.9f));
        sm.SetFloat("_OutlineWidth", 0f);
        var sr = scr.GetComponent<Renderer>();
        sr.sharedMaterial = sm;
        sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        var lg = new GameObject("ScreenLight");
        lg.transform.SetParent(mon, false);
        lg.transform.localPosition = new Vector3(0f, 0.75f, -0.75f);
        var light = lg.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 2.6f;
        light.intensity = 0.9f;

        var face = scr.AddComponent<ScreenFace>();
        face.mat = sm;
        face.glow = light;
        face.Set(Art.Face.Sick);

        // Tower
        var tw = new GameObject("Tower").transform;
        tw.SetParent(root, false);
        tw.localPosition = new Vector3(1.35f, 0f, 0.25f);
        Art.Box(tw, new Vector3(0f, 0.55f, 0f), new Vector3(0.5f, 1.1f, 1.0f), beige);
        Art.Box(tw, new Vector3(0f, 0.98f, -0.505f), new Vector3(0.4f, 0.12f, 0.02f), beige2);
        Art.Box(tw, new Vector3(0.1f, 0.96f, -0.518f), new Vector3(0.1f, 0.025f, 0.01f), dark);
        Art.Box(tw, new Vector3(0f, 0.82f, -0.505f), new Vector3(0.32f, 0.035f, 0.02f), dark);
        Art.Cyl(tw, new Vector3(0f, 0.58f, -0.51f), new Vector3(0.12f, 0.015f, 0.12f), beige2, new Vector3(90f, 0f, 0f));
        Art.Box(tw, new Vector3(0.15f, 0.45f, -0.51f), new Vector3(0.03f, 0.03f, 0.01f), Art.Glow(new Color(1f, 0.35f, 0.3f)));
        for (int i = 0; i < 5; i++)
            Art.Box(tw, new Vector3(-0.252f, 0.3f + i * 0.08f, 0.1f), new Vector3(0.01f, 0.025f, 0.5f), beige2);
        // USB port with glowing frame
        Art.Box(tw, new Vector3(0f, 0.25f, -0.502f), new Vector3(0.24f, 0.14f, 0.01f), Art.Glow(new Color(0.3f, 0.9f, 1f), 0.9f));
        Art.Box(tw, new Vector3(0f, 0.25f, -0.507f), new Vector3(0.18f, 0.09f, 0.01f), dark);
        Art.Box(tw, new Vector3(0f, 0.235f, -0.509f), new Vector3(0.13f, 0.025f, 0.01f), metal);
        var usb = new GameObject("USB").transform;
        usb.SetParent(tw, false);
        usb.localPosition = new Vector3(0f, 0.25f, -0.5f);
        var smoke = new GameObject("SmokePoint").transform;
        smoke.SetParent(tw, false);
        smoke.localPosition = new Vector3(0f, 1.15f, 0.2f);

        // Keyboard and mouse
        Art.Box(root, new Vector3(-0.3f, 0.025f, -0.45f), new Vector3(1.1f, 0.05f, 0.35f), beige);
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 10; c++)
                Art.Box(root, new Vector3(-0.75f + c * 0.1f, 0.06f, -0.55f + r * 0.1f), new Vector3(0.08f, 0.03f, 0.08f), beige2);
        Art.Ball(root, new Vector3(0.55f, 0.03f, -0.45f), new Vector3(0.12f, 0.06f, 0.18f), beige);

        var cg = root.gameObject.AddComponent<Cougher>();
        cg.Setup(mon, tw, smoke);

        rig.monitor = mon; rig.tower = tw; rig.usb = usb; rig.smoke = smoke; rig.face = face; rig.cougher = cg;
        return rig;
    }

    public static RoomRig BuildRoom(Transform w)
    {
        Game.I.SetEnv(new Color(0.03f, 0.03f, 0.08f), new Color(0.06f, 0.05f, 0.12f), new Color(0.03f, 0.03f, 0.06f), 0f,
            new Color(0.75f, 0.8f, 1f), 0.6f, new Vector3(38f, 28f, 0f), new Color(0.34f, 0.31f, 0.42f));
        var rig = new RoomRig();

        var wood = Art.Mat(new Color(0.58f, 0.4f, 0.26f), 0f);
        var wood2 = Art.Mat(new Color(0.5f, 0.34f, 0.22f), 0f);
        var desk = Art.Mat(new Color(0.85f, 0.58f, 0.35f), 0.02f);
        var deskDark = Art.Mat(new Color(0.68f, 0.44f, 0.26f), 0.02f);
        var wall = Art.Mat(new Color(0.42f, 0.52f, 0.78f), 0f);
        var wall2 = Art.Mat(new Color(0.36f, 0.45f, 0.7f), 0f);
        var white = Art.Mat(new Color(0.95f, 0.95f, 0.95f), 0.015f);
        var yellow = Art.Mat(new Color(1f, 0.8f, 0.25f), 0.015f);
        var darkM = Art.Mat(new Color(0.2f, 0.2f, 0.25f), 0.01f);

        // Floor, walls
        Art.Box(w, new Vector3(0f, -0.1f, 0f), new Vector3(14f, 0.2f, 14f), wood);
        for (int i = -6; i <= 6; i++) Art.Box(w, new Vector3(i * 1f, 0.002f, 0f), new Vector3(0.03f, 0.01f, 14f), wood2);
        Art.Box(w, new Vector3(0f, 3f, 2.3f), new Vector3(14f, 6f, 0.2f), wall);
        Art.Box(w, new Vector3(-5f, 3f, -2f), new Vector3(0.2f, 6f, 10f), wall2);
        Art.Box(w, new Vector3(5f, 3f, -2f), new Vector3(0.2f, 6f, 10f), wall2);
        Art.Box(w, new Vector3(0f, 0.08f, 2.18f), new Vector3(14f, 0.16f, 0.06f), white);

        // Night window
        Art.Box(w, new Vector3(-2.9f, 3.1f, 2.17f), new Vector3(2.3f, 1.7f, 0.08f), white);
        Art.Box(w, new Vector3(-2.9f, 3.1f, 2.12f), new Vector3(2.05f, 1.45f, 0.04f), Art.Glow(new Color(0.12f, 0.16f, 0.42f), 1f));
        Art.Box(w, new Vector3(-2.9f, 3.1f, 2.09f), new Vector3(0.06f, 1.45f, 0.03f), white);
        Art.Box(w, new Vector3(-2.9f, 3.1f, 2.09f), new Vector3(2.05f, 0.06f, 0.03f), white);
        Art.Ball(w, new Vector3(-2.4f, 3.48f, 2.095f), new Vector3(0.38f, 0.38f, 0.02f), Art.Glow(new Color(1f, 0.95f, 0.7f), 1f));
        var starM = Art.Glow(new Color(1f, 1f, 0.85f), 1f);
        Vector2[] stars = { new Vector2(-3.6f, 3.6f), new Vector2(-3.3f, 2.6f), new Vector2(-3.7f, 2.9f), new Vector2(-2.2f, 2.7f), new Vector2(-2.6f, 2.55f), new Vector2(-3.1f, 3.5f), new Vector2(-2.1f, 3.15f) };
        foreach (var s in stars) Art.Box(w, new Vector3(s.x, s.y, 2.095f), new Vector3(0.04f, 0.04f, 0.01f), starM, new Vector3(0f, 0f, 45f));

        // Poster and shelf
        Art.Box(w, new Vector3(2.6f, 3.3f, 2.18f), new Vector3(1.1f, 1.4f, 0.03f), Art.Mat(new Color(1f, 0.55f, 0.3f), 0.01f));
        Art.Ball(w, new Vector3(2.6f, 3.5f, 2.16f), new Vector3(0.6f, 0.6f, 0.02f), Art.Mat(new Color(1f, 0.9f, 0.35f), 0f));
        Art.Box(w, new Vector3(2.6f, 2.9f, 2.16f), new Vector3(0.8f, 0.12f, 0.02f), white);
        Art.Box(w, new Vector3(2.6f, 2.2f, 2.05f), new Vector3(1.6f, 0.06f, 0.35f), deskDark);
        Color[] bookC = { new Color(0.9f, 0.3f, 0.35f), new Color(0.3f, 0.7f, 0.5f), new Color(0.35f, 0.5f, 0.95f), new Color(1f, 0.75f, 0.3f), new Color(0.7f, 0.4f, 0.9f), new Color(0.3f, 0.8f, 0.9f) };
        for (int i = 0; i < 6; i++)
        {
            float h = 0.3f + (i % 3) * 0.06f;
            Art.Box(w, new Vector3(2.0f + i * 0.13f, 2.23f + h * 0.5f, 2.05f), new Vector3(0.11f, h, 0.28f), Art.Mat(bookC[i], 0.01f));
        }

        // Desk
        Art.Box(w, new Vector3(0f, 0.96f, 0f), new Vector3(4.4f, 0.08f, 1.8f), desk);
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
                Art.Box(w, new Vector3(sx * 2.05f, 0.46f, sz * 0.78f), new Vector3(0.12f, 0.92f, 0.12f), deskDark);
        Art.Box(w, new Vector3(-1.5f, 0.75f, -0.1f), new Vector3(1.1f, 0.35f, 1.5f), deskDark);
        Art.Box(w, new Vector3(-1.5f, 0.75f, -0.86f), new Vector3(0.3f, 0.05f, 0.04f), white);
        Art.Cyl(w, new Vector3(0f, 0.005f, -1.7f), new Vector3(4f, 0.005f, 2.6f), Art.Mat(new Color(0.85f, 0.4f, 0.45f), 0f));

        // Lamp
        Art.Cyl(w, new Vector3(-1.75f, 1.02f, 0.5f), new Vector3(0.32f, 0.02f, 0.32f), yellow);
        Art.Box(w, new Vector3(-1.75f, 1.35f, 0.5f), new Vector3(0.05f, 0.65f, 0.05f), darkM);
        Art.Box(w, new Vector3(-1.62f, 1.72f, 0.42f), new Vector3(0.05f, 0.35f, 0.05f), darkM, new Vector3(0f, 0f, -50f));
        Art.Cyl(w, new Vector3(-1.45f, 1.8f, 0.34f), new Vector3(0.32f, 0.1f, 0.32f), yellow, new Vector3(25f, 0f, -35f));
        Art.Ball(w, new Vector3(-1.4f, 1.72f, 0.3f), Vector3.one * 0.12f, Art.Glow(new Color(1f, 0.95f, 0.7f), 1f));
        var lampG = new GameObject("LampLight");
        lampG.transform.SetParent(w, false);
        lampG.transform.localPosition = new Vector3(-1.3f, 1.6f, 0.15f);
        var lamp = lampG.AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.color = new Color(1f, 0.8f, 0.55f);
        lamp.intensity = 1.5f;
        lamp.range = 4.5f;

        // Pencil cup, mug, plant
        Art.Cyl(w, new Vector3(-1.5f, 1.18f, -0.2f), new Vector3(0.24f, 0.18f, 0.24f), Art.Mat(new Color(0.95f, 0.35f, 0.35f), 0.015f));
        Art.Cyl(w, new Vector3(-1.58f, 1.42f, -0.14f), new Vector3(0.03f, 0.2f, 0.03f), yellow, new Vector3(8f, 0f, 12f));
        Art.Cyl(w, new Vector3(-1.42f, 1.4f, -0.26f), new Vector3(0.03f, 0.18f, 0.03f), Art.Mat(new Color(0.4f, 0.85f, 0.45f), 0.01f), new Vector3(-6f, 0f, -14f));
        Art.Cyl(w, new Vector3(0.75f, 1.08f, -0.12f), new Vector3(0.16f, 0.08f, 0.16f), white);
        Art.Box(w, new Vector3(0.85f, 1.08f, -0.12f), new Vector3(0.04f, 0.1f, 0.04f), white);
        Art.Cyl(w, new Vector3(1.95f, 1.1f, -0.5f), new Vector3(0.25f, 0.1f, 0.25f), Art.Mat(new Color(0.85f, 0.45f, 0.3f), 0.015f));
        Art.Ball(w, new Vector3(1.95f, 1.32f, -0.5f), new Vector3(0.35f, 0.3f, 0.35f), Art.Mat(new Color(0.35f, 0.75f, 0.35f), 0.015f));
        Art.Ball(w, new Vector3(1.88f, 1.46f, -0.45f), Vector3.one * 0.22f, Art.Mat(new Color(0.45f, 0.85f, 0.4f), 0.015f));
        Art.Ball(w, new Vector3(2.03f, 1.43f, -0.56f), Vector3.one * 0.2f, Art.Mat(new Color(0.3f, 0.65f, 0.3f), 0.015f));

        rig.comp = BuildComputer(w, new Vector3(0f, 1.0f, 0f));
        rig.flash = BuildFlashka(w);
        rig.flash.root.position = new Vector3(-1.5f, 1.45f, -0.2f);
        return rig;
    }
}
