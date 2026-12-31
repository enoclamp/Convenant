using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CovenantKenneySetup
{
    [MenuItem("Covenant/Build Kenney Sinai Camp")]
    public static void BuildKenneyScene()
    {
        const string sceneDirectory = "Assets/Scenes";
        const string scenePath = sceneDirectory + "/KenneySinaiCamp.unity";
        if (!Directory.Exists(sceneDirectory)) Directory.CreateDirectory(sceneDirectory);

        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);

        GameObject systems = new GameObject("Covenant / Kenney Sinai systems");
        systems.AddComponent<CovenantLowPolyKit>();

        SpawnCharacter();
        SpawnNature();
        SpawnCampProps();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        Selection.activeGameObject = systems;
        Debug.Log("Kenney Sinai camp created at " + scenePath);
    }

    private static void SpawnCharacter()
    {
        GameObject character = LoadPrefab("Assets/Kenney/kenney_animated-characters-protagonists/Models/FBX format/character-medium.fbx");
        if (character == null) return;

        for (int i = 0; i < 4; i++)
        {
            Vector3 position = i switch
            {
                0 => new Vector3(0f, 0.1f, -2f),
                1 => new Vector3(-3f, 0.1f, -1f),
                2 => new Vector3(3f, 0.1f, 1f),
                _ => new Vector3(6f, 0.1f, -3f)
            };

            GameObject instance = PrefabUtility.InstantiatePrefab(character) as GameObject;
            instance.name = i == 0 ? "Azriel / Kenney Character" : "Sinai Villager " + i;
            instance.transform.position = position;
            instance.transform.localScale = Vector3.one * (i == 0 ? 1.25f : 1.05f);
            instance.transform.rotation = Quaternion.Euler(0f, i == 0 ? 180f : Random.Range(-35f, 35f), 0f);

            Animator animator = instance.GetComponentInChildren<Animator>();
            if (animator == null) animator = instance.AddComponent<Animator>();

            AnimationClip idle = LoadAnimation("idle");
            if (idle != null && animator.runtimeAnimatorController == null)
                animator.applyRootMotion = false;
        }
    }

    private static AnimationClip LoadAnimation(string name)
    {
        return AssetDatabase.LoadAssetAtPath<AnimationClip>(
            "Assets/Kenney/kenney_animated-characters-protagonists/Animations/FBX format/" + name + ".fbx");
    }

    private static void SpawnNature()
    {
        string[] natureNames =
        {
            "rock_smallA", "rock_smallFlatB", "rock_largeA", "cliff_large_rock",
            "plant_bush", "plant_bushSmall", "plant_bushLarge", "grass_large",
            "flower_purpleA", "flower_yellowC", "log", "campfire_logs"
        };

        Random.InitState(31415);
        foreach (string modelName in natureNames)
        {
            string path = "Assets/Kenney/kenney_nature-kit/Models/FBX format/" + modelName + ".fbx";
            GameObject prefab = LoadPrefab(path);
            if (prefab == null) continue;

            int count = modelName.StartsWith("rock") || modelName.StartsWith("cliff") ? 8 :
                        modelName.StartsWith("plant") || modelName.StartsWith("grass") ? 12 :
                        modelName.StartsWith("flower") ? 6 : 3;

            for (int i = 0; i < count; i++)
            {
                Vector3 position = new Vector3(Random.Range(-22f, 22f), 0f, Random.Range(-18f, 22f));
                if (position.magnitude < 7f) position += position.normalized * 9f;

                GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                instance.name = "Kenney " + modelName;
                instance.transform.position = position;
                instance.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                float scale = modelName.StartsWith("cliff") ? Random.Range(0.8f, 1.4f) : Random.Range(0.6f, 1.35f);
                instance.transform.localScale = Vector3.one * scale;
            }
        }
    }

    private static void SpawnCampProps()
    {
        SpawnNamed("Assets/Kenney/kenney_retro-fantasy-kit/Models/FBX format/barrels.fbx", new Vector3(-6f, 0f, -5f), 1.2f);
        SpawnNamed("Assets/Kenney/kenney_retro-fantasy-kit/Models/FBX format/detail-crate.fbx", new Vector3(6f, 0f, -5f), 1.2f);
        SpawnNamed("Assets/Kenney/kenney_furniture-kit/Models/FBX format/tableRound.fbx", new Vector3(-8f, 0f, 3f), 1f);
        SpawnNamed("Assets/Kenney/kenney_furniture-kit/Models/FBX format/chair.fbx", new Vector3(-7f, 0f, 4f), 1f);

        string[] food = { "apple", "banana", "bread", "barrel", "bag" };
        foreach (string name in food)
        {
            GameObject prefab = LoadPrefab("Assets/Kenney/kenney_food-kit/Models/FBX format/" + name + ".fbx");
            if (prefab == null) continue;
            GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            instance.name = "Camp Food / " + name;
            instance.transform.position = new Vector3(Random.Range(-9f, 9f), 0.7f, Random.Range(-7f, 7f));
            instance.transform.localScale = Vector3.one * 1.5f;
        }
    }

    private static void SpawnNamed(string path, Vector3 position, float scale)
    {
        GameObject prefab = LoadPrefab(path);
        if (prefab == null) return;
        GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        instance.transform.position = position;
        instance.transform.localScale = Vector3.one * scale;
        instance.name = "Kenney Camp / " + prefab.name;
    }

    private static GameObject LoadPrefab(string path)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }
}
