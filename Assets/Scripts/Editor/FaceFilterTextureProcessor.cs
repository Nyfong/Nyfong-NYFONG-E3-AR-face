using System.IO;
using UnityEditor;
using UnityEngine;

namespace UnityEditor.XR.ARFoundation.Samples
{
    /// <summary>
    /// Strips solid white backgrounds from filter PNGs so they render transparent in AR.
    /// </summary>
    public static class FaceFilterTextureProcessor
    {
        const int k_WhiteThreshold = 235;
        const string k_ResourcesRoot = "Assets/Resources/FaceFilters";
        const string k_ArtRoot = "Assets/Art/FaceFilters";

        [MenuItem("Face Filters/Fix Filter PNG Transparency (Remove White Background)")]
        public static void ProcessAllFilterTextures()
        {
            var count = 0;
            if (Directory.Exists(k_ResourcesRoot))
                count += ProcessFolder(k_ResourcesRoot);
            if (Directory.Exists(k_ArtRoot))
                count += ProcessFolder(k_ArtRoot);

            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog(
                "Face Filters",
                $"Processed {count} PNG(s). White backgrounds converted to transparency.\n\nRebuild iOS after this.",
                "OK");
        }

        static int ProcessFolder(string root)
        {
            var count = 0;
            foreach (var path in Directory.GetFiles(root, "*.png", SearchOption.AllDirectories))
            {
                if (ProcessTexture(path))
                    count++;
            }
            return count;
        }

        static bool ProcessTexture(string assetPath)
        {
            var fullPath = Path.GetFullPath(assetPath);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
                return false;

            var wasReadable = importer.isReadable;
            if (!wasReadable)
            {
                importer.isReadable = true;
                importer.SaveAndReimport();
            }

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (texture == null)
                return false;

            var pixels = texture.GetPixels();
            var changed = 0;
            for (var i = 0; i < pixels.Length; i++)
            {
                var p = pixels[i];
                if (p.r >= k_WhiteThreshold / 255f &&
                    p.g >= k_WhiteThreshold / 255f &&
                    p.b >= k_WhiteThreshold / 255f)
                {
                    pixels[i] = new Color(p.r, p.g, p.b, 0f);
                    changed++;
                }
            }

            if (changed == 0)
                return false;

            var output = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
            output.SetPixels(pixels);
            output.Apply();
            File.WriteAllBytes(fullPath, output.EncodeToPNG());
            Object.DestroyImmediate(output);

            importer.isReadable = wasReadable;
            importer.alphaIsTransparency = true;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.SaveAndReimport();

            Debug.Log($"Face Filters: {assetPath} — {changed} pixels made transparent.");
            return true;
        }
    }
}
