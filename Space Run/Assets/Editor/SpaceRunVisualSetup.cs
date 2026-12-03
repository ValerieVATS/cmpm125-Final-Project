using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Creates reusable art assets and applies them to both playable scenes.
/// Run once from Tools > Space Run > Apply Sky and Collectible Art, or in batch
/// mode with -executeMethod SpaceRunVisualSetup.ApplyVisuals.
/// The sky photograph is credited in the project README.md.
/// </summary>
public static class SpaceRunVisualSetup
{
    const string Art = "Assets/Art";
    const string Photo = Art + "/Sky/MilkyWay_ESO_SBrunier.jpg";
    const string AsteroidMesh = Art + "/Meshes/BlueAsteroidPlatform.asset";
    const string StarMesh = Art + "/Meshes/FivePointStar.asset";
    const string StarMaterial = Art + "/Materials/GlowingStar.mat";
    const string ParticleMaterial = Art + "/Materials/StarSparkle.mat";
    const string ParticleTexture = Art + "/Materials/SoftSparkle.asset";
    const string SkyMaterial = Art + "/Materials/RealMilkyWaySky.mat";
    const string BloomProfile = Art + "/Materials/StarBloom.asset";

    [MenuItem("Tools/Space Run/Apply Sky and Collectible Art")]
    public static void ApplyVisuals()
    {
        EnsureFolder(Art);
        EnsureFolder(Art + "/Meshes");
        EnsureFolder(Art + "/Materials");
        EnsureFolder(Art + "/Prefabs");

        Texture2D photo = AssetDatabase.LoadAssetAtPath<Texture2D>(Photo);
        if (photo == null) throw new System.Exception("Missing real-sky photograph: " + Photo);

        Mesh[] asteroids =
        {
            GetOrCreateMesh(AsteroidMesh, () => MakeAsteroidMesh(0)),
            GetOrCreateMesh(Art + "/Meshes/BlueAsteroidPlatform_B.asset", () => MakeAsteroidMesh(1)),
            GetOrCreateMesh(Art + "/Meshes/BlueAsteroidPlatform_C.asset", () => MakeAsteroidMesh(2))
        };
        Mesh star = GetOrCreateMesh(StarMesh, MakeStarMesh);
        Material sky = GetOrCreateMaterial(SkyMaterial, "Skybox/Panoramic");
        sky.SetTexture("_MainTex", photo);
        sky.SetFloat("_Exposure", 0.92f);
        sky.SetColor("_Tint", new Color(0.75f, 0.82f, 1f));
        EditorUtility.SetDirty(sky);

        Material starMat = GetOrCreateMaterial(StarMaterial, "Universal Render Pipeline/Lit");
        starMat.SetColor("_BaseColor", new Color(1f, 0.78f, 0.25f));
        starMat.SetColor("_EmissionColor", new Color(3f, 2f, 0.48f));
        starMat.EnableKeyword("_EMISSION");
        EditorUtility.SetDirty(starMat);

        Material sparkMat = GetOrCreateMaterial(ParticleMaterial, "Universal Render Pipeline/Particles/Unlit");
        sparkMat.SetTexture("_BaseMap", GetOrCreateSparkleTexture());
        sparkMat.SetColor("_BaseColor", new Color(1f, 0.87f, 0.48f, 0.85f));
        sparkMat.SetFloat("_Surface", 1f);
        sparkMat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        sparkMat.SetFloat("_DstBlend", (float)BlendMode.One);
        sparkMat.SetFloat("_ZWrite", 0f);
        sparkMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        sparkMat.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(sparkMat);

        VolumeProfile bloomProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(BloomProfile);
        if (bloomProfile == null)
        {
            bloomProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            Bloom bloom = bloomProfile.Add<Bloom>();
            bloom.intensity.Override(0.65f);
            bloom.threshold.Override(0.85f);
            bloom.scatter.Override(0.7f);
            AssetDatabase.CreateAsset(bloomProfile, BloomProfile);
        }

        CreatePrefabs(asteroids, star, starMat, sparkMat);
        foreach (string scenePath in new[] { "Assets/Scenes/Level1.unity", "Assets/Scenes/Level2.unity" })
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            RenderSettings.skybox = sky;

            var camera = Camera.main;
            if (camera == null) throw new System.Exception("No main camera in " + scenePath);
            camera.clearFlags = CameraClearFlags.Skybox;
            var cameraData = camera.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData != null) cameraData.renderPostProcessing = true;

            GameObject atmosphere = GameObject.Find("SpaceAtmosphere");
            if (atmosphere == null) atmosphere = new GameObject("SpaceAtmosphere");
            Volume volume = atmosphere.GetComponent<Volume>();
            if (volume == null) volume = atmosphere.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 5f;
            volume.sharedProfile = bloomProfile;

            // Retain the original flat BoxColliders: asteroid art does not alter jumps.
            string[] platformNames = { "Platform2", "Platform3", "Platform4", "Platform5", "Platform6" };
            for (int i = 0; i < platformNames.Length; i++)
            {
                string name = platformNames[i];
                GameObject platform = GameObject.Find(name);
                if (platform == null || platform.GetComponent<BoxCollider>() == null)
                    throw new System.Exception("Missing playable blue platform: " + name + " in " + scenePath);
                platform.GetComponent<MeshFilter>().sharedMesh = asteroids[i % asteroids.Length];
            }

            for (int i = 1; i <= 3; i++)
            {
                GameObject pickup = GameObject.Find("Star" + i);
                if (pickup == null || !pickup.CompareTag("Star"))
                    throw new System.Exception("Missing star pickup " + i + " in " + scenePath);
                DecorateStar(pickup, star, starMat, sparkMat);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Updated sky, asteroid platforms and star pickups in " + scenePath);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Space Run visual setup complete.");
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }

    static Mesh GetOrCreateMesh(string path, System.Func<Mesh> create)
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh != null) return mesh;
        mesh = create();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    static Material GetOrCreateMaterial(string path, string shaderName)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        Shader shader = Shader.Find(shaderName);
        if (shader == null) throw new System.Exception("Unity shader unavailable: " + shaderName);
        material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static Texture2D GetOrCreateSparkleTexture()
    {
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(ParticleTexture);
        if (texture != null) return texture;
        const int size = 64;
        texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Soft radial sparkle for star particles",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = (x + 0.5f - size / 2f) / (size / 2f);
            float dy = (y + 0.5f - size / 2f) / (size / 2f);
            float opacity = Mathf.Pow(Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy)), 2f);
            texture.SetPixel(x, y, new Color(1f, 1f, 1f, opacity));
        }
        texture.Apply();
        AssetDatabase.CreateAsset(texture, ParticleTexture);
        return texture;
    }

    static void CreatePrefabs(Mesh[] asteroids, Mesh star, Material starMat, Material sparkMat)
    {
        for (int i = 0; i < asteroids.Length; i++)
        {
            string suffix = i == 0 ? "" : i == 1 ? "_B" : "_C";
            string platformPath = Art + "/Prefabs/BlueAsteroidPlatform" + suffix + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(platformPath) == null)
            {
                GameObject platform = new GameObject("BlueAsteroidPlatform" + suffix);
                platform.AddComponent<MeshFilter>().sharedMesh = asteroids[i];
                platform.AddComponent<MeshRenderer>().sharedMaterial =
                    AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/PlatformBlue.mat");
                platform.AddComponent<BoxCollider>();
                PrefabUtility.SaveAsPrefabAsset(platform, platformPath);
                Object.DestroyImmediate(platform);
            }
        }

        string starPath = Art + "/Prefabs/GlowingStarPickup.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(starPath) == null)
        {
            GameObject pickup = new GameObject("GlowingStarPickup");
            pickup.tag = "Star";
            pickup.AddComponent<MeshFilter>();
            pickup.AddComponent<MeshRenderer>();
            SphereCollider trigger = pickup.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.75f;
            Rigidbody body = pickup.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            DecorateStar(pickup, star, starMat, sparkMat);
            PrefabUtility.SaveAsPrefabAsset(pickup, starPath);
            Object.DestroyImmediate(pickup);
        }
        else
        {
            GameObject pickup = PrefabUtility.LoadPrefabContents(starPath);
            DecorateStar(pickup, star, starMat, sparkMat);
            PrefabUtility.SaveAsPrefabAsset(pickup, starPath);
            PrefabUtility.UnloadPrefabContents(pickup);
        }
    }

    static void DecorateStar(GameObject pickup, Mesh mesh, Material starMat, Material sparkMat)
    {
        pickup.GetComponent<MeshFilter>().sharedMesh = mesh;
        pickup.GetComponent<MeshRenderer>().sharedMaterial = starMat;
        SphereCollider trigger = pickup.GetComponent<SphereCollider>();
        if (trigger != null) trigger.radius = 0.75f;
        if (pickup.GetComponent<StarPickupVFX>() == null) pickup.AddComponent<StarPickupVFX>();

        Transform lamp = pickup.transform.Find("StarLight");
        if (lamp == null)
        {
            lamp = new GameObject("StarLight").transform;
            lamp.SetParent(pickup.transform, false);
        }
        Light light = lamp.GetComponent<Light>();
        if (light == null) light = lamp.gameObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.78f, 0.34f);
        light.intensity = 2.2f;
        light.range = 3.5f;
        light.shadows = LightShadows.None;

        Transform sparkle = pickup.transform.Find("StarSparkles");
        if (sparkle == null)
        {
            sparkle = new GameObject("StarSparkles").transform;
            sparkle.SetParent(pickup.transform, false);
        }
        ParticleSystem particles = sparkle.GetComponent<ParticleSystem>();
        if (particles == null) particles = sparkle.gameObject.AddComponent<ParticleSystem>();
        var main = particles.main;
        main.loop = true;
        main.playOnAwake = true;
        main.startLifetime = 0.8f;
        main.startSpeed = 0.22f;
        main.startSize = 0.09f;
        main.startColor = new Color(1f, 0.88f, 0.4f, 0.8f);
        main.maxParticles = 40;
        var emission = particles.emission;
        emission.rateOverTime = 12f;
        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.58f;
        particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = sparkMat;
    }

    static Mesh MakeAsteroidMesh(int variant)
    {
        const int count = 14;
        Vector3[] top = new Vector3[count];
        Vector3[] middle = new Vector3[count];
        Vector3[] bottom = new Vector3[count];
        for (int i = 0; i < count; i++)
        {
            float angle = 2f * Mathf.PI * i / count;
            float x = Mathf.Cos(angle), z = Mathf.Sin(angle);
            float square = 1f / Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
            float variation = 0.96f + 0.035f * Mathf.Sin(i * 11.7f + variant * 3.3f);
            top[i] = new Vector3(x * square * 0.49f * variation, 0.49f, z * square * 0.49f * variation);
            float shoulder = 0.53f + 0.04f * Mathf.Sin(i * 7.1f + variant * 2.2f);
            float baseRadius = 0.29f + 0.07f * Mathf.Sin(i * 5.4f + variant * 1.8f);
            middle[i] = new Vector3(x * square * shoulder,
                -0.10f + 0.08f * Mathf.Sin(i * 3.3f + variant), z * square * shoulder);
            bottom[i] = new Vector3(x * square * baseRadius,
                -0.62f + 0.07f * Mathf.Sin(i * 8.2f + variant), z * square * baseRadius);
        }
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            AddTriangle(vertices, triangles, new Vector3(0, 0.49f, 0), top[next], top[i]);
            AddTriangle(vertices, triangles, top[i], top[next], middle[next]);
            AddTriangle(vertices, triangles, top[i], middle[next], middle[i]);
            AddTriangle(vertices, triangles, middle[i], middle[next], bottom[next]);
            AddTriangle(vertices, triangles, middle[i], bottom[next], bottom[i]);
            AddTriangle(vertices, triangles, new Vector3(0, -0.58f, 0), bottom[i], bottom[next]);
        }
        Mesh mesh = new Mesh { name = "Faceted blue asteroid with flat landing surface" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static Mesh MakeStarMesh()
    {
        const int points = 10;
        Vector3[] rim = new Vector3[points];
        for (int i = 0; i < points; i++)
        {
            float angle = Mathf.PI * 0.5f + i * Mathf.PI / 5f;
            float radius = i % 2 == 0 ? 0.70f : 0.31f;
            rim[i] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, -0.08f);
        }
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int i = 0; i < points; i++)
        {
            int next = (i + 1) % points;
            Vector3 backA = rim[i] + Vector3.forward * 0.22f;
            Vector3 backB = rim[next] + Vector3.forward * 0.22f;
            AddTriangle(vertices, triangles, new Vector3(0, 0, -0.24f), rim[next], rim[i]);
            AddTriangle(vertices, triangles, new Vector3(0, 0, 0.14f), backA, backB);
            AddTriangle(vertices, triangles, rim[i], backB, backA);
            AddTriangle(vertices, triangles, rim[i], rim[next], backB);
        }
        Mesh mesh = new Mesh { name = "Extruded five-point collectible star" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static void AddTriangle(List<Vector3> vertices, List<int> triangles, Vector3 a, Vector3 b, Vector3 c)
    {
        int start = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        triangles.Add(start);
        triangles.Add(start + 1);
        triangles.Add(start + 2);
    }
}
