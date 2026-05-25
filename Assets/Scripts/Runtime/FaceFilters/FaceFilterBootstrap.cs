using UnityEngine.SceneManagement;

namespace UnityEngine.XR.ARFoundation.Samples
{
    /// <summary>
    /// Installs the filter UI whenever a face-tracking scene loads (e.g. after tapping Face Mesh in the menu).
    /// </summary>
    public static class FaceFilterBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryInstallFilterSystem();
        }

        public static void TryInstallFilterSystem()
        {
            if (Object.FindAnyObjectByType<FaceFilterManager>() != null)
                return;

            if (Object.FindAnyObjectByType<UnityEngine.XR.ARFoundation.ARFaceManager>() == null)
                return;

            var go = new GameObject("FaceFilterSystem");
            go.AddComponent<FaceFilterManager>();
            go.AddComponent<FaceFilterSelectorUI>();
        }
    }
}
