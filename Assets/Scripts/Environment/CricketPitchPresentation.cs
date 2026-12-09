using UnityEngine;
using UnityEngine.Rendering;

namespace WorldCricket
{
    /// <summary>Procedural regulation-style pitch markings and boundary rope for the generated venue.</summary>
    [DisallowMultipleComponent]
    public sealed class CricketPitchPresentation : MonoBehaviour
    {
        [SerializeField] private float pitchWidth = 3.05f;
        [SerializeField] private float pitchLength = 12.2f;
        [SerializeField] private float pitchCenterZ = 2.9f;
        [SerializeField] private float boundaryX = 61f;
        [SerializeField] private float boundaryZ = 46f;
        [SerializeField] private int ropeSegments = 160;

        private void Start()
        {
            if (transform.Find("Generated Pitch Presentation") != null) return;
            Build();
        }

        [ContextMenu("Build Pitch Presentation")]
        public void Build()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material prepared = CreateMaterial(shader, "Prepared Pitch", new Color(0.48f, 0.34f, 0.19f), 0.02f);
            Material worn = CreateMaterial(shader, "Worn Crease", new Color(0.63f, 0.51f, 0.34f), 0.01f);
            Material white = CreateMaterial(shader, "Crease Marking White", new Color(0.94f, 0.94f, 0.86f), 0.04f);
            Material rope = CreateMaterial(shader, "Boundary Rope Ivory", new Color(0.92f, 0.87f, 0.68f), 0.12f);

            GameObject root = new GameObject("Generated Pitch Presentation");
            root.transform.SetParent(transform, false);
            CreateCube(root.transform, "Central Prepared Pitch", new Vector3(0f, -0.025f, pitchCenterZ),
                new Vector3(pitchWidth, 0.035f, pitchLength), prepared);
            CreateCube(root.transform, "Central Worn Strip", new Vector3(0f, -0.003f, pitchCenterZ),
                new Vector3(pitchWidth * 0.72f, 0.012f, pitchLength * 0.88f), worn);

            float half = pitchLength * 0.5f;
            float creaseOffset = 1.22f;
            CreateCrease(root.transform, "Striker Popping Crease", pitchCenterZ - half + creaseOffset, white);
            CreateCrease(root.transform, "Bowler Popping Crease", pitchCenterZ + half - creaseOffset, white);
            CreateCube(root.transform, "Striker Return Crease Left", new Vector3(-pitchWidth * 0.5f + 0.08f, 0.012f, pitchCenterZ - half + creaseOffset + 0.52f),
                new Vector3(0.035f, 0.018f, 1.04f), white);
            CreateCube(root.transform, "Striker Return Crease Right", new Vector3(pitchWidth * 0.5f - 0.08f, 0.012f, pitchCenterZ - half + creaseOffset + 0.52f),
                new Vector3(0.035f, 0.018f, 1.04f), white);
            CreateCube(root.transform, "Bowler Return Crease Left", new Vector3(-pitchWidth * 0.5f + 0.08f, 0.012f, pitchCenterZ + half - creaseOffset - 0.52f),
                new Vector3(0.035f, 0.018f, 1.04f), white);
            CreateCube(root.transform, "Bowler Return Crease Right", new Vector3(pitchWidth * 0.5f - 0.08f, 0.012f, pitchCenterZ + half - creaseOffset - 0.52f),
                new Vector3(0.035f, 0.018f, 1.04f), white);

            CreateBoundaryRope(root.transform, rope);
            CreateWicketGuides(root.transform, white, pitchCenterZ - half + 0.45f, "Striker");
            CreateWicketGuides(root.transform, white, pitchCenterZ + half - 0.45f, "Bowler");
        }

        private void CreateCrease(Transform root, string name, float z, Material material)
        {
            CreateCube(root, name, new Vector3(0f, 0.012f, z),
                new Vector3(pitchWidth + 0.34f, 0.018f, 0.045f), material);
        }

        private void CreateWicketGuides(Transform root, Material material, float z, string label)
        {
            float x = 0.34f;
            CreateCube(root, label + " Wicket Mark Left", new Vector3(-x, 0.014f, z),
                new Vector3(0.035f, 0.02f, 0.36f), material);
            CreateCube(root, label + " Wicket Mark Right", new Vector3(x, 0.014f, z),
                new Vector3(0.035f, 0.02f, 0.36f), material);
        }

        private void CreateBoundaryRope(Transform root, Material material)
        {
            GameObject lineObject = new GameObject("Continuous Oval Boundary Rope");
            lineObject.transform.SetParent(root, false);
            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = Mathf.Clamp(ropeSegments, 64, 256);
            line.widthMultiplier = 0.13f;
            line.numCapVertices = 3;
            line.numCornerVertices = 2;
            line.sharedMaterial = material;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = true;
            for (int i = 0; i < line.positionCount; i++)
            {
                float a = i * Mathf.PI * 2f / line.positionCount;
                line.SetPosition(i, new Vector3(Mathf.Cos(a) * boundaryX, 0.06f, Mathf.Sin(a) * boundaryZ));
            }
        }

        private static Material CreateMaterial(Shader shader, string name, Color color, float smoothness)
        {
            Material material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private static void CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = cube.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);
        }
    }
}
