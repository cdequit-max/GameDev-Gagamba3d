using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.EditorTools
{
    public static class BuildGameTool
    {
        private const string MainScenePath = "Assets/Skyden_Games/Low Poly Environment/Scenes/Level Design.unity";
        private const string OutputFolder = "Build/GagambaFight3D";
        private const string ExeName = "GagambaFight3D.exe";

        [MenuItem("Tools/Build Gagamba Fight 3D (.exe)")]
        public static void BuildWindowsFromMenu()
        {
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("BuildGameTool: Exit Play Mode before building.");
                return;
            }

            BuildWindowsInternal(revealInExplorer: true, exitOnFail: false);
        }

        public static void BuildWindowsCli()
        {
            BuildWindowsInternal(revealInExplorer: false, exitOnFail: true);
        }

        private static void BuildWindowsInternal(bool revealInExplorer, bool exitOnFail)
        {
            if (!File.Exists(MainScenePath))
            {
                Debug.LogError($"BuildGameTool: Scene not found at '{MainScenePath}'.");
                if (exitOnFail) EditorApplication.Exit(1);
                return;
            }

            if (!Application.isBatchMode)
            {
                Scene active = SceneManager.GetActiveScene();
                if (active.IsValid() && active.isDirty)
                {
                    EditorSceneManager.SaveScene(active);
                }
            }

            PlayerSettings.companyName = "GagambaStudio";
            PlayerSettings.productName = "Gagamba Fight 3D";
            PlayerSettings.defaultIsNativeResolution = true;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.allowFullscreenSwitch = true;

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };

            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string fullOutputDir = Path.Combine(projectRoot, OutputFolder);
            Directory.CreateDirectory(fullOutputDir);
            string exePath = Path.Combine(fullOutputDir, ExeName);

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[] { MainScenePath },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"BuildGameTool: Windows EXE build SUCCEEDED! Output: {exePath} ({summary.totalSize / (1024f * 1024f):0.0} MB)");
                if (revealInExplorer && !Application.isBatchMode)
                {
                    EditorUtility.RevealInFinder(exePath);
                }
                if (exitOnFail) EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError($"BuildGameTool: Build FAILED with result '{summary.result}' ({summary.totalErrors} errors).");
                if (exitOnFail) EditorApplication.Exit(1);
            }
        }
    }
}
