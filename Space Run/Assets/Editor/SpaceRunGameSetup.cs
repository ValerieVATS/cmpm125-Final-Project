using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Creates the menu scene and applies the neutral platforms and portal art to both levels.</summary>
public static class SpaceRunGameSetup
{
    const string Art = "Assets/Art";
    const string Materials = Art + "/Materials";
    const string Meshes = Art + "/Meshes";
    const string MenuScene = "Assets/Scenes/MainMenu.unity";

    [MenuItem("Tools/Space Run/Add Second Checkpoints")]
    public static void AddSecondCheckpoints()
    {
        foreach (string name in new[] { "Level1", "Level2" })
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + name + ".unity", OpenSceneMode.Single);
            GameObject original = GameObject.Find("Checkpoint1");
            GameObject platform = GameObject.Find("Platform5");
            if (original == null || platform == null || original.GetComponent<CheckpointColor>() == null)
                throw new System.Exception("Missing Checkpoint1 or Platform5 in " + name);
            if (GameObject.Find("Checkpoint2") != null) continue;

            // Clone the working checkpoint trigger/materials and place it on a later
            // asteroid. Respawning there is handled by the existing PlayerInteractions.
            GameObject second = Object.Instantiate(original, original.transform.parent);
            second.name = "Checkpoint2";
            float platformTop = platform.GetComponent<BoxCollider>().bounds.max.y;
            second.transform.position = new Vector3(platform.transform.position.x,
                platformTop + 0.06f, platform.transform.position.z);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Two reachable checkpoints ready in " + name);
        }
    }

    [MenuItem("Tools/Space Run/Validate Menu and Music")]
    public static void ValidateMenuAndMusic()
    {
        AudioClip music = Resources.Load<AudioClip>("SpaceAmbient");
        Texture2D poster = Resources.Load<Texture2D>("SpaceProgramBackdrop");
        if (music == null || music.length < 170f)
            throw new System.Exception("The menu/level background music was not imported correctly.");
        if (poster == null)
            throw new System.Exception("The vintage menu background was not imported correctly.");
        if (EditorBuildSettings.scenes.Length != 3 || EditorBuildSettings.scenes[0].path != MenuScene)
            throw new System.Exception("MainMenu, Level1 and Level2 must be in the build scene list.");
        EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Single);
        if (GameObject.Find("MainMenuUI")?.GetComponent<MainMenuUI>() == null)
            throw new System.Exception("The menu UI is missing from MainMenu.unity.");
        Debug.Log("Menu art and " + music.length.ToString("F0") +
            "-second music clip are present; main menu is the first build scene.");
    }

    [MenuItem("Tools/Space Run/Apply Menu and Portal Setup")]
    public static void Apply()
    {
        Material gray = MaterialAt(Materials + "/AsteroidGray.mat", "Universal Render Pipeline/Lit");
        gray.SetColor("_BaseColor", new Color(0.50f, 0.51f, 0.53f));
        gray.SetFloat("_Smoothness", 0.22f);
        EditorUtility.SetDirty(gray);

        Material ringMaterial = MaterialAt(Materials + "/PortalGlow.mat", "Universal Render Pipeline/Lit");
        ringMaterial.SetColor("_BaseColor", new Color(0.20f, 0.86f, 1f));
        ringMaterial.SetColor("_EmissionColor", new Color(0.3f, 3f, 5f));
        ringMaterial.EnableKeyword("_EMISSION");
        ringMaterial.SetFloat("_Cull", 0f);
        EditorUtility.SetDirty(ringMaterial);

        Material coreMaterial = MaterialAt(Materials + "/PortalCore.mat", "Universal Render Pipeline/Unlit");
        coreMaterial.SetColor("_BaseColor", new Color(0.08f, 0.73f, 1f, 0.43f));
        coreMaterial.SetFloat("_Surface", 1f);
        coreMaterial.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        coreMaterial.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        coreMaterial.SetFloat("_ZWrite", 0f);
        coreMaterial.SetFloat("_Cull", 0f);
        coreMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        coreMaterial.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(coreMaterial);

        Material sparkle = MaterialAt(Materials + "/PortalSparkle.mat", "Universal Render Pipeline/Particles/Unlit");
        sparkle.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Materials + "/SoftSparkle.asset"));
        sparkle.SetColor("_BaseColor", new Color(0.36f, 0.85f, 1f, 0.85f));
        sparkle.SetFloat("_Surface", 1f);
        sparkle.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        sparkle.SetFloat("_DstBlend", (float)BlendMode.One);
        sparkle.SetFloat("_ZWrite", 0f);
        sparkle.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        sparkle.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(sparkle);

        Mesh ring = MeshAt(Meshes + "/PortalRing.asset", CreateRing);
        Mesh core = MeshAt(Meshes + "/PortalCore.asset", CreateCore);

        foreach (string name in new[] { "Level1", "Level2" })
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + name + ".unity", OpenSceneMode.Single);
            foreach (string platformName in new[]
                     { "StartPlatform", "Platform2", "Platform3", "Platform4", "Platform5", "Platform6", "EndPlatform" })
            {
                GameObject platform = GameObject.Find(platformName);
                if (platform == null) throw new System.Exception("Missing " + platformName + " in " + name);
                platform.GetComponent<MeshRenderer>().sharedMaterial = gray;
            }

            GameObject player = GameObject.Find("Player");
            if (player == null) throw new System.Exception("Missing player in " + name);
            player.GetComponent<PlayerMovement>().gravity = -13f;

            GameObject gate = GameObject.Find("ExitGate");
            if (gate == null || gate.GetComponent<BoxCollider>() == null)
                throw new System.Exception("Missing exit gate collider in " + name);
            DecoratePortal(gate, ring, core, ringMaterial, coreMaterial, sparkle);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Gray platforms, lower gravity, and glowing portal set in " + name);
        }

        // Fresh platform prefabs inherit the new gray material as well.
        foreach (string suffix in new[] { "", "_B", "_C" })
        {
            string path = Art + "/Prefabs/BlueAsteroidPlatform" + suffix + ".prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            root.GetComponent<MeshRenderer>().sharedMaterial = gray;
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        string portalPath = Art + "/Prefabs/GlowingExitPortal.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(portalPath) == null)
        {
            GameObject portal = new GameObject("GlowingExitPortal");
            portal.tag = "Finish";
            portal.transform.localScale = new Vector3(3f, 3f, 0.5f);
            portal.AddComponent<MeshFilter>();
            portal.AddComponent<MeshRenderer>();
            BoxCollider trigger = portal.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            Rigidbody body = portal.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            DecoratePortal(portal, ring, core, ringMaterial, coreMaterial, sparkle);
            PrefabUtility.SaveAsPrefabAsset(portal, portalPath);
            Object.DestroyImmediate(portal);
        }

        CreateMenuScene();
        AssetDatabase.Refresh();
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScene, true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2.unity", true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("Space Run menu, options, gray platforms and portals are ready.");
    }

    static void CreateMenuScene()
    {
        var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScene) != null
            ? EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraGo = GameObject.Find("Main Camera");
        if (cameraGo == null) cameraGo = new GameObject("Main Camera");
        cameraGo.tag = "MainCamera";
        Camera camera = cameraGo.GetComponent<Camera>();
        if (camera == null) camera = cameraGo.AddComponent<Camera>();
        if (cameraGo.GetComponent<AudioListener>() == null) cameraGo.AddComponent<AudioListener>();
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.fieldOfView = 60f;
        cameraGo.transform.position = Vector3.zero;
        cameraGo.transform.rotation = Quaternion.identity;
        RenderSettings.skybox = AssetDatabase.LoadAssetAtPath<Material>(Materials + "/RealMilkyWaySky.mat");
        if (cameraGo.GetComponent<UniversalAdditionalCameraData>() == null)
            cameraGo.AddComponent<UniversalAdditionalCameraData>();

        GameObject ui = GameObject.Find("MainMenuUI");
        if (ui == null) ui = new GameObject("MainMenuUI");
        if (ui.GetComponent<MainMenuUI>() == null) ui.AddComponent<MainMenuUI>();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MenuScene);
    }

    static void DecoratePortal(GameObject gate, Mesh ring, Mesh core, Material ringMat,
        Material coreMat, Material particleMat)
    {
        gate.GetComponent<MeshFilter>().sharedMesh = ring;
        gate.GetComponent<MeshRenderer>().sharedMaterial = ringMat;

        Transform middle = gate.transform.Find("GlowingPortalCore");
        if (middle == null)
        {
            middle = new GameObject("GlowingPortalCore").transform;
            middle.SetParent(gate.transform, false);
        }
        middle.localPosition = new Vector3(0, 0, 0.15f);
        MeshFilter coreFilter = middle.GetComponent<MeshFilter>();
        if (coreFilter == null) coreFilter = middle.gameObject.AddComponent<MeshFilter>();
        coreFilter.sharedMesh = core;
        MeshRenderer coreRenderer = middle.GetComponent<MeshRenderer>();
        if (coreRenderer == null) coreRenderer = middle.gameObject.AddComponent<MeshRenderer>();
        coreRenderer.sharedMaterial = coreMat;

        Transform glow = gate.transform.Find("PortalLight");
        if (glow == null)
        {
            glow = new GameObject("PortalLight").transform;
            glow.SetParent(gate.transform, false);
        }
        Light light = glow.GetComponent<Light>();
        if (light == null) light = glow.gameObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(0.32f, 0.84f, 1f);
        light.intensity = 3f;
        light.range = 7f;
        light.shadows = LightShadows.None;

        Transform sparks = gate.transform.Find("PortalSparks");
        if (sparks == null)
        {
            sparks = new GameObject("PortalSparks").transform;
            sparks.SetParent(gate.transform, false);
        }
        ParticleSystem particles = sparks.GetComponent<ParticleSystem>();
        if (particles == null) particles = sparks.gameObject.AddComponent<ParticleSystem>();
        var main = particles.main;
        main.loop = true;
        main.playOnAwake = true;
        main.startLifetime = 0.9f;
        main.startSpeed = 0.12f;
        main.startSize = 0.045f;
        main.startColor = new Color(0.47f, 0.87f, 1f, 0.8f);
        main.maxParticles = 80;
        var emission = particles.emission;
        emission.rateOverTime = 36f;
        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.44f;
        particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = particleMat;
    }

    static Material MaterialAt(string path, string shaderName)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        Shader shader = Shader.Find(shaderName);
        if (shader == null) throw new System.Exception("Missing shader: " + shaderName);
        material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static Mesh MeshAt(string path, System.Func<Mesh> create)
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh != null) return mesh;
        mesh = create();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    static Mesh CreateRing()
    {
        const int around = 32, tube = 10;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int i = 0; i <= around; i++)
        {
            float angle = i * Mathf.PI * 2f / around;
            for (int j = 0; j <= tube; j++)
            {
                float cross = j * Mathf.PI * 2f / tube;
                float radius = 0.43f + 0.085f * Mathf.Cos(cross);
                vertices.Add(new Vector3(radius * Mathf.Cos(angle), radius * Mathf.Sin(angle),
                    0.085f * Mathf.Sin(cross)));
            }
        }
        for (int i = 0; i < around; i++)
        for (int j = 0; j < tube; j++)
        {
            int a = i * (tube + 1) + j, b = a + tube + 1;
            triangles.Add(a); triangles.Add(b); triangles.Add(a + 1);
            triangles.Add(b); triangles.Add(b + 1); triangles.Add(a + 1);
        }
        Mesh mesh = new Mesh { name = "Glowing portal ring" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static Mesh CreateCore()
    {
        var vertices = new List<Vector3> { Vector3.zero };
        var triangles = new List<int>();
        for (int i = 0; i <= 32; i++)
        {
            float a = i * Mathf.PI * 2f / 32;
            vertices.Add(new Vector3(0.425f * Mathf.Cos(a), 0.425f * Mathf.Sin(a), 0));
        }
        for (int i = 1; i <= 32; i++)
        {
            triangles.Add(0); triangles.Add(i + 1); triangles.Add(i);
        }
        Mesh mesh = new Mesh { name = "Transparent portal surface" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
}
