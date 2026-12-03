using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Paused, LevelComplete, GameOver }

/// <summary>
/// Owns overall game state (playing / paused / won / game over) and the stats
/// that carry between level scenes. Persists across scene loads.
/// Created by the player when testing any level on its own; extra scene copies
/// destroy themselves automatically.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    /// <summary>UI scripts (pause panel, game-over screen, HUD) subscribe to this.</summary>
    public static event Action<GameState> OnStateChanged;

    [Header("Scene names (must be in Build Profiles > Scene List)")]
    public string mainMenuScene = "MainMenu";
    public string creditsScene = "Credits";

    public GameState State { get; private set; } = GameState.Playing;

    // ---- Stats carried between scenes ----
    public int TotalStars { get; private set; }
    public int RemainingStars { get; private set; }
    public int Deaths { get; private set; }
    public float PlayTime { get; private set; }
    public int MaxDeaths = 3;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += HandleSceneLoaded;
        SpaceRunAudioSettings.EnsureAudioManager();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            Instance = null;
        }
    }

    void Update()
    {
        if (!IsLevelScene) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (State == GameState.Playing) Pause();
            else if (State == GameState.Paused) Resume();
        }

        if (State == GameState.Playing)
        {
            PlayTime += Time.deltaTime;
        }

        if (State == GameState.LevelComplete && Input.GetKeyDown(KeyCode.Return))
        {
            if (HasNextLevel) LoadNextLevel();
            else RestartFromFirstLevel();
        }
    }

    bool HasNextLevel => SpaceRunLevelProgress.TryGetNextLevel(
        SceneManager.GetActiveScene().buildIndex, out _);
    bool IsLevelScene => SpaceRunLevelProgress.GetLevelNumber(
        SceneManager.GetActiveScene().buildIndex) > 0;

    void RestartFromFirstLevel()
    {
        if (SpaceRunLevelProgress.TryGetFirstLevel(out var first)) StartNewRun(first.SceneName);
        else QuitToMenu();
    }

    // A self-contained level HUD and completion screen until the final menus are built.
    // This works in a standalone/WebGL build without needing scene-specific UI references.
    GUIStyle fixedTextButton;
    GUIStyle fixedTextBox;
    GUIStyle fixedTextTitle;

    GUIStyle FixedTextButton => fixedTextButton ??
        (fixedTextButton = SpaceRunGUIText.KeepColor(new GUIStyle(GUI.skin.button)));

    GUIStyle FixedTextBox => fixedTextBox ??
        (fixedTextBox = SpaceRunGUIText.KeepColor(new GUIStyle(GUI.skin.box)));

    GUIStyle FixedTextTitle => fixedTextTitle ??
        (fixedTextTitle = SpaceRunGUIText.KeepColor(new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 24,
            fontStyle = FontStyle.Bold
        }));

    void OnGUI()
    {
        if (!IsLevelScene) return;

        if (State == GameState.Playing)
        {
            GUI.Box(new Rect(12, 12, 220, 76),
                $"Level {SpaceRunLevelProgress.GetLevelNumber(SceneManager.GetActiveScene().buildIndex)}\nStars left: {RemainingStars}  |  Total: {TotalStars}", FixedTextBox);
            return;
        }

        if (State != GameState.LevelComplete && State != GameState.Paused &&
            State != GameState.GameOver) return;

        float width = Mathf.Min(440f, Screen.width - 24f);
        float height = 230f;
        Rect panel = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height);
        GUILayout.BeginArea(panel, FixedTextBox);
        GUILayout.Space(18);

        if (State == GameState.Paused)
        {
            GUILayout.Label("Paused", FixedTextTitle);
            GUILayout.Space(20);
            if (GUILayout.Button("Resume (Esc)", FixedTextButton, GUILayout.Height(44))) Resume();
            if (GUILayout.Button("Main menu", FixedTextButton, GUILayout.Height(36)))
            {
                QuitToMenu();
                GUIUtility.ExitGUI();
            }
        }
        else if (State == GameState.GameOver)
        {
            GUILayout.Label("Mission failed", FixedTextTitle);
            GUILayout.Label($"Deaths: {Deaths} / {MaxDeaths}", FixedTextTitle);
            GUILayout.Space(16);
            if (GUILayout.Button("Try again", FixedTextButton, GUILayout.Height(44)))
            {
                // Restart this mission with fresh run stats, but keep saved unlocks.
                StartNewRun(SceneManager.GetActiveScene().name);
                GUIUtility.ExitGUI();
            }
            if (GUILayout.Button("Main menu", FixedTextButton, GUILayout.Height(32)))
            {
                QuitToMenu();
                GUIUtility.ExitGUI();
            }
        }
        else
        {
            GUILayout.Label(HasNextLevel ? "Level complete!" : "You finished Space Run!", FixedTextTitle);
            GUILayout.Label($"Total stars: {TotalStars}    |    Deaths: {Deaths}", FixedTextTitle);
            GUILayout.Space(16);
            if (GUILayout.Button(HasNextLevel ? "Next level (Enter)" : "Play again (Enter)",
                    FixedTextButton, GUILayout.Height(44)))
            {
                if (HasNextLevel) LoadNextLevel();
                else RestartFromFirstLevel();
                GUIUtility.ExitGUI();
            }
            if (GUILayout.Button("Main menu", FixedTextButton, GUILayout.Height(32)))
            {
                QuitToMenu();
                GUIUtility.ExitGUI();
            }
        }
        GUILayout.EndArea();
    }

    void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetState(GameState.Playing);
    }

    void SetState(GameState newState)
    {
        State = newState;
        Time.timeScale = (newState == GameState.Playing) ? 1f : 0f;
        OnStateChanged?.Invoke(newState);
    }

    // ---- Called by gameplay scripts ----

    public void AddStars(int amount) => TotalStars += amount;

    public void SetStarsRemaining(int count) => RemainingStars = Mathf.Max(0, count);

    public void RegisterDeath()
    {
        if (State != GameState.Playing) return;
        Deaths++;
        if (Deaths >= MaxDeaths) GameOver();
    }

    /// <summary>Call when the player reaches the exit with enough stars / solves the puzzle.</summary>
    public void CompleteLevel()
    {
        if (State != GameState.Playing || !IsLevelScene) return;
        SpaceRunLevelProgress.MarkCompleted(
            SpaceRunLevelProgress.GetLevelNumber(SceneManager.GetActiveScene().buildIndex));
        SetState(GameState.LevelComplete);
    }

    /// <summary>Call when health hits zero (Valerie's health system).</summary>
    public void GameOver()
    {
        if (State == GameState.Playing) SetState(GameState.GameOver);
    }

    // ---- Called by UI buttons ----

    public void Pause() => SetState(GameState.Paused);

    public void Resume() => SetState(GameState.Playing);

    public void LoadNextLevel()
    {
        if (SpaceRunLevelProgress.TryGetNextLevel(
                SceneManager.GetActiveScene().buildIndex, out var next))
            SceneManager.LoadScene(next.BuildIndex);
        // The last level stays on the victory screen.
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Start a fresh run from the menu: clears carried stats.</summary>
    public void StartNewRun(string firstLevelScene)
    {
        TotalStars = 0;
        RemainingStars = 0;
        Deaths = 0;
        PlayTime = 0f;
        SceneManager.LoadScene(firstLevelScene);
    }

    public void QuitToMenu() => SceneManager.LoadScene(mainMenuScene);
}
