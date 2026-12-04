using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Builds reusable alien art and corrects jump-sized routes in every campaign scene.</summary>
public static class SpaceRunAlienCampaign
{
    const string Art = "Assets/Art";
    const string AlienPrefab = Art + "/Prefabs/GlowingRedAlien.prefab";
    const string BurstPrefab = Art + "/Prefabs/AlienExplosion.prefab";

    // Same-height projectile flight time: 2 * sqrt(2 * jumpHeight / -gravity).
    public static float JumpRange(PlayerMovement movement) =>
        2f * movement.moveSpeed * Mathf.Sqrt(2f * movement.jumpHeight / -movement.gravity);

    [MenuItem("Tools/Space Run/Apply Aliens and Jump Spacing")]
    public static void ApplyCampaign()
    {
        GameObject alienPrefab = CreateAlienAssets();
        for (int number = 1; number <= 22; number++)
        {
            string path = $"Assets/Scenes/Level{number}.unity";
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            ReplaceHazards(alienPrefab);
            SpaceRoute();
            ValidateActiveScene(path);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("ALIEN CAMPAIGN saved " + path);
        }
        AssetDatabase.SaveAssets();
    }

    // Used when the generator adds a missing level in an already-upgraded campaign.
    public static void ApplyNewLevel(string path)
    {
        ReplaceHazards(CreateAlienAssets());
        SpaceRoute();
        ValidateActiveScene(path);
    }

    static GameObject CreateAlienAssets()
    {
        Material body = MaterialAt(Art + "/Materials/AlienCrimson.mat", new Color(0.78f, 0.03f, 0.075f),
            new Color(3.5f, 0.04f, 0.07f));
        Material trim = MaterialAt(Art + "/Materials/AlienHotPink.mat", new Color(0.92f, 0.1f, 0.2f),
            new Color(5f, 0.18f, 0.27f));
        Material eyes = MaterialAt(Art + "/Materials/AlienEyes.mat", new Color(1f, 0.88f, 0.62f),
            new Color(4f, 1.9f, 0.85f));
        Material particleMaterial = AssetDatabase.LoadAssetAtPath<Material>(Art + "/Materials/AlienBurst.mat");
        if (particleMaterial == null)
        {
            particleMaterial = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            particleMaterial.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(
                Art + "/Materials/SoftSparkle.asset"));
            particleMaterial.SetColor("_BaseColor", Color.white);
            particleMaterial.SetFloat("_Surface", 1f);
            particleMaterial.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            particleMaterial.SetFloat("_DstBlend", (float)BlendMode.One);
            particleMaterial.SetFloat("_ZWrite", 0f);
            particleMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            particleMaterial.renderQueue = (int)RenderQueue.Transparent;
            AssetDatabase.CreateAsset(particleMaterial, Art + "/Materials/AlienBurst.mat");
        }

        GameObject burst = AssetDatabase.LoadAssetAtPath<GameObject>(BurstPrefab);
        if (burst == null)
        {
            var effect = new GameObject("AlienExplosion");
            ParticleSystem particles = effect.AddComponent<ParticleSystem>();
            var main = particles.main;
            main.duration = 0.6f;
            main.loop = false;
            main.playOnAwake = false;
            main.useUnscaledTime = true;
            main.stopAction = ParticleSystemStopAction.Destroy;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.7f, 5.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.09f, 0.24f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.06f, 0.12f, 1f), new Color(1f, 0.5f, 0.16f, 1f));
            main.maxParticles = 96;
            main.gravityModifier = 0.32f;
            var emission = particles.emission;
            emission.enabled = false;
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;
            particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = particleMaterial;
            PrefabUtility.SaveAsPrefabAsset(effect, BurstPrefab);
            UnityEngine.Object.DestroyImmediate(effect);
            burst = AssetDatabase.LoadAssetAtPath<GameObject>(BurstPrefab);
        }

        GameObject alien = AssetDatabase.LoadAssetAtPath<GameObject>(AlienPrefab);
        if (alien != null) return alien;
        var root = new GameObject("GlowingRedAlien") { tag = "Hazard" };
        var trigger = root.AddComponent<CapsuleCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.55f;
        trigger.height = 1.45f;
        trigger.center = new Vector3(0, 0.73f, 0);
        var rigidbody = root.AddComponent<Rigidbody>();
        rigidbody.isKinematic = true;
        rigidbody.useGravity = false;

        Piece(root.transform, "Head", PrimitiveType.Sphere, body,
            new Vector3(0, 0.85f, 0), new Vector3(0.83f, 0.73f, 0.72f));
        Piece(root.transform, "Face", PrimitiveType.Sphere, trim,
            new Vector3(0, 0.77f, 0.27f), new Vector3(0.68f, 0.44f, 0.34f));
        Piece(root.transform, "LeftEye", PrimitiveType.Sphere, eyes,
            new Vector3(-0.2f, 0.84f, 0.51f), new Vector3(0.20f, 0.28f, 0.10f));
        Piece(root.transform, "RightEye", PrimitiveType.Sphere, eyes,
            new Vector3(0.2f, 0.84f, 0.51f), new Vector3(0.20f, 0.28f, 0.10f));
        Piece(root.transform, "Torso", PrimitiveType.Capsule, body,
            new Vector3(0, 0.3f, 0), new Vector3(0.5f, 0.29f, 0.45f));
        Piece(root.transform, "LeftAntenna", PrimitiveType.Capsule, trim,
            new Vector3(-0.26f, 1.42f, 0), new Vector3(0.11f, 0.25f, 0.11f));
        Piece(root.transform, "RightAntenna", PrimitiveType.Capsule, trim,
            new Vector3(0.26f, 1.42f, 0), new Vector3(0.11f, 0.25f, 0.11f));
        Piece(root.transform, "LeftAntennaTip", PrimitiveType.Sphere, eyes,
            new Vector3(-0.26f, 1.67f, 0), Vector3.one * 0.17f);
        Piece(root.transform, "RightAntennaTip", PrimitiveType.Sphere, eyes,
            new Vector3(0.26f, 1.67f, 0), Vector3.one * 0.17f);
        Piece(root.transform, "LeftHand", PrimitiveType.Sphere, trim,
            new Vector3(-0.49f, 0.42f, 0.07f), new Vector3(0.21f, 0.27f, 0.22f));
        Piece(root.transform, "RightHand", PrimitiveType.Sphere, trim,
            new Vector3(0.49f, 0.42f, 0.07f), new Vector3(0.21f, 0.27f, 0.22f));
        var lamp = new GameObject("RedGlow");
        lamp.transform.SetParent(root.transform, false);
        lamp.transform.localPosition = new Vector3(0, 0.95f, 0);
        var light = lamp.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.1f, 0.16f);
        light.intensity = 2.6f;
        light.range = 3f;
        light.shadows = LightShadows.None;
        var behaviour = root.AddComponent<AlienHazard>();
        var serialized = new SerializedObject(behaviour);
        serialized.FindProperty("impactBurst").objectReferenceValue = burst.GetComponent<ParticleSystem>();
        serialized.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(root, AlienPrefab);
        UnityEngine.Object.DestroyImmediate(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(AlienPrefab);
    }

    static Material MaterialAt(string path, Color baseColor, Color emission)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor", baseColor);
        material.SetColor("_EmissionColor", emission);
        material.EnableKeyword("_EMISSION");
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static void Piece(Transform parent, string name, PrimitiveType primitive, Material material,
        Vector3 position, Vector3 scale)
    {
        GameObject piece = GameObject.CreatePrimitive(primitive);
        piece.name = name;
        piece.transform.SetParent(parent, false);
        piece.transform.localPosition = position;
        piece.transform.localScale = scale;
        UnityEngine.Object.DestroyImmediate(piece.GetComponent<Collider>());
        piece.GetComponent<Renderer>().sharedMaterial = material;
    }

    static void ReplaceHazards(GameObject prefab)
    {
        Transform parent = GameObject.Find("Obstacles").transform;
        BoxCollider[] route = Route();
        foreach (GameObject old in GameObject.FindGameObjectsWithTag("Hazard"))
        {
            if (old.GetComponent<AlienHazard>() != null) continue;
            BoxCollider platform = route.OrderBy(c =>
                (new Vector2(c.bounds.center.x - old.transform.position.x,
                    c.bounds.center.z - old.transform.position.z)).sqrMagnitude).First();
            GameObject replacement = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            replacement.name = old.name.Replace("SpikeHazard", "AlienHazard");
            replacement.transform.position = new Vector3(old.transform.position.x,
                platform.bounds.max.y + 0.02f, old.transform.position.z);
            UnityEngine.Object.DestroyImmediate(old);
        }
    }

    static BoxCollider[] Route()
    {
        BoxCollider start = GameObject.Find("StartPlatform").GetComponent<BoxCollider>();
        BoxCollider end = GameObject.Find("EndPlatform").GetComponent<BoxCollider>();
        int direction = Math.Sign(end.bounds.center.z - start.bounds.center.z);
        if (direction == 0) throw new Exception("Start and end platforms have the same z position");
        return new[] { start }.Concat(GameObject.Find("Platforms")
            .GetComponentsInChildren<BoxCollider>(true)
            .Where(c => c != start && c != end)
            .OrderBy(c => direction * c.bounds.center.z)).Concat(new[] { end }).ToArray();
    }

    static void SpaceRoute()
    {
        BoxCollider[] route = Route();
        var movement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        float gap = JumpRange(movement) * 0.65f;
        int direction = Math.Sign(route[route.Length - 1].bounds.center.z - route[0].bounds.center.z);
        float startTop = route[0].bounds.max.y;
        var changes = new Dictionary<Transform, Vector3>();
        for (int i = 1; i < route.Length; i++)
        {
            BoxCollider previous = route[i - 1];
            BoxCollider platform = route[i];
            Bounds before = platform.bounds;
            float desiredZ = previous.bounds.center.z + direction *
                (previous.bounds.extents.z + before.extents.z + gap);
            // Limit lateral drift to keep both landing and collectible lanes reachable.
            float desiredX = Mathf.Clamp(before.center.x,
                previous.bounds.center.x - 0.45f, previous.bounds.center.x + 0.45f);
            Vector3 delta = new Vector3(desiredX - before.center.x,
                startTop - before.max.y, desiredZ - before.center.z);
            changes[platform.transform] = delta;
            platform.transform.position += delta;
            // In edit mode BoxCollider.bounds may otherwise retain the old position.
            Physics.SyncTransforms();
        }

        // Attach each gameplay object to the nearest platform in the ORIGINAL layout,
        // rather than reassigning stars after the platforms move.
        var objects = GameObject.FindGameObjectsWithTag("Star")
            .Concat(GameObject.FindGameObjectsWithTag("Checkpoint"))
            .Concat(GameObject.FindGameObjectsWithTag("Hazard"))
            .Concat(new[] { GameObject.Find("ExitGate") });
        foreach (GameObject item in objects)
        {
            if (item == null) continue;
            BoxCollider anchor = route.OrderBy(platform =>
            {
                Vector3 original = platform.bounds.center -
                    (changes.TryGetValue(platform.transform, out Vector3 shift) ? shift : Vector3.zero);
                Vector2 distance = new Vector2(item.transform.position.x - original.x,
                    item.transform.position.z - original.z);
                return distance.sqrMagnitude;
            }).First();
            if (changes.TryGetValue(anchor.transform, out Vector3 delta)) item.transform.position += delta;
        }
        Physics.SyncTransforms();
    }

    public static void ValidateActiveScene(string path)
    {
        Physics.SyncTransforms();
        var movement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        float jump = JumpRange(movement);
        BoxCollider[] route = Route();
        for (int i = 1; i < route.Length; i++)
        {
            Bounds previous = route[i - 1].bounds, next = route[i].bounds;
            float dx = Mathf.Max(0f, Mathf.Abs(next.center.x - previous.center.x) -
                previous.extents.x - next.extents.x);
            float dz = Mathf.Max(0f, Mathf.Abs(next.center.z - previous.center.z) -
                previous.extents.z - next.extents.z);
            float edgeGap = Mathf.Sqrt(dx * dx + dz * dz);
            if (edgeGap < jump * 0.5f - 0.03f || edgeGap > jump * 0.8f + 0.03f ||
                Mathf.Abs(previous.max.y - next.max.y) > 0.06f)
                throw new Exception($"{path} {route[i - 1].name} -> {route[i].name}: " +
                    $"edge gap {edgeGap:F2}, jump {jump:F2}, height delta {next.max.y - previous.max.y:F2}");
        }
        foreach (GameObject hazard in GameObject.FindGameObjectsWithTag("Hazard"))
            if (hazard.GetComponent<AlienHazard>() == null ||
                !hazard.GetComponent<Collider>().isTrigger)
                throw new Exception("Missing alien trigger in " + path + ": " + hazard.name);
        Debug.Log($"ALIEN ROUTE {path}: {route.Length} platforms, {jump:F2} jump, " +
            $"target edge gap {jump * 0.65f:F2}, {GameObject.FindGameObjectsWithTag("Hazard").Length} aliens");
    }

    [MenuItem("Tools/Space Run/Inspect Campaign Routes")]
    public static void Inspect()
    {
        foreach (int number in new[] { 1, 2, 3, 22 })
        {
            EditorSceneManager.OpenScene($"Assets/Scenes/Level{number}.unity", OpenSceneMode.Single);
            var movement = GameObject.Find("Player").GetComponent<PlayerMovement>();
            Debug.Log($"ROUTE Level{number} player={movement.transform.position} jump={JumpRange(movement):F3}");
            foreach (var platform in Route())
                Debug.Log($"ROUTE Level{number} {platform.name} center={platform.bounds.center} size={platform.bounds.size}");
        }
    }
}
