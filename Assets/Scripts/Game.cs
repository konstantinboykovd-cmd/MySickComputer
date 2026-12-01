using System.Collections;
using UnityEngine;

// Entry point. Starts by itself in any scene when you press Play.
public class Game : MonoBehaviour
{
    public enum Mode { Menu, Cutscene, Play, Paused, Dead, End }
    public static Game I;
    public static readonly string[] Titles = { "USB-порт", "Оперативная память", "Жёсткий диск", "Процессор" };

    public Camera cam;
    public Light sun;
    public UIKit ui;
    public Mode mode = Mode.Menu;
    public bool skip;
    public int level;
    public Characters.RoomRig room;
    Transform world, sky;
    Material skyMat;
    bool transitioning, rollingCredits;

    public Transform World { get { return world; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (I != null) return;
        foreach (var c in FindObjectsOfType<Camera>()) Destroy(c.gameObject);
        foreach (var l in FindObjectsOfType<Light>()) Destroy(l.gameObject);
        new GameObject("Game").AddComponent<Game>();
    }

    void Awake()
    {
        I = this;
        Time.timeScale = 1f;
        QualitySettings.antiAliasing = 4;
        QualitySettings.shadowDistance = 70f;
        QualitySettings.pixelLightCount = 4;

        var cg = new GameObject("Camera");
        cg.tag = "MainCamera";
        cam = cg.AddComponent<Camera>();
        cg.AddComponent<AudioListener>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 400f;
        cam.clearFlags = CameraClearFlags.SolidColor;

        var sg = new GameObject("Sun");
        sun = sg.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.55f;
        sun.shadowBias = 0.05f;
        sun.shadowNormalBias = 0.4f;

        var skyShader = Shader.Find("Flashka/Sky");
        if (skyShader != null)
        {
            skyMat = new Material(skyShader);
            var s = Art.Ball(null, Vector3.zero, Vector3.one * 700f, skyMat);
            s.name = "Sky";
            var r = s.GetComponent<Renderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            sky = s.transform;
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        Sfx.Init(gameObject);
        ui = gameObject.AddComponent<UIKit>();
        ui.Build();
        world = new GameObject("World").transform;
    }

    void Start()
    {
        ShowMenu();
    }

    void OnDestroy()
    {
        if (I == this) I = null;
    }

    void LateUpdate()
    {
        if (sky != null) sky.position = cam.transform.position;
    }

    public void SetEnv(Color top, Color horizon, Color bottom, float fogDensity, Color sunCol, float sunInt, Vector3 sunEuler, Color ambient)
    {
        cam.backgroundColor = horizon;
        if (skyMat != null)
        {
            skyMat.SetColor("_Top", top);
            skyMat.SetColor("_Mid", horizon);
            skyMat.SetColor("_Bottom", bottom);
        }
        RenderSettings.fog = fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = horizon;
        RenderSettings.fogDensity = fogDensity;
        sun.color = sunCol;
        sun.intensity = sunInt;
        sun.transform.rotation = Quaternion.Euler(sunEuler);
        RenderSettings.ambientLight = ambient;
        Shader.SetGlobalColor("_ToonAmbient", ambient);
    }

    Transform NewWorld()
    {
        cam.transform.SetParent(null, true);
        Enemy.All.Clear();
        EnemyShot.All.Clear();
        Player.I = null;
        LevelRun.Current = null;
        if (world != null) Destroy(world.gameObject);
        world = new GameObject("World").transform;
        return world;
    }

    void LockCursor(bool on)
    {
        Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !on;
    }

    void Update()
    {
        if (mode == Mode.Cutscene || (mode == Mode.End && rollingCredits))
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)) skip = true;
        }
        else if (mode == Mode.Play)
        {
            if (Input.GetKeyDown(KeyCode.Escape) && !transitioning) { Pause(true); return; }
            if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) LockCursor(true);
            var p = Player.I;
            if (p != null)
            {
                ui.SetHealth(p.hp / p.maxHp);
                ui.SetWave(p.WaveReady);
            }
            var lr = LevelRun.Current;
            float prog = lr != null ? lr.Progress : 0f;
            ui.SetInfection(Mathf.Clamp(Mathf.RoundToInt(100f - 25f * level - 25f * prog), 0, 100));
            if (lr != null)
            {
                if (lr.bossLevel) ui.SetBar(lr.boss != null ? lr.boss.hp / lr.boss.maxHp : 0f, new Color(1f, 0.2f, 0.3f));
                else if (lr.Defending && lr.objective != null) ui.SetBar(lr.objective.hp / lr.objective.maxHp, new Color(0.35f, 1f, 0.6f));
                else ui.SetBar(-1f, Color.white);
                ui.ShowTimer(lr.Defending);
                if (lr.Defending) ui.SetTimer(lr.timer);
                ui.ShowPrompt(lr.PromptVisible);
            }
        }
        else if (mode == Mode.Paused)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Pause(false);
        }
    }

    // ---------- Menu ----------
    public void ShowMenu()
    {
        StopAllCoroutines();
        rollingCredits = false;
        Time.timeScale = 1f;
        transitioning = false;
        mode = Mode.Menu;
        ui.SetFade(0f, Color.black);
        var w = NewWorld();
        room = Characters.BuildRoom(w);
        room.comp.face.Set(Art.Face.Sick);
        room.comp.face.glitch = true;
        room.comp.cougher.auto = true;
        cam.fieldOfView = 45f;
        Sfx.Music("calm");
        ui.ShowMenu();
        LockCursor(false);
        StartCoroutine(MenuCam());
    }

    IEnumerator MenuCam()
    {
        float t = 0f;
        Vector3 look = new Vector3(-0.9f, 1.45f, 0f);
        while (mode == Mode.Menu)
        {
            t += Time.deltaTime;
            Vector3 pos = new Vector3(-0.9f + Mathf.Sin(t * 0.15f) * 0.8f, 2.1f + Mathf.Sin(t * 0.21f) * 0.12f, -3.6f);
            cam.transform.position = pos;
            cam.transform.rotation = Quaternion.LookRotation(look + new Vector3(Mathf.Sin(t * 0.15f) * 0.4f, 0f, 0f) - pos);
            yield return null;
        }
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Intro ----------
    public void StartGame()
    {
        if (mode != Mode.Menu) return;
        StopAllCoroutines();
        ui.HideAll();
        StartCoroutine(RunIntro());
    }

    IEnumerator RunIntro()
    {
        mode = Mode.Cutscene;
        skip = false;
        LockCursor(true);
        yield return ui.Fade(1f, 0.5f, Color.black);
        var w = NewWorld();
        room = Characters.BuildRoom(w);
        yield return StartCoroutine(Cutscenes.Intro(this, room));
        if (skip || ui.FadeAlpha < 0.99f) yield return ui.Fade(1f, 0.3f, Color.white);
        StartLevelNow(0);
        yield return ui.Fade(0f, 0.8f, Color.white);
    }

    // ---------- Levels ----------
    void StartLevelNow(int i)
    {
        level = i;
        Time.timeScale = 1f;
        skip = false;
        var w = NewWorld();
        var lr = Levels.Build(i, w);
        Player.Create(lr.playerStart, lr.playerYaw, cam, w);
        mode = Mode.Play;
        LockCursor(true);
        ui.ShowHUD(true);
        ui.ShowTitle(Titles[i], i < 3 ? "Серия " + (i + 1) : "Финальная серия");
        Sfx.Music(i == 3 ? "boss" : "battle");
        if (i == 0) StartCoroutine(ControlsTip());
    }

    IEnumerator ControlsTip()
    {
        yield return new WaitForSeconds(2.6f);
        if (mode == Mode.Play && level == 0) ui.ShowControls();
    }

    public void NextLevel()
    {
        if (transitioning || mode != Mode.Play) return;
        StartCoroutine(NextRoutine());
    }

    IEnumerator NextRoutine()
    {
        transitioning = true;
        if (Player.I != null) Player.I.controlsEnabled = false;
        yield return ui.Fade(1f, 0.6f, Color.white);
        StartLevelNow(Mathf.Min(level + 1, 3));
        transitioning = false;
        yield return ui.Fade(0f, 0.6f, Color.white);
    }

    public void Pause(bool on)
    {
        if (on && mode != Mode.Play) return;
        if (!on && mode != Mode.Paused) return;
        mode = on ? Mode.Paused : Mode.Play;
        Time.timeScale = on ? 0f : 1f;
        ui.ShowPause(on);
        LockCursor(!on);
    }

    // ---------- Death ----------
    public void OnPlayerDied()
    {
        if (mode != Mode.Play) return;
        mode = Mode.Dead;
        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        Sfx.Play("fail", 1f, 0f);
        Time.timeScale = 0.3f;
        yield return new WaitForSecondsRealtime(1.2f);
        Time.timeScale = 0f;
        Sfx.Play("birds", 0.7f, 0f);
        ui.ShowDeath();
        LockCursor(false);
    }

    public void Retry()
    {
        StartCoroutine(RetryRoutine());
    }

    IEnumerator RetryRoutine()
    {
        ui.HideAll();
        Time.timeScale = 1f;
        yield return ui.Fade(1f, 0.3f, Color.black);
        StartLevelNow(level);
        yield return ui.Fade(0f, 0.5f, Color.black);
    }

    // ---------- Ending ----------
    public void OnBossDefeated()
    {
        if (transitioning) return;
        StartCoroutine(RunOutro());
    }

    IEnumerator RunOutro()
    {
        transitioning = true;
        if (Player.I != null) Player.I.controlsEnabled = false;
        ui.SetBar(-1f, Color.white);
        yield return new WaitForSeconds(1.5f);
        yield return ui.Fade(1f, 0.8f, Color.white);
        ui.HideAll();
        mode = Mode.Cutscene;
        skip = false;
        var w = NewWorld();
        room = Characters.BuildRoom(w);
        yield return StartCoroutine(Cutscenes.Outro(this, room));
        skip = false;
        yield return ui.Fade(1f, 0.7f, Color.black);
        transitioning = false;
        mode = Mode.End;
        Sfx.Music("credits");
        StartCoroutine(Cutscenes.EndIdle(this, room));
        yield return ui.Fade(0f, 0.8f, Color.black);
        rollingCredits = true;
        yield return ui.RollCredits();
        rollingCredits = false;
        skip = false;
        ui.ShowEnd();
        LockCursor(false);
    }
}
