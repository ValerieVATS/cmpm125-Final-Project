using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Level unlocks survive closing the game; only finishing a level opens the next one.</summary>
public static class SpaceRunLevelProgress
{
    const string CompletedKey = "SpaceRun.HighestCompletedLevel";

    public struct LevelInfo
    {
        public int Number;
        public int BuildIndex;
        public string SceneName;
    }

    public static int HighestCompleted => Mathf.Max(0, PlayerPrefs.GetInt(CompletedKey, 0));

    public static bool IsUnlocked(int levelNumber) => levelNumber <= HighestCompleted + 1;

    // The enabled build scenes are the source of truth. Menu/utility scenes are omitted;
    // every other scene automatically appears as LEVEL 1, LEVEL 2, etc.
    public static List<LevelInfo> GetLevels()
    {
        var levels = new List<LevelInfo>();
        for (int index = 0; index < SceneManager.sceneCountInBuildSettings; index++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(index);
            string sceneName = Path.GetFileNameWithoutExtension(path);
            if (string.IsNullOrEmpty(sceneName) || IsUtilityScene(sceneName)) continue;
            levels.Add(new LevelInfo
            {
                Number = levels.Count + 1,
                BuildIndex = index,
                SceneName = sceneName
            });
        }
        return levels;
    }

    static bool IsUtilityScene(string name) =>
        name.Equals("MainMenu", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("Credits", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("GameOver", StringComparison.OrdinalIgnoreCase) ||
        name.Equals("SampleScene", StringComparison.OrdinalIgnoreCase);

    public static int GetLevelNumber(int buildIndex)
    {
        foreach (LevelInfo level in GetLevels())
            if (level.BuildIndex == buildIndex) return level.Number;
        return 0;
    }

    public static bool TryGetFirstLevel(out LevelInfo first)
    {
        List<LevelInfo> levels = GetLevels();
        first = levels.Count > 0 ? levels[0] : default;
        return levels.Count > 0;
    }

    public static bool TryGetNextLevel(int buildIndex, out LevelInfo next)
    {
        List<LevelInfo> levels = GetLevels();
        for (int i = 0; i < levels.Count - 1; i++)
            if (levels[i].BuildIndex == buildIndex)
            {
                next = levels[i + 1];
                return true;
            }
        next = default;
        return false;
    }

    public static void MarkCompleted(int levelNumber)
    {
        if (levelNumber <= 0 || levelNumber <= HighestCompleted) return;
        PlayerPrefs.SetInt(CompletedKey, levelNumber);
        PlayerPrefs.Save();
    }
}
