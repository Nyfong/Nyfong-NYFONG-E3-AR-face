using UnityEngine.UI;

namespace UnityEngine.XR.ARFoundation.Samples
{
    /// <summary>
    /// Simple on-screen filter picker (works reliably on iOS builds).
    /// </summary>
    [RequireComponent(typeof(FaceFilterManager))]
    public class FaceFilterSelectorUI : MonoBehaviour
    {
        FaceFilterManager m_Manager;
        GUIStyle m_ButtonStyle;
        GUIStyle m_LabelStyle;

        void Awake()
        {
            m_Manager = GetComponent<FaceFilterManager>();
        }

        void Start()
        {
            HideOldUi();
        }

        static void HideOldUi()
        {
            var faceInfo = GameObject.Find("Face Info");
            if (faceInfo != null)
                faceInfo.SetActive(false);

            var canvas = GameObject.Find("Canvas");
            if (canvas != null)
                canvas.SetActive(false);
        }

        void OnGUI()
        {
            EnsureStyles();

            const float barHeight = 200f;
            var bar = new Rect(0f, Screen.height - barHeight, Screen.width, barHeight);
            GUI.Box(bar, "");

            var titleRect = new Rect(bar.x + 8f, bar.y + 6f, bar.width - 16f, 36f);
            GUI.Label(titleRect, "Choose a filter", m_LabelStyle);

            var filters = FaceFilterManager.AvailableFilters;
            var columns = 4;
            var buttonWidth = (bar.width - 24f) / columns;
            var buttonHeight = 64f;
            var startY = bar.y + 48f;

            for (var i = 0; i < filters.Length; i++)
            {
                var col = i % columns;
                var row = i / columns;
                var rect = new Rect(
                    8f + col * buttonWidth,
                    startY + row * (buttonHeight + 8f),
                    buttonWidth - 6f,
                    buttonHeight);

                var filter = filters[i];
                if (GUI.Button(rect, GetLabel(filter), m_ButtonStyle))
                    m_Manager.SelectFilter(filter);
            }
        }

        void EnsureStyles()
        {
            if (m_ButtonStyle != null)
                return;

            m_ButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };

            m_LabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white }
            };
        }

        static string GetLabel(FaceFilterKind filter)
        {
            switch (filter)
            {
                case FaceFilterKind.Default: return "Normal";
                case FaceFilterKind.PopFace: return "Pop";
                case FaceFilterKind.RobotFace: return "Robot";
                case FaceFilterKind.FacetedHead: return "Faceted";
                case FaceFilterKind.PlasticeneHead: return "Plasto";
                case FaceFilterKind.Rollaball: return "Ball";
                case FaceFilterKind.JohnLemon: return "Lemon";
                case FaceFilterKind.CreateWithCode: return "Code";
                default: return filter.ToString();
            }
        }
    }
}
