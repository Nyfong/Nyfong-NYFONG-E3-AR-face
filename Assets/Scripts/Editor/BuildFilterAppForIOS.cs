using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace UnityEditor.XR.ARFoundation.Samples
{
    public static class BuildFilterAppForIOS
    {
        const string k_FilterScene = "Assets/Scenes/FilterOnlyApp/FilterOnlyApp.unity";
        const string k_OutputPath = "Builds/iOS";

        [MenuItem("Face Filters/Build iOS App (Filter Only)")]
        public static void BuildIOS()
        {
            var ok = BuildInternal();
            if (!Application.isBatchMode)
            {
                if (ok)
                {
                    EditorUtility.DisplayDialog(
                        "Face Filters — build OK",
                        "New iOS project exported.\n\n1. Delete old app on iPhone\n2. Double-click OPEN IN XCODE.command\n3. Run in Xcode",
                        "OK");
                }
                else
                {
                    EditorUtility.DisplayDialog(
                        "Face Filters — build FAILED",
                        "See Console window for errors.",
                        "OK");
                }
            }
            else
            {
                EditorApplication.Exit(ok ? 0 : 1);
            }
        }

        static bool BuildInternal()
        {
            if (!File.Exists(k_FilterScene))
            {
                Debug.LogError($"Missing scene: {k_FilterScene}");
                return false;
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(k_FilterScene, true)
            };

            PlayerSettings.productName = "Face Filters";

            if (Directory.Exists(k_OutputPath))
            {
                Debug.Log("Removing old iOS build folder...");
                FileUtil.DeleteFileOrDirectory(k_OutputPath);
                FileUtil.DeleteFileOrDirectory(k_OutputPath + ".meta");
                AssetDatabase.Refresh();
            }

            var options = new BuildPlayerOptions
            {
                scenes = new[] { k_FilterScene },
                locationPathName = k_OutputPath,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            var succeeded = report.summary.result == BuildResult.Succeeded;
            Debug.Log(succeeded
                ? "Face Filters iOS build succeeded."
                : $"Face Filters iOS build failed: {report.summary.result}");
            return succeeded;
        }

        [MenuItem("Face Filters/Use Filter-Only Scene In Build Settings")]
        public static void SetBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(k_FilterScene, true)
            };
            Debug.Log("Build Settings: FilterOnlyApp only.");
        }
    }
}
