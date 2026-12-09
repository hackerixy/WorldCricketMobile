using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace WorldCricket
{
    /// <summary>
    /// Builds a full-scale broadcast-style cricket venue shell around the playable pitch.
    /// Uses low-poly-count generated meshes and shared materials for mobile performance.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CricketStadiumPresentation : MonoBehaviour
    {
        [Header("Venue dimensions (metres)")]
        [SerializeField] private float boundaryRadiusX = 61f;
        [SerializeField] private float boundaryRadiusZ = 46f;
        [SerializeField] private float standInnerRadiusX = 69f;
        [SerializeField] private float standInnerRadiusZ = 54f;
        [SerializeField] private int angularSegments = 96;
        [SerializeField] private int standTiers = 3;
        [SerializeField] private int rowsPerTier = 5;
        [SerializeField] private bool buildOnStart = true;

        private Material grassMaterial;
        private Material seatMaterialA;
        private Material seatMaterialB;
        private Material concreteMaterial;
        private Material boardMaterial;
        private Material lightMaterial;

        private void Start()
        {
            if (buildOnStart) BuildVenue();
        }

        [ContextMenu("Build Stadium Presentation")]
        public void BuildVenue()
        {
            if (transform.Find("Generated Broadcast Stadium") != null) return;
            CreateMaterials();
            GameObject root = new GameObject("Generated Broadcast Stadium");
            root.transform.SetParent(transform, false);
            BuildOutfield(root.transform);
            BuildSeatingBowl(root.transform);
            BuildBoundaryBoards(root.transform);
            BuildFloodlights(root.transform);
            BuildSightScreens(root.transform);
        }

        private void CreateMaterials()
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) lit = Shader.Find("Standard");
            grassMaterial = MakeMaterial(lit, "Outfield - Natural Turf", new Color(0.12f, 0.29f, 0.12f), 0.08f, 0.05f);
            seatMaterialA = MakeMaterial(lit, "Stadium Seats - Deep Green", new Color(0.025f, 0.19f, 0.14f), 0.18f, 0.1f);
            seatMaterialB = MakeMaterial(lit, "Stadium Seats - Forest", new Color(0.055f, 0.29f, 0.21f), 0.16f, 0.08f);
            concreteMaterial = MakeMaterial(lit, "Stand Concrete", new Color(0.31f, 0.34f, 0.35f), 0.12f, 0.05f);
            boardMaterial = MakeMaterial(lit, "Boundary Advertising Panels", new Color(0.025f, 0.075f, 0.09f), 0.2f, 0.12f);
            lightMaterial = MakeMaterial(lit, "Floodlight Housing", new Color(0.78f, 0.82f, 0.8f), 0.45f, 0.2f);
        }

        private static Material MakeMaterial(Shader shader, string materialName, Color color, float metallic, float smoothness)
        {
            Material material = new Material(shader);
            material.name = materialName;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private void BuildOutfield(Transform parent)
        {
            const int rings = 12;
            Mesh mesh = new Mesh { name = "Mown Outfield Ellipse" };
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            List<Vector2> uv = new List<Vector2>();
            for (int ring = 0; ring <= rings; ring++)
            {
                float radius = (ring + 1f) / (rings + 1f);
                for (int i = 0; i <= angularSegments; i++)
                {
                    float angle = i * Mathf.PI * 2f / angularSegments;
                    vertices.Add(new Vector3(Mathf.Cos(angle) * boundaryRadiusX * radius, -0.11f, Mathf.Sin(angle) * boundaryRadiusZ * radius));
                    uv.Add(new Vector2(i / (float)angularSegments, radius * 8f));
                }
            }
            for (int ring = 0; ring < rings; ring++)
            for (int i = 0; i < angularSegments; i++)
            {
                int a = ring * (angularSegments + 1) + i;
                int b = a + angularSegments + 1;
                triangles.Add(a); triangles.Add(b); triangles.Add(a + 1);
                triangles.Add(a + 1); triangles.Add(b); triangles.Add(b + 1);
            }
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.SetUVs(0, uv);
            mesh.RecalculateNormals();
            CreateMeshObject(parent, "Full Size Oval Outfield", mesh, grassMaterial);
        }

        private void BuildSeatingBowl(Transform parent)
        {
            int segments = Mathf.Clamp(angularSegments, 48, 160);
            int tiers = Mathf.Clamp(standTiers, 1, 4);
            int rows = Mathf.Clamp(rowsPerTier, 3, 8);
            for (int tier = 0; tier < tiers; tier++)
            {
                float tierBaseX = standInnerRadiusX + tier * 8.5f;
                float tierBaseZ = standInnerRadiusZ + tier * 8.5f;
                float baseY = 2.2f + tier * 5.1f;
                CreateEllipticalRing(parent, "Tier " + (tier + 1) + " Concrete Terrace", tierBaseX, tierBaseZ,
                    tierBaseX + 8.2f, tierBaseZ + 8.2f, baseY - 0.65f, 0.8f, segments, concreteMaterial);

                for (int row = 0; row < rows; row++)
                {
                    float x = tierBaseX + 1.0f + row * 1.32f;
                    float z = tierBaseZ + 1.0f + row * 1.32f;
                    float y = baseY + row * 0.72f;
                    CreateEllipticalRing(parent, "Tier " + (tier + 1) + " Seat Row " + (row + 1),
                        x, z, x + 0.95f, z + 0.95f, y, 0.48f, segments,
                        ((row + tier) % 2 == 0) ? seatMaterialA : seatMaterialB);
                }
            }

            // Upper concourse fascia gives the bowl a clear stadium silhouette.
            CreateEllipticalRing(parent, "Upper Concourse Fascia",
                standInnerRadiusX + tiers * 8.5f + 1f, standInnerRadiusZ + tiers * 8.5f + 1f,
                standInnerRadiusX + tiers * 8.5f + 2.2f, standInnerRadiusZ + tiers * 8.5f + 2.2f,
                2.2f + tiers * 5.1f + rows * 0.72f, 3.2f, segments, concreteMaterial);
        }

        private static void CreateEllipticalRing(Transform parent, string objectName,
            float innerX, float innerZ, float outerX, float outerZ, float y, float height,
            int segments, Material material)
        {
            Mesh mesh = new Mesh { name = objectName + " Mesh" };
            Vector3[] vertices = new Vector3[(segments + 1) * 4];
            int[] triangles = new int[segments * 24];
            for (int i = 0; i <= segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                float c = Mathf.Cos(a);
                float s = Mathf.Sin(a);
                int v = i * 4;
                vertices[v] = new Vector3(c * innerX, y, s * innerZ);
                vertices[v + 1] = new Vector3(c * outerX, y, s * outerZ);
                vertices[v + 2] = new Vector3(c * innerX, y + height, s * innerZ);
                vertices[v + 3] = new Vector3(c * outerX, y + height, s * outerZ);
                if (i == segments) continue;
                int n = v + 4;
                int t = i * 24;
                // Horizontal tread, outer riser, inner riser and underside.
                triangles[t] = v + 2; triangles[t + 1] = v + 3; triangles[t + 2] = n + 2;
                triangles[t + 3] = v + 3; triangles[t + 4] = n + 3; triangles[t + 5] = n + 2;
                triangles[t + 6] = v + 1; triangles[t + 7] = n + 1; triangles[t + 8] = v + 3;
                triangles[t + 9] = n + 1; triangles[t + 10] = n + 3; triangles[t + 11] = v + 3;
                triangles[t + 12] = v; triangles[t + 13] = v + 2; triangles[t + 14] = n;
                triangles[t + 15] = n; triangles[t + 16] = v + 2; triangles[t + 17] = n + 2;
                triangles[t + 18] = v; triangles[t + 19] = n; triangles[t + 20] = v + 1;
                triangles[t + 21] = v + 1; triangles[t + 22] = n; triangles[t + 23] = n + 1;
            }
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            CreateMeshObject(parent, objectName, mesh, material);
        }

        private void BuildBoundaryBoards(Transform parent)
        {
            GameObject boards = new GameObject("Continuous Boundary Advertising Ring");
            boards.transform.SetParent(parent, false);
            int count = 72;
            for (int i = 0; i < count; i++)
            {
                float a = (i + 0.5f) * Mathf.PI * 2f / count;
                Vector3 p = new Vector3(Mathf.Cos(a) * (boundaryRadiusX + 0.7f), 0.62f,
                    Mathf.Sin(a) * (boundaryRadiusZ + 0.7f));
                GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
                panel.name = "Boundary Panel " + (i + 1);
                panel.transform.SetParent(boards.transform, false);
                panel.transform.position = p;
                panel.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f);
                panel.transform.localScale = new Vector3(5.5f, 1.05f, 0.12f);
                panel.GetComponent<Renderer>().sharedMaterial = boardMaterial;
                Collider collider = panel.GetComponent<Collider>();
                if (collider != null) Destroy(collider);
            }
        }

        private void BuildFloodlights(Transform parent)
        {
            Vector3[] positions =
            {
                new Vector3(-73f, 0f, -48f), new Vector3(73f, 0f, -48f),
                new Vector3(-73f, 0f, 48f), new Vector3(73f, 0f, 48f)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject mast = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                mast.name = "Floodlight Mast " + (i + 1);
                mast.transform.SetParent(parent, false);
                mast.transform.position = positions[i] + Vector3.up * 17f;
                mast.transform.localScale = new Vector3(0.42f, 17f, 0.42f);
                mast.GetComponent<Renderer>().sharedMaterial = lightMaterial;
                Collider mastCollider = mast.GetComponent<Collider>();
                if (mastCollider != null) Destroy(mastCollider);

                GameObject bank = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bank.name = "Floodlight Bank " + (i + 1);
                bank.transform.SetParent(parent, false);
                bank.transform.position = positions[i] + Vector3.up * 34.5f;
                bank.transform.localScale = new Vector3(4.2f, 1.25f, 0.5f);
                bank.GetComponent<Renderer>().sharedMaterial = lightMaterial;
                Collider bankCollider = bank.GetComponent<Collider>();
                if (bankCollider != null) Destroy(bankCollider);
            }
        }

        private void BuildSightScreens(Transform parent)
        {
            CreateScreen(parent, "North Sight Screen", new Vector3(0f, 8f, 62f), new Vector3(23f, 13f, 0.8f));
            CreateScreen(parent, "South Sight Screen", new Vector3(0f, 8f, -62f), new Vector3(23f, 13f, 0.8f));
        }

        private void CreateScreen(Transform parent, string objectName, Vector3 position, Vector3 scale)
        {
            GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
            screen.name = objectName;
            screen.transform.SetParent(parent, false);
            screen.transform.localPosition = position;
            screen.transform.localScale = scale;
            screen.GetComponent<Renderer>().sharedMaterial = boardMaterial;
            Collider collider = screen.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private static void CreateMeshObject(Transform parent, string objectName, Mesh mesh, Material material)
        {
            GameObject go = new GameObject(objectName, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            go.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.On;
            go.GetComponent<MeshRenderer>().receiveShadows = true;
        }
    }
}
