using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// One canvas, laid out in a 1280 x 720 safe area. Rebuild only on a page change.
public sealed class MissionView : MonoBehaviour
{
    [SerializeField] Texture2D backdrop;
    readonly Color paper = new Color32(248, 241, 215, 255);
    readonly Color gold = new Color32(255, 198, 98, 255);
    readonly Color mint = new Color32(129, 219, 201, 255);
    readonly Color quiet = new Color32(160, 186, 203, 255);
    readonly Color ink = new Color32(7, 21, 36, 255);
    readonly Color panel = new Color32(6, 19, 34, 224);
    readonly List<(Image face, Color tint, Action press)> buttons = new();
    MissionSession session;
    NightSettings settings;
    MissionDefinition definition => session.Definition;
    Canvas canvas;
    RectTransform root;
    Camera eyes;
    Font font;
    Text[] objectives, options;
    Image dot, border;
    Text action, caption, hint, optional;
    Image prompt, progress;
    RectTransform tracker;
    float showUntil, tipUntil;
    bool introduced;
    AudioSource radio;
    AudioClip click, crunch, buzz;
    int pageFrame;

    public void Initialize(MissionSession owner, NightSettings controls)
    {
        session = owner;
        settings = controls;

        eyes = GetComponentInChildren<Camera>();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var go = new GameObject("Night watch", typeof(RectTransform), typeof(Canvas));
        go.transform.SetParent(transform, false);
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = eyes;
        canvas.planeDistance = .12f;
        canvas.pixelPerfect = true;
        radio = go.AddComponent<AudioSource>();
        radio.playOnAwake = false;
        radio.ignoreListenerPause = true;
        click = Signal(.17f, 940, 0);
        crunch = Signal(.62f, 0, 1);
        buzz = Signal(.43f, 106, 2);
    }

    // Radio key, double biscuit crunch and a deflating buzzer.
    static AudioClip Signal(float duration, float hz, int kind)
    {
        var rng = new System.Random(37);
        var samples = new float[(int)(22050 * duration)];
        for (int i = 0; i < samples.Length; i++)
        {
            float t = i / (float)samples.Length;
            float hiss = (float)rng.NextDouble() * 2 - 1;
            float envelope = Mathf.Min(1, t * 120) * (1 - t);
            samples[i] = kind == 1 ? hiss * Mathf.Pow(1 - t * 2 % 1, 4) * Mathf.Abs(Mathf.Sin(66 * t)) :
                envelope * (.44f * Mathf.Sin(2 * Mathf.PI * hz * duration * t * (kind == 2 ? 1 - .3f * t : 1))
                + hiss * (kind == 2 ? .18f : .08f));
        }
        var clip = AudioClip.Create("Mission cue", samples.Length, 1, 22050, false);
        clip.SetData(samples, 0);
        return clip;
    }

    void OnDestroy()
    {
        if (click) Destroy(click);
        if (crunch) Destroy(crunch);
        if (buzz) Destroy(buzz);
    }

    RectTransform RectAt(string title, float x, float y, float w, float h, Transform parent = null)
    {
        var r = (RectTransform)new GameObject(title, typeof(RectTransform)).transform;
        r.SetParent(parent ? parent : root, false);
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
        r.anchoredPosition = new Vector2(x, -y);
        r.sizeDelta = new Vector2(w, h);
        return r;
    }

    Image Bar(float x, float y, float w, float h, Color color, Transform parent = null)
    {
        var image = RectAt("Fill", x, y, w, h, parent).gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    Text Label(string value, float x, float y, int size, Color color, float width = 610,
        bool bold = false, bool center = false, Transform parent = null)
    {
        var text = RectAt("Label", x, y, width, size * 1.48f, parent).gameObject.AddComponent<Text>();
        text.font = font;
        text.text = value;
        text.color = color;
        text.fontSize = size;
        text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        text.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    void Button(string title, float x, float y, float width, Action press, bool primary = false)
    {
        Color c = primary ? gold : new Color32(29, 55, 74, 255);
        var face = Bar(x, y, width, 51, c);
        face.name = title;
        Label(title, x, y + 11, 19, primary ? ink : paper, width, true, true);
        buttons.Add((face, c, press));
    }

    void Header(string text)
    {
        Bar(85, 78, 34, 3, gold);
        Label(text, 132, 66, 17, gold, bold: true);
    }

    public void DrawPage()
    {
        if (!canvas) return;
        pageFrame = Time.frameCount;
        buttons.Clear();
        if (root) { root.gameObject.SetActive(false); Destroy(root.gameObject); }
        root = RectAt("Safe area", 0, 0, 1280, 720, canvas.transform);
        root.anchorMin = root.anchorMax = root.pivot = Vector2.one * .5f;
        root.anchoredPosition = Vector2.zero;
        if (session.Active) { Gameplay(); return; }
        Bar(-4096, -4096, 9600, 9000, ink);
        RectAt("Suburb", 0, 0, 1280, 720).gameObject.AddComponent<RawImage>().texture = backdrop;
        switch (session.Page)
        {
            case MissionPage.Menu:
                Header("AFTER HOURS     /     2003");
                Label("DON'T", 78, 131, 98, paper, bold: true);
                Label("WAKE DAD", 78, 225, 98, gold, bold: true);
                Button("PLAY", 85, 414, 294, session.SelectMission, true);
                Button("SETTINGS", 85, 478, 294, session.Options);
                Button("QUIT", 85, 542, 294, Quit);
                Label("ENTER    /    PLAY", 85, 650, 15, quiet, bold: true);
                break;
            case MissionPage.Selection:
                Header("AFTER HOURS     /     2003");
                Label("SELECT MISSION", 82, 126, 49, paper, bold: true);
                Button("01    OPERATION MIDNIGHT SNACK", 85, 245, 460, () => session.Choose(1), true);
                Label(session.Record(1), 89, 303, 18, mint);
                if (session.Unlocked)
                    Button("02    JUST ONE MORE LEVEL", 85, 380, 460, () => session.Choose(2));
                else Label("02    JUST ONE MORE LEVEL", 89, 386, 22, quiet, bold: true);
                Label(session.Unlocked ? session.Record(2) : "Locked    /    Finish Mission 01 to unlock", 89, 438, 18, mint);
                Button("BACK", 85, 587, 158, session.Back);
                break;
            case MissionPage.Briefing:
                Header($"MISSION   {definition.number:00}       /       {definition.clock}");
                Label(definition.operation.ToUpperInvariant(), 82, 126, 39, paper, bold: true);
                Label(definition.briefing, 85, 196, 23, mint);
                Label("PRIMARY OBJECTIVES", 85, 282, 16, quiet, bold: true);
                for (int i = 0; i < definition.objectives.Length; i++)
                {
                    Label((i + 1).ToString("00"), 85, 328 + 48 * i, 18, gold, bold: true);
                    Label(definition.objectives[i], 136, 321 + 48 * i, 25, paper);
                }
                Label("OPTIONAL     /     " + definition.optional, 85, session.Arcade ? 526 : 494, 19, mint, bold: true);
                Button("BEGIN MISSION", 85, 587, 253, session.Begin, true);
                Button("BACK", 350, 587, 128, session.Back);
                radio.PlayOneShot(click, .46f);
                break;
            case MissionPage.Paused:
                Header($"MISSION   {definition.number:00}     /     ON HOLD");
                Label("PAUSED", 79, 135, 72, paper, bold: true);
                Button("RESUME", 85, 295, 295, session.Back, true);
                Button("RESTART", 85, 359, 295, () => session.Reload(true));
                Button("SETTINGS", 85, 423, 295, session.Options);
                Button("MAIN MENU", 85, 487, 295, () => session.Reload(false));
                break;
            case MissionPage.Settings:
                SettingsPage();
                break;
            case MissionPage.Results:
                Debrief();
                break;
        }
    }

    void SettingsPage()
    {
        Header("PREFERENCES");
        Label("SETTINGS", 80, 122, 60, paper, bold: true);
        options = new Text[5];
        string[] names = { "Mouse sensitivity", "Master volume", "Sound effects", "Display", "Music" };
        for (int i = 0; i < names.Length; i++)
        {
            float y = 216 + 62 * i;
            int row = i;
            Label(names[i], 85, y + 8, 22, paper);
            Button("-", 333, y, 48, () => Adjust(row, -1));
            options[i] = Label("", 381, y + 12, 18, mint, 143, true, true);
            Button("+", 524, y, 48, () => Adjust(row, 1));
        }
        RefreshSettings();
        Button("DONE", 85, 587, 228, session.Back, true);
        if (Application.isEditor) Label("Display applies in the Windows player.", 85, 542, 16, quiet);
    }

    void Adjust(int index, int direction)
    {
        settings.Adjust(index, direction);
        settings.GetComponent<HouseCues>().Click();
        RefreshSettings();
        radio.PlayOneShot(click, .25f);
    }

    void RefreshSettings()
    {
        options[0].text = settings.Sensitivity.ToString("0.000");
        options[1].text = Mathf.RoundToInt(settings.Master * 100) + "%";
        options[2].text = Mathf.RoundToInt(settings.Effects * 100) + "%";
        options[4].text = Mathf.RoundToInt(settings.Music * 100) + "%";
        options[3].text = settings.Fullscreen ? "Fullscreen" : "Windowed";
    }

    void Debrief()
    {
        var run = session.Run;
        Color accent = run.Success ? mint : new Color32(255, 144, 108, 255);
        Header(definition.operation.ToUpperInvariant());
        Label(run.Success ? "OPERATION COMPLETE" : "MISSION FAILED", 82, 106, 46, paper, bold: true);
        Label(run.Grade, 79, 165, 114, accent, bold: true);
        Label(definition.Title(run.Grade), 198, 212, 28, gold, bold: true);
        Label(run.Success ? $"{run.Score} / 100" + (run.PersonalBest ? "     /     PERSONAL BEST" : "") :
            Lawn, 200, 260, 18, accent, bold: true);
        Bar(85, 333, 510, 2, new Color32(67, 99, 115, 255));
        int seconds = Mathf.FloorToInt(run.Seconds);
        Stat(85, 355, "TIME", $"{seconds / 60:00}:{seconds % 60:00}");
        Stat(274, 355, "NOISE", Mathf.RoundToInt(run.Noise).ToString());
        Stat(461, 355, "WAKES", run.Wakes.ToString());
        Stat(85, 431, "DETECTIONS", run.Detections.ToString());
        Stat(274, 431, "CLOSE CALLS", run.CloseCalls.ToString());
        Stat(461, 431, "EVIDENCE", run.Evidence.ToString());
        int done = Array.FindAll(run.Done, d => d).Length;
        if (session.Arcade)
            Label($"Orbit Invaders   {run.ArcadeBest}     /     " + (run.Wakes == 0 ? "Dad stayed asleep" : "Dad woke up"), 85, 522, 19, mint);
        else Label($"{done}/{run.Done.Length} primary    /    " + (run.Clean ? "No evidence left" : "Evidence left behind"),
            85, 522, 19, run.Clean ? mint : paper);
        Button("RETRY MISSION", 85, 588, 232, () => session.Reload(true), true);
        Button("MAIN MENU", 330, 588, 225, () => session.Reload(false));
        radio.PlayOneShot(run.Success ? crunch : buzz, .58f);
    }

    void Stat(float x, float y, string key, string value)
    {
        Label(key, x, y, 15, quiet, bold: true);
        Label(value, x, y + 21, 26, paper, bold: true);
    }

    void Gameplay()
    {
        tracker = RectAt("Objectives", 35, 34, 320, session.Arcade ? 206 : 176);
        Bar(0, 0, 320, session.Arcade ? 206 : 176, panel, tracker);
        Bar(0, 0, 4, session.Arcade ? 206 : 176, gold, tracker);
        Label($"MISSION   {definition.number:00}      /      TAB", 19, 10, 15, gold, 278, true, false, tracker);
        objectives = new Text[definition.objectives.Length];
        for (int i = 0; i < objectives.Length; i++)
            objectives[i] = Label("", 19, 42 + 29 * i, 18, paper, 278, false, false, tracker);
        optional = Label("", 19, session.Arcade ? 166 : 136, 15, quiet, 278, false, false, tracker);
        border = Bar(636, 356, 8, 8, panel);
        dot = Bar(638, 358, 4, 4, paper);
        prompt = Bar(436, 397, 408, 40, panel);
        action = Label("", 0, 7, 17, paper, 408, true, true, prompt.transform);
        progress = Bar(0, 37, 408, 3, gold, prompt.transform);
        caption = Label("", 240, 595, 21, paper, 800, true, true);
        caption.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -2);
        hint = Label("", 165, 651, 18, paper, 950, true, true);
        hint.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -2);
        if (!introduced) { tipUntil = Time.time + 9; introduced = true; }
        ShowObjectives();
    }

    public void ShowObjectives()
    {
        showUntil = Time.time + 5;
        for (int i = 0; i < objectives.Length; i++)
        {
            bool done = session.Run.Done[i];
            objectives[i].text = (done ? "OK    " : " -      ") + definition.objectives[i];
            objectives[i].color = done ? mint : paper;
        }
    }

    const string Lawn = "Tomorrow, you're mowing the lawn.";

    public void Reprimand()
    {
        tracker.gameObject.SetActive(false);
        prompt.gameObject.SetActive(false);
        hint.text = "";
        caption.text = session.Reaction ?? Lawn;
    }

    public void GameplayText(string context, string line)
    {
        if (!tracker || !session.Active) return;
        bool visible = Time.time < showUntil || Keyboard.current?.tabKey.isPressed == true;
        bool playing = session.Station.Focused;
        dot.enabled = border.enabled = !playing;
        tracker.gameObject.SetActive(visible && !playing);
        if (playing) context = null;
        if (visible) optional.text = session.Arcade ? (session.Run.Wakes == 0 ? "Optional   /   Don't wake Dad" : "Dad woke up") : session.Snacks.Evidence() == 0 ? "Optional   /   No evidence" : "Optional   /   Clean up evidence";
        prompt.gameObject.SetActive(!string.IsNullOrEmpty(context));
        action.text = context;
        progress.rectTransform.sizeDelta = new Vector2(408 * session.Snacks.Progress, 3);
        caption.text = line;
        hint.text = session.Arcade ? session.Station.Hint : Time.time < tipUntil ? "WASD   Move      C   Crouch      E   Use      F   Careful      TAB   Objectives" :
            session.Snacks.Filled && !session.Snacks.HasGlass && visible ? "Take the filled glass back to bed." : "";
    }

    void Update()
    {
        if (!canvas) return;
        canvas.scaleFactor = Mathf.Min(eyes.pixelWidth / 1280f, eyes.pixelHeight / 720f);
        if (session.Active || Time.frameCount == pageFrame || Mouse.current == null) return;
        Vector2 pointer = Mouse.current.position.ReadValue();
        foreach (var b in buttons)
        {
            bool inside = RectTransformUtility.RectangleContainsScreenPoint(b.face.rectTransform, pointer, eyes);
            b.face.color = inside ? Color.Lerp(b.tint, Color.white, .25f) : b.tint;
            if (!inside || !Mouse.current.leftButton.wasPressedThisFrame) continue;
            b.press();
            return;
        }
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
