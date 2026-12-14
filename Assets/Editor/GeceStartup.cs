using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class GeceStartup
{
    private const string ScenePath = "Assets/Gece.unity";

    [InitializeOnLoadMethod]
    private static void Initialize()
    {
        EditorApplication.delayCall += Configure;
    }

    private static void Configure()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
            UnityEngine.Application.isBatchMode) return;
        var game = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        if (game == null) return;
        var current = SceneManager.GetActiveScene();
        if (!current.IsValid() || !current.isLoaded || SceneManager.sceneCount != 1 ||
            !string.IsNullOrEmpty(current.path) || current.isDirty ||
            PrefabStageUtility.GetCurrentPrefabStage() != null) return;
        // Only replace Unity's untouched, unsaved startup scene.
        foreach (var root in current.GetRootGameObjects())
            if (root.name != "Main Camera" && root.name != "Directional Light") return;
        EditorSceneManager.OpenScene(ScenePath);
    }

    [MenuItem("Hat 07/Oyunu Başlat", false, 1)]
    public static void Play()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (SceneManager.GetActiveScene().path != ScenePath)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath);
        }
        EditorApplication.EnterPlaymode();
    }
}
