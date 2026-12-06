using UnityEngine;

namespace AxoFootball
{
    /// <summary>Builds an original low-poly stadium at runtime; no external assets required.</summary>
    public class AxoFootballStadiumBuilder : MonoBehaviour
    {
        [Header("Pitch dimensions")]
        [SerializeField, Min(40f)] private float pitchLength = 105f;
        [SerializeField, Min(25f)] private float pitchWidth = 68f;
        [SerializeField] private float lineWidth = 0.12f;
        [Header("Stadium")]
        [SerializeField, Min(1)] private int standRows = 7;
        [SerializeField, Min(8)] private int seatsPerSide = 34;
        [SerializeField] private bool buildOnStart = true;
        [SerializeField] private bool buildFloodlights = true;
        [SerializeField] private bool buildCrowd = true;

        private Material grass, stripeGrass, white, dark, seatBlue, seatPurple, goalMaterial;

        private void Start()
        {
            if (buildOnStart) BuildStadium();
        }

        [ContextMenu("Build AxoFootball Stadium")]
        public void BuildStadium()
        {
            ClearChildren();
            grass = MakeMaterial(new Color(0.08f, 0.34f, 0.17f));
            stripeGrass = MakeMaterial(new Color(0.10f, 0.40f, 0.20f));
            white = MakeMaterial(Color.white);
            dark = MakeMaterial(new Color(0.055f, 0.075f, 0.12f));
            seatBlue = MakeMaterial(new Color(0.08f, 0.32f, 0.78f));
            seatPurple = MakeMaterial(new Color(0.42f, 0.12f, 0.72f));
            goalMaterial = MakeMaterial(new Color(0.88f, 0.92f, 1f));

            float halfL = pitchLength * 0.5f;
            float halfW = pitchWidth * 0.5f;
            CreateCube("Pitch Base", new Vector3(0f, -0.12f, 0f), new Vector3(pitchWidth, 0.2f, pitchLength), grass);
            for (int i = 0; i < 10; i++)
            {
                float z = -halfL + pitchLength * (i + 0.5f) / 10f;
                CreateCube("Mowing Stripe " + (i + 1), new Vector3(0f, -0.012f, z),
                    new Vector3(pitchWidth, 0.012f, pitchLength / 10f), i % 2 == 0 ? stripeGrass : grass);
            }

            Line("Touchline North", new Vector3(0f, 0.015f, halfL), new Vector3(pitchWidth, lineWidth, lineWidth));
            Line("Touchline South", new Vector3(0f, 0.015f, -halfL), new Vector3(pitchWidth, lineWidth, lineWidth));
            Line("Goal Line East", new Vector3(halfW, 0.015f, 0f), new Vector3(lineWidth, lineWidth, pitchLength));
            Line("Goal Line West", new Vector3(-halfW, 0.015f, 0f), new Vector3(lineWidth, lineWidth, pitchLength));
            Line("Halfway Line", Vector3.up * 0.015f, new Vector3(pitchWidth, lineWidth, lineWidth));
            Circle("Centre Circle", Vector3.up * 0.025f, 9.15f, 64);
            Circle("Centre Spot", new Vector3(0f, 0.03f, 0f), 0.16f, 20);
            BuildPenaltyArea(-1f, halfW, halfL);
            BuildPenaltyArea(1f, halfW, halfL);
            BuildGoal(-1f, halfW, halfL);
            BuildGoal(1f, halfW, halfL);
            BuildStands(halfW, halfL);
            if (buildFloodlights) BuildFloodlights(halfW, halfL);
            if (buildCrowd) BuildCrowd(halfW, halfL);
        }

        private void BuildPenaltyArea(float side, float halfW, float halfL)
        {
            float x = side * (halfW - 16.5f);
            float z = halfL - 5.5f;
            Line("Penalty Box Side A", new Vector3(-10.9f, 0.025f, side * z), new Vector3(lineWidth, lineWidth, 33f));
            Line("Penalty Box Side B", new Vector3(10.9f, 0.025f, side * z), new Vector3(lineWidth, lineWidth, 33f));
            Line("Penalty Box Front", new Vector3(0f, 0.025f, side * (halfL - 16.5f)), new Vector3(21.8f, lineWidth, lineWidth));
            Line("Six Yard Side A", new Vector3(-4.1f, 0.03f, side * (halfL - 2.75f)), new Vector3(lineWidth, lineWidth, 5.5f));
            Line("Six Yard Side B", new Vector3(4.1f, 0.03f, side * (halfL - 2.75f)), new Vector3(lineWidth, lineWidth, 5.5f));
            Line("Six Yard Front", new Vector3(0f, 0.03f, side * (halfL - 5.5f)), new Vector3(8.2f, lineWidth, lineWidth));
            Circle("Penalty Spot", new Vector3(0f, 0.035f, side * (halfL - 11f)), 0.15f, 16);
        }

        private void BuildGoal(float side, float halfW, float halfL)
        {
            float z = side * (halfL + 1.4f);
            CreateCube("Goal Post Left", new Vector3(-3.66f, 1.22f, z), new Vector3(0.18f, 2.44f, 0.18f), goalMaterial);
            CreateCube("Goal Post Right", new Vector3(3.66f, 1.22f, z), new Vector3(0.18f, 2.44f, 0.18f), goalMaterial);
            CreateCube("Goal Crossbar", new Vector3(0f, 2.44f, z), new Vector3(7.5f, 0.18f, 0.18f), goalMaterial);
            CreateCube("Goal Net Back", new Vector3(0f, 1.2f, z + side * 2.2f), new Vector3(7.3f, 2.4f, 0.08f), goalMaterial);
            for (int i = -3; i <= 3; i++)
                CreateCube("Net Vertical", new Vector3(i * 1.04f, 1.2f, z + side * 1.1f), new Vector3(0.035f, 2.35f, 2.2f), goalMaterial);
            for (int i = 1; i <= 3; i++)
                CreateCube("Net Horizontal", new Vector3(0f, i * 0.58f, z + side * 1.1f), new Vector3(7.25f, 0.035f, 2.2f), goalMaterial);
        }

        private void BuildStands(float halfW, float halfL)
        {
            for (int row = 0; row < standRows; row++)
            {
                float height = 2.2f + row * 0.82f;
                float offset = 5f + row * 0.72f;
                CreateCube("East Stand Tier", new Vector3(halfW + offset, height, 0f),
                    new Vector3(5f, 0.7f, pitchLength + 15f), dark);
                CreateCube("West Stand Tier", new Vector3(-halfW - offset, height, 0f),
                    new Vector3(5f, 0.7f, pitchLength + 15f), dark);
                CreateCube("North Stand Tier", new Vector3(0f, height, halfL + offset),
                    new Vector3(pitchWidth + 18f, 0.7f, 5f), dark);
                CreateCube("South Stand Tier", new Vector3(0f, height, -halfL - offset),
                    new Vector3(pitchWidth + 18f, 0.7f, 5f), dark);
            }
        }

        private void BuildCrowd(float halfW, float halfL)
        {
            for (int row = 0; row < Mathf.Min(standRows, 5); row++)
            {
                float y = 2.9f + row * 0.82f;
                for (int i = 0; i < seatsPerSide; i++)
                {
                    float t = (i + 0.5f) / seatsPerSide;
                    float z = Mathf.Lerp(-halfL - 6f, halfL + 6f, t);
                    float x = Mathf.Lerp(-halfW - 6f, halfW + 6f, t);
                    Material m = (i + row) % 2 == 0 ? seatBlue : seatPurple;
                    CreateCube("Crowd East", new Vector3(halfW + 4.8f + row * 0.72f, y, z), new Vector3(0.28f, 0.48f, 0.28f), m);
                    CreateCube("Crowd West", new Vector3(-halfW - 4.8f - row * 0.72f, y, z), new Vector3(0.28f, 0.48f, 0.28f), m);
                    if (i < seatsPerSide * pitchWidth / pitchLength)
                    {
                        CreateCube("Crowd North", new Vector3(x, y, halfL + 4.8f + row * 0.72f), new Vector3(0.28f, 0.48f, 0.28f), m);
                        CreateCube("Crowd South", new Vector3(x, y, -halfL - 4.8f - row * 0.72f), new Vector3(0.28f, 0.48f, 0.28f), m);
                    }
                }
            }
        }

        private void BuildFloodlights(float halfW, float halfL)
        {
            Vector3[] positions = {
                new Vector3(halfW + 9f, 18f, halfL + 8f), new Vector3(-halfW - 9f, 18f, halfL + 8f),
                new Vector3(halfW + 9f, 18f, -halfL - 8f), new Vector3(-halfW - 9f, 18f, -halfL - 8f)
            };
            foreach (Vector3 p in positions)
            {
                CreateCube("Floodlight Tower", p - Vector3.up * 9f, new Vector3(0.45f, 18f, 0.45f), dark);
                GameObject lamp = CreateCube("Floodlight Panel", p, new Vector3(2.8f, 0.8f, 0.35f), white);
                Light light = lamp.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 28f;
                light.intensity = 2.2f;
            }
        }

        private void Line(string objectName, Vector3 position, Vector3 scale)
        {
            CreateCube(objectName, position, scale, white);
        }

        private void Circle(string objectName, Vector3 center, float radius, int segments)
        {
            for (int i = 0; i < segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                float b = (i + 1) * Mathf.PI * 2f / segments;
                Vector3 p1 = center + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                Vector3 p2 = center + new Vector3(Mathf.Cos(b) * radius, 0f, Mathf.Sin(b) * radius);
                Vector3 mid = (p1 + p2) * 0.5f;
                Vector3 delta = p2 - p1;
                GameObject segment = CreateCube(objectName, mid, new Vector3(lineWidth, lineWidth, delta.magnitude), white);
                segment.transform.rotation = Quaternion.LookRotation(delta, Vector3.up);
            }
        }

        private GameObject CreateCube(string objectName, Vector3 localPosition, Vector3 scale, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = objectName;
            item.transform.SetParent(transform, false);
            item.transform.localPosition = localPosition;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = material;
            return item;
        }

        private Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = transform.GetChild(i).gameObject;
                if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
            }
        }
    }
}