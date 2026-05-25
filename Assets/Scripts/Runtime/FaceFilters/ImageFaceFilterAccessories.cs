using UnityEngine;
using UnityEngine.Rendering;

namespace UnityEngine.XR.ARFoundation.Samples
{
    /// <summary>
    /// Places custom 2D filter art on tracked faces using transparent sprites.
    /// </summary>
    public static class ImageFaceFilterAccessories
    {
        const int k_SortingOrder = 200;
        const float k_FaceWidthMeters = 0.14f;
        static Material s_SpriteMaterial;

        public static GameObject Create(string filterId, Transform faceTransform, float faceScale)
        {
            if (!FaceFilterSpriteLibrary.TryGetSprites(filterId, out var earsSprite, out var noseSprite))
            {
                Debug.LogWarning($"Missing art: Resources/FaceFilters/{filterId}/");
                return null;
            }

            var scale = Mathf.Max(0.75f, faceScale);
            var root = new GameObject($"{filterId}Filter");
            root.transform.SetParent(faceTransform, false);
            root.AddComponent<BillboardToCamera>();

            // Forehead / ears — slightly in front of the face mesh
            CreateSprite(
                root.transform,
                "Ears",
                earsSprite,
                new Vector3(0f, 0.068f * scale, 0.018f),
                k_FaceWidthMeters * 1.35f * scale);

            // Nose — sits on the nose bridge
            CreateSprite(
                root.transform,
                "Nose",
                noseSprite,
                new Vector3(0f, -0.018f * scale, 0.055f),
                k_FaceWidthMeters * 0.55f * scale);

            return root;
        }

        static void CreateSprite(Transform parent, string name, Sprite sprite, Vector3 localPosition, float targetWidthMeters)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = k_SortingOrder;
            renderer.material = CreateSpriteMaterial(sprite.texture);
            renderer.color = Color.white;

            var spriteWidth = sprite.bounds.size.x;
            if (spriteWidth > 0.0001f)
            {
                var uniformScale = targetWidthMeters / spriteWidth;
                go.transform.localScale = new Vector3(uniformScale, uniformScale, 1f);
            }
        }

        public static Material CreateSpriteMaterial(Texture texture)
        {
            EnsureSpriteMaterial();
            var material = new Material(s_SpriteMaterial);
            material.mainTexture = texture;
            if (material.HasProperty("_BaseMap"))
                material.SetTexture("_BaseMap", texture);
            return material;
        }

        static void EnsureSpriteMaterial()
        {
            if (s_SpriteMaterial != null)
                return;

            var shader = Shader.Find("Sprites/Default");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Unlit");

            s_SpriteMaterial = new Material(shader);
            if (s_SpriteMaterial.HasProperty("_Surface"))
            {
                s_SpriteMaterial.SetFloat("_Surface", 1f);
                s_SpriteMaterial.SetFloat("_Blend", 0f);
                s_SpriteMaterial.SetFloat("_AlphaClip", 0f);
                s_SpriteMaterial.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                s_SpriteMaterial.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                s_SpriteMaterial.SetFloat("_ZWrite", 0f);
                s_SpriteMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                s_SpriteMaterial.renderQueue = (int)RenderQueue.Transparent;
            }
        }

        public sealed class BillboardToCamera : MonoBehaviour
        {
            Camera m_Camera;

            void Awake()
            {
                m_Camera = Camera.main;
            }

            void LateUpdate()
            {
                if (m_Camera == null)
                    m_Camera = Camera.main;
                if (m_Camera == null)
                    return;

                var toCamera = m_Camera.transform.position - transform.position;
                if (toCamera.sqrMagnitude < 0.0001f)
                    return;

                transform.rotation = Quaternion.LookRotation(-toCamera.normalized, Vector3.up);
            }
        }
    }
}
