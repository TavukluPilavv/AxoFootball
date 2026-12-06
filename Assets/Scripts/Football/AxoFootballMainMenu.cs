using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace AxoFootball
{
    /// <summary>Original AxoFootball title menu. Assign a gameplay scene name in the Inspector.</summary>
    public class AxoFootballMainMenu : MonoBehaviour
    {
        [SerializeField] private string gameplaySceneName = "AxoFootballMatch";
        [SerializeField] private Color backgroundColor = new Color(0.015f, 0.025f, 0.07f, 1f);
        [SerializeField] private Color blue = new Color(0.08f, 0.34f, 0.95f);
        [SerializeField] private Color purple = new Color(0.48f, 0.16f, 0.82f);
        private GameObject root;

        private void Start() { BuildMenu(); }

        [ContextMenu("Build AxoFootball Main Menu")]
        public void BuildMenu()
        {
            if (root != null) Destroy(root);
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObject = new GameObject("Axo Main Menu Canvas");
                canvas = canvasObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                canvasObject.AddComponent<GraphicRaycaster>();
            }
            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject events = new GameObject("EventSystem");
                events.AddComponent<EventSystem>();
                events.AddComponent<StandaloneInputModule>();
            }

            root = new GameObject("Axo Main Menu");
            root.transform.SetParent(canvas.transform, false);
            Image backdrop = root.AddComponent<Image>();
            backdrop.color = backgroundColor;
            RectTransform full = root.GetComponent<RectTransform>();
            full.anchorMin = Vector2.zero; full.anchorMax = Vector2.one;
            full.offsetMin = Vector2.zero; full.offsetMax = Vector2.zero;

            Text logo = MakeText(root.transform, "AXO", 112, blue, new Vector2(0.5f, 0.74f), new Vector2(0.5f, 0.94f));
            logo.fontStyle = FontStyle.Bold;
            Text subtitle = MakeText(root.transform, "FOOTBALL", 48, Color.white, new Vector2(0.5f, 0.65f), new Vector2(0.5f, 0.76f));
            MakeText(root.transform, "KENDİ SAHAN • KENDİ TAKIMIN", 22, new Color(0.72f,0.79f,0.95f), new Vector2(0.5f,0.58f), new Vector2(0.5f,0.64f));
            MakeButton(root.transform, "MAÇA BAŞLA", new Vector2(0.5f,0.43f), blue, StartGame);
            MakeButton(root.transform, "ÇIKIŞ", new Vector2(0.5f,0.31f), purple, QuitGame);
            MakeText(root.transform, "AXO BLUE FC   •   AXO PURPLE FC", 20, Color.white, new Vector2(0.5f,0.12f), new Vector2(0.5f,0.18f));
        }

        private Text MakeText(Transform parent, string value, int size, Color color, Vector2 min, Vector2 max)
        {
            GameObject obj = new GameObject(value);
            obj.transform.SetParent(parent, false);
            Text text = obj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value; text.fontSize = size; text.color = color;
            text.alignment = TextAnchor.MiddleCenter; text.fontStyle = FontStyle.Bold;
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            return text;
        }

        private void MakeButton(Transform parent, string label, Vector2 center, Color color, UnityEngine.Events.UnityAction action)
        {
            GameObject obj = new GameObject(label);
            obj.transform.SetParent(parent, false);
            Image image = obj.AddComponent<Image>(); image.color = color;
            Button button = obj.AddComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(action);
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = center; rect.anchorMax = center; rect.sizeDelta = new Vector2(420f, 78f);
            Text text = MakeText(obj.transform, label, 28, Color.white, Vector2.zero, Vector2.one);
        }

        private void StartGame()
        {
            if (Application.CanStreamedLevelBeLoaded(gameplaySceneName))
                UnityEngine.SceneManagement.SceneManager.LoadScene(gameplaySceneName);
            else Debug.LogWarning("AxoFootball gameplay scene is not in Build Settings: " + gameplaySceneName);
        }

        private void QuitGame() { Application.Quit(); }
    }
}