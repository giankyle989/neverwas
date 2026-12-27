using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Neverwas;

public static class MakePlayer
{
    const string Scene = "Assets/Neverwas/Scenes/Prototype.unity";

    public static void Bootstrap()
    {
        if (File.Exists(Scene)) throw new InvalidOperationException("Scene already exists");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        new GameObject("What we owe").AddComponent<AttemptController>();
        var lit = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        AssetDatabase.CreateAsset(lit, "Assets/Neverwas/Resources/DistrictLit.mat");
        if (!EditorSceneManager.SaveScene(scene, Scene)) throw new IOException(Scene);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.bundleVersion = "0.1.0";
        AssetDatabase.SaveAssets();
        Build();
    }

    [MenuItem("Neverwas/Build Windows player")]
    public static void Build()
    {
        var id = Environment.GetEnvironmentVariable("NW_BUILD") ?? "local";
        var output = Path.GetFullPath("../Builds/" + id + "/Neverwas.exe");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { Scene },
            target = BuildTarget.StandaloneWindows64,
            locationPathName = output,
            options = id.StartsWith("dev-", StringComparison.Ordinal) ? BuildOptions.Development : BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded) throw new Exception(report.summary.result.ToString());
        Debug.Log("Built " + output);
    }
}
