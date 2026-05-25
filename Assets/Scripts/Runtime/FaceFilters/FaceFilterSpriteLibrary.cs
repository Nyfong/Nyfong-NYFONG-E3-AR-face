using UnityEngine;

namespace UnityEngine.XR.ARFoundation.Samples
{
    /// <summary>
    /// Loads custom 2D filter art from Resources/FaceFilters/.
    /// </summary>
    public static class FaceFilterSpriteLibrary
    {
        public static readonly string[] FilterIds =
        {
            "Bunny",
            "Kitten",
            "Panda",
            "Bear",
            "Fox",
            "Wolf"
        };

        public static bool TryGetSprites(string filterId, out Sprite ears, out Sprite nose)
        {
            ears = Resources.Load<Sprite>($"FaceFilters/{filterId}/{filterId}_ears");
            nose = Resources.Load<Sprite>($"FaceFilters/{filterId}/{filterId}_nose");
            return ears != null && nose != null;
        }
    }
}
