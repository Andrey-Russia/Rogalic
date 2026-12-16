#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Rogalik.Editor
{
    public static class DemoBuildTools
    {
        private const string SceneRoot = "Assets/_project/DemoGenerated/Scenes/";

        [MenuItem("Tools/Rogalik/Build Windows Demo")]
        public static void BuildWindows()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
            PlayerSettings.productName = "На дне удачи";
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            string output = Path.GetFullPath("Builds/Windows");
            Directory.CreateDirectory(output);
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { SceneRoot + "MainMenu.unity", SceneRoot + "RogalikDemo.unity" },
                locationPathName = Path.Combine(output, "Rogalik.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            string result = $"Build: {report.summary.result}; errors: {report.summary.totalErrors}; "
                + $"warnings: {report.summary.totalWarnings}; output: {output}";
            File.WriteAllText(Path.Combine(output, "BUILD_REPORT.txt"), result);
            if (report.summary.result != BuildResult.Succeeded) throw new InvalidOperationException(result);
            Debug.Log(result);
        }

        [MenuItem("Tools/Rogalik/Checks/Gameplay and Victory")]
        public static void CheckGameplay() => StartChecks("victory");

        [MenuItem("Tools/Rogalik/Checks/Defeat Screen")]
        public static void CheckDefeat() => StartChecks("defeat");

        private static void StartChecks(string mode)
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
            Directory.CreateDirectory("Logs");
            File.WriteAllText(Path.GetFullPath("Logs/RogalikSmokeTest.request"), mode);
            EditorSceneManager.OpenScene(SceneRoot + "RogalikDemo.unity");
            EditorApplication.isPlaying = true;
        }
    }
}
#endif

