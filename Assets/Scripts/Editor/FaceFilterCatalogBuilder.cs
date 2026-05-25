using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.ARFoundation.Samples;

namespace UnityEditor.XR.ARFoundation.Samples
{
    public static class FaceFilterCatalogBuilder
    {
        const string k_CatalogPath = "Assets/Resources/FaceFilterCatalog.asset";
        const string k_AssetsRoot = "Assets/AR face Assets";

        [MenuItem("Face Filters/Setup AR Face Assets Catalog")]
        public static void BuildCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<FaceFilterCatalog>(k_CatalogPath);
            if (catalog == null)
            {
                Directory.CreateDirectory("Assets/Resources");
                catalog = ScriptableObject.CreateInstance<FaceFilterCatalog>();
                AssetDatabase.CreateAsset(catalog, k_CatalogPath);
            }

            catalog.entries = new[]
            {
                Entry(FaceFilterKind.PopFace, FaceFilterApplyMode.FaceMeshMaterial,
                    faceMaterial: Load<Material>($"{k_AssetsRoot}/Face Textures/Pop Face/PopFace.mat")),
                Entry(FaceFilterKind.RobotFace, FaceFilterApplyMode.FaceMeshMaterial,
                    faceMaterial: Load<Material>($"{k_AssetsRoot}/Face Textures/Robot Face/Materials/Robot_Albedo.mat")),
                Entry(FaceFilterKind.FacetedHead, FaceFilterApplyMode.HeadModel,
                    headModel: LoadModel($"{k_AssetsRoot}/3D Heads/Faceted Head/FacitedHead.FBX"), headScale: 1f),
                Entry(FaceFilterKind.PlasticeneHead, FaceFilterApplyMode.HeadModel,
                    headModel: LoadModel($"{k_AssetsRoot}/3D Heads/Plasticene Head/Plasto_Head.FBX"), headScale: 1f),
                Entry(FaceFilterKind.Rollaball, FaceFilterApplyMode.ImageOverlay,
                    overlaySprite: Load<Sprite>($"{k_AssetsRoot}/Images/rollaball.png")),
                Entry(FaceFilterKind.JohnLemon, FaceFilterApplyMode.ImageOverlay,
                    overlaySprite: Load<Sprite>($"{k_AssetsRoot}/Images/johnlemon.png")),
                Entry(FaceFilterKind.CreateWithCode, FaceFilterApplyMode.ImageOverlay,
                    overlaySprite: Load<Sprite>($"{k_AssetsRoot}/Images/createwithcode.png")),
            };

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            AssignCatalogToScene(catalog);

            EditorUtility.DisplayDialog(
                "Face Filters",
                "AR Face Assets catalog created at Resources/FaceFilterCatalog.asset.\n\nRebuild iOS to test on device.",
                "OK");
        }

        static FaceFilterCatalog.Entry Entry(
            FaceFilterKind kind,
            FaceFilterApplyMode mode,
            Material faceMaterial = null,
            GameObject headModel = null,
            Sprite overlaySprite = null,
            float headScale = 1f)
        {
            return new FaceFilterCatalog.Entry
            {
                kind = kind,
                mode = mode,
                faceMaterial = faceMaterial,
                headModel = headModel,
                overlaySprite = overlaySprite,
                headScale = headScale
            };
        }

        static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
                Debug.LogWarning($"Face Filters: Missing asset at {path}");
            return asset;
        }

        static GameObject LoadModel(string fbxPath)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
        }

        static void AssignCatalogToScene(FaceFilterCatalog catalog)
        {
            var manager = Object.FindAnyObjectByType<FaceFilterManager>();
            if (manager == null)
                return;

            var so = new SerializedObject(manager);
            so.FindProperty("m_Catalog").objectReferenceValue = catalog;
            so.FindProperty("m_StartingFilter").enumValueIndex = (int)FaceFilterKind.PopFace;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(manager);
        }
    }
}
