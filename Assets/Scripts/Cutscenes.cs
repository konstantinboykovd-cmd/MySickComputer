using System.Collections;
using UnityEngine;

// Intro (Flashka plugs into the sick computer) and ending.
public static class Cutscenes
{
    static bool Skip { get { return Game.I == null || Game.I.skip; } }
    static bool follow;
    static Transform followT;
    static Vector3 followOff;
    static readonly Vector3 Land = new Vector3(0.65f, 1.28f, -0.72f);

    static void CamSet(Camera cam, Vector3 pos, Vector3 look, float fov)
    {
        cam.transform.position = pos;
        cam.transform.rotation = Quaternion.LookRotation(look - pos);
        cam.fieldOfView = fov;
    }

    static IEnumerator Cam(Camera cam, Vector3 pos, Vector3 look, float dur, float fov)
    {
        Vector3 p0 = cam.transform.position;
        Quaternion r0 = cam.transform.rotation;
        Quaternion r1 = Quaternion.LookRotation(look - pos);
        float f0 = cam.fieldOfView;
        for (float t = 0f; t < dur; t += Time.deltaTime)
        {
            if (Skip) yield break;
            float k = Ease.InOutSine(t / dur);
            cam.transform.position = Vector3.Lerp(p0, pos, k);
            cam.transform.rotation = Quaternion.Slerp(r0, r1, k);
            cam.fieldOfView = Mathf.Lerp(f0, fov, k);
            yield return null;
        }
        cam.transform.position = pos;
        cam.transform.rotation = r1;
        cam.fieldOfView = fov;
    }

    static IEnumerator Wait(float d)
    {
        while (d > 0f)
        {
            if (Skip) yield break;
            d -= Time.deltaTime;
            yield return null;
        }
    }

    static IEnumerator Hop(Transform t, Vector3 to, float h, float dur, Quaternion rot, bool sound = true)
    {
        Vector3 from = t.position;
        Quaternion r0 = t.rotation;
        if (sound) Sfx.Play("jump", 0.5f);
        for (float e = 0f; e < dur; e += Time.deltaTime)
        {
            if (Skip) yield break;
            float k = e / dur;
            t.position = Vector3.Lerp(from, to, k) + Vector3.up * h * 4f * k * (1f - k);
            t.rotation = Quaternion.Slerp(r0, rot, Ease.InOutSine(k));
            yield return null;
        }
        t.position = to;
        t.rotation = rot;
    }

    static IEnumerator Move(Transform t, Vector3 to, float dur)
    {
        Vector3 from = t.position;
        for (float e = 0f; e < dur; e += Time.deltaTime)
        {
            t.position = Vector3.Lerp(from, to, e / dur);
            yield return null;
        }
        t.position = to;
    }

    static IEnumerator Turn(Transform t, Quaternion to, float dur)
    {
        Quaternion from = t.localRotation;
        for (float e = 0f; e < dur; e += Time.deltaTime)
        {
            if (Skip) yield break;
            t.localRotation = Quaternion.Slerp(from, to, Ease.InOutSine(e / dur));
            yield return null;
        }
        t.localRotation = to;
    }

    static IEnumerator Squash(Transform m)
    {
        for (float e = 0f; e < 0.25f; e += Time.deltaTime)
        {
            float s = 1f - Mathf.Sin(e / 0.25f * Mathf.PI) * 0.3f;
            m.localScale = new Vector3(1f + (1f - s) * 0.6f, s, 1f + (1f - s) * 0.6f);
            yield return null;
        }
        m.localScale = Vector3.one;
    }

    static IEnumerator Surprise(Transform[] eyes)
    {
        for (float e = 0f; e < 0.6f; e += Time.deltaTime)
        {
            float s = 1f + Mathf.Sin(Mathf.Clamp01(e / 0.6f) * Mathf.PI) * 0.45f;
            foreach (var eye in eyes) eye.localScale = Vector3.one * s;
            yield return null;
        }
        foreach (var eye in eyes) eye.localScale = Vector3.one;
    }

    static IEnumerator Follow(Camera cam)
    {
        while (follow && !Skip)
        {
            if (followT != null)
            {
                float dt = Time.deltaTime;
                Vector3 want = followT.position + followOff;
                cam.transform.position = Vector3.Lerp(cam.transform.position, want, 1f - Mathf.Exp(-4f * dt));
                Quaternion r = Quaternion.LookRotation(followT.position + Vector3.up * 0.05f - cam.transform.position);
                cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, r, 1f - Mathf.Exp(-6f * dt));
            }
            yield return null;
        }
    }

    public static IEnumerator Intro(Game g, Characters.RoomRig room)
    {
        var cam = g.cam;
        var f = room.flash;
        var c = room.comp;
        c.face.Set(Art.Face.Sick);
        c.face.glitch = true;
        c.cougher.auto = false;
        Sfx.Music("calm");

        CamSet(cam, new Vector3(0.3f, 2.5f, -4.4f), new Vector3(0.1f, 1.45f, 0f), 42f);
        g.StartCoroutine(g.ui.Fade(0f, 1.2f, Color.black));
        yield return Cam(cam, new Vector3(0.2f, 2.15f, -3.3f), new Vector3(0.1f, 1.5f, 0f), 3f, 42f);
        if (Skip) yield break;
        c.cougher.Cough();
        yield return Wait(1.3f); if (Skip) yield break;
        c.cougher.Cough();
        yield return Wait(1.1f); if (Skip) yield break;

        yield return Cam(cam, new Vector3(-0.3f, 1.8f, -1.45f), new Vector3(-0.3f, 1.75f, 0.05f), 1.3f, 40f);
        if (Skip) yield break;
        c.face.glitch = false;
        c.face.Set(Art.Face.Bsod);
        Sfx.Play("glitch", 0.8f, 0f);
        yield return Wait(1.8f); if (Skip) yield break;

        // Flashka notices
        Vector3 fp = f.root.position;
        CamSet(cam, fp + new Vector3(0.45f, 0.12f, -0.75f), fp + new Vector3(0f, 0.02f, 0f), 38f);
        yield return Wait(0.6f); if (Skip) yield break;
        yield return Turn(f.root, Quaternion.Euler(0f, -55f, 0f), 0.35f); if (Skip) yield break;
        Sfx.Play("pop", 0.7f, 0f);
        g.StartCoroutine(Surprise(f.eyes));
        yield return Wait(0.8f); if (Skip) yield break;
        yield return Turn(f.root, Quaternion.identity, 0.25f); if (Skip) yield break;
        yield return Turn(f.cap, Quaternion.Euler(-25f, 0f, 0f), 0.15f);
        yield return Turn(f.cap, Quaternion.identity, 0.15f); if (Skip) yield break;
        yield return Wait(0.3f); if (Skip) yield break;

        // Run across the desk
        Quaternion faceRun = Quaternion.Euler(0f, -60f, 0f);
        follow = true;
        followT = f.root;
        followOff = new Vector3(-0.2f, 0.45f, -1.25f);
        g.StartCoroutine(Follow(cam));
        Sfx.Play("tiptoe", 0.9f, 0f);
        float deskY = 1.28f;
        yield return Hop(f.root, new Vector3(-1.2f, deskY, -0.72f), 0.35f, 0.5f, faceRun);
        g.StartCoroutine(Squash(f.model));
        if (Skip) { follow = false; yield break; }
        float[] xs = { -0.6f, -0.05f, 0.5f, 0.95f };
        foreach (float x in xs)
        {
            yield return Hop(f.root, new Vector3(x, deskY, -0.72f), 0.18f, 0.32f, faceRun, false);
            g.StartCoroutine(Squash(f.model));
            if (Skip) { follow = false; yield break; }
        }
        follow = false;

        // Plug in!
        Vector3 P = c.usb.position;
        Quaternion ins = Quaternion.LookRotation(Vector3.down, Vector3.back);
        yield return Cam(cam, P + new Vector3(-0.75f, 0.25f, -1.0f), P + new Vector3(0f, 0f, -0.2f), 0.5f, 40f);
        if (Skip) yield break;
        yield return Hop(f.root, P + new Vector3(0f, 0f, -0.55f), 0.4f, 0.55f, ins);
        if (Skip) yield break;
        yield return Wait(0.35f); if (Skip) yield break;
        yield return Move(f.root, P + new Vector3(0f, 0f, -0.18f), 0.12f);
        Sfx.Play("usb", 1f, 0f);
        c.cougher.Shake(0.25f);
        c.face.Set(Art.Face.Load1);
        yield return Wait(0.9f); if (Skip) yield break;

        // Dive inside
        g.StartCoroutine(g.ui.Fade(1f, 0.9f, Color.white));
        yield return Cam(cam, P + new Vector3(0f, 0.02f, -0.35f), P + new Vector3(0f, 0f, 1f), 1.0f, 28f);
        yield return Wait(0.15f);
    }

    public static IEnumerator Outro(Game g, Characters.RoomRig room)
    {
        var cam = g.cam;
        var f = room.flash;
        var c = room.comp;
        Vector3 P = c.usb.position;
        f.root.position = P + new Vector3(0f, 0f, -0.18f);
        f.root.rotation = Quaternion.LookRotation(Vector3.down, Vector3.back);
        c.face.glitch = false;
        c.face.Set(Art.Face.Load1);
        c.cougher.auto = false;
        Sfx.StopMusic();

        CamSet(cam, new Vector3(0.5f, 1.9f, -2.7f), new Vector3(0.4f, 1.5f, 0f), 42f);
        g.StartCoroutine(g.ui.Fade(0f, 1f, Color.white));
        yield return Wait(0.8f); if (Skip) yield break;
        Art.Face[] load = { Art.Face.Load1, Art.Face.Load2, Art.Face.Load3, Art.Face.Load4 };
        foreach (var lf in load)
        {
            c.face.Set(lf);
            Sfx.Play("click", 0.5f, 0f);
            yield return Wait(0.45f);
            if (Skip) yield break;
        }
        c.face.Set(Art.Face.Happy);
        Sfx.Play("boot", 1f, 0f);
        c.cougher.Bounce();
        Sfx.Music("calm");
        yield return Wait(1.2f); if (Skip) yield break;

        Sfx.Play("unplug", 1f, 0f);
        yield return Move(f.root, P + new Vector3(0f, 0f, -0.55f), 0.15f);
        yield return Hop(f.root, Land, 0.45f, 0.6f, Quaternion.Euler(0f, 20f, 0f));
        if (Skip) yield break;
        g.StartCoroutine(Squash(f.model));
        yield return Wait(0.4f); if (Skip) yield break;
        for (int i = 0; i < 3; i++)
        {
            c.cougher.Bounce();
            Fx.Hearts(Land + new Vector3(-0.4f, 0.3f, 0.2f));
            yield return Hop(f.root, Land, 0.25f, 0.4f, Quaternion.Euler(0f, 20f, 0f));
            g.StartCoroutine(Squash(f.model));
            yield return Wait(0.2f);
            if (Skip) yield break;
        }
        yield return Wait(0.5f);
    }

    // Keeps the happy scene alive behind the end screen.
    public static IEnumerator EndIdle(Game g, Characters.RoomRig room)
    {
        var cam = g.cam;
        var f = room.flash;
        var c = room.comp;
        f.root.position = Land;
        f.root.rotation = Quaternion.Euler(0f, 20f, 0f);
        c.face.glitch = false;
        c.face.Set(Art.Face.Happy);
        Vector3 center = new Vector3(0.3f, 1.45f, 0f);
        float t = 0f, hop = 1.5f;
        while (g.mode == Game.Mode.End)
        {
            float dt = Time.deltaTime;
            t += dt;
            float a = Mathf.Sin(t * 0.25f) * 0.5f;
            Vector3 pos = center + new Vector3(Mathf.Sin(a) * 3f, 0.55f, -Mathf.Cos(a) * 3f);
            cam.transform.position = Vector3.Lerp(cam.transform.position, pos, 1f - Mathf.Exp(-2f * dt));
            cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(center - cam.transform.position), 1f - Mathf.Exp(-3f * dt));
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 42f, dt);
            hop -= dt;
            if (hop <= 0f)
            {
                hop = Random.Range(1.2f, 2.2f);
                g.StartCoroutine(Hop(f.root, Land, 0.22f, 0.38f, Quaternion.Euler(0f, 20f, 0f), false));
                c.cougher.Bounce();
                Fx.Hearts(Land + new Vector3(-0.4f, 0.3f, 0.2f));
            }
            yield return null;
        }
    }
}
