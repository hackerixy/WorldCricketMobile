using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace WorldCricket
{
    /// <summary>Adds subtle alternating mowing bands to the oval outfield.</summary>
    [DisallowMultipleComponent]
    public sealed class CricketOutfieldMowing : MonoBehaviour
    {
        [SerializeField] private float radiusX = 60.8f;
        [SerializeField] private float radiusZ = 45.8f;
        [SerializeField, Range(4, 12)] private int bands = 8;
        [SerializeField, Range(48, 192)] private int segments = 128;

        private void Start()
        {
            if (transform.Find("Generated Mowing Bands") != null) return;
            Build();
        }

        [ContextMenu("Build Outfield Mowing Bands")]
        public void Build()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material[] materials =
            {
                MakeMaterial(shader, "Mowing - Deep Turf", new Color(0.105f, 0.265f, 0.105f)),
                MakeMaterial(shader, "Mowing - Light Turf", new Color(0.125f, 0.305f, 0.125f))
            };

            GameObject root = new GameObject("Generated Mowing Bands");
            root.transform.SetParent(transform, false);
            for (int band = 0; band < bands; band++)
            {
                float inner = band / (float)bands;
                float outer = (band + 1f) / bands;
                Mesh mesh = BuildBand(inner, outer);
                GameObject stripe = new GameObject("Mowing Band " + (band + 1));
                stripe.transform.SetParent(root.transform, false);
                MeshFilter filter = stripe.AddComponent<MeshFilter>();
                filter.sharedMesh = mesh;
                MeshRenderer renderer = stripe.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = materials[band % materials.Length];
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = true;
            }
        }

        private Mesh BuildBand(float inner, float outer)
        {
            Mesh mesh = new Mesh { name = "Elliptical Mowing Band" };
            List<Vector3> vertices = new List<Vector3>((segments + 1) * 2);
            List<int> triangles = new List<int>(segments * 6);
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                float x = Mathf.Cos(angle);
                float z = Mathf.Sin(angle);
                vertices.Add(new Vector3(x * radiusX * inner, -0.092f, z * radiusZ * inner));
                vertices.Add(new Vector3(x * radiusX * outer, -0.092f, z * radiusZ * outer));
                if (i == segments) continue;
                int a = i * 2;
                int b = a + 2;
                triangles.Add(a); triangles.Add(b); triangles.Add(a + 1);
                triangles.Add(a + 1); triangles.Add(b); triangles.Add(b + 1);
            }
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        private static Material MakeMaterial(Shader shader, string name, Color color)
        {
            Material material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.04f);
            return material;
        }
    }
}