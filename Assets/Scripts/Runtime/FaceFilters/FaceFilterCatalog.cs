using UnityEngine;

namespace UnityEngine.XR.ARFoundation.Samples
{
    public enum FaceFilterKind
    {
        Default,
        PopFace,
        RobotFace,
        FacetedHead,
        PlasticeneHead,
        Rollaball,
        JohnLemon,
        CreateWithCode
    }

    public enum FaceFilterApplyMode
    {
        None,
        FaceMeshMaterial,
        HeadModel,
        ImageOverlay
    }

    [CreateAssetMenu(fileName = "FaceFilterCatalog", menuName = "Face Filters/AR Face Assets Catalog")]
    public class FaceFilterCatalog : ScriptableObject
    {
        [System.Serializable]
        public struct Entry
        {
            public FaceFilterKind kind;
            public FaceFilterApplyMode mode;
            public Material faceMaterial;
            public GameObject headModel;
            public Sprite overlaySprite;
            [Tooltip("Local scale multiplier for 3D head models.")]
            public float headScale;
        }

        public Entry[] entries;

        public bool TryGetEntry(FaceFilterKind kind, out Entry entry)
        {
            if (entries != null)
            {
                foreach (var e in entries)
                {
                    if (e.kind == kind)
                    {
                        entry = e;
                        return true;
                    }
                }
            }

            entry = default;
            return false;
        }
    }
}
