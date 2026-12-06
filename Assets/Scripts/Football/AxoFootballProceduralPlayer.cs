using UnityEngine;

namespace AxoFootball
{
    /// <summary>Creates an original lightweight humanoid footballer visual and animates it procedurally.</summary>
    [RequireComponent(typeof(FootballPlayerController))]
    public class AxoFootballProceduralPlayer : MonoBehaviour
    {
        [SerializeField] private Color kitColor = new Color(0.08f, 0.32f, 0.88f);
        [SerializeField] private Color shortsColor = new Color(0.04f, 0.06f, 0.12f);
        [SerializeField] private Color skinColor = new Color(0.72f, 0.48f, 0.32f);
        [SerializeField] private float animationRate = 8f;
        [SerializeField] private bool buildOnAwake = true;
        private Transform leftLeg, rightLeg, leftArm, rightArm, torso;
        private FootballPlayerController controller;
        private bool built;

        private void Awake()
        {
            controller = GetComponent<FootballPlayerController>();
            if (buildOnAwake) BuildVisual();
        }

        [ContextMenu("Build AxoFootball Player Visual")]
        public void BuildVisual()
        {
            if (built) return;
            built = true;
            Material kit = Mat(kitColor), shorts = Mat(shortsColor), skin = Mat(skinColor);
            Material boots = Mat(new Color(0.025f, 0.03f, 0.04f));
            torso = Part("Jersey", PrimitiveType.Capsule, new Vector3(0f, 1.15f, 0f), new Vector3(0.58f, 0.62f, 0.34f), kit).transform;
            Part("Shorts", PrimitiveType.Cube, new Vector3(0f, 0.66f, 0f), new Vector3(0.48f, 0.28f, 0.3f), shorts);
            Part("Head", PrimitiveType.Sphere, new Vector3(0f, 1.95f, 0f), new Vector3(0.27f, 0.3f, 0.27f), skin);
            leftLeg = Part("Left Leg", PrimitiveType.Capsule, new Vector3(-0.16f, 0.34f, 0f), new Vector3(0.18f, 0.52f, 0.2f), shorts).transform;
            rightLeg = Part("Right Leg", PrimitiveType.Capsule, new Vector3(0.16f, 0.34f, 0f), new Vector3(0.18f, 0.52f, 0.2f), shorts).transform;
            leftArm = Part("Left Arm", PrimitiveType.Capsule, new Vector3(-0.38f, 1.18f, 0f), new Vector3(0.15f, 0.43f, 0.15f), kit).transform;
            rightArm = Part("Right Arm", PrimitiveType.Capsule, new Vector3(0.38f, 1.18f, 0f), new Vector3(0.15f, 0.43f, 0.15f), kit).transform;
            Part("Left Boot", PrimitiveType.Cube, new Vector3(-0.16f, 0.08f, 0.08f), new Vector3(0.2f, 0.12f, 0.34f), boots);
            Part("Right Boot", PrimitiveType.Cube, new Vector3(0.16f, 0.08f, 0.08f), new Vector3(0.2f, 0.12f, 0.34f), boots);
            Part("Number Plate", PrimitiveType.Cube, new Vector3(0f, 1.18f, 0.176f), new Vector3(0.22f, 0.26f, 0.018f), Mat(Color.white));
        }

        private void Update()
        {
            if (!built || controller == null) return;
            float speed = controller.Movement01;
            float swing = Mathf.Sin(Time.time * animationRate) * 32f * speed;
            leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            leftArm.localRotation = Quaternion.Euler(-swing * 0.65f, 0f, -12f);
            rightArm.localRotation = Quaternion.Euler(swing * 0.65f, 0f, 12f);
            torso.localPosition = new Vector3(0f, 1.15f + Mathf.Abs(Mathf.Sin(Time.time * animationRate * 2f)) * 0.035f * speed, 0f);
        }

        private GameObject Part(string label, PrimitiveType type, Vector3 localPosition, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = label;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return part;
        }

        private Material Mat(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}