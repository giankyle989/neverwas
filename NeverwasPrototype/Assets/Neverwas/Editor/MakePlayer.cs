using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class MakePlayer
{
    const string Scene = "Assets/Neverwas/Scenes/LetterRoom.unity";

    [MenuItem("Neverwas/Build Windows player")]
    public static void Build()
    {
        var id = Environment.GetEnvironmentVariable("NW_BUILD") ?? "local";
        if (string.IsNullOrWhiteSpace(id) || id == "." || id == ".." || id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("Invalid build id");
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
