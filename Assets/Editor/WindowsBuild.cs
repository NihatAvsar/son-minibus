using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

public static class WindowsBuild {
    [MenuItem("Hat 07/Windows Build")]
    public static void Create() {
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        var scene=EditorSceneManager.OpenScene("Assets/Gece.unity");
        if(!scene.IsValid()||Object.FindAnyObjectByType<NightBus>()==null)throw new System.Exception("Gece sahnesi yüklenemedi");
        Directory.CreateDirectory("Build");
        var result=BuildPipeline.BuildPlayer(new[]{"Assets/Gece.unity"},"Build/SonMinibus.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Windows build failed");
    }
}


