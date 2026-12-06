using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace AxoFootball
{
    /// <summary>Creates a clean original broadcast-style score HUD and team-pick screen at runtime.</summary>
    public class AxoFootballMatchPresentation : MonoBehaviour
    {
        [SerializeField] private FootballMatchManager matchManager;
        [SerializeField] private FootballTeamSelection teamSelection;
        [SerializeField] private string homeClubName = "AXO BLUE FC";
        [SerializeField] private string awayClubName = "AXO PURPLE FC";
        [SerializeField] private Color homeColor = new Color(0.08f, 0.32f, 0.88f);
        [SerializeField] private Color awayColor = new Color(0.42f, 0.12f, 0.72f);
        [SerializeField] private bool createOnStart = true;

        private Text homeScore, awayScore, clock, status, homeName, awayName, selectionTitle;
        private GameObject selectionPanel;

        private void Start()
        {
            if (createOnStart) BuildInterface();
        }

        private void Update()
        {
            if (matchManager != null)
            {
                if (homeScore != null) homeScore.text = matchManager.HomeScore.ToString();
                if (awayScore != null) awayScore.text = matchManager.AwayScore.ToString();
                if (clock != null)
                {
                    int seconds = Mathf.CeilToInt(matchManager.TimeRemaining);
                    clock.text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
                }
            }
        }

        [ContextMenu("Build AxoFootball HUD")]
        public void BuildInterface()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObject = new GameObject("AxoFootball Canvas");
                canvas = canvasObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
                canvasObject.AddComponent<GraphicRaycaster>();
            }

            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject events = new GameObject("EventSystem");
                events.AddComponent<EventSystem>();
                events.AddComponent<StandaloneInputModule>();
            }

            RectTransform root = canvas.GetComponent<RectTransform>();
            GameObject top = Panel("Axo Scoreboard", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -24f), new Vector2(620f, 108f), new Color(0.025f, 0.04f, 0.09f, 0.92f));
            homeName = Label("Home Club", top.transform, homeClubName, 24, TextAnchor.MiddleCenter, homeColor,
                new Vector2(0.08f, 0f), new Vector2(0.35f, 1f));
            awayName = Label("Away Club", top.transform, awayClubName, 24, TextAnchor.MiddleCenter, awayColor,
                new Vector2(0.65f, 0f), new Vector2(0.92f, 1f));
            homeScore = Label("Home Score", top.transform, "0", 48, TextAnchor.MiddleCenter, Color.white,
                new Vector2(0.35f, 0.12f), new Vector2(0.45f, 0.88f));
            awayScore = Label("Away Score", top.transform, "0", 48, TextAnchor.MiddleCenter, Color.white,
                new Vector2(0.55f, 0.12f), new Vector2(0.65f, 0.88f));
            clock = Label("Match Clock", top.transform, "05:00", 22, TextAnchor.MiddleCenter, new Color(0.9f, 0.94f, 1f),
                new Vector2(0.44f, 0.08f), new Vector2(0.56f, 0.42f));
            status = Label("Match Status", root, "AXOFOOTBALL • MAÇ GÜNÜ", 20, TextAnchor.MiddleCenter, Color.white,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -145f), new Vector2(560f, 42f));

            selectionPanel = Panel("Team Selection", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(720f, 390f), new Color(0.02f, 0.035f, 0.08f, 0.96f));
            selectionTitle = Label("Selection Title", selectionPanel.transform, "TAKIMINI SEÇ", 42,
                TextAnchor.MiddleCenter, Color.white, new Vector2(0.1f, 0.68f), new Vector2(0.9f, 0.94f));
            CreateTeamButton(selectionPanel.transform, homeClubName, homeColor, new Vector2(0.06f, 0.2f),
                new Vector2(0.47f, 0.62f), true);
            CreateTeamButton(selectionPanel.transform, awayClubName, awayColor, new Vector2(0.53f, 0.2f),
                new Vector2(0.94f, 0.62f), false);
        }

        private void CreateTeamButton(Transform parent, string label, Color color, Vector2 min, Vector2 max, bool home)
        {
            GameObject buttonObject = new GameObject(label + " Button");
            buttonObject.transform.SetParent(parent, false);
            Image image = buttonObject.AddComponent<Image>();
            image.color = color;
            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            Label("Button Label", buttonObject.transform, label, 28, TextAnchor.MiddleCenter, Color.white,
                Vector2.zero, Vector2.one);
            button.onClick.AddListener(() =>
            {
                if (teamSelection != null)
                {
                    if (home) teamSelection.SelectHomeTeam(); else teamSelection.SelectAwayTeam();
                }
                if (selectionPanel != null) selectionPanel.SetActive(false);
                if (status != null) status.text = label + " • MAÇA HAZIR";
            });
        }

        private GameObject Panel(string objectName, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 anchoredPosition, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(objectName);
            panel.transform.SetParent(parent, false);
            Image image = panel.AddComponent<Image>();
            image.color = color;
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin; rect.anchorMax = anchorMax; rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            return panel;
        }

        private Text Label(string objectName, Transform parent, string value, int fontSize, TextAnchor alignment,
            Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition = default(Vector2),
            Vector2 size = default(Vector2))
        {
            GameObject label = new GameObject(objectName);
            label.transform.SetParent(parent, false);
            Text text = label.AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.fontStyle = FontStyle.Bold;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform rect = label.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            rect.anchoredPosition += anchoredPosition;
            if (size != Vector2.zero) rect.sizeDelta = size;
            return text;
        }
    }
}