using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public static class AndroidApkBuilder
{
    private const string Request = "Library/BuildAndroidApk.request";
    private const string Output = @"C:\Users\acer\Documents\Codex\2026-12-12\files-mentioned-by-the-user-codex\outputs\Android";
    static AndroidApkBuilder() { EditorApplication.update += CheckRequest; }
    private static void CheckRequest()
    {
        if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer) return;
        File.Delete(Request);
        EditorApplication.delayCall += Build;
    }
    [MenuItem("Tools/Build Android APK")]
    public static void Build()
    {
        Directory.CreateDirectory(Output);
        var status = Path.Combine(Output, "build-status.txt");
        File.WriteAllText(status, "BUILDING " + DateTime.Now.ToString("s"));
        bool oldBundle = EditorUserBuildSettings.buildAppBundle;
        bool oldExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        bool oldKeystore = PlayerSettings.Android.useCustomKeystore;
        try
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android)) throw new Exception("Could not select Android build target");
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            // Local installable APK signed by Unity's Android debug key.
            PlayerSettings.Android.useCustomKeystore = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new [] { "Assets/Scenes/MainMenuScene.unity", "Assets/Scenes/GameScene.unity" },
                locationPathName = Path.Combine(Output, "Avatar-Path-of-the-Elements.apk"),
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            File.WriteAllText(status, report.summary.result + "\nErrors: " + report.summary.totalErrors + "\nSize: " + report.summary.totalSize + "\nDuration: " + report.summary.totalTime);
            using (var log = new StreamWriter(Path.Combine(Output, "build-messages.txt")))
                foreach (var step in report.steps)
                    foreach (var message in step.messages)
                        if (message.type == LogType.Error || message.type == LogType.Exception || message.type == LogType.Warning) log.WriteLine(message.type + ": " + message.content);
        }
        catch (Exception e) { File.WriteAllText(status, "FAILED\n" + e); Debug.LogException(e); }
        finally {
            EditorUserBuildSettings.buildAppBundle = oldBundle;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = oldExport;
            PlayerSettings.Android.useCustomKeystore = oldKeystore;
        }
    }
}
