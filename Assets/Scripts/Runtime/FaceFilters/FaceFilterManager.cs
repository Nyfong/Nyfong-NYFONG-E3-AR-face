using System.Collections.Generic;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace UnityEngine.XR.ARFoundation.Samples
{
    /// <summary>
    /// Switches AR Face Assets filters (textures, 3D heads, image overlays) on tracked faces.
    /// Filter logic is in this file (no separate applier class).
    /// </summary>
    public class FaceFilterManager : MonoBehaviour
    {
        [SerializeField]
        FaceFilterKind m_StartingFilter = FaceFilterKind.PopFace;

        [SerializeField]
        FaceFilterCatalog m_Catalog;

        ARFaceManager m_FaceManager;
        FaceFilterKind m_CurrentFilter;
        readonly Dictionary<TrackableId, FaceFilterState> m_FaceStates = new Dictionary<TrackableId, FaceFilterState>();

        public FaceFilterKind currentFilter => m_CurrentFilter;

        public static FaceFilterKind[] AvailableFilters { get; } =
        {
            FaceFilterKind.Default,
            FaceFilterKind.PopFace,
            FaceFilterKind.RobotFace,
            FaceFilterKind.FacetedHead,
            FaceFilterKind.PlasticeneHead,
            FaceFilterKind.Rollaball,
            FaceFilterKind.JohnLemon,
            FaceFilterKind.CreateWithCode
        };

        class FaceFilterState
        {
            public GameObject accessoryRoot;
            public Material originalMaterial;
            public bool originalRendererEnabled;
            public float faceScale = 1f;
        }

        void Awake()
        {
            m_FaceManager = FindAnyObjectByType<ARFaceManager>();
            m_CurrentFilter = m_StartingFilter;

            if (m_Catalog == null)
                m_Catalog = Resources.Load<FaceFilterCatalog>("FaceFilterCatalog");
        }

        void Start()
        {
            if (m_FaceManager == null)
                m_FaceManager = FindAnyObjectByType<ARFaceManager>();

            ApplyFilterToAllFaces();
        }

        void OnEnable()
        {
            if (m_FaceManager == null)
                return;

            m_FaceManager.trackablesChanged.AddListener(OnFacesChanged);
            ApplyFilterToAllFaces();
        }

        void OnDisable()
        {
            if (m_FaceManager != null)
                m_FaceManager.trackablesChanged.RemoveListener(OnFacesChanged);
        }

        void OnFacesChanged(ARTrackablesChangedEventArgs<ARFace> eventArgs)
        {
            foreach (var face in eventArgs.added)
                ApplyFilter(face);

            foreach (var face in eventArgs.updated)
                ApplyFilter(face);

            foreach (var (_, face) in eventArgs.removed)
            {
                if (m_FaceStates.TryGetValue(face.trackableId, out var state))
                {
                    if (state.accessoryRoot != null)
                        Destroy(state.accessoryRoot);
                    m_FaceStates.Remove(face.trackableId);
                }
            }
        }

        public void SelectFilter(FaceFilterKind filter)
        {
            m_CurrentFilter = filter;
            ApplyFilterToAllFaces();
        }

        public void SelectFilterByIndex(int index)
        {
            if (index < 0 || index >= AvailableFilters.Length)
                return;

            SelectFilter(AvailableFilters[index]);
        }

        void ApplyFilterToAllFaces()
        {
            if (m_FaceManager == null)
                return;

            foreach (var face in m_FaceManager.trackables)
                ApplyFilter(face);
        }

        void LateUpdate()
        {
            if (m_CurrentFilter == FaceFilterKind.Default || m_FaceManager == null || m_Catalog == null)
                return;

            if (!m_Catalog.TryGetEntry(m_CurrentFilter, out var entry))
                return;

            if (entry.mode != FaceFilterApplyMode.FaceMeshMaterial)
                return;

            foreach (var face in m_FaceManager.trackables)
            {
                var meshVisualizer = face.GetComponent<ARFaceMeshVisualizer>();
                if (meshVisualizer != null && !meshVisualizer.enabled)
                    meshVisualizer.enabled = true;

                var meshRenderer = face.GetComponent<MeshRenderer>();
                if (meshRenderer != null && entry.faceMaterial != null)
                {
                    meshRenderer.enabled = true;
                    meshRenderer.sharedMaterial = entry.faceMaterial;
                }
            }
        }

        void ApplyFilter(ARFace face)
        {
            if (face == null)
                return;

            if (!m_FaceStates.TryGetValue(face.trackableId, out var state))
            {
                var renderer = face.GetComponent<MeshRenderer>();
                state = new FaceFilterState
                {
                    originalMaterial = renderer != null ? renderer.sharedMaterial : null,
                    originalRendererEnabled = renderer != null && renderer.enabled,
                    faceScale = EstimateFaceScale(face)
                };
                m_FaceStates.Add(face.trackableId, state);
            }
            else
            {
                state.faceScale = EstimateFaceScale(face);
            }

            if (state.accessoryRoot != null)
            {
                Destroy(state.accessoryRoot);
                state.accessoryRoot = null;
            }

            if (m_CurrentFilter == FaceFilterKind.Default || m_Catalog == null)
            {
                ApplyDefault(face, state.originalMaterial, state.originalRendererEnabled);
                return;
            }

            if (!m_Catalog.TryGetEntry(m_CurrentFilter, out var entry))
            {
                Debug.LogWarning($"Face Filters: No catalog entry for {m_CurrentFilter}");
                ApplyDefault(face, state.originalMaterial, state.originalRendererEnabled);
                return;
            }

            state.accessoryRoot = ApplyEntry(face, entry, state.faceScale);
        }

        static GameObject ApplyEntry(ARFace face, FaceFilterCatalog.Entry entry, float faceScale)
        {
            switch (entry.mode)
            {
                case FaceFilterApplyMode.FaceMeshMaterial:
                    ApplyFaceMaterial(face, entry.faceMaterial);
                    return null;

                case FaceFilterApplyMode.HeadModel:
                    HideFaceMesh(face);
                    return SpawnHeadModel(face.transform, entry.headModel, entry.headScale, faceScale);

                case FaceFilterApplyMode.ImageOverlay:
                    HideFaceMesh(face);
                    return CreateImageOverlay(face.transform, entry.overlaySprite, faceScale);

                default:
                    HideFaceMesh(face);
                    return null;
            }
        }

        static void ApplyDefault(ARFace face, Material originalMaterial, bool originalRendererEnabled)
        {
            HideFaceMesh(face);
            var renderer = face.GetComponent<MeshRenderer>();
            if (renderer == null)
                return;

            renderer.enabled = originalRendererEnabled;
            if (originalMaterial != null)
                renderer.sharedMaterial = originalMaterial;
        }

        static void ApplyFaceMaterial(ARFace face, Material material)
        {
            if (material == null)
            {
                HideFaceMesh(face);
                return;
            }

            var materialSwitcher = face.GetComponent<FaceMaterialSwitcher>();
            if (materialSwitcher != null)
                materialSwitcher.enabled = false;

            var meshVisualizer = face.GetComponent<ARFaceMeshVisualizer>();
            if (meshVisualizer != null)
                meshVisualizer.enabled = true;

            var meshRenderer = face.GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.enabled = true;
                meshRenderer.sharedMaterial = material;
            }
        }

        static void HideFaceMesh(ARFace face)
        {
            var setup = face.GetComponent<FaceFilterFaceSetup>();
            if (setup == null)
                setup = face.gameObject.AddComponent<FaceFilterFaceSetup>();
            setup.HideDebugFaceMesh();
        }

        static GameObject SpawnHeadModel(Transform faceTransform, GameObject headModel, float headScale, float faceScale)
        {
            if (headModel == null)
                return null;

            var instance = Instantiate(headModel, faceTransform);
            instance.name = headModel.name + "Filter";
            var scale = Mathf.Max(0.5f, headScale * faceScale);
            instance.transform.localPosition = new Vector3(0f, 0f, 0.02f);
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one * scale;
            return instance;
        }

        static GameObject CreateImageOverlay(Transform faceTransform, Sprite sprite, float faceScale)
        {
            if (sprite == null)
                return null;

            var root = new GameObject("ImageOverlayFilter");
            root.transform.SetParent(faceTransform, false);
            root.AddComponent<ImageFaceFilterAccessories.BillboardToCamera>();

            var go = new GameObject("Overlay");
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = new Vector3(0f, 0.02f, 0.04f);

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 200;
            renderer.material = ImageFaceFilterAccessories.CreateSpriteMaterial(sprite.texture);

            var scale = Mathf.Max(0.75f, faceScale) * 0.22f;
            var spriteWidth = sprite.bounds.size.x;
            if (spriteWidth > 0.0001f)
            {
                var uniformScale = scale / spriteWidth;
                go.transform.localScale = new Vector3(uniformScale, uniformScale, 1f);
            }

            return root;
        }

        static float EstimateFaceScale(ARFace face)
        {
            if (face.vertices.IsCreated && face.vertices.Length > 0)
            {
                var min = face.vertices[0];
                var max = face.vertices[0];
                for (var i = 1; i < face.vertices.Length; i++)
                {
                    var v = face.vertices[i];
                    min = Vector3.Min(min, v);
                    max = Vector3.Max(max, v);
                }

                var width = (max.x - min.x) * face.transform.lossyScale.x;
                if (width > 0.001f)
                    return width / 0.14f;
            }

            return 1f;
        }
    }
}
