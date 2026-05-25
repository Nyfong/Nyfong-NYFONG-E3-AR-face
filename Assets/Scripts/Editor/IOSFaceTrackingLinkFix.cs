#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace UnityEditor.XR.ARFoundation.Samples
{
    /// <summary>
    /// Ensures libUnityARKitFaceTracking.a is copied and linked for face filter builds.
    /// Unity sometimes omits this library when building from batch mode.
    /// </summary>
    static class IOSFaceTrackingLinkFix
    {
        const string k_LibFileName = "libUnityARKitFaceTracking.a";
        const string k_LibProjectPath = "Libraries/com.unity.xr.arkit/Runtime/iOS/Xcode2600/" + k_LibFileName;

        [PostProcessBuild(999)]
        public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
        {
            if (target != BuildTarget.iOS)
                return;

            var sourceLib = FindSourceLibrary();
            if (string.IsNullOrEmpty(sourceLib))
            {
                Debug.LogError($"Face Filters: Could not find {k_LibFileName}. Face tracking will not work on device.");
                return;
            }

            var destDir = Path.Combine(pathToBuiltProject, "Libraries/com.unity.xr.arkit/Runtime/iOS/Xcode2600");
            Directory.CreateDirectory(destDir);
            File.Copy(sourceLib, Path.Combine(destDir, k_LibFileName), true);

            var projectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);

            var frameworkTarget = project.GetUnityFrameworkTargetGuid();
            var libGuid = project.FindFileGuidByProjectPath(k_LibProjectPath);
            if (string.IsNullOrEmpty(libGuid))
                libGuid = project.AddFile(k_LibProjectPath, k_LibProjectPath, PBXSourceTree.Source);

            project.AddFileToBuild(frameworkTarget, libGuid);
            project.WriteToFile(projectPath);

            Debug.Log($"Face Filters: Linked {k_LibFileName} for iOS face tracking.");
        }

        static string FindSourceLibrary()
        {
            foreach (var guid in AssetDatabase.FindAssets(Path.GetFileNameWithoutExtension(k_LibFileName)))
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                if (assetPath.EndsWith(k_LibFileName))
                    return Path.GetFullPath(assetPath);
            }

            return null;
        }
    }
}
#endif
