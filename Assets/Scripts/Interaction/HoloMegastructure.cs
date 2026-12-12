using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shiguang.Interaction
{
    public sealed class HoloMegastructure : MonoBehaviour
    {
        [SerializeField] private Material fieldMaterial;
        [SerializeField] private Material planetMaterial;

        private readonly List<Vector3> vertices = new List<Vector3>();
        private readonly List<Color> colors = new List<Color>();
        private readonly List<int> triangles = new List<int>();
        private Transform dome;
        private Transform orbits;
        private Transform planet;
        private float pulse;
        private bool built;

        public void Configure(Material field, Material planetSurface)
        {
            fieldMaterial = field;
            planetMaterial = planetSurface;
        }

        private void Start()
        {
            Build();
        }

        public void Build()
        {
            if (built) return;
            built = true;
            dome = CreateMeshRoot("Thousand Window Dome");
            BuildDome();
            FlushMesh(dome);
            vertices.Clear();
            colors.Clear();
            triangles.Clear();
            orbits = CreateMeshRoot("Remote Orbital Megastructure");
            BuildOrbits();
            FlushMesh(orbits);
            CreatePlanet();
            Debug.Log("SHIGUANG_HOLO_MEGA domeWindows=301 orbitalRings=3 planet=1");
        }

        private void Update()
        {
            pulse = Mathf.MoveTowards(pulse, 0.0f, Time.unscaledDeltaTime * 0.28f);
            if (fieldMaterial != null) fieldMaterial.SetFloat("_Pulse", pulse);
            if (dome != null) dome.localRotation = Quaternion.Euler(0.0f, Time.unscaledTime * 0.012f, 0.0f);
            if (orbits != null) orbits.localRotation = Quaternion.Euler(0.0f, Mathf.Sin(Time.unscaledTime * 0.035f) * 0.8f, 0.0f);
            if (planet != null) planet.Rotate(0.0f, Time.unscaledDeltaTime * 0.22f, 0.0f, Space.Self);
        }

        public void Pulse()
        {
            pulse = 1.0f;
        }

        public void SetMood(Color color, float activity)
        {
            if (fieldMaterial == null) return;
            fieldMaterial.SetColor("_MoodColor", color);
            fieldMaterial.SetFloat("_Activity", activity);
        }

        private void BuildDome()
        {
            const int columns = 48;
            const int rows = 7;
            const float radius = 4.8f;
            int visible = 0;
            for (int column = 0; column < columns; column++)
            {
                float angle = column / (float)columns * Mathf.PI * 2.0f;
                bool quietZone = (angle < 0.48f || angle > Mathf.PI * 2.0f - 0.48f);
                for (int row = 0; row < rows; row++)
                {
                    if (quietZone && row < 5) continue;
                    float y = 0.45f + row * 0.64f;
                    float halfAngle = 0.042f;
                    Vector3 center = new Vector3(Mathf.Sin(angle) * radius, y, -Mathf.Cos(angle) * radius);
                    Vector3 tangent = new Vector3(Mathf.Cos(angle), 0.0f, Mathf.Sin(angle));
                    Vector3 left = center - tangent * (radius * halfAngle);
                    Vector3 right = center + tangent * (radius * halfAngle);
                    Vector3 bottomLeft = left + Vector3.down * 0.12f;
                    Vector3 bottomRight = right + Vector3.down * 0.12f;
                    Vector3 topLeft = left + Vector3.up * 0.12f;
                    Vector3 topRight = right + Vector3.up * 0.12f;
                    Color color = column % 11 == 0
                        ? new Color(0.78f, 0.65f, 0.39f, 0.075f)
                        : new Color(0.31f, 0.57f, 0.66f, 0.035f + row * 0.003f);
                    AddQuad(bottomLeft, bottomRight, topRight, topLeft, color);
                    AddLine(bottomLeft, bottomRight, 0.006f, color * 1.25f);
                    visible++;
                }
                if (column % 4 == 0)
                {
                    Vector3 bottom = new Vector3(Mathf.Sin(angle) * radius, 0.12f, -Mathf.Cos(angle) * radius);
                    Vector3 top = bottom + Vector3.up * 5.1f;
                    AddLine(bottom, top, 0.012f, new Color(0.28f, 0.49f, 0.56f, 0.12f));
                }
            }
            for (int ring = 0; ring < 3; ring++)
            {
                float y = ring == 0 ? 0.12f : ring == 1 ? 2.55f : 5.22f;
                for (int segment = 0; segment < 128; segment++)
                {
                    float a = segment / 128.0f * Mathf.PI * 2.0f;
                    float b = (segment + 1) / 128.0f * Mathf.PI * 2.0f;
                    Vector3 start = new Vector3(Mathf.Sin(a) * radius, y, -Mathf.Cos(a) * radius);
                    Vector3 end = new Vector3(Mathf.Sin(b) * radius, y, -Mathf.Cos(b) * radius);
                    AddLine(start, end, 0.010f, new Color(0.30f, 0.55f, 0.62f, 0.12f));
                }
            }
            Debug.Log("SHIGUANG_DOME_PANELS " + visible);
        }

        private void BuildOrbits()
        {
            for (int ring = 0; ring < 3; ring++)
            {
                float radius = 8.0f + ring * 4.0f;
                float z = -16.0f - ring * 14.0f;
                Quaternion rotation = Quaternion.Euler(12.0f + ring * 7.0f, ring * 15.0f, ring * 9.0f);
                Vector3 center = new Vector3(0.0f, 0.8f, z);
                Color color = new Color(0.32f, 0.61f, 0.72f, 0.20f - ring * 0.025f);
                for (int segment = 0; segment < 128; segment++)
                {
                    float a = segment / 128.0f * Mathf.PI * 2.0f;
                    float b = (segment + 1) / 128.0f * Mathf.PI * 2.0f;
                    Vector3 start = center + rotation * new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0.0f);
                    Vector3 end = center + rotation * new Vector3(Mathf.Cos(b) * radius, Mathf.Sin(b) * radius, 0.0f);
                    AddLine(start, end, 0.032f, color);
                    if (segment % 4 == 0)
                    {
                        Vector3 inner = center + rotation * new Vector3(Mathf.Cos(a) * radius * 0.94f, Mathf.Sin(a) * radius * 0.94f, 0.0f);
                        Vector3 outer = center + rotation * new Vector3(Mathf.Cos(a) * radius * 1.06f, Mathf.Sin(a) * radius * 1.06f, 0.0f);
                        AddLine(inner, outer, 0.020f, color * 0.82f);
                        Vector3 tangent = rotation * new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0.0f);
                        Vector3 up = rotation * Vector3.forward;
                        Vector3 panelCenter = center + rotation * new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0.18f);
                        float width = 0.26f + ring * 0.08f;
                        float height = 0.16f + ring * 0.04f;
                        AddQuad(panelCenter - tangent * width - up * height, panelCenter + tangent * width - up * height, panelCenter + tangent * width + up * height, panelCenter - tangent * width + up * height, color * 0.72f);
                    }
                }
            }
        }

        private void CreatePlanet()
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            item.name = "Distant Planet";
            RemoveCollider(item.GetComponent<Collider>());
            item.transform.SetParent(transform, false);
            item.transform.position = new Vector3(-11.0f, 6.0f, -48.0f);
            item.transform.localScale = Vector3.one * 14.0f;
            Renderer renderer = item.GetComponent<Renderer>();
            renderer.sharedMaterial = planetMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            planet = item.transform;
        }

        private Transform CreateMeshRoot(string name)
        {
            GameObject item = new GameObject(name);
            item.transform.SetParent(transform, false);
            return item.transform;
        }

        private void FlushMesh(Transform target)
        {
            Mesh mesh = new Mesh { name = target.name + " Mesh" };
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(new Vector3(0.0f, 1.0f, -20.0f), new Vector3(100.0f, 60.0f, 100.0f));
            MeshFilter filter = target.gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = target.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = fieldMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color)
        {
            int index = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);
            for (int i = 0; i < 4; i++) colors.Add(color);
            triangles.Add(index);
            triangles.Add(index + 1);
            triangles.Add(index + 2);
            triangles.Add(index);
            triangles.Add(index + 2);
            triangles.Add(index + 3);
        }

        private void AddLine(Vector3 start, Vector3 end, float width, Color color)
        {
            Vector3 midpoint = (start + end) * 0.5f;
            Vector3 view = (new Vector3(0.0f, 1.15f, 0.0f) - midpoint).normalized;
            Vector3 side = Vector3.Cross((end - start).normalized, view).normalized * width * 0.5f;
            if (side.sqrMagnitude < 0.000001f) side = Vector3.right * width * 0.5f;
            AddQuad(start - side, start + side, end + side, end - side, color);
        }

        private static void RemoveCollider(Collider item)
        {
            if (Application.isPlaying) Destroy(item);
            else UnityEngine.Object.DestroyImmediate(item);
        }
    }
}
