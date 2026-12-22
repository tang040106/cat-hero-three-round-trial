using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class WebGLProjectSetup
{
    private const string ScenePath = "Assets/Scenes/Main.unity";
    private const string BuildPath = "Builds/WebGL";
    private const string ResponsiveTemplate = "PROJECT:CatHeroResponsive";

    public static void Setup()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            if (!switched)
            {
                throw new Exception("Failed to switch active build target to WebGL.");
            }
        }

        ApplyWebGLTemplate();
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            throw new Exception("Failed to save Main scene.");
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("WEBGL_SETUP_OK target=" + EditorUserBuildSettings.activeBuildTarget +
                  " scene=" + ScenePath + " template=" + PlayerSettings.WebGL.template);
    }

    public static void BuildSmokeTest()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            throw new Exception("Active build target is not WebGL.");
        }

        ApplyWebGLTemplate();
        Directory.CreateDirectory(BuildPath);
        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = BuildPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception("WebGL build failed: " + report.summary.result);
        }

        Debug.Log("WEBGL_BUILD_OK sizeBytes=" + report.summary.totalSize +
                  " time=" + report.summary.totalTime +
                  " template=" + PlayerSettings.WebGL.template);
    }

    private static void ApplyWebGLTemplate()
    {
        PlayerSettings.WebGL.template = ResponsiveTemplate;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback = true;
        Debug.Log("WEBGL_TEMPLATE_SET=" + PlayerSettings.WebGL.template +
                  " decompressionFallback=" + PlayerSettings.WebGL.decompressionFallback);
    }
}