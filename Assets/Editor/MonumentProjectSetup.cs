using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class MonumentProjectSetup
{
    [MenuItem("Tools/Monument System/Build Starter Scene")]
    public static void BuildStarterScene()
    {
        string folder = "Assets/MonumentSystem";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            if (!AssetDatabase.IsValidFolder("Assets/MonumentSystem"))
                AssetDatabase.CreateFolder("Assets", "MonumentSystem");
        }
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject bootstrap = new GameObject("Monument System Bootstrap");
        bootstrap.AddComponent<MonumentSystemBootstrap>();

        string path = "Assets/Scenes/MonumentVisualization.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(path, true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(path);
        EditorUtility.DisplayDialog("Monument System",
            "Starter scene created at Assets/Scenes/MonumentVisualization.unity. Press Play to test the seven-button home screen.", "OK");
    }

    [MenuItem("Tools/Monument System/Build Windows Player")]
    public static void BuildWindows()
    {
        string output = EditorUtility.SaveFolderPanel("Choose Windows build output folder", "", "MonumentVisualizationBuild");
        if (string.IsNullOrEmpty(output)) return;

        string[] scenes = new string[] { "Assets/Scenes/MonumentVisualization.unity" };
        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = scenes;
        options.locationPathName = Path.Combine(output, "MonumentVisualization.exe");
        options.target = BuildTarget.StandaloneWindows64;
        options.options = BuildOptions.None;
        BuildPipeline.BuildPlayer(options);
    }
}
