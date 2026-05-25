using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace UnityEngine.XR.ARFoundation.Samples
{
    /// <summary>
    /// Hides the AR Foundation debug face mesh on spawned faces.
    /// </summary>
    [RequireComponent(typeof(ARFace))]
    public class FaceFilterFaceSetup : MonoBehaviour
    {
        void Awake()
        {
            HideDebugFaceMesh();
        }

        public void HideDebugFaceMesh()
        {
            var meshVisualizer = GetComponent<ARFaceMeshVisualizer>();
            if (meshVisualizer != null)
                meshVisualizer.enabled = false;

            var materialSwitcher = GetComponent<FaceMaterialSwitcher>();
            if (materialSwitcher != null)
                materialSwitcher.enabled = false;

            var meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
                meshRenderer.enabled = false;
        }
    }
}
