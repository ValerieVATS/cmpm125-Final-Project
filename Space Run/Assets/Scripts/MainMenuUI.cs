using UnityEngine;

/// <summary>Vintage space-program main menu, saved level select, options and credits.</summary>
public class MainMenuUI : MonoBehaviour
{
    enum Page { Home, Levels, Options, Credits }
    Page page;
    Vector2 scrollPosition;

    static readonly Color Red = new Color(0.52f, 0.14f, 0.13f);
    static readonly Color Paper = new Color(0.95f, 0.90f, 0.78f, 0.97f);
    static readonly Color Ink = new Color(0.18f, 0.20f, 0.20f);

    Texture2D backdrop;
    Texture2D redTexture;
    GUIStyle heading;
    GUIStyle overline;
    GUIStyle body;
    GUIStyle button;

    void Awake()
    {
        backdrop = Resources.Load<Texture2D>("SpaceProgramBackdrop");
        redTexture = SolidTexture(Red);
        SpaceRunAudioSettings.EnsureAudioManager();
    }

    void OnDestroy()
    {
        if (redTexture != null) Destroy(redTexture);
    }

    static Texture2D SolidTexture(Color color)
    {
        Texture2D texture = new Texture2D(2, 2);
        texture.SetPixels(new[] { color, color, color, color });
        texture.Apply();
        return texture;
    }

    void SetupStyles()
    {
        if (heading != null) return;
        heading = new GUIStyle(GUI.skin.label)
        {
            fontSize = Screen.width < 720 ? 38 : 53,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };
        heading.normal.textColor = Red;

        overline = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold };
        overline.normal.textColor = Ink;

        body = new GUIStyle(GUI.skin.label) { fontSize = 17, wordWrap = true };
        body.normal.textColor = Ink;

        button = new GUIStyle(GUI.skin.button)
        {
            fontSize = 19,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            margin = new RectOffset(2, 2, 5, 5),
            border = new RectOffset(0, 0, 0, 0)
        };
        button.normal.background = redTexture;
        button.hover.background = redTexture;
        button.active.background = redTexture;
        button.focused.background = redTexture;
        button.onNormal.background = redTexture;
        button.onHover.background = redTexture;
        button.onActive.background = redTexture;
        button.onFocused.background = redTexture;
        button.normal.textColor = Color.white;
        button.hover.textColor = Color.white;
        button.active.textColor = Color.white;
        button.focused.textColor = Color.white;
        button.onNormal.textColor = Color.white;
        button.onHover.textColor = Color.white;
        button.onActive.textColor = Color.white;
        button.onFocused.textColor = Color.white;
    }

    static void FillRect(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    void OnGUI()
    {
        SetupStyles();
        if (backdrop != null)
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), backdrop, ScaleMode.ScaleAndCrop);

        float width = Mathf.Min(620, Screen.width - 28);
        float nominalHeight = page == Page.Options ? 570 : page == Page.Home ? 495 : 465;
        float height = Mathf.Min(nominalHeight, Mathf.Max(285, Screen.height - 110));
        float x = Screen.width >= 900 ? Screen.width * 0.085f : (Screen.width - width) / 2;
        float y = (Screen.height - height) / 2;
        Rect panel = new Rect(x, y, width, height);
        FillRect(new Rect(x + 9, y + 10, width, height), new Color(0.23f, 0.13f, 0.12f, 0.22f));
        FillRect(panel, Paper);
        FillRect(new Rect(x, y, width, 6), Red);
        FillRect(new Rect(x, y + height - 6, width, 6), Red);
        FillRect(new Rect(x, y, 5, height), Red);
        FillRect(new Rect(x + width - 5, y, 5, height), Red);

        GUILayout.BeginArea(new Rect(x + 30, y + 23, width - 60, height - 46));
        scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);
        GUILayout.Label("TEAM NOVA   /   MISSION CONTROL", overline);
        GUILayout.Label(page == Page.Home ? "SPACE RUN" :
            page == Page.Levels ? "MISSIONS" : page == Page.Options ? "SETTINGS" : "CREDITS",
            heading, GUILayout.Height(72));
        FillRect(GUILayoutUtility.GetRect(1, 4, GUILayout.ExpandWidth(true)), Red);
        GUILayout.Space(13);

        if (page == Page.Home) DrawHome();
        else if (page == Page.Levels) DrawLevels();
        else if (page == Page.Options) DrawOptions();
        else DrawCredits();

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    void DrawHome()
    {
        GUILayout.Label("ASTEROID FLIGHT PROGRAM  /  COLLECT STARS  /  COMPLETE CONSTELLATIONS",
            body, GUILayout.Height(50));
        GUILayout.Space(9);
        bool hasLevel = SpaceRunLevelProgress.TryGetFirstLevel(out var first);
        GUI.enabled = hasLevel;
        if (GUILayout.Button("START GAME    >", button, GUILayout.Height(52))) Launch(first);
        GUI.enabled = true;
        if (GUILayout.Button("LEVEL SELECT", button, GUILayout.Height(52))) Show(Page.Levels);
        if (GUILayout.Button("OPTIONS", button, GUILayout.Height(52))) Show(Page.Options);
        if (GUILayout.Button("CREDITS", button, GUILayout.Height(52))) Show(Page.Credits);
    }

    void DrawLevels()
    {
        GUILayout.Label("FINISH A MISSION TO UNLOCK THE NEXT ONE. PROGRESS IS SAVED.",
            body, GUILayout.Height(48));
        var levels = SpaceRunLevelProgress.GetLevels();
        if (levels.Count == 0)
            GUILayout.Label("NO PLAYABLE SCENES IN BUILD SETTINGS.", body, GUILayout.Height(48));
        foreach (var level in levels)
        {
            bool unlocked = SpaceRunLevelProgress.IsUnlocked(level.Number);
            GUI.enabled = unlocked;
            string label = "LEVEL " + level.Number.ToString("00") +
                (unlocked ? "    /    READY" : "    /    LOCKED");
            if (GUILayout.Button(label, button, GUILayout.Height(56))) Launch(level);
            GUI.enabled = true;
        }
        GUILayout.Space(4);
        GUILayout.Label("FINISH EACH LEVEL TO UNLOCK THE NEXT.", overline, GUILayout.Height(35));
        if (GUILayout.Button("<   BACK", button, GUILayout.Height(45))) Show(Page.Home);
    }

    void DrawOptions()
    {
        GUILayout.Label("AUDIO CONTROL", overline);
        DrawVolume("MASTER", SpaceRunAudioSettings.Master, SpaceRunAudioSettings.SetMaster);
        DrawVolume("MUSIC", SpaceRunAudioSettings.Music, SpaceRunAudioSettings.SetMusic);
        DrawVolume("EFFECTS", SpaceRunAudioSettings.Effects, SpaceRunAudioSettings.SetEffects);
        GUILayout.Space(9);
        GUILayout.Label("KEYBINDS", overline);
        GUILayout.Label("WASD / ARROWS     MOVE\nSPACE                         JUMP\nMOUSE CLICK           CONNECT STARS\nESC                               PAUSE / RESUME\nENTER                          NEXT MISSION",
            body, GUILayout.Height(142));
        GUILayout.Space(10);
        if (GUILayout.Button("<   BACK", button, GUILayout.Height(46))) Show(Page.Home);
    }

    void DrawCredits()
    {
        GUILayout.Label("SPACE RUN  /  A TEAM NOVA PROJECT\n\nDaisy and Valerie\nDeveloped in Unity 6",
            body, GUILayout.Height(185));
        if (GUILayout.Button("<   BACK", button, GUILayout.Height(48))) Show(Page.Home);
    }

    void Show(Page next)
    {
        page = next;
        scrollPosition = Vector2.zero;
    }

    void Launch(SpaceRunLevelProgress.LevelInfo level)
    {
        if (!SpaceRunLevelProgress.IsUnlocked(level.Number)) return;
        if (GameManager.Instance == null) new GameObject("GameManager").AddComponent<GameManager>();
        GameManager.Instance.StartNewRun(level.SceneName);
        GUIUtility.ExitGUI();
    }

    void DrawVolume(string name, float value, System.Action<float> set)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(name, overline, GUILayout.Width(100));
        Color old = GUI.color;
        GUI.color = Red;
        float changed = GUILayout.HorizontalSlider(value, 0, 1, GUILayout.Height(32));
        GUI.color = old;
        GUILayout.Label(Mathf.RoundToInt(changed * 100) + "%", overline, GUILayout.Width(50));
        GUILayout.EndHorizontal();
        if (Mathf.Abs(value - changed) > 0.005f) set(changed);
    }
}
