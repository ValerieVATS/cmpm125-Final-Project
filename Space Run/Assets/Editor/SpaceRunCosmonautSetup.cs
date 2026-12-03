using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Builds original, low-poly space-suit art from Unity geometry and installs it in both levels.</summary>
public static class SpaceRunCosmonautSetup
{
    const string ModelFolder = "Assets/Models";
    const string PrefabPath = ModelFolder + "/CosmonautVisual.prefab";

    [MenuItem("Tools/Space Run/Build Cosmonaut Player")]
    public static void Apply()
    {
        Material suit = MaterialAt("SuitIvory", new Color(0.85f, 0.83f, 0.70f));
        Material trim = MaterialAt("MissionRed", new Color(0.55f, 0.12f, 0.11f));
        Material metal = MaterialAt("SuitMetal", new Color(0.22f, 0.27f, 0.31f));
        Material visor = MaterialAt("VisorBlue", new Color(0.08f, 0.39f, 0.51f), true);
        Material lamp = MaterialAt("SuitLamp", new Color(0.72f, 0.92f, 0.83f), true);

        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
        {
            GameObject figure = new GameObject("CosmonautVisual");
            figure.AddComponent<CosmonautMotion>();
            Part(figure.transform, "Torso", PrimitiveType.Capsule, suit,
                new Vector3(0, -0.13f, 0), new Vector3(0.68f, 0.46f, 0.52f));
            Part(figure.transform, "Waist", PrimitiveType.Cube, metal,
                new Vector3(0, -0.50f, 0), new Vector3(0.60f, 0.12f, 0.43f));

            Transform leftArm = Pivot(figure.transform, "LeftArm", new Vector3(-0.36f, 0.10f, 0));
            Transform rightArm = Pivot(figure.transform, "RightArm", new Vector3(0.36f, 0.10f, 0));
            Arm(leftArm, -1, suit, trim, metal);
            Arm(rightArm, 1, suit, trim, metal);
            Transform leftLeg = Pivot(figure.transform, "LeftLeg", new Vector3(-0.18f, -0.52f, 0));
            Transform rightLeg = Pivot(figure.transform, "RightLeg", new Vector3(0.18f, -0.52f, 0));
            Leg(leftLeg, suit, metal);
            Leg(rightLeg, suit, metal);

            Part(figure.transform, "HelmetRing", PrimitiveType.Cylinder, trim,
                new Vector3(0, 0.30f, 0), new Vector3(0.35f, 0.05f, 0.35f));
            Part(figure.transform, "Helmet", PrimitiveType.Sphere, suit,
                new Vector3(0, 0.56f, 0), new Vector3(0.71f, 0.69f, 0.68f));
            Part(figure.transform, "VisorRim", PrimitiveType.Sphere, metal,
                new Vector3(0, 0.57f, 0.285f), new Vector3(0.56f, 0.42f, 0.16f));
            Part(figure.transform, "BlueVisor", PrimitiveType.Sphere, visor,
                new Vector3(0, 0.57f, 0.37f), new Vector3(0.48f, 0.34f, 0.11f));
            Part(figure.transform, "VisorReflection", PrimitiveType.Sphere, lamp,
                new Vector3(-0.12f, 0.66f, 0.43f), new Vector3(0.10f, 0.04f, 0.016f));

            Part(figure.transform, "OxygenPack", PrimitiveType.Cube, metal,
                new Vector3(0, -0.16f, -0.36f), new Vector3(0.52f, 0.62f, 0.24f));
            Part(figure.transform, "OxygenStripe", PrimitiveType.Cube, trim,
                new Vector3(0, -0.16f, -0.49f), new Vector3(0.38f, 0.10f, 0.02f));
            Part(figure.transform, "ChestPanel", PrimitiveType.Cube, metal,
                new Vector3(0, -0.14f, 0.276f), new Vector3(0.34f, 0.20f, 0.04f));
            Part(figure.transform, "SignalLight", PrimitiveType.Sphere, lamp,
                new Vector3(-0.09f, -0.14f, 0.306f), new Vector3(0.065f, 0.065f, 0.025f));
            Part(figure.transform, "MissionPatch", PrimitiveType.Cube, trim,
                new Vector3(0.24f, 0.08f, 0.215f), new Vector3(0.10f, 0.10f, 0.035f));

            PrefabUtility.SaveAsPrefabAsset(figure, PrefabPath);
            Object.DestroyImmediate(figure);
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        foreach (string name in new[] { "Level1", "Level2" })
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/" + name + ".unity", OpenSceneMode.Single);
            GameObject player = GameObject.Find("Player");
            if (player == null || player.GetComponent<CharacterController>() == null)
                throw new System.Exception("Missing player controller in " + name);
            MeshRenderer oldCapsule = player.GetComponent<MeshRenderer>();
            if (oldCapsule != null) oldCapsule.enabled = false;
            if (player.transform.Find("CosmonautVisual") == null)
            {
                var visual = (GameObject)PrefabUtility.InstantiatePrefab(prefab, player.transform);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Cosmonaut model installed in both playable scenes; gameplay colliders unchanged.");
    }

    static Transform Pivot(Transform parent, string name, Vector3 position)
    {
        Transform pivot = new GameObject(name).transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = position;
        return pivot;
    }

    static void Arm(Transform pivot, int side, Material suit, Material trim, Material metal)
    {
        Part(pivot, "Sleeve", PrimitiveType.Capsule, suit,
            new Vector3(side * 0.085f, -0.22f, 0), new Vector3(0.27f, 0.32f, 0.27f));
        Part(pivot, "Cuff", PrimitiveType.Cylinder, trim,
            new Vector3(side * 0.15f, -0.44f, 0), new Vector3(0.15f, 0.06f, 0.15f));
        Part(pivot, "Glove", PrimitiveType.Sphere, metal,
            new Vector3(side * 0.15f, -0.50f, 0), new Vector3(0.23f, 0.20f, 0.23f));
    }

    static void Leg(Transform pivot, Material suit, Material metal)
    {
        Part(pivot, "Leg", PrimitiveType.Capsule, suit,
            new Vector3(0, -0.18f, 0), new Vector3(0.28f, 0.30f, 0.30f));
        Part(pivot, "Boot", PrimitiveType.Cube, metal,
            new Vector3(0, -0.42f, 0.06f), new Vector3(0.28f, 0.18f, 0.41f));
    }

    static void Part(Transform parent, string name, PrimitiveType type, Material material,
        Vector3 position, Vector3 scale)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    static Material MaterialAt(string name, Color color, bool glow = false)
    {
        string path = ModelFolder + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) throw new System.Exception("URP Lit shader is missing.");
        material = new Material(shader) { name = name };
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", glow ? 0.82f : 0.15f);
        if (glow)
        {
            material.SetColor("_EmissionColor", color * 0.8f);
            material.EnableKeyword("_EMISSION");
        }
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
