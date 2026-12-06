using UnityEngine;

namespace AxoFootball
{
    /// <summary>Applies original club colors and a floating team/player label.</summary>
    public class AxoFootballTeamIdentity : MonoBehaviour
    {
        [SerializeField] private string clubName = "AXO BLUE FC";
        [SerializeField] private string shortName = "AXB";
        [SerializeField] private Color primaryColor = new Color(0.08f, 0.32f, 0.88f);
        [SerializeField] private Color accentColor = Color.white;
        [SerializeField] private Renderer[] kitRenderers;
        [SerializeField] private bool createNameplate = true;

        public string ClubName => clubName;
        public string ShortName => shortName;

        private void Awake()
        {
            ApplyIdentity();
        }

        public void Configure(string fullName, string abbreviation, Color primary, Color accent)
        {
            clubName = fullName;
            shortName = abbreviation;
            primaryColor = primary;
            accentColor = accent;
            ApplyIdentity();
        }

        [ContextMenu("Apply Team Identity")]
        public void ApplyIdentity()
        {
            if (kitRenderers == null || kitRenderers.Length == 0)
                kitRenderers = GetComponentsInChildren<Renderer>();
            Material kit = CreateMaterial(primaryColor);
            foreach (Renderer item in kitRenderers)
            {
                if (item == null) continue;
                if (item.gameObject == gameObject) continue;
                item.material = kit;
            }

            if (!createNameplate) return;
            Transform existing = transform.Find("AxoTeamNameplate");
            if (existing != null) return;
            GameObject label = new GameObject("AxoTeamNameplate");
            label.transform.SetParent(transform, false);
            label.transform.localPosition = Vector3.up * 2.25f;
            TextMesh text = label.AddComponent<TextMesh>();
            text.text = clubName;
            text.fontSize = 48;
            text.characterSize = 0.075f;
            text.anchor = TextAnchor.LowerCenter;
            text.alignment = TextAlignment.Center;
            text.color = accentColor;
            text.fontStyle = FontStyle.Bold;
            label.AddComponent<AxoFootballBillboard>();
        }

        private Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }

    public class AxoFootballBillboard : MonoBehaviour
    {
        private Camera targetCamera;
        private void LateUpdate()
        {
            if (targetCamera == null) targetCamera = Camera.main;
            if (targetCamera != null)
                transform.rotation = Quaternion.LookRotation(transform.position - targetCamera.transform.position);
        }
    }
}