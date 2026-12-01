using System.Collections.Generic;
using UnityEngine;

// All sounds and music are synthesized at startup (chiptune style).
public static class Sfx
{
    const int SR = 22050;
    static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    static readonly Dictionary<string, List<AudioClip>> variants = new Dictionary<string, List<AudioClip>>();
    static AudioSource[] srcs;
    static int next;
    static AudioSource music;
    static string musicName;
    static uint seed = 12345u;

    delegate float Gen(float t);

    static float N()
    {
        seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
        return (seed / 4294967295f) * 2f - 1f;
    }
    static float Fr(float x) { return x - Mathf.Floor(x); }
    static float Sq(float ph) { return Fr(ph) < 0.5f ? 1f : -1f; }
    static float Pu(float ph, float duty) { return Fr(ph) < duty ? 1f : -1f; }
    static float Tri(float ph) { return 4f * Mathf.Abs(Fr(ph) - 0.5f) - 1f; }
    static float Saw(float ph) { return 2f * Fr(ph) - 1f; }
    static float Si(float ph) { return Mathf.Sin(ph * 6.2831853f); }
    static float Env(float t, float d) { return t >= d ? 0f : Mathf.Pow(1f - t / d, 2f); }
    static float Mtof(int m) { return 440f * Mathf.Pow(2f, (m - 69) / 12f); }
    static float Hash(int k) { return Fr(Mathf.Sin(k * 12.9898f) * 43758.5453f); }
    static float Burst(float t, float s, float d)
    {
        if (t < s || t > s + d) return 0f;
        float k = (t - s) / d;
        return Mathf.Min(1f, (t - s) * 80f) * Mathf.Pow(1f - k, 1.5f);
    }

    public static void Init(GameObject host)
    {
        srcs = new AudioSource[12];
        for (int i = 0; i < srcs.Length; i++)
        {
            srcs[i] = host.AddComponent<AudioSource>();
            srcs[i].playOnAwake = false;
            srcs[i].spatialBlend = 0f;
        }
        music = host.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.volume = 0.3f;
        BuildSounds();
        BuildMusic();
        LoadFiles();
    }

    // Sound files in Resources/Sounds named "key__anything" replace the synthesized sound "key"
    // (several files with the same key = random variants). Files without "__" are stored by full name.
    static void LoadFiles()
    {
        foreach (var c in Resources.LoadAll<AudioClip>("Sounds"))
        {
            string n = c.name;
            int k = n.IndexOf("__");
            if (k > 0)
            {
                string key = n.Substring(0, k);
                List<AudioClip> l;
                if (!variants.TryGetValue(key, out l)) { l = new List<AudioClip>(); variants[key] = l; }
                l.Add(c);
            }
            else clips[n] = c;
        }
    }

    public static void Play(string name, float vol = 1f, float pitchVar = 0.06f)
    {
        if (srcs == null) return;
        AudioClip c;
        List<AudioClip> l;
        if (variants.TryGetValue(name, out l) && l.Count > 0) c = l[Random.Range(0, l.Count)];
        else if (!clips.TryGetValue(name, out c)) return;
        var s = srcs[next];
        next = (next + 1) % srcs.Length;
        s.pitch = 1f + Random.Range(-pitchVar, pitchVar);
        s.clip = c;
        s.volume = vol;
        s.Play();
    }

    public static void Music(string name)
    {
        if (music == null || musicName == name) return;
        AudioClip c;
        if (!clips.TryGetValue("m_" + name, out c)) return;
        musicName = name;
        music.clip = c;
        music.Play();
    }

    public static void StopMusic()
    {
        if (music != null) music.Stop();
        musicName = null;
    }

    static void Make(string name, float dur, Gen g, float gain)
    {
        int n = Mathf.Max(1, (int)(dur * SR));
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SR;
            float edge = Mathf.Min(1f, (n - i) / 200f);
            d[i] = Mathf.Clamp(g(t) * gain * edge, -1f, 1f);
        }
        var c = AudioClip.Create(name, n, 1, SR, false);
        c.SetData(d, 0);
        clips[name] = c;
    }

    static void BuildSounds()
    {
        Make("shoot", 0.14f, t => (Sq(1100f * t - 3000f * t * t) * 0.6f + N() * 0.2f) * Env(t, 0.14f), 0.45f);
        Make("hitbeep", 0.07f, t => (N() * 0.7f + Sq(t * 320f) * 0.3f) * Env(t, 0.07f), 0.5f);
        Make("kill", 0.3f, t =>
        {
            float f = t < 0.08f ? 880f : (t < 0.16f ? 660f : 440f);
            return (Sq(t * f) * 0.5f + N() * 0.35f * Env(t, 0.15f)) * Env(t, 0.3f);
        }, 0.5f);
        Make("hurt", 0.28f, t => (Saw(140f * t - 150f * t * t) * 0.7f + N() * 0.25f) * Env(t, 0.28f), 0.55f);
        Make("jump", 0.13f, t => Si(300f * t + 1400f * t * t) * Env(t, 0.13f), 0.4f);
        Make("pop", 0.12f, t => Si(400f * t + 2400f * t * t) * Env(t, 0.12f), 0.5f);
        Make("usb", 0.6f, t => t < 0.2f
            ? (Si(t * 660f) * 0.7f + Tri(t * 1320f) * 0.2f) * Mathf.Exp(-t * 8f)
            : (Si(t * 990f) * 0.7f + Tri(t * 1980f) * 0.2f) * Mathf.Exp(-(t - 0.2f) * 6f), 0.6f);
        Make("unplug", 0.6f, t => t < 0.2f
            ? (Si(t * 990f) * 0.7f + Tri(t * 1980f) * 0.2f) * Mathf.Exp(-t * 8f)
            : (Si(t * 660f) * 0.7f + Tri(t * 1320f) * 0.2f) * Mathf.Exp(-(t - 0.2f) * 6f), 0.6f);

        float lp1 = 0f;
        Make("cough", 0.6f, t =>
        {
            lp1 += (N() - lp1) * 0.22f;
            float e = Burst(t, 0f, 0.2f) + Burst(t, 0.28f, 0.24f);
            return lp1 * e * 2.4f + Sq(t * 120f) * e * 0.12f;
        }, 0.7f);

        float lp2 = 0f;
        Make("wave", 0.7f, t =>
        {
            lp2 += (N() - lp2) * 0.1f;
            return (Si(220f * t - 125f * t * t) * 0.8f + lp2 * 0.8f) * Env(t, 0.7f);
        }, 0.7f);

        float[] arp = { 523f, 659f, 784f, 1047f, 1319f };
        Make("pickupbeep", 0.34f, t =>
        {
            int i = Mathf.Min(arp.Length - 1, (int)(t / 0.065f));
            return (Sq(t * arp[i]) * 0.4f + Tri(t * arp[i] * 2f) * 0.2f) * (1f - t / 0.34f);
        }, 0.5f);

        Make("popup", 0.2f, t => ((t < 0.07f) || (t > 0.1f && t < 0.17f) ? Sq(t * 1300f) : 0f) * 0.6f, 0.35f);

        float lp3 = 0f;
        Make("spit", 0.18f, t =>
        {
            lp3 += (N() - lp3) * 0.3f;
            return (lp3 * 0.7f + Sq(500f * t - 1200f * t * t) * 0.3f) * Env(t, 0.18f);
        }, 0.6f);

        float lp4 = 0f;
        Make("roar", 1.3f, t =>
        {
            lp4 += (N() - lp4) * 0.08f;
            float a = Mathf.Min(1f, t * 8f) * (1f - t / 1.3f);
            return (Saw(65f * t + Mathf.Sin(t * 22f) * 0.6f) * 0.6f + Saw(98f * t) * 0.3f + lp4 * 0.9f) * a;
        }, 0.6f);

        Make("portal", 0.9f, t => Si(300f * t + 555f * t * t) * (0.6f + 0.4f * Mathf.Sin(t * 45f)) * Mathf.Min(1f, t * 20f) * (1f - t / 0.9f), 0.5f);
        Make("click", 0.05f, t => Sq(t * 1500f) * Env(t, 0.05f), 0.3f);
        Make("glitch", 0.45f, t =>
        {
            int k = (int)(t / 0.03f);
            float f = 200f + Hash(k) * 1600f;
            return (Sq(t * f) * 0.5f + N() * 0.2f) * (1f - t / 0.45f);
        }, 0.45f);

        int[] bootN = { 72, 76, 79, 84 };
        float[] bootF = new float[4];
        for (int j = 0; j < 4; j++) bootF[j] = Mtof(bootN[j]);
        Make("boot", 1.6f, t =>
        {
            float v = 0f;
            for (int j = 0; j < 4; j++)
            {
                float tt = t - j * 0.15f;
                if (tt >= 0f) v += (Tri(tt * bootF[j]) * 0.5f + Si(tt * bootF[j] * 2f) * 0.2f) * Mathf.Exp(-tt * 2.5f);
            }
            return v * Mathf.Min(1f, (1.6f - t) * 4f);
        }, 0.4f);

        float lp5 = 0f;
        Make("trojan", 0.35f, t =>
        {
            lp5 += (N() - lp5) * 0.3f;
            return lp5 * Env(t, 0.12f) * 1.5f + Sq(200f * t - 200f * t * t) * 0.4f * Env(t, 0.35f);
        }, 0.5f);

        float lp6 = 0f;
        Make("bossdie", 2.2f, t =>
        {
            lp6 += (N() - lp6) * 0.05f;
            return (lp6 * 1.6f + Si(t * 50f) * 0.6f) * Mathf.Exp(-t * 1.8f) * Mathf.Min(1f, t * 30f);
        }, 0.8f);
    }

    static void BuildMusic()
    {
        Song("m_calm", 84f, new[] { 57, 62, 52, 57 }, new[] { true, true, false, true }, 4, false, 2f);
        Song("m_battle", 140f, new[] { 57, 53, 60, 55, 57, 53, 52, 52 }, new[] { true, false, false, false, true, false, false, false }, 4, true, 4f);
        Song("m_boss", 156f, new[] { 50, 50, 58, 57, 50, 50, 55, 57 }, new[] { true, true, false, false, true, true, true, false }, 4, true, 4f);
        Song("m_happy", 120f, new[] { 60, 65, 67, 60, 60, 65, 67, 67 }, new[] { false, false, false, false, false, false, false, false }, 4, true, 2f);
    }

    static void Song(string name, float bpm, int[] roots, bool[] minor, int beatsPerChord, bool drums, float arpRate)
    {
        float beat = 60f / bpm;
        int beats = roots.Length * beatsPerChord;
        int n = (int)(beats * beat * SR);
        var d = new float[n];
        float max = 0.0001f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)SR;
            float bp = t / beat;
            int b = (int)bp;
            float bf = bp - b;
            int ci = (b / beatsPerChord) % roots.Length;
            int r = roots[ci];
            int third = minor[ci] ? 3 : 4;

            float e8 = bp * 2f;
            int ei = (int)e8;
            float ef = e8 - ei;
            float bfreq = Mtof(r - 24 + ((ei & 1) == 1 ? 12 : 0));
            float v = Pu(t * bfreq, 0.5f) * (0.55f + 0.45f * Mathf.Exp(-ef * 4f)) * 0.28f;

            float ap = bp * arpRate;
            int ai = (int)ap;
            float af = ap - ai;
            int step = ai % 4;
            int an = r + 12 + (step == 0 ? 0 : (step == 1 ? third : (step == 2 ? 7 : 12)));
            v += Pu(t * Mtof(an), 0.25f) * Mathf.Exp(-af * 3.5f) * 0.14f;
            v += (Tri(t * Mtof(r)) + Tri(t * Mtof(r + third)) + Tri(t * Mtof(r + 7))) * 0.045f;

            if (drums)
            {
                int inBar = b % 4;
                float kt = bf * beat;
                if (inBar == 0 || inBar == 2) v += Si(50f * kt + 4f * (1f - Mathf.Exp(-30f * kt))) * Mathf.Exp(-kt * 9f) * 0.55f;
                else v += N() * Mathf.Exp(-kt * 16f) * 0.22f;
                float ht = ef * beat * 0.5f;
                v += N() * Mathf.Exp(-ht * 70f) * 0.07f;
            }
            d[i] = v;
            float av = Mathf.Abs(v);
            if (av > max) max = av;
        }
        float g = 0.9f / max;
        for (int i = 0; i < n; i++) d[i] *= g;
        var c = AudioClip.Create(name, n, 1, SR, false);
        c.SetData(d, 0);
        clips[name] = c;
    }
}
