using System;
using System.IO;
using Neverwas;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MakeTitanic
{
    public const string Scene = "Assets/Neverwas/Scenes/Titanic.unity";

    public static void Bootstrap()
    {
        if (File.Exists(Scene)) throw new IOException("Titanic scene already exists.");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Ellis's view", typeof(Camera), typeof(AudioListener));
        camera.tag = "MainCamera";
        new GameObject("Where You Left Me").AddComponent<TitanicController>();
        if (!EditorSceneManager.SaveScene(scene, Scene)) throw new IOException(Scene);
    }

    [MenuItem("Neverwas/Build Titanic Windows player")]
    public static void Build()
    {
        var id = Environment.GetEnvironmentVariable("NW_BUILD") ?? "local";
        if (id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || string.IsNullOrEmpty(id))
            throw new ArgumentException("Invalid build id");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { Scene },
            target = BuildTarget.StandaloneWindows64,
            locationPathName = Path.GetFullPath("../Builds/Titanic-" + id + "/Neverwas.exe"),
            options = id.StartsWith("dev-", StringComparison.Ordinal) ? BuildOptions.Development : BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded) throw new Exception(report.summary.result.ToString());
        Debug.Log("Titanic built " + report.summary.outputPath);
    }
}
