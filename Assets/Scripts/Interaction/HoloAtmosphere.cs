using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shiguang.Interaction
{
    public sealed class HoloAtmosphere : MonoBehaviour
    {
        [SerializeField] private Material lineMaterial;
        [SerializeField] private int seed = 17055;

        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color> colors = new List<Color>();
        private readonly List<int> triangles = new List<int>();
        private readonly List<Vector2> coordinates = new List<Vector2>();
        private Transform driftRoot;
        private Vector2 coordinate;
        private float pulse;
        private float density = 0.62f;
        private float gather;
        private Color mood = new Color(0.48f, 0.64f, 0.66f, 1.0f);
        private float targetDensity = 0.62f;
        private float targetGather;
        private Color targetMood = new Color(0.48f, 0.64f, 0.66f, 1.0f);
        private bool paused;

        public void SetPaused(bool value)
        {
            paused = value;
        }

        public void Configure(Material material)
        {
            lineMaterial = material;
        }

        private void Start()
        {
            Build();
        }

        public void Build()
        {
            if (driftRoot != null) return;
            GameObject root = new GameObject("Distant Thousand Windows");
            driftRoot = root.transform;
            driftRoot.SetParent(transform, false);
            Random.InitState(seed);
            for (int i = 0; i < 56; i++) AddGhostWindow(i);
            for (int i = 0; i < 260; i++) AddStar();
            AddMemoryArcs();
            AddFloorRings();
            FlushMesh();
        }

        private void Update()
        {
            if (paused) return;
            pulse = Mathf.MoveTowards(pulse, 0.0f, Time.unscaledDeltaTime * 0.24f);
            density = Mathf.Lerp(density, targetDensity, 1.0f - Mathf.Exp(-1.7f * Time.unscaledDeltaTime));
            gather = Mathf.Lerp(gather, targetGather, 1.0f - Mathf.Exp(-1.4f * Time.unscaledDeltaTime));
            mood = Color.Lerp(mood, targetMood, 1.0f - Mathf.Exp(-1.2f * Time.unscaledDeltaTime));
            if (lineMaterial != null)
            {
                lineMaterial.SetFloat("_Pulse", pulse);
                lineMaterial.SetFloat("_Density", density);
                lineMaterial.SetFloat("_Gather", gather);
                lineMaterial.SetColor("_MoodColor", mood);
            }
            if (driftRoot == null) return;
            driftRoot.localRotation = Quaternion.Euler(0.0f, Mathf.Sin(Time.unscaledTime * 0.055f) * 0.7f, 0.0f);
        }

        public void Pulse()
        {
            pulse = 1.0f;
        }

        public void SetMood(float windowDensity, float gathering, Color tint)
        {
            targetDensity = Mathf.Clamp01(windowDensity);
            targetGather = Mathf.Clamp01(gathering);
            targetMood = tint;
        }

        private void AddGhostWindow(int index)
        {
            coordinate = new Vector2(1.0f, Random.value);
            float depth = Random.Range(2.0f, 18.0f);
            float spread = 0.65f + depth * 0.48f;
            float x = Random.Range(-spread, spread);
            float y = Random.Range(0.35f, 4.2f);
            if (depth < 8.0f && Mathf.Abs(x) < 1.65f) x += x < 0.0f ? -1.8f : 1.8f;
            float z = -depth;
            float width = Random.Range(0.22f, 0.82f);
            float height = width * Random.Range(0.48f, 0.72f);
            float alpha = Mathf.Lerp(0.10f, 0.022f, depth / 18.0f);
            Color color = index % 9 == 0
                ? new Color(0.77f, 0.65f, 0.39f, alpha * 1.4f)
                : new Color(0.34f, 0.57f, 0.65f, alpha);
            Vector3 center = new Vector3(x, y, z);
            Quaternion rotation = Quaternion.Euler(0.0f, -x * 2.2f, Random.Range(-2.0f, 2.0f));
            Vector3[] corners =
            {
                rotation * new Vector3(-width * 0.5f, -height * 0.5f, 0.0f) + center,
                rotation * new Vector3(-width * 0.5f, height * 0.5f, 0.0f) + center,
                rotation * new Vector3(width * 0.5f, height * 0.5f, 0.0f) + center,
                rotation * new Vector3(width * 0.5f, -height * 0.5f, 0.0f) + center
            };
            float thickness = Mathf.Lerp(0.004f, 0.012f, depth / 18.0f);
            for (int i = 0; i < 4; i++) AddLine(corners[i], corners[(i + 1) % 4], thickness, color);
            AddLine(corners[1] + Vector3.down * height * 0.16f, corners[2] + Vector3.down * height * 0.16f, thickness * 0.55f, color * 0.72f);
            if (index % 3 == 0)
            {
                Vector3 barStart = Vector3.Lerp(corners[0], corners[1], 0.30f);
                Vector3 barEnd = Vector3.Lerp(corners[3], corners[2], 0.30f);
                AddLine(barStart, Vector3.Lerp(barStart, barEnd, Random.Range(0.25f, 0.72f)), thickness * 0.8f, color * 0.65f);
            }
        }

        private void AddStar()
        {
            coordinate = new Vector2(2.0f, Random.value);
            float depth = Random.Range(1.4f, 22.0f);
            float size = Random.Range(0.003f, 0.013f) * Mathf.Lerp(1.0f, 2.5f, depth / 22.0f);
            Vector3 center = new Vector3(Random.Range(-9.0f, 9.0f), Random.Range(0.05f, 5.5f), -depth);
            Color color = Random.value > 0.84f
                ? new Color(0.86f, 0.72f, 0.45f, Random.Range(0.18f, 0.50f))
                : new Color(0.48f, 0.68f, 0.74f, Random.Range(0.08f, 0.34f));
            AddQuad(center, Vector3.right * size, Vector3.up * size, color);
        }

        private void AddMemoryArcs()
        {
            coordinate = new Vector2(3.0f, 0.0f);
            Color color = new Color(0.38f, 0.62f, 0.66f, 0.065f);
            for (int ring = 0; ring < 3; ring++)
            {
                float radius = 1.4f + ring * 0.52f;
                Vector3 center = new Vector3(0.0f, 1.10f, -2.5f - ring * 0.42f);
                for (int segment = 0; segment < 72; segment++)
                {
                    float a = Mathf.Lerp(-0.15f, Mathf.PI + 0.15f, segment / 72.0f);
                    float b = Mathf.Lerp(-0.15f, Mathf.PI + 0.15f, (segment + 1) / 72.0f);
                    Vector3 start = center + new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius * 0.62f, 0.0f);
                    Vector3 end = center + new Vector3(Mathf.Cos(b) * radius, Mathf.Sin(b) * radius * 0.62f, 0.0f);
                    AddLine(start, end, 0.0035f, color);
                }
            }
        }

        private void AddFloorRings()
        {
            coordinate = new Vector2(4.0f, 0.0f);
            Color color = new Color(0.32f, 0.51f, 0.56f, 0.08f);
            Vector3 center = new Vector3(0.0f, 0.04f, -3.8f);
            for (int ring = 0; ring < 5; ring++)
            {
                float radius = 1.4f + ring * 1.2f;
                for (int segment = 0; segment < 96; segment++)
                {
                    float a = segment / 96.0f * Mathf.PI * 2.0f;
                    float b = (segment + 1) / 96.0f * Mathf.PI * 2.0f;
                    Vector3 start = center + new Vector3(Mathf.Cos(a) * radius, 0.0f, Mathf.Sin(a) * radius);
                    Vector3 end = center + new Vector3(Mathf.Cos(b) * radius, 0.0f, Mathf.Sin(b) * radius);
                    AddLine(start, end, 0.004f, color);
                }
            }
        }

        private void AddLine(Vector3 start, Vector3 end, float width, Color color)
        {
            Vector3 midpoint = (start + end) * 0.5f;
            Vector3 view = (new Vector3(0.0f, 1.18f, 0.05f) - midpoint).normalized;
            Vector3 side = Vector3.Cross((end - start).normalized, view).normalized * width * 0.5f;
            if (side.sqrMagnitude < 0.000001f) side = Vector3.right * width * 0.5f;
            int index = vertices.Count;
            vertices.Add(start - side);
            vertices.Add(start + side);
            vertices.Add(end + side);
            vertices.Add(end - side);
            for (int i = 0; i < 4; i++)
            {
                colors.Add(color);
                coordinates.Add(coordinate);
            }
            triangles.Add(index);
            triangles.Add(index + 1);
            triangles.Add(index + 2);
            triangles.Add(index);
            triangles.Add(index + 2);
            triangles.Add(index + 3);
        }

        private void AddQuad(Vector3 center, Vector3 right, Vector3 up, Color color)
        {
            int index = vertices.Count;
            vertices.Add(center - right - up);
            vertices.Add(center - right + up);
            vertices.Add(center + right + up);
            vertices.Add(center + right - up);
            for (int i = 0; i < 4; i++)
            {
                colors.Add(color);
                coordinates.Add(coordinate);
            }
            triangles.Add(index);
            triangles.Add(index + 1);
            triangles.Add(index + 2);
            triangles.Add(index);
            triangles.Add(index + 2);
            triangles.Add(index + 3);
        }

        private void FlushMesh()
        {
            Mesh mesh = new Mesh { name = "Thousand Windows Field" };
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetUVs(0, coordinates);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(new Vector3(0.0f, 1.5f, -8.0f), new Vector3(30.0f, 20.0f, 30.0f));
            MeshFilter filter = driftRoot.gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = driftRoot.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = lineMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }
}
