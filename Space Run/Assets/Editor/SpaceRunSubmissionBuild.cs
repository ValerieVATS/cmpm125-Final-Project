using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Validates the hand-in assets and produces a browser-playable WebGL folder.</summary>
public static class SpaceRunSubmissionBuild
{
    [MenuItem("Tools/Space Run/Build WebGL for Submission")]
    public static void BuildWebGL()
    {
        string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled)
            .Select(scene => scene.path).ToArray();
        var levels = SpaceRunLevelProgress.GetLevels();
        if (levels.Count < 2 || scenes.Length == 0 || scenes[0] != "Assets/Scenes/MainMenu.unity")
            throw new Exception("Enable MainMenu and at least two levels in Build Profiles > Scene List.");

        if (AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/CosmonautVisual.prefab") == null)
            throw new Exception("Run Tools > Space Run > Build Cosmonaut Player first.");
        if (AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/SpaceAmbient.ogg") == null)
            throw new Exception("SpaceAmbient.ogg has not imported.");

        foreach (var level in levels)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(level.BuildIndex);
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            GameObject player = GameObject.Find("Player");
            if (player == null || player.GetComponent<PlayerMovement>() == null ||
                player.GetComponentInChildren<CosmonautMotion>() == null)
                throw new Exception("Scene is missing its playable cosmonaut: " + path);
            if (Camera.main == null || Camera.main.GetComponent<CameraFollow>() == null)
                throw new Exception("Scene is missing its following camera: " + path);
            if (GameObject.Find("Checkpoint1") == null || GameObject.Find("Checkpoint2") == null)
                throw new Exception("Scene needs two checkpoints for the rubric: " + path);
            SpaceRunAlienCampaign.ValidateActiveScene(path);
            if (int.TryParse(Path.GetFileNameWithoutExtension(path).Replace("Level", ""), out int number)
                && number >= 3 && number <= 22)
            {
                var interactions = player.GetComponent<PlayerInteractions>();
                int stars = GameObject.FindGameObjectsWithTag("Star").Length;
                int hazards = GameObject.FindGameObjectsWithTag("Hazard").Length;
                int checkpoints = GameObject.Find("Checkpoints")
                    .GetComponentsInChildren<CheckpointColor>(true).Length;
                if (stars != number + 1 || hazards != number - 1 || checkpoints != number ||
                    interactions == null || interactions.requiredStars != stars)
                    throw new Exception($"Level {number} should have {number + 1} stars, " +
                        $"{number} checkpoints and {number - 1} obstacles; found " +
                        $"{stars}, {checkpoints}, {hazards}: {path}");
                var puzzle = UnityEngine.Object.FindFirstObjectByType<SpaceConstellationPuzzle>(
                    FindObjectsInactive.Include);
                if (puzzle == null || puzzle.playerMovement != player.GetComponent<PlayerMovement>() ||
                    puzzle.exitGate != GameObject.Find("ExitGate"))
                    throw new Exception("Puzzle or exit gate lost its scene reference: " + path);
            }
            if (!scene.isLoaded) throw new Exception("Failed to load " + path);
        }

        // Builds are deliberately ignored by git; zip the folder for the host.
        string output = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Builds", "WebGL");
        Directory.CreateDirectory(output);
        BuildReport report = BuildPipeline.BuildPlayer(scenes, output, BuildTarget.WebGL,
            BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("WebGL build failed: " + report.summary.result);
        Debug.Log("WebGL submission build complete: " + output);
    }
}
