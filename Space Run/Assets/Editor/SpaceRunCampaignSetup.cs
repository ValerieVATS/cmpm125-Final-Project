using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Adds 20 playable, separately saved scenes (Level3–Level22). Each stage has
/// exactly one more collectible, checkpoint and damaging obstacle than the
/// previous stage. Generation is deterministic and never overwrites a scene
/// somebody has already edited.
/// </summary>
public static class SpaceRunCampaignSetup
{
    const string ScenesFolder = "Assets/Scenes/";
    const string Template = ScenesFolder + "Level2.unity";
    const string StarPrefab = "Assets/Art/Prefabs/GlowingStarPickup.prefab";

    [MenuItem("Tools/Space Run/Create 20 More Levels")]
    public static void CreateLevels()
    {
        GameObject starPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(StarPrefab);
        if (starPrefab == null) throw new System.Exception("Missing star pickup prefab: " + StarPrefab);

        var buildScenes = EditorBuildSettings.scenes.ToList();
        for (int number = 3; number <= 22; number++)
        {
            string path = ScenesFolder + "Level" + number + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                if (!AssetDatabase.CopyAsset(Template, path))
                    throw new System.Exception("Failed to copy " + Template + " to " + path);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                ConfigureLevel(path, number, starPrefab);
            }
            // The existing menu reads enabled build scenes automatically, so new
            // files become LEVEL 03 through LEVEL 22 with completion-based unlocks.
            if (!buildScenes.Any(scene => scene.path == path))
                buildScenes.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = buildScenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Campaign ready: 22 levels total. Level 22 has 22 checkpoints, 21 obstacles and 23 stars.");
    }

    static void ConfigureLevel(string path, int number, GameObject starPrefab)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        Transform platforms = Find("Platforms").transform;
        Transform collectibles = Find("Collectibles").transform;
        Transform checkpoints = Find("Checkpoints").transform;
        Transform obstacles = Find("Obstacles").transform;
        GameObject platformSample = Find("Platform3");
        GameObject checkpointSample = Find("Checkpoint1");
        GameObject hazardSample = Find("SpikeHazard");
        GameObject endPlatform = Find("EndPlatform");
        GameObject exitGate = Find("ExitGate");
        BoxCollider previous = Find("StartPlatform").GetComponent<BoxCollider>();
        PlayerInteractions player = Find("Player").GetComponent<PlayerInteractions>();
        if (player == null) throw new System.Exception("No player interactions in " + path);
        float jump = SpaceRunAlienCampaign.JumpRange(player.GetComponent<PlayerMovement>());
        float targetGap = jump * 0.65f;
        float routeTop = previous.bounds.max.y;

        // Clear template pickups only. UI constellation nodes remain untouched.
        foreach (var star in GameObject.FindGameObjectsWithTag("Star"))
            Object.DestroyImmediate(star);

        // Remove the five small template platforms; the new long route uses the
        // same tested mesh/material/collider as Platform3. Keep Start and End.
        for (int index = 2; index <= 6; index++)
        {
            GameObject platform = Find("Platform" + index);
            if (platform != platformSample) Object.DestroyImmediate(platform);
        }

        int platformCount = number + 3;
        var route = new List<GameObject>();
        for (int i = 0; i < platformCount; i++)
        {
            GameObject platform = i == 0 ? platformSample : Object.Instantiate(platformSample, platforms);
            platform.name = "Platform" + (i + 2);
            BoxCollider surface = platform.GetComponent<BoxCollider>();
            float x = Mathf.Clamp(Mathf.Sin((i + 1) * 0.62f + number * 0.38f) * 1.35f,
                previous.bounds.center.x - 0.45f, previous.bounds.center.x + 0.45f);
            platform.transform.position += new Vector3(x - surface.bounds.center.x,
                routeTop - surface.bounds.max.y,
                previous.bounds.max.z + surface.bounds.extents.z + targetGap - surface.bounds.center.z);
            Physics.SyncTransforms();
            route.Add(platform);
            previous = surface;
        }

        Vector3 gateOffset = exitGate.transform.position - endPlatform.transform.position;
        BoxCollider endSurface = endPlatform.GetComponent<BoxCollider>();
        float endX = Mathf.Clamp(Mathf.Sin((platformCount + 1) * 0.62f + number * 0.38f) * 1.1f,
            previous.bounds.center.x - 0.45f, previous.bounds.center.x + 0.45f);
        endPlatform.transform.position += new Vector3(endX - endSurface.bounds.center.x,
            routeTop - endSurface.bounds.max.y,
            previous.bounds.max.z + endSurface.bounds.extents.z + targetGap - endSurface.bounds.center.z);
        Physics.SyncTransforms();
        exitGate.transform.position = endPlatform.transform.position + gateOffset;

        // The safe lane alternates each platform. Stars and checkpoints reward
        // following it; red obstacle triggers on the other side can be avoided.
        for (int i = 0; i < route.Count; i++)
        {
            Vector3 center = route[i].transform.position;
            float top = route[i].GetComponent<BoxCollider>().bounds.max.y;
            float hazardSide = i % 2 == 0 ? 1f : -1f;

            if (i < number + 1) // Level 3: 4 stars; Level 22: 23 stars.
            {
                GameObject star = (GameObject)PrefabUtility.InstantiatePrefab(starPrefab, collectibles);
                star.name = "Star" + (i + 1);
                star.transform.position = new Vector3(center.x - hazardSide * 0.75f,
                    top + 0.95f, center.z);
            }

            if (i < number) // Level 3: 3 checkpoints; Level 22: 22 checkpoints.
            {
                GameObject checkpoint = i == 0 ? checkpointSample :
                    i == 1 ? Find("Checkpoint2") : Object.Instantiate(checkpointSample, checkpoints);
                checkpoint.name = "Checkpoint" + (i + 1);
                checkpoint.transform.position = new Vector3(center.x - hazardSide * 1.05f,
                    top + 0.06f, center.z);
            }

            if (i < number - 1) // Level 3: 2 hazards; Level 22: 21 hazards.
            {
                GameObject hazard = i == 0 ? hazardSample : Object.Instantiate(hazardSample, obstacles);
                hazard.name = "SpikeHazard" + (i + 1);
                hazard.transform.position = new Vector3(center.x + hazardSide * 0.9f,
                    top + 0.25f, center.z);
                hazard.transform.localScale = new Vector3(0.65f, 0.48f, 0.65f);
            }
        }
        player.starsCollected = 0;
        player.requiredStars = number + 1;
        SpaceRunAlienCampaign.ApplyNewLevel(path);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Created Level" + number + " with " + number + " checkpoints, " +
            (number - 1) + " obstacles and " + (number + 1) + " stars.");
    }

    static GameObject Find(string name) => GameObject.Find(name) ??
        throw new System.Exception("Template Level2 is missing " + name);
}
