using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// All screens: menu, HUD (infection, health, timer, bar, E prompt), pause, death, ending, fades, pop-up ads.
public class UIKit : MonoBehaviour
{
    static readonly Color Panel = new Color(0.05f, 0.06f, 0.16f, 0.85f);
    static readonly Color Blue = new Color(0.2f, 0.55f, 1f);
    static readonly Color Green = new Color(0.35f, 1f, 0.5f);

    Font font, titleFont;
    Sprite round, circle;
    RectTransform root, ads;
    GameObject menu, hud, pause, death, end, barBg, timerBox, prompt, credits;
    RectTransform creditsContent, creditsBand;
    float creditsHeight;
    Material irisMat;
    float irisA;
    Sprite star, rings, vignette;
    RectTransform powLayer, controls;
    CanvasGroup titleGroup;
    Text titleSub;
    RectTransform ribbonRT;
    Image fade, dmg, healthImg, waveImg, barImg, timerBg;
    RectTransform healthFill, infFill, barFill, crosshair;
    Image[] crossParts;
    Text infText, title, hint, timerText;
    float dmgA, hitT;
    int fadeId, lastInf = -1, lastTimer = -1;
    Coroutine titleCo, hintCo;

    public void Build()
    {
        Font arial = Resources.GetBuiltinResource<Font>("Arial.ttf");
        font = Resources.Load<Font>("Fonts/CartoonFont");
        if (font == null) font = arial;
        titleFont = Resources.Load<Font>("Fonts/TitleFont");
        if (titleFont == null) titleFont = font;
        round = MakeRound(64, 22);
        circle = MakeRound(128, 64);
        star = MakeStar(256, 12);
        rings = MakeRings(512);
        vignette = MakeVignette(256);

        var cg = new GameObject("UI");
        var canvas = cg.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var sc = cg.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920f, 1080f);
        sc.matchWidthOrHeight = 0.5f;
        cg.AddComponent<GraphicRaycaster>();
        root = cg.GetComponent<RectTransform>();
        if (FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        BuildHud();
        ads = Rect("Ads", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        BuildMenu();
        BuildPanels();
        BuildCredits();
        fade = Img("Iris", root, Vector2.zero, Vector2.one, Color.black, Vector2.zero, Vector2.zero, null);
        fade.raycastTarget = false;
        var irisShader = Shader.Find("Flashka/Iris");
        if (irisShader != null)
        {
            irisMat = new Material(irisShader);
            fade.material = irisMat;
        }
        ApplyIris(0f);
        HideAll();
    }

    // ---------- helpers ----------
    static Sprite MakeRound(int size, int rad)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Bilinear;
        var px = new Color32[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, rad, size - rad);
                float cy = Mathf.Clamp(y + 0.5f, rad, size - rad);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                float a = Mathf.Clamp01(rad - d + 0.5f);
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        t.SetPixels32(px);
        t.Apply();
        return Sprite.Create(t, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(rad, rad, rad, rad));
    }

    static Sprite MakeStar(int size, int points)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        var px = new Color32[size * size];
        float h = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - h, dy = y + 0.5f - h;
                float r = Mathf.Sqrt(dx * dx + dy * dy) / h;
                float a = Mathf.Atan2(dy, dx);
                float k = Mathf.Abs(Mathf.Repeat(a * points / (2f * Mathf.PI), 1f) - 0.5f) * 2f;
                float edge = Mathf.Lerp(0.62f, 0.98f, k);
                float al = Mathf.Clamp01((edge - r) * h * 0.5f);
                px[y * size + x] = new Color32(255, 255, 255, (byte)(al * 255f));
            }
        t.SetPixels32(px);
        t.Apply();
        return Sprite.Create(t, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    // Classic cartoon "end card" concentric rings.
    static Sprite MakeRings(int size)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        var px = new Color32[size * size];
        Color32[] cols = { new Color32(255, 90, 90, 255), new Color32(255, 170, 60, 255), new Color32(255, 225, 90, 255), new Color32(120, 220, 255, 255), new Color32(110, 120, 255, 255) };
        float h = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - h, dy = y + 0.5f - h;
                float r = Mathf.Sqrt(dx * dx + dy * dy) / h;
                int band = Mathf.FloorToInt(r * 9f);
                Color32 c = cols[band % cols.Length];
                if (r > 1f) c.a = 0;
                px[y * size + x] = c;
            }
        t.SetPixels32(px);
        t.Apply();
        return Sprite.Create(t, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    static Sprite MakeVignette(int size)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        var px = new Color32[size * size];
        float h = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - h) / h, dy = (y + 0.5f - h) / h;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((r - 0.45f) / 0.9f));
                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        t.SetPixels32(px);
        t.Apply();
        return Sprite.Create(t, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    RectTransform Rect(string name, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size)
    {
        var g = new GameObject(name, typeof(RectTransform));
        var r = g.GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = aMin;
        r.anchorMax = aMax;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        return r;
    }

    Image Img(string name, Transform parent, Vector2 aMin, Vector2 aMax, Color c, Vector2 pos, Vector2 size, Sprite sp)
    {
        var r = Rect(name, parent, aMin, aMax, pos, size);
        var i = r.gameObject.AddComponent<Image>();
        i.color = c;
        if (sp != null) { i.sprite = sp; i.type = Image.Type.Sliced; }
        return i;
    }

    Text Txt(Transform parent, string s, int size, Color c, TextAnchor a, Vector2 anchor, Vector2 pos, Vector2 box, bool isTitle = false)
    {
        var r = Rect("Text", parent, anchor, anchor, pos, box);
        var t = r.gameObject.AddComponent<Text>();
        t.font = isTitle ? titleFont : font;
        t.text = s;
        t.fontSize = size;
        t.color = c;
        t.alignment = a;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.supportRichText = true;
        return t;
    }

    Text Fill(Transform parent, string s, int size, Color c, bool isTitle = false)
    {
        var t = Txt(parent, s, size, c, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, isTitle);
        t.rectTransform.anchorMin = Vector2.zero;
        t.rectTransform.anchorMax = Vector2.one;
        return t;
    }

    static void Outlined(Graphic g, float d)
    {
        var o = g.gameObject.AddComponent<SolidOutline>();
        o.color = new Color(0.05f, 0.03f, 0.12f, 1f);
        o.size = d * 1.4f;
    }

    Button Btn(Transform parent, string label, Vector2 anchor, Vector2 pos, float w, Color col, UnityAction act, float h = 90f, int textSize = 40)
    {
        var img = Img("Button", parent, anchor, anchor, col, pos, new Vector2(w, h), round);
        var bo = img.gameObject.AddComponent<SolidOutline>();
        bo.color = new Color(0.08f, 0.05f, 0.18f, 1f);
        bo.size = 5f;
        var b = img.gameObject.AddComponent<Button>();
        var cb = b.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f);
        cb.selectedColor = Color.white;
        cb.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        cb.fadeDuration = 0.08f;
        b.colors = cb;
        b.targetGraphic = img;
        b.onClick.AddListener(() => { Sfx.Play("click", 0.6f, 0f); act(); });
        var sh = img.gameObject.AddComponent<Shadow>();
        sh.effectColor = new Color(0.05f, 0.02f, 0.15f, 0.85f);
        sh.effectDistance = new Vector2(0f, -10f);
        var t = Fill(img.transform, label, textSize, Color.white, true);
        Outlined(t, 2f);
        img.gameObject.AddComponent<ButtonHover>();
        return b;
    }

    RectTransform Bar(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color fill, out Image fillImg, out GameObject bg)
    {
        var back = Img("Bar", parent, anchor, anchor, Panel, pos, size, round);
        bg = back.gameObject;
        var area = Rect("Area", back.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        area.offsetMin = new Vector2(6f, 6f);
        area.offsetMax = new Vector2(-6f, -6f);
        fillImg = Img("Fill", area, Vector2.zero, Vector2.one, fill, Vector2.zero, Vector2.zero, round);
        return fillImg.rectTransform;
    }

    // ---------- build ----------
    void BuildHud()
    {
        hud = Rect("HUD", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        var h = hud.transform;
        dmg = Img("Damage", h, Vector2.zero, Vector2.one, new Color(1f, 0.1f, 0.2f, 0f), Vector2.zero, Vector2.zero, null);
        dmg.raycastTarget = false;

        crosshair = Rect("Cross", h, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(40f, 40f));
        crossParts = new Image[5];
        crossParts[0] = Img("Dot", crosshair, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white, Vector2.zero, new Vector2(8f, 8f), circle);
        crossParts[0].type = Image.Type.Simple;
        Vector2[] tp = { new Vector2(0f, 16f), new Vector2(0f, -16f), new Vector2(16f, 0f), new Vector2(-16f, 0f) };
        for (int i = 0; i < 4; i++)
        {
            Vector2 sz = i < 2 ? new Vector2(4f, 12f) : new Vector2(12f, 4f);
            crossParts[i + 1] = Img("Tick", crosshair, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white, tp[i], sz, null);
        }
        foreach (var p in crossParts) { p.raycastTarget = false; Outlined(p, 1.5f); }

        GameObject tmp;
        healthFill = Bar(h, new Vector2(0f, 0f), new Vector2(210f, 70f), new Vector2(320f, 60f), Green, out healthImg, out tmp);
        Img("Nub", tmp.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Panel, new Vector2(10f, 0f), new Vector2(16f, 28f), null);
        var hp = Fill(tmp.transform, "+", 44, new Color(1f, 1f, 1f, 0.9f));
        hp.alignment = TextAnchor.MiddleLeft;
        hp.rectTransform.offsetMin = new Vector2(16f, 0f);
        Outlined(hp, 2f);

        Image infImg;
        infFill = Bar(h, new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(640f, 52f), new Color(0.85f, 0.25f, 0.8f), out infImg, out tmp);
        infText = Fill(tmp.transform, "Заражение 100%", 30, Color.white);
        Outlined(infText, 2f);

        barFill = Bar(h, new Vector2(0.5f, 1f), new Vector2(0f, -106f), new Vector2(820f, 30f), new Color(1f, 0.2f, 0.3f), out barImg, out barBg);

        timerBg = Img("Timer", h, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Panel, new Vector2(0f, -180f), new Vector2(190f, 96f), round);
        timerBox = timerBg.gameObject;
        timerText = Fill(timerBox.transform, "30", 70, Color.white, true);
        Outlined(timerText, 3f);

        var pr = Img("Prompt", h, new Vector2(0.5f, 0.32f), new Vector2(0.5f, 0.32f), Color.white, Vector2.zero, new Vector2(110f, 110f), round);
        prompt = pr.gameObject;
        var sh = pr.gameObject.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0.1f, 0.5f);
        sh.effectDistance = new Vector2(0f, -8f);
        Fill(pr.transform, "E", 72, new Color(0.15f, 0.2f, 0.45f), true);

        var wbg = Img("Wave", h, new Vector2(1f, 0f), new Vector2(1f, 0f), Panel, new Vector2(-110f, 110f), new Vector2(120f, 120f), circle);
        wbg.type = Image.Type.Simple;
        waveImg = Img("WaveFill", wbg.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(0.3f, 1f, 0.9f), Vector2.zero, new Vector2(100f, 100f), circle);
        waveImg.type = Image.Type.Filled;
        waveImg.fillMethod = Image.FillMethod.Radial360;
        waveImg.fillOrigin = (int)Image.Origin360.Top;
        waveImg.fillClockwise = true;
        var ring = Img("WaveCore", wbg.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Panel, Vector2.zero, new Vector2(62f, 62f), circle);
        ring.type = Image.Type.Simple;

        var tg = Rect("EpisodeCard", h, new Vector2(0.5f, 0.68f), new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(1000f, 220f));
        titleGroup = tg.gameObject.AddComponent<CanvasGroup>();
        titleGroup.alpha = 0f;
        titleGroup.blocksRaycasts = false;
        var ribbon = Img("Ribbon", tg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(1f, 0.82f, 0.3f), new Vector2(0f, 100f), new Vector2(330f, 66f), round);
        ribbonRT = ribbon.rectTransform;
        ribbon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 3f);
        var ro = ribbon.gameObject.AddComponent<SolidOutline>();
        ro.size = 5f;
        titleSub = Fill(ribbon.transform, "Серия 1", 36, new Color(0.2f, 0.1f, 0.3f), true);
        title = Txt(tg, "", 10, Color.clear, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(1400f, 140f), true);
        powLayer = Rect("Pows", h, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        BuildControls(h);
        hint = Txt(h, "", 40, Color.white, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.2f), Vector2.zero, new Vector2(1400f, 60f));
        Outlined(hint, 2f);
    }

    void BuildMenu()
    {
        menu = Rect("Menu", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        var m = menu.transform;
        var vig = Img("Vignette", m, Vector2.zero, Vector2.one, new Color(0.03f, 0.02f, 0.1f, 0.75f), Vector2.zero, Vector2.zero, null);
        vig.sprite = vignette;
        vig.type = Image.Type.Simple;
        vig.raycastTarget = false;

        BuildCartoonTitle(m);

        // Chunky cartoon buttons, bottom-left
        var play = Btn(m, "Играть", new Vector2(0f, 0f), new Vector2(330f, 250f), 460f, new Color(0.3f, 0.78f, 0.45f), () => Game.I.StartGame(), 120f, 62);
        play.transform.localRotation = Quaternion.Euler(0f, 0f, 2f);
        var quit = Btn(m, "Выход", new Vector2(0f, 0f), new Vector2(290f, 110f), 360f, new Color(0.95f, 0.45f, 0.55f), () => Game.I.Quit(), 92f, 46);
        quit.transform.localRotation = Quaternion.Euler(0f, 0f, -2f);
    }

    static readonly Color TitleYellow = new Color(1f, 0.92f, 0.22f);
    static readonly Color Ink = new Color(0.08f, 0.04f, 0.14f, 1f);

    // Hand-lettered bouncy title: every letter on its own, tilted and wobbling.
    void BuildCartoonTitle(Transform m)
    {
        var tb = Rect("TitleBlock", m, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -30f), new Vector2(1000f, 620f));
        tb.pivot = new Vector2(0f, 1f);
        TitleWord(tb, "Мой", 86, new Vector2(30f, -10f), -8f);
        TitleWord(tb, "болеющий", 104, new Vector2(80f, -100f), -3f);
        TitleWord(tb, "КОМПЬ", 156, new Vector2(0f, -215f), -5f);
        TitleWord(tb, "ЮТЕР", 156, new Vector2(170f, -380f), -2f);
        var tag = Txt(tb, "4 серии!", 48, Color.white, TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(110f, -585f), new Vector2(500f, 70f), true);
        tag.rectTransform.pivot = new Vector2(0f, 0.5f);
        tag.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 4f);
        Outlined(tag, 5f);
        tag.gameObject.AddComponent<UIWobble>();
    }

    void TitleWord(RectTransform parent, string word, int size, Vector2 pos, float rot)
    {
        var w = CartoonWord(parent, word, size, TitleYellow, false);
        w.anchorMin = w.anchorMax = new Vector2(0f, 1f);
        w.pivot = new Vector2(0f, 1f);
        w.anchoredPosition = pos;
        w.localRotation = Quaternion.Euler(0f, 0f, rot);
    }

    // Bouncy hand-lettered word: every letter separate, tilted, outlined, wobbling.
    // center = letters are laid out around the middle of the returned rect.
    RectTransform CartoonWord(Transform parent, string word, int size, Color fill, bool center)
    {
        var w = Rect("CartoonWord", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, size));
        titleFont.RequestCharactersInTexture(word, size);
        var adv = new float[word.Length];
        float total = 0f;
        for (int i = 0; i < word.Length; i++)
        {
            CharacterInfo ci;
            adv[i] = titleFont.GetCharacterInfo(word[i], out ci, size) && ci.advance > 0 ? ci.advance : size * 0.45f;
            total += adv[i] * 0.96f;
        }
        w.sizeDelta = new Vector2(total, size);
        float x = center ? -total * 0.5f : 0f;
        float yc = center ? 0f : -size * 0.5f;
        var anchor = center ? new Vector2(0.5f, 0.5f) : new Vector2(0f, 1f);
        float seed = Random.value * 10f;
        for (int i = 0; i < word.Length; i++)
        {
            char ch = word[i];
            Vector2 c = new Vector2(x + adv[i] * 0.5f, yc);
            x += adv[i] * 0.96f;
            if (ch == ' ') continue;
            var t = Txt(w, ch.ToString(), size, fill, TextAnchor.MiddleCenter, anchor, c, new Vector2(size * 1.6f, size * 1.6f), true);
            var so = t.gameObject.AddComponent<SolidOutline>();
            so.color = Ink;
            so.size = Mathf.Max(4f, size * 0.055f);
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0.3f, 0.1f, 0.4f, 0.9f);
            sh.effectDistance = new Vector2(size * 0.03f, -size * 0.07f);
            t.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-9f, 9f));
            t.rectTransform.localScale = Vector3.one * Random.Range(0.92f, 1.1f);
            var lw = t.gameObject.AddComponent<LetterWobble>();
            lw.phase = i * 0.55f + seed;
            lw.amp = size * 0.05f;
        }
        return w;
    }

    void ClearChildren(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
    }

    Image Part(Transform parent, Vector2 pos, Vector2 size, Color c, Sprite sp, float outline, float rot = 0f)
    {
        var i = Img("Part", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), c, pos, size, sp);
        if (sp == circle) i.type = Image.Type.Simple;
        else if (sp == round) i.pixelsPerUnitMultiplier = 3f;
        i.raycastTarget = false;
        if (rot != 0f) i.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rot);
        if (outline > 0f)
        {
            var o = i.gameObject.AddComponent<SolidOutline>();
            o.color = Ink;
            o.size = outline;
        }
        return i;
    }

    GameObject MakePanel(string name, string head, Color headCol, float yAnchor)
    {
        var g = Rect(name, root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        var dim = Img("Dim", g.transform, Vector2.zero, Vector2.one, new Color(0f, 0f, 0.05f, 0.45f), Vector2.zero, Vector2.zero, null);
        dim.raycastTarget = true;
        var p = Img("Panel", g.transform, new Vector2(0.5f, yAnchor), new Vector2(0.5f, yAnchor), Panel, Vector2.zero, new Vector2(700f, 410f), round);
        var hw = CartoonWord(p.transform, head, 70, headCol, true);
        hw.anchorMin = hw.anchorMax = new Vector2(0.5f, 1f);
        hw.anchoredPosition = new Vector2(0f, -85f);
        hw.localRotation = Quaternion.Euler(0f, 0f, -3f);
        return g;
    }

    void BuildPanels()
    {
        pause = MakePanel("Pause", "Антракт!", TitleYellow, 0.5f);
        var pp = pause.transform.Find("Panel");
        Btn(pp, "Продолжить", new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), 430f, Blue, () => Game.I.Pause(false));
        Btn(pp, "В меню", new Vector2(0.5f, 0.5f), new Vector2(0f, -118f), 430f, new Color(0.45f, 0.45f, 0.6f), () => Game.I.ShowMenu());

        death = MakePanel("Death", "Ой-ой-ой!", new Color(1f, 0.45f, 0.6f), 0.5f);
        var dp = death.transform.Find("Panel");
        Btn(dp, "Ещё раз", new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), 430f, Blue, () => Game.I.Retry());
        Btn(dp, "В меню", new Vector2(0.5f, 0.5f), new Vector2(0f, -118f), 430f, new Color(0.45f, 0.45f, 0.6f), () => Game.I.ShowMenu());

        end = Rect("End", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        var bg = Img("Black", end.transform, Vector2.zero, Vector2.one, new Color(0.05f, 0.03f, 0.1f, 1f), Vector2.zero, Vector2.zero, null);
        bg.raycastTarget = true;
        var rg = Img("Rings", end.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white, new Vector2(0f, 40f), new Vector2(1500f, 1500f), null);
        rg.sprite = rings;
        rg.type = Image.Type.Simple;
        rg.raycastTarget = false;
        rg.gameObject.AddComponent<UIWobble>().spin = 6f;
        var e1 = CartoonWord(end.transform, "Вот и всё,", 120, TitleYellow, true);
        e1.anchoredPosition = new Vector2(-40f, 190f);
        e1.localRotation = Quaternion.Euler(0f, 0f, -5f);
        var e2 = CartoonWord(end.transform, "ребята!", 150, TitleYellow, true);
        e2.anchoredPosition = new Vector2(60f, 30f);
        e2.localRotation = Quaternion.Euler(0f, 0f, -2f);
        Btn(end.transform, "В меню", new Vector2(0.5f, 0.5f), new Vector2(0f, -200f), 420f, new Color(0.3f, 0.78f, 0.45f), () => Game.I.ShowMenu(), 110f, 56);
    }

    // ---------- API ----------
    public void HideAll()
    {
        menu.SetActive(false); hud.SetActive(false); pause.SetActive(false);
        death.SetActive(false); end.SetActive(false); credits.SetActive(false);
        ClearAds();
    }

    public void ShowMenu() { HideAll(); menu.SetActive(true); }

    public void ShowHUD(bool on)
    {
        HideAll();
        hud.SetActive(on);
        title.text = "";
        hint.text = "";
        dmgA = 0f;
        lastInf = -1;
        SetBar(-1f, Color.red);
        ShowTimer(false);
        ShowPrompt(false);
    }

    public void ShowPause(bool on) { pause.SetActive(on); }
    public void ShowDeath() { ClearAds(); death.SetActive(true); }
    public void ShowEnd() { HideAll(); end.SetActive(true); }
    public void ShowSkip(bool on) { }

    public void SetHealth(float v)
    {
        v = Mathf.Clamp01(v);
        healthFill.anchorMax = new Vector2(Mathf.Max(0.04f, v), 1f);
        healthImg.color = Color.Lerp(new Color(1f, 0.3f, 0.3f), Green, v);
    }

    public void SetInfection(int p)
    {
        infFill.anchorMax = new Vector2(Mathf.Max(0.03f, p / 100f), 1f);
        if (p != lastInf) { lastInf = p; infText.text = "Заражение " + p + "%"; }
    }

    public void SetWave(float v)
    {
        waveImg.fillAmount = v;
        waveImg.color = v >= 1f ? new Color(0.3f, 1f, 0.9f) : new Color(0.2f, 0.5f, 0.6f);
    }

    public void SetBar(float v, Color c)
    {
        bool on = v >= 0f;
        if (barBg.activeSelf != on) barBg.SetActive(on);
        if (!on) return;
        barFill.anchorMax = new Vector2(Mathf.Max(0.03f, Mathf.Clamp01(v)), 1f);
        barImg.color = c;
    }

    public void ShowTimer(bool on)
    {
        if (timerBox.activeSelf != on) timerBox.SetActive(on);
        if (!on) lastTimer = -1;
    }

    public void SetTimer(float t)
    {
        int s = Mathf.Max(0, Mathf.CeilToInt(t));
        if (s != lastTimer)
        {
            lastTimer = s;
            timerText.text = s.ToString();
            timerText.color = s <= 5 ? new Color(1f, 0.45f, 0.5f) : Color.white;
            timerBox.transform.localScale = Vector3.one * 1.18f;
        }
        timerBox.transform.localScale = Vector3.Lerp(timerBox.transform.localScale, Vector3.one, 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime));
    }

    public void ShowPrompt(bool on)
    {
        if (prompt.activeSelf != on) prompt.SetActive(on);
        if (on) prompt.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * 6f) * 0.06f);
    }

    public void DamageFlash() { dmgA = 0.45f; }
    public void HitMarker() { hitT = 0.1f; }

    public void ShowTitle(string s, string sub)
    {
        if (titleCo != null) StopCoroutine(titleCo);
        titleCo = StartCoroutine(EpisodeCard(s, sub));
    }

    IEnumerator EpisodeCard(string s, string sub)
    {
        ClearChildren(title.transform);
        var cw = CartoonWord(title.transform, s, 96, TitleYellow, true);
        cw.localRotation = Quaternion.Euler(0f, 0f, -3f);
        titleSub.text = sub;
        ribbonRT.sizeDelta = new Vector2(titleSub.preferredWidth + 70f, ribbonRT.sizeDelta.y);
        var tr = titleGroup.transform;
        const float d = 3f;
        for (float e = 0f; e < d; e += Time.unscaledDeltaTime)
        {
            titleGroup.alpha = Mathf.Clamp01(Mathf.Min(e * 5f, (d - e) * 2.5f));
            float s0 = e < 0.3f ? Ease.OutBack(e / 0.3f) : 1f;
            tr.localScale = Vector3.one * s0;
            tr.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(e * 3f) * 1.5f);
            yield return null;
        }
        titleGroup.alpha = 0f;
    }

    // ---------- Quick cartoon controls tip (first location) ----------
    void BuildControls(Transform h)
    {
        controls = Rect("Controls", h, new Vector2(0.5f, 0.2f), new Vector2(0.5f, 0.2f), Vector2.zero, new Vector2(1500f, 260f));
        string[][] keys =
        {
            new[] { "W", "A", "S", "D" }, new[] { "ЛКМ" }, new[] { "ПКМ" }, new[] { "Пробел" }, new[] { "E" }
        };
        string[] caps = { "бегать", "пиу-пиу!", "ВЖУХ!", "прыг-скок", "чинить" };
        Color[] cols = { new Color(0.55f, 0.85f, 1f), new Color(0.6f, 1f, 0.65f), new Color(0.5f, 1f, 0.95f), new Color(1f, 0.75f, 0.5f), new Color(1f, 0.6f, 0.8f) };
        for (int i = 0; i < caps.Length; i++)
        {
            float x = -600f + i * 300f;
            var card = Img("Card", controls, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white, new Vector2(x, 0f), new Vector2(270f, 220f), round);
            card.raycastTarget = false;
            card.rectTransform.localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? -1f : 1f) * Random.Range(2f, 5f));
            var co = card.gameObject.AddComponent<SolidOutline>();
            co.color = Ink;
            co.size = 5f;
            var sh = card.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0.05f, 0.02f, 0.15f, 0.6f);
            sh.effectDistance = new Vector2(0f, -10f);
            string[] k = keys[i];
            float kw = k.Length > 1 ? 54f : (k[0].Length > 2 ? 190f : (k[0].Length > 1 ? 130f : 80f));
            for (int j = 0; j < k.Length; j++)
            {
                Vector2 kp = k.Length == 4 ? (j == 0 ? new Vector2(0f, 64f) : new Vector2(-60f + (j - 1) * 60f, 6f)) : new Vector2(0f, 36f);
                var key = Img("Key", card.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), cols[i], kp, new Vector2(kw, k.Length == 4 ? 54f : 80f), round);
                key.pixelsPerUnitMultiplier = 2f;
                key.raycastTarget = false;
                var ko = key.gameObject.AddComponent<SolidOutline>();
                ko.color = Ink;
                ko.size = 4f;
                var ksh = key.gameObject.AddComponent<Shadow>();
                ksh.effectColor = Ink;
                ksh.effectDistance = new Vector2(0f, -6f);
                Fill(key.transform, k[j], k.Length == 4 ? 30 : 38, Ink, true);
            }
            var cap = Txt(card.transform, caps[i], 40, Color.white, TextAnchor.MiddleCenter, new Vector2(0.5f, 0f), new Vector2(0f, 42f), new Vector2(260f, 60f), true);
            Outlined(cap, 4f);
        }
        controls.gameObject.SetActive(false);
    }

    public void ShowControls() { StartCoroutine(ControlsR()); }

    IEnumerator ControlsR()
    {
        controls.gameObject.SetActive(true);
        int n = controls.childCount;
        var cards = new RectTransform[n];
        for (int i = 0; i < n; i++) { cards[i] = (RectTransform)controls.GetChild(i); cards[i].localScale = Vector3.zero; }
        Sfx.Play("pop", 0.6f, 0f);
        const float stay = 6.5f;
        for (float e = 0f; e < stay + 1f; e += Time.unscaledDeltaTime)
        {
            if (!hud.activeInHierarchy) break;
            for (int i = 0; i < n; i++)
            {
                float t0 = i * 0.12f;
                float tin = Mathf.Clamp01((e - t0) / 0.35f);
                float tout = Mathf.Clamp01((e - stay - i * 0.08f) / 0.25f);
                float s = Ease.OutBack(tin) * (1f - tout * tout);
                cards[i].localScale = Vector3.one * Mathf.Max(0f, s);
                Vector2 ap = cards[i].anchoredPosition;
                ap.y = Mathf.Sin(Time.unscaledTime * 3f + i) * 6f;
                cards[i].anchoredPosition = ap;
            }
            yield return null;
        }
        controls.gameObject.SetActive(false);
    }

    // ---------- Comic "POW!" bursts ----------
    public void Pow(Vector3 world, string text, Color col, float size = 60f)
    {
        if (powLayer == null || !hud.activeInHierarchy || Game.I == null) return;
        Vector3 sp = Game.I.cam.WorldToScreenPoint(world);
        if (sp.z < 0.5f) return;
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(powLayer, sp, null, out local)) return;
        StartCoroutine(PowR(local, text, col, size));
    }

    IEnumerator PowR(Vector2 pos, string text, Color col, float size)
    {
        var g = Rect("Pow", powLayer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(size * 4f, size * 2.6f));
        var cg = g.gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        var burst = Img("Burst", g, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), col, Vector2.zero, new Vector2(size * 3.4f, size * 2.4f), null);
        burst.sprite = star;
        burst.type = Image.Type.Simple;
        burst.raycastTarget = false;
        var bo = burst.gameObject.AddComponent<SolidOutline>();
        bo.size = 4f;
        var t = Fill(g, text, Mathf.RoundToInt(size), Color.white, true);
        Outlined(t, 3.5f);
        g.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-15f, 15f));
        for (float e = 0f; e < 0.75f; e += Time.unscaledDeltaTime)
        {
            if (g == null) yield break;
            float s = e < 0.12f ? Ease.OutBack(e / 0.12f) * 1.15f : 1f;
            g.localScale = Vector3.one * s;
            g.anchoredPosition = pos + Vector2.up * e * 60f;
            cg.alpha = e > 0.5f ? 1f - (e - 0.5f) / 0.25f : 1f;
            yield return null;
        }
        if (g != null) Destroy(g.gameObject);
    }

    public void ShowHint(string s, float d)
    {
        if (hintCo != null) StopCoroutine(hintCo);
        hintCo = StartCoroutine(TextFade(hint, s, d));
    }

    public static readonly string[] KillWords = { "БАМ!", "ПУФ!", "БАЦ!", "ХРЯСЬ!", "ДЗЫНЬ!", "ПЛЮХ!", "БУМ!", "ХЛОП!", "ШМЯК!" };

    IEnumerator TextFade(Text t, string s, float d)
    {
        t.text = s;
        for (float e = 0f; e < d; e += Time.unscaledDeltaTime)
        {
            float a = Mathf.Clamp01(Mathf.Min(e * 4f, (d - e) * 2f));
            t.color = new Color(1f, 1f, 1f, a);
            t.transform.localScale = Vector3.one * (1f + Mathf.Max(0f, 0.25f - e) * 0.8f);
            yield return null;
        }
        t.text = "";
    }

    void Update()
    {
        if (dmg == null) return;
        dmgA = Mathf.MoveTowards(dmgA, 0f, Time.unscaledDeltaTime * 1.2f);
        dmg.color = new Color(1f, 0.1f, 0.2f, dmgA);
        hitT -= Time.unscaledDeltaTime;
        bool hit = hitT > 0f;
        foreach (var p in crossParts) p.color = hit ? new Color(1f, 0.45f, 0.45f) : Color.white;
        crosshair.localScale = Vector3.one * (hit ? 1.35f : 1f);
    }

    // ---------- Iris ("spotlight") transitions. 1 = closed (black), 0 = open ----------
    public float FadeAlpha { get { return irisA; } }

    void ApplyIris(float a)
    {
        irisA = Mathf.Clamp01(a);
        if (irisMat != null)
        {
            irisMat.SetFloat("_Radius", (1f - irisA) * 1.15f);
            fade.color = Color.black;
        }
        else fade.color = new Color(0f, 0f, 0f, irisA);
        fade.enabled = irisA > 0.001f;
    }

    public void SetFade(float a, Color c)
    {
        fadeId++;
        ApplyIris(a);
    }

    public IEnumerator Fade(float to, float dur, Color col)
    {
        int id = ++fadeId;
        float from = irisA;
        bool closing = to > from + 0.01f;
        if (closing) Sfx.Play("iris", 0.7f, 0.05f);
        for (float e = 0f; e < dur; e += Time.unscaledDeltaTime)
        {
            if (id != fadeId) yield break;
            float u = e / dur;
            float k = closing ? u * u : 1f - (1f - u) * (1f - u);
            ApplyIris(Mathf.Lerp(from, to, k));
            yield return null;
        }
        if (id == fadeId) ApplyIris(to);
    }

    // ---------- Credits ----------
    void BuildCredits()
    {
        credits = Rect("Credits", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        var band = Img("Band", credits.transform, Vector2.zero, Vector2.one, Color.black, Vector2.zero, Vector2.zero, null);
        band.raycastTarget = false;
        band.gameObject.AddComponent<RectMask2D>();
        creditsBand = band.rectTransform;
        creditsContent = Rect("Content", band.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(1700f, 10f));
        creditsContent.pivot = new Vector2(0.5f, 1f);
        Color g = Green, w = Color.white, p = new Color(1f, 0.55f, 0.75f);
        Color yy = new Color(1f, 0.92f, 0.22f);
        object[] lines =
        {
            "Мой болеющий\nкомпьютер", 120, w, true,
            "", 80, w, false,
            "Над этой игрой трудились", 46, yy, false,
            "", 30, w, false,
            "Главная роль", 40, g, false,
            "Флешка", 64, w, true,
            "Дублёр Флешки в опасных сценах", 40, g, false,
            "Другая флешка (поменьше)", 56, w, false,
            "Дублёр дублёра", 40, g, false,
            "Флешка из ящика стола", 56, w, false,
            "Компьютер", 40, g, false,
            "Компьютер (играл сам себя)", 56, w, false,
            "Кашель компьютера", 40, g, false,
            "записан вживую, без дублей", 56, w, false,
            "Синий экран", 40, g, false,
            "сыграл драматическую роль", 56, w, false,
            "Голос загрузки", 40, g, false,
            "«Тынь-дынь»", 64, w, true,
            "Мышка", 40, g, false,
            "лежала рядом и всё видела", 56, w, false,
            "Клавиатура", 40, g, false,
            "не нажималась", 64, w, true,
            "Лампа", 40, g, false,
            "светила", 64, w, true,
            "Кружка", 40, g, false,
            "стояла", 64, w, true,
            "Карандаши", 40, g, false,
            "скучали", 64, w, true,
            "", 60, w, false,
            "Злодеи", 90, w, true,
            "Жуки-баги", 40, p, false,
            "1 024 жука (по головам не считали)", 58, w, false,
            "Жук в тёмных очках", 40, p, false,
            "в роли самого себя", 58, w, false,
            "Толстый жук", 40, p, false,
            "просил не указывать вес", 58, w, false,
            "Жук-малыш", 40, p, false,
            "старался изо всех сил", 58, w, false,
            "Колючий жук", 40, p, false,
            "обнимашки не предлагать", 58, w, false,
            "Жук-прыгун", 40, p, false,
            "прыгал без страховки", 58, w, false,
            "Тренер жуков по прыжкам", 40, p, false,
            "Пружинка", 58, w, false,
            "Трояны", 40, p, false,
            "любезно предоставлены Древней Грецией", 58, w, false,
            "Колёса для троянов", 40, p, false,
            "украдены у тележки из супермаркета", 58, w, false,
            "Спам-конверты", 40, p, false,
            "пришли сами. Без приглашения", 58, w, false,
            "Почтальон спама", 40, p, false,
            "уволен", 58, w, false,
            "Поп-апы", 40, p, false,
            "закрыть их так никто и не смог", 58, w, false,
            "Крестик на поп-апах", 40, p, false,
            "декоративный", 58, w, false,
            "Глюк", 40, p, false,
            "был, есть и, возможно, ещё будет", 58, w, false,
            "Вирус-бомба", 40, p, false,
            "взорвался строго по сценарию", 58, w, false,
            "Червь", 40, p, false,
            "длинный. Очень длинный", 58, w, false,
            "Хвост червя", 40, p, false,
            "прибыл на 3 секунды позже головы", 58, w, false,
            "Мега-Вирус", 40, p, false,
            "злодей года (по версии самого себя)", 58, w, false,
            "Корона Мега-Вируса", 40, p, false,
            "картон, покрашенный жёлтым", 58, w, false,
            "", 60, w, false,
            "Съёмочная группа", 90, w, true,
            "Главный по пикселям", 40, g, false,
            "Пиксель Пикселевич", 58, w, false,
            "Помощник главного по пикселям", 40, g, false,
            "Пиксель поменьше", 58, w, false,
            "Отдел квадратиков", 40, g, false,
            "трудился над квадратиками", 58, w, false,
            "Отдел кружочков", 40, g, false,
            "круглосуточно", 58, w, false,
            "Отдел треугольников", 40, g, false,
            "в отпуске", 58, w, false,
            "Оператор камеры", 40, g, false,
            "камера (сама)", 58, w, false,
            "Режиссёр тряски экрана", 40, g, false,
            "Землетрясение Петрович", 58, w, false,
            "Монтажёр", 40, g, false,
            "Ножницы", 58, w, false,
            "Звукорежиссёр", 40, g, false,
            "Тот, кто кричит «БАМ!»", 58, w, false,
            "Звук «ВЖУХ»", 40, g, false,
            "произнесён вручную", 58, w, false,
            "Звук «НЯМ»", 40, g, false,
            "был очень голоден", 58, w, false,
            "Специалист по взрывам", 40, g, false,
            "держится на расстоянии", 58, w, false,
            "Постановщик падения наковальни", 40, g, false,
            "Гравитация", 58, w, false,
            "Каскадёр-наковальня", 40, g, false,
            "без страховки", 58, w, false,
            "Главный по банановым шкуркам", 40, g, false,
            "Обезьяна Галя", 58, w, false,
            "Раскладка шкурок", 40, g, false,
            "вручную", 58, w, false,
            "Отдел облаков", 40, g, false,
            "облака не завезли", 58, w, false,
            "Небо", 40, g, false,
            "нарисовано градиентом", 58, w, false,
            "Двоичный код в небе", 40, g, false,
            "0101 лет стажа", 58, w, false,
            "Ответственный за туман", 40, g, false,
            "не видно", 58, w, false,
            "Свет", 40, g, false,
            "включён", 58, w, false,
            "Тени", 40, g, false,
            "отбрасывались добровольно", 58, w, false,
            "Кулер процессора", 40, g, false,
            "крутился ради искусства", 58, w, false,
            "Вентиляция", 40, g, false,
            "дует", 58, w, false,
            "Охрана портала", 40, g, false,
            "не справилась", 58, w, false,
            "", 60, w, false,
            "Технические подробности", 80, w, true,
            "Выпито чая", 40, yy, false,
            "47 кружек", 58, w, false,
            "Съедено печенек", 40, yy, false,
            "на 3 больше, чем выпито чая", 58, w, false,
            "Нажато кнопок «Отмена»", 40, yy, false,
            "очень много", 58, w, false,
            "Синих экранов", 40, yy, false,
            "1 (для драмы)", 58, w, false,
            "Перезагрузок", 40, yy, false,
            "не считали, было стыдно", 58, w, false,
            "Потеряно носков", 40, yy, false,
            "2 (один найден)", 58, w, false,
            "Разряжено батареек в мышке", 40, yy, false,
            "1,5", 58, w, false,
            "Шрифтов перепробовано", 40, yy, false,
            "примерно все", 58, w, false,
            "Буква «Ю»", 40, yy, false,
            "почти стала флешкой", 58, w, false,
            "Пикселей использовано", 40, yy, false,
            "все до последнего", 58, w, false,
            "Пикселей сэкономлено", 40, yy, false,
            "0", 58, w, false,
            "Строчек кода", 40, yy, false,
            "достаточно", 58, w, false,
            "Ошибок в коде", 40, yy, false,
            "это не ошибки, это особенности", 58, w, false,
            "Скорость флешки", 40, yy, false,
            "7 метров в секунду (проверено)", 58, w, false,
            "Сила наковальни", 40, yy, false,
            "1 БОНК", 58, w, false,
            "Громкость кашля", 40, yy, false,
            "средняя", 58, w, false,
            "", 60, w, false,
            "Массовка", 80, w, true,
            "Толпа жуков на заднем плане", 40, p, false,
            "очень старалась выглядеть страшно", 58, w, false,
            "Жук, который просто шёл мимо", 40, p, false,
            "Геннадий", 58, w, false,
            "Жук, который случайно попал в кадр", 40, p, false,
            "извинился", 58, w, false,
            "Ещё один спам-конверт", 40, p, false,
            "без марки", 58, w, false,
            "Поп-ап «Вы выиграли»", 40, p, false,
            "не выиграли", 58, w, false,
            "Файлы с жёсткого диска", 40, p, false,
            "летали за отдельную плату", 58, w, false,
            "Папка «Новая папка (2)»", 40, p, false,
            "в роли себя", 58, w, false,
            "Корзина", 40, p, false,
            "не пустая", 58, w, false,
            "Ярлык на рабочем столе", 40, p, false,
            "просто лежал", 58, w, false,
            "Курсор мыши", 40, p, false,
            "мигал", 58, w, false,
            "", 60, w, false,
            "Отдел качества", 80, w, true,
            "Проверка прыжков", 40, yy, false,
            "прыгали 3 дня", 58, w, false,
            "Проверка банановых шкурок", 40, yy, false,
            "поскользнулись все", 58, w, false,
            "Проверка наковальни", 40, yy, false,
            "больше никто не вызвался", 58, w, false,
            "Проверка поп-апов", 40, yy, false,
            "до сих пор закрывают", 58, w, false,
            "Тестировщик кнопки «Играть»", 40, yy, false,
            "нажимал её 1 000 раз", 58, w, false,
            "Тестировщик кнопки «Выход»", 40, yy, false,
            "ушёл и не вернулся", 58, w, false,
            "Главный по багам", 40, yy, false,
            "лично знаком с каждым жуком", 58, w, false,
            "Отдел жалоб", 40, yy, false,
            "закрыт на обед", 58, w, false,
            "Отдел обеда", 40, yy, false,
            "закрыт на жалобы", 58, w, false,
            "", 60, w, false,
            "Кейтеринг", 80, w, true,
            "Главный повар", 40, g, false,
            "Микроволновка", 58, w, false,
            "Меню дня", 40, g, false,
            "электричество с кетчупом", 58, w, false,
            "Десерт", 40, g, false,
            "печеньки (cookies)", 58, w, false,
            "Напитки", 40, g, false,
            "охлаждающая жидкость", 58, w, false,
            "Посудомойка", 40, g, false,
            "не пускали к компьютеру", 58, w, false,
            "Сладкое для жуков", 40, g, false,
            "запрещено", 58, w, false,
            "", 60, w, false,
            "Юридический отдел", 80, w, true,
            "Все вирусы вымышлены.\nСовпадения случайны", 52, w, false,
            "", 30, w, false,
            "Ни один пиксель не пострадал", 52, w, false,
            "", 30, w, false,
            "Ни один жук не был обижен\n(они сами начали)", 52, w, false,
            "", 30, w, false,
            "Наковальни прошли техосмотр", 52, w, false,
            "", 30, w, false,
            "Банановые шкурки\nбиоразлагаемы", 52, w, false,
            "", 30, w, false,
            "Флешка была безопасно извлечена", 52, w, false,
            "", 30, w, false,
            "Компьютер дал согласие на лечение", 52, w, false,
            "", 30, w, false,
            "Не пытайтесь повторить\nэто с настоящим компьютером", 52, w, false,
            "", 30, w, false,
            "Поп-апы не являются публичной офертой", 52, w, false,
            "", 30, w, false,
            "Тётя Люба – вымышленный персонаж.\nНаверное", 52, w, false,
            "", 30, w, false,
            "", 60, w, false,
            "Особая благодарность", 80, w, true,
            "кнопке Reset", 58, w, false,
            "клавишам Ctrl+Z", 58, w, false,
            "клавише Пробел (за то, что пропускала катсцены)", 58, w, false,
            "всем пикселям, которые остались на месте", 58, w, false,
            "тёте Любе (так и не подружились)", 58, w, false,
            "коту, который ходил по клавиатуре", 58, w, false,
            "второму коту (он просто смотрел)", 58, w, false,
            "вентилятору за свежий воздух", 58, w, false,
            "розетке", 58, w, false,
            "Wi-Fi соседа", 58, w, false,
            "дивану (за моральную поддержку)", 58, w, false,
            "маме, которая просила не кликать", 58, w, false,
            "всем, кто дочитал до этого места", 58, w, false,
            "тебе. Да, тебе", 58, w, false,
            "", 60, w, false,
            "Не участвовали", 80, w, true,
            "Принтер (снова зажевал бумагу)", 58, w, false,
            "Сканер (обиделся)", 58, w, false,
            "Факс (а что это?)", 58, w, false,
            "Дискета (на пенсии)", 58, w, false,
            "Облака (сказали, что они в облаке)", 58, w, false,
            "", 60, w, false,
            "В следующей серии", 80, w, true,
            "Флешка уходит в отпуск", 58, w, false,
            "Компьютер учится танцевать", 58, w, false,
            "Мега-Вирус возвращается\n(в виде открытки)", 58, w, false,
            "Жуки открывают кафе", 58, w, false,
            "Наковальня падает снова.\nНа этот раз – точно", 58, w, false,
            "", 80, w, false,
            "Сцены после титров не будет", 54, w, false,
            "Наверное.", 54, yy, false,
            "", 60, w, false,
            "Хотя...", 54, w, false,
            "", 30, w, false,
            "Нет. Точно не будет.", 54, w, false,
            "", 160, w, false,
            "Компьютер здоров!", 110, g, true,
            "", 40, w, false,
            "Конец", 100, w, true,
            "", 30, w, false,
            "(правда конец)", 44, w, false
        };
        float y = 0f;
        for (int i = 0; i < lines.Length; i += 4)
        {
            string s = (string)lines[i];
            int size = (int)lines[i + 1];
            int rows = s.Split('\n').Length;
            float h = size * 1.35f * rows;
            if (s.Length > 0)
            {
                if ((bool)lines[i + 3])
                {
                    string[] parts = s.Split('\n');
                    for (int r = 0; r < parts.Length; r++)
                    {
                        var cw = CartoonWord(creditsContent, parts[r], size, (Color)lines[i + 2] == Color.white ? TitleYellow : (Color)lines[i + 2], true);
                        cw.anchorMin = cw.anchorMax = new Vector2(0.5f, 1f);
                        cw.anchoredPosition = new Vector2(0f, -y - size * 1.35f * (r + 0.5f));
                        cw.localRotation = Quaternion.Euler(0f, 0f, r % 2 == 0 ? -3f : 2f);
                    }
                }
                else
                {
                    var t = Txt(creditsContent, s, size, (Color)lines[i + 2], TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0f, -y - h * 0.5f), new Vector2(1680f, h), false);
                    Outlined(t, size > 50 ? 3f : 2f);
                }
            }
            y += h + size * 0.25f;
        }
        creditsHeight = y;
        credits.SetActive(false);
    }

    public IEnumerator RollCredits()
    {
        credits.SetActive(true);
        float bandH = creditsBand.rect.height;
        if (bandH < 10f) bandH = 1080f;
        float dur = (creditsHeight + bandH * 0.5f) / 75f;   // slow, readable speed
        for (float e = 0f; e < dur; e += Time.unscaledDeltaTime)
        {
            if (Game.I != null && Game.I.skip) break;
            float k = e / dur;
            creditsContent.anchoredPosition = new Vector2(0f, Mathf.Lerp(0f, creditsHeight + bandH * 0.5f, k));
            yield return null;
        }
        credits.SetActive(false);
    }

    // ---------- pop-up ads ----------
    public void ShowAd() { StartCoroutine(AdR()); }

    void ClearAds()
    {
        if (ads == null) return;
        for (int i = ads.childCount - 1; i >= 0; i--) Destroy(ads.GetChild(i).gameObject);
    }

    IEnumerator AdR()
    {
        Color[] bgs = { new Color(1f, 0.85f, 0.2f), new Color(1f, 0.45f, 0.75f), new Color(0.45f, 1f, 0.55f), new Color(0.5f, 0.8f, 1f) };
        string[] heads = { "Внимание!!!", "Срочно!", "Поздравляем!", "Акция!", "Ошибка 404", "Не закрывать!" };
        string[] words =
        {
            "Вы выиграли\nмиллион рублей!", "Скачать\nоперативку\nбесплатно", "Вирусы рядом!\nСкидка 0%",
            "Ваш ПК заражён!\n(это правда)", "Кликни –\nполучишь котика", "Вы миллионный\nпосетитель!",
            "Мама просила\nне кликать", "Похудей за 5 минут!\nСпроси флешку как", "Обновите драйвер\nхомячка",
            "Бесплатный\nинтернет\nНАВСЕГДА", "Тётя Люба хочет\nс вами дружить", "Купи слона!",
            "Ваша мышка\nустала", "Нажми сюда,\nтам вкусно", "Пиксели со скидкой\n-90%",
            "Ребята, давайте\nжить дружно!", "Ну, погоди!..", "Наковальни оптом\nи в розницу",
            "Банановые шкурки\n-50%", "Динамит для\nкойотов. Дёшево!", "Пять минут –\nполёт нормальный"
        };
        var size = new Vector2(Random.Range(500f, 600f), Random.Range(300f, 360f));
        var pos = new Vector2(Random.Range(-600f, 600f), Random.Range(-260f, 260f));
        var win = Img("Ad", ads, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Color.white, pos, size, round);
        win.raycastTarget = false;
        var head = Img("Head", win.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), Blue, new Vector2(0f, -26f), new Vector2(0f, 52f), round);
        head.raycastTarget = false;
        var x = Img("X", head.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Color(1f, 0.3f, 0.35f), new Vector2(-30f, 0f), new Vector2(42f, 38f), round);
        x.raycastTarget = false;
        Fill(x.transform, "X", 28, Color.white);
        var ht = Fill(head.transform, heads[Random.Range(0, heads.Length)], 28, Color.white);
        ht.alignment = TextAnchor.MiddleLeft;
        ht.rectTransform.offsetMin = new Vector2(18f, 0f);
        var body = Img("Body", win.transform, Vector2.zero, Vector2.one, bgs[Random.Range(0, bgs.Length)], Vector2.zero, Vector2.zero, round);
        body.raycastTarget = false;
        body.rectTransform.offsetMin = new Vector2(12f, 12f);
        body.rectTransform.offsetMax = new Vector2(-12f, -62f);
        var w = Fill(body.transform, words[Random.Range(0, words.Length)], 46, Color.white);
        w.lineSpacing = 0.95f;
        Outlined(w, 3f);
        var tr = win.transform;
        tr.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-6f, 6f));
        for (float e = 0f; e < 2.8f; e += Time.deltaTime)
        {
            if (win == null) yield break;
            float s = e < 0.15f ? Ease.OutBack(e / 0.15f) : (e > 2.65f ? 1f - (e - 2.65f) / 0.15f : 1f);
            tr.localScale = Vector3.one * Mathf.Max(0f, s);
            w.transform.localScale = Vector3.one * (1f + Mathf.Sin(e * 10f) * 0.04f);
            yield return null;
        }
        if (win != null) Destroy(win.gameObject);
    }
}
