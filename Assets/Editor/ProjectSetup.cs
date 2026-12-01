using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// One-time project setup: creates the game scene, adds it to Build Settings, sets the game name.
[InitializeOnLoad]
public static class ProjectSetup
{
    const string ScenePath = "Assets/Scenes/Game.unity";

    static ProjectSetup()
    {
        EditorApplication.delayCall += Run;
    }

    static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        PlayerSettings.productName = "Мой болеющий компьютер";
        PlayerSettings.companyName = "Flashka";
        if (System.IO.File.Exists(ScenePath)) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // Fog is enabled in the saved scene so fog shader variants are kept in builds.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.01f;
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        Debug.Log("«Мой болеющий компьютер»: сцена Assets/Scenes/Game.unity готова. Нажмите Play!");
    }

    [MenuItem("Мой болеющий компьютер/Открыть сцену игры")]
    static void OpenScene()
    {
        if (System.IO.File.Exists(ScenePath) && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(ScenePath);
        else Run();
    }
}
