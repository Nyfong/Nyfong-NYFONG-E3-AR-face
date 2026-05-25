using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace UnityEngine.XR.ARFoundation.Samples
{
    /// <summary>
    /// Ensures filter UI + front camera run as soon as the app starts.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class FaceFilterAppController : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnAppStart()
        {
            var faceManager = Object.FindAnyObjectByType<ARFaceManager>();
            if (faceManager == null)
                return;

            if (Object.FindAnyObjectByType<FaceFilterManager>() != null)
                return;

            var go = new GameObject("FaceFilterSystem");
            go.AddComponent<FaceFilterManager>();
            go.AddComponent<FaceFilterSelectorUI>();

            var cameraManager = Object.FindAnyObjectByType<ARCameraManager>();
            if (cameraManager != null)
                cameraManager.requestedFacingDirection = CameraFacingDirection.User;
        }
    }
}
