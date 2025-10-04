using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public class BuildScript
{
    static string[] GetScenes()
    {
        return new string[]
        {
            "Assets/Scenes/MainScene.unity"
        };
    }
    
    [MenuItem("Build/Build iOS")]
    public static void BuildIOS()
    {
        string buildPath = "Builds/iOS";
        Directory.CreateDirectory(buildPath);
        
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = GetScenes();
        buildPlayerOptions.locationPathName = buildPath;
        buildPlayerOptions.target = BuildTarget.iOS;
        buildPlayerOptions.options = BuildOptions.None;
        
        Debug.Log("Building iOS...");
        var report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log("✅ iOS build succeeded: " + report.summary.totalSize + " bytes");
        }
        else
        {
            Debug.LogError("❌ iOS build failed");
        }
    }
    
    [MenuItem("Build/Build Android")]
    public static void BuildAndroid()
    {
        string buildPath = "Builds/ARMemoryJournal.apk";
        Directory.CreateDirectory("Builds");
        
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = GetScenes();
        buildPlayerOptions.locationPathName = buildPath;
        buildPlayerOptions.target = BuildTarget.Android;
        buildPlayerOptions.options = BuildOptions.None;
        
        Debug.Log("Building Android...");
        var report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log("✅ Android build succeeded: " + report.summary.totalSize + " bytes");
            Debug.Log("APK location: " + Path.GetFullPath(buildPath));
        }
        else
        {
            Debug.LogError("❌ Android build failed");
        }
    }
    
    // Command line build
    public static void BuildFromCommandLine()
    {
        string[] args = Environment.GetCommandLineArgs();
        string buildTarget = "Android"; // Default
        
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "-buildTarget" && i + 1 < args.Length)
            {
                buildTarget = args[i + 1];
            }
        }
        
        if (buildTarget.ToLower() == "ios")
        {
            BuildIOS();
        }
        else
        {
            BuildAndroid();
        }
    }
}

