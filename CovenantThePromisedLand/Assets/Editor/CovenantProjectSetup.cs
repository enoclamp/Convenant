using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CovenantProjectSetup
{
    [MenuItem("Covenant/Build Low-Poly Action Camp")]
    public static void CreateLowPolyScene()
    {
        const string sceneDirectory = "Assets/Scenes";
        const string scenePath = sceneDirectory + "/SinaiLowPolyCamp.unity";
        if (!Directory.Exists(sceneDirectory)) Directory.CreateDirectory(sceneDirectory);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
        GameObject game = new GameObject("Covenant / Low-poly Sinai camp");
        game.AddComponent<CovenantLowPolyKit>();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, scenePath);

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        Selection.activeGameObject = game;
        Debug.Log("Low-poly Covenant scene created at " + scenePath);
    }

    [MenuItem("Covenant/Build Classic Sinai Scene")]
    public static void CreatePlayableScene()
    {
        const string sceneDirectory = "Assets/Scenes";
        const string scenePath = sceneDirectory + "/SinaiCamp.unity";
        if (!Directory.Exists(sceneDirectory)) Directory.CreateDirectory(sceneDirectory);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
        GameObject game = new GameObject("Covenant / Sinai vertical slice");
        game.AddComponent<CovenantGame>();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, scenePath);

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        Selection.activeGameObject = game;
        Debug.Log("Covenant playable scene created at " + scenePath);
    }
}