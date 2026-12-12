using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shiguang.Editor
{
    /// <summary>
    /// Generates the procedural art the archive hall is built from: the dome shell, the
    /// gilt trim that runs over it, the spotlight cone and the inlaid stone floor.
    /// Everything is written to disk as a real asset so the built scene keeps its
    /// references and nothing has to be created at runtime.
    /// </summary>
    public static class ShellArt
    {
        private const string Folder = "Assets/Art/Shell/Generated";
        private const string DomePath = Folder + "/shell_dome.asset";
        private const string TrimPath = Folder + "/shell_trim.asset";
        private const string ConePath = Folder + "/shell_cone.asset";
        private const string GalaxyPath = Folder + "/shell_galaxy.asset";
        private const string OrbitPath = Folder + "/shell_orbit.asset";
        private const string FloorPath = Folder + "/shell_floor.png";

        // Hall measurements. The dome is centred on the hall axis, which the scene
        // places at z = -0.8, so the meshes stay symmetric around their own origin.
        public const float WallRadius = 6.45f;
        public const float CorniceY = 4.0f;
        public const float DomeRise = 2.45f;
        public const float OculusRadius = 1.6f;
        private const int Around = 64;

        public static void EnsureAssets()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/Art/Shell", "Generated");
            SaveMesh(DomePath, BuildDome());
            SaveMesh(TrimPath, BuildTrim());
            SaveMesh(ConePath, BuildCone());
            SaveMesh(GalaxyPath, BuildGalaxy());
            SaveMesh(OrbitPath, BuildOrbitRing());
            WriteFloorTexture();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("SHELL_ART_OK " + DomePath + " " + TrimPath + " " + ConePath + " " + GalaxyPath + " " + OrbitPath + " " + FloorPath);
        }

        private static Vector2 Profile(float t)
        {
            return new Vector2(
                OculusRadius + (WallRadius - OculusRadius) * Mathf.Cos(t),
                CorniceY + DomeRise * Mathf.Sin(t));
        }

        private static Vector3 Point(Vector2 profile, float angle, float inset)
        {
            // Inset pulls the vertex towards the hall axis so trim never z-fights the dome.
            float radius = profile.x - inset;
            return new Vector3(Mathf.Sin(angle) * radius, profile.y, -Mathf.Cos(angle) * radius);
        }

        private static Vector3 Inward(Vector2 profile, float angle)
        {
            float t = Mathf.Atan2((profile.y - CorniceY) / DomeRise, (profile.x - OculusRadius) / (WallRadius - OculusRadius));
            Vector2 tangent = new Vector2(-(WallRadius - OculusRadius) * Mathf.Sin(t), DomeRise * Mathf.Cos(t));
            Vector2 outward = new Vector2(tangent.y, -tangent.x).normalized;
            Vector2 inward = -outward;
            return new Vector3(Mathf.Sin(angle) * inward.x, inward.y, -Mathf.Cos(angle) * inward.x);
        }

        private static Mesh BuildDome()
        {
            // Wall, then the dome curve, then a flat cap that closes the oculus.
            var profile = new System.Collections.Generic.List<Vector2> { new Vector2(WallRadius, 0.0f), new Vector2(WallRadius, CorniceY) };
            const int steps = 14;
            for (int step = 1; step <= steps; step++)
                profile.Add(Profile(step / (float)steps * Mathf.PI * 0.5f));
            profile.Add(new Vector2(0.0f, CorniceY + DomeRise));

            var vertices = new System.Collections.Generic.List<Vector3>();
            var normals = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var triangles = new System.Collections.Generic.List<int>();
            for (int row = 0; row < profile.Count; row++)
            {
                for (int column = 0; column <= Around; column++)
                {
                    float angle = column / (float)Around * Mathf.PI * 2.0f;
                    vertices.Add(Point(profile[row], angle, 0.0f));
                    normals.Add(Inward(profile[row], angle));
                    uvs.Add(new Vector2(column / (float)Around, row / (float)(profile.Count - 1)));
                }
            }
            int stride = Around + 1;
            for (int row = 0; row < profile.Count - 1; row++)
                for (int column = 0; column < Around; column++)
                {
                    int a = row * stride + column;
                    int b = a + 1;
                    int c = a + stride;
                    int d = c + 1;
                    triangles.Add(a); triangles.Add(c); triangles.Add(b);
                    triangles.Add(b); triangles.Add(c); triangles.Add(d);
                }
            return Assemble("Archive Dome", vertices, normals, uvs, triangles);
        }

        private static Mesh BuildTrim()
        {
            var vertices = new System.Collections.Generic.List<Vector3>();
            var normals = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var triangles = new System.Collections.Generic.List<int>();
            const float inset = 0.014f;

            // Cornice band where the wall meets the dome.
            Band(vertices, normals, uvs, triangles, new Vector2(WallRadius, CorniceY - 0.05f), new Vector2(WallRadius, CorniceY + 0.035f), inset);

            // Rings that follow the dome surface.
            float[] ringT = { 0.30f, 0.62f, 0.98f, 1.34f };
            foreach (float t in ringT)
            {
                float speed = Mathf.Sqrt(Mathf.Pow((WallRadius - OculusRadius) * Mathf.Sin(t), 2) + Mathf.Pow(DomeRise * Mathf.Cos(t), 2));
                float half = 0.026f / Mathf.Max(0.3f, speed);
                Band(vertices, normals, uvs, triangles, Profile(t - half), Profile(t + half), inset);
            }

            // Twelve ribs running from the cornice up to the oculus.
            const int ribSteps = 14;
            for (int rib = 0; rib < 12; rib++)
            {
                float angle = (rib + 0.5f) * 30.0f * Mathf.Deg2Rad;
                int start = vertices.Count;
                for (int step = 0; step <= ribSteps; step++)
                {
                    Vector2 profile = Profile(step / (float)ribSteps * Mathf.PI * 0.5f);
                    float spread = 0.032f / Mathf.Max(0.4f, profile.x);
                    for (int side = 0; side < 2; side++)
                    {
                        float a = angle + (side == 0 ? -spread : spread);
                        vertices.Add(Point(profile, a, inset));
                        normals.Add(Inward(profile, a));
                        uvs.Add(new Vector2(side, step / (float)ribSteps));
                    }
                }
                for (int step = 0; step < ribSteps; step++)
                {
                    int a = start + step * 2;
                    triangles.Add(a); triangles.Add(a + 2); triangles.Add(a + 1);
                    triangles.Add(a + 1); triangles.Add(a + 2); triangles.Add(a + 3);
                }
            }
            return Assemble("Archive Trim", vertices, normals, uvs, triangles);
        }

        private static void Band(System.Collections.Generic.List<Vector3> vertices, System.Collections.Generic.List<Vector3> normals,
            System.Collections.Generic.List<Vector2> uvs, System.Collections.Generic.List<int> triangles, Vector2 lower, Vector2 upper, float inset)
        {
            int start = vertices.Count;
            for (int column = 0; column <= Around; column++)
            {
                float angle = column / (float)Around * Mathf.PI * 2.0f;
                vertices.Add(Point(lower, angle, inset));
                normals.Add(Inward(lower, angle));
                uvs.Add(new Vector2(column / (float)Around, 0.0f));
                vertices.Add(Point(upper, angle, inset));
                normals.Add(Inward(upper, angle));
                uvs.Add(new Vector2(column / (float)Around, 1.0f));
            }
            for (int column = 0; column < Around; column++)
            {
                int a = start + column * 2;
                triangles.Add(a); triangles.Add(a + 2); triangles.Add(a + 1);
                triangles.Add(a + 1); triangles.Add(a + 2); triangles.Add(a + 3);
            }
        }

        private static Mesh BuildCone()
        {
            // Unit spotlight cone: apex ring at y = 0, mouth at y = -1. Instances scale it.
            const int segments = 28;
            const float topRadius = 0.16f;
            const float bottomRadius = 0.62f;
            var vertices = new System.Collections.Generic.List<Vector3>();
            var normals = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var triangles = new System.Collections.Generic.List<int>();
            for (int column = 0; column <= segments; column++)
            {
                float angle = column / (float)segments * Mathf.PI * 2.0f;
                Vector3 radial = new Vector3(Mathf.Sin(angle), 0.0f, -Mathf.Cos(angle));
                Vector3 normal = (radial + Vector3.up * 0.25f).normalized;
                vertices.Add(radial * topRadius);
                normals.Add(normal);
                uvs.Add(new Vector2(column / (float)segments, 0.0f));
                vertices.Add(radial * bottomRadius + Vector3.down);
                normals.Add(normal);
                uvs.Add(new Vector2(column / (float)segments, 1.0f));
            }
            for (int column = 0; column < segments; column++)
            {
                int a = column * 2;
                triangles.Add(a); triangles.Add(a + 1); triangles.Add(a + 2);
                triangles.Add(a + 1); triangles.Add(a + 3); triangles.Add(a + 2);
            }
            return Assemble("Archive Beam", vertices, normals, uvs, triangles);
        }

        private static Mesh BuildGalaxy()
        {
            // Two logarithmic spiral arms as a flat ribbon. The particle system emits
            // from this surface, so the ribbon's area decides where the stars land.
            const int steps = 56;
            const float inner = 0.07f;
            const float outer = 0.44f;
            const float turns = 1.15f;
            float twist = turns * Mathf.PI * 2.0f / Mathf.Log(outer / inner);
            var vertices = new System.Collections.Generic.List<Vector3>();
            var normals = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var triangles = new System.Collections.Generic.List<int>();
            for (int arm = 0; arm < 2; arm++)
            {
                float phase = arm * Mathf.PI;
                int start = vertices.Count;
                for (int step = 0; step <= steps; step++)
                {
                    float t = step / (float)steps;
                    float radius = inner * Mathf.Pow(outer / inner, t);
                    float angle = phase + twist * Mathf.Log(radius / inner);
                    Vector3 radial = new Vector3(Mathf.Cos(angle), 0.0f, Mathf.Sin(angle));
                    Vector3 across = new Vector3(-radial.z, 0.0f, radial.x);
                    float width = 0.022f + 0.055f * t;
                    for (int side = 0; side < 2; side++)
                    {
                        float offset = side == 0 ? -width : width;
                        vertices.Add(radial * radius + across * offset);
                        normals.Add(Vector3.up);
                        uvs.Add(new Vector2(side, t));
                    }
                }
                for (int step = 0; step < steps; step++)
                {
                    int a = start + step * 2;
                    triangles.Add(a); triangles.Add(a + 1); triangles.Add(a + 2);
                    triangles.Add(a + 1); triangles.Add(a + 3); triangles.Add(a + 2);
                }
            }
            return Assemble("Archive Galaxy", vertices, normals, uvs, triangles);
        }

        private static Mesh BuildOrbitRing()
        {
            // A wide flat ring the drifting motes are emitted from.
            const int segments = 96;
            const float inner = 4.05f;
            const float outer = 5.15f;
            var vertices = new System.Collections.Generic.List<Vector3>();
            var normals = new System.Collections.Generic.List<Vector3>();
            var uvs = new System.Collections.Generic.List<Vector2>();
            var triangles = new System.Collections.Generic.List<int>();
            for (int column = 0; column <= segments; column++)
            {
                float angle = column / (float)segments * Mathf.PI * 2.0f;
                Vector3 radial = new Vector3(Mathf.Cos(angle), 0.0f, Mathf.Sin(angle));
                vertices.Add(radial * inner);
                normals.Add(Vector3.up);
                uvs.Add(new Vector2(column / (float)segments, 0.0f));
                vertices.Add(radial * outer);
                normals.Add(Vector3.up);
                uvs.Add(new Vector2(column / (float)segments, 1.0f));
            }
            for (int column = 0; column < segments; column++)
            {
                int a = column * 2;
                triangles.Add(a); triangles.Add(a + 1); triangles.Add(a + 2);
                triangles.Add(a + 1); triangles.Add(a + 3); triangles.Add(a + 2);
            }
            return Assemble("Archive Orbit", vertices, normals, uvs, triangles);
        }

        private static Mesh Assemble(string name, System.Collections.Generic.List<Vector3> vertices, System.Collections.Generic.List<Vector3> normals,
            System.Collections.Generic.List<Vector2> uvs, System.Collections.Generic.List<int> triangles)
        {
            Mesh mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            mesh.UploadMeshData(false);
            return mesh;
        }

        private static void SaveMesh(string path, Mesh source)
        {
            // Reuse the existing asset so its GUID, and every scene reference, survives.
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = new Mesh();
                AssetDatabase.CreateAsset(mesh, path);
            }
            mesh.Clear();
            mesh.name = source.name;
            mesh.indexFormat = IndexFormat.UInt16;
            mesh.SetVertices(source.vertices);
            mesh.SetNormals(source.normals);
            mesh.SetUVs(0, source.uv);
            mesh.SetTriangles(source.triangles, 0);
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
        }

        private static void WriteFloorTexture()
        {
            const int size = 1024;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color center = new Color32(0x42, 0x3A, 0x30, 0xFF);
            Color edge = new Color32(0x15, 0x18, 0x1D, 0xFF);
            Color inlay = new Color32(0x9A, 0x83, 0x57, 0xFF);
            Color seam = new Color32(0x0D, 0x0F, 0x12, 0xFF);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2.0f - 1.0f;
                    float dy = (y + 0.5f) / size * 2.0f - 1.0f;
                    float radius = Mathf.Sqrt(dx * dx + dy * dy);
                    float angle = Mathf.Atan2(dy, dx);
                    Color color = Color.Lerp(center, edge, Mathf.SmoothStep(0.0f, 1.0f, radius));
                    // Stone mottling: two octaves of value noise, strongest near the centre.
                    float grain = Noise(x * 0.035f, y * 0.035f) * 0.6f + Noise(x * 0.11f + 31.7f, y * 0.11f + 11.3f) * 0.4f;
                    color *= 0.82f + grain * 0.36f;
                    // Radial paving joints, fading out towards the wall.
                    float joint = Mathf.Abs(Mathf.Repeat(angle / (Mathf.PI * 2.0f) * 24.0f, 1.0f) - 0.5f);
                    float jointMask = Mathf.SmoothStep(0.0f, 0.06f, 0.5f - joint) * Mathf.SmoothStep(0.18f, 0.34f, radius);
                    color = Color.Lerp(seam, color, jointMask);
                    // Fine gilt inlays that sit between the three line-renderer rings
                    // the hall already draws, so nothing doubles up.
                    color = Ring(color, inlay, radius, 0.310f, 0.005f);
                    color = Ring(color, inlay, radius, 0.500f, 0.004f);
                    color = Ring(color, inlay, radius, 0.660f, 0.007f);
                    color = Ring(color, inlay, radius, 0.905f, 0.005f);
                    pixels[y * size + x] = color;
                }
            }
            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(FloorPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(FloorPath, ImportAssetOptions.ForceSynchronousImport);
        }

        private static Color Ring(Color color, Color inlay, float radius, float at, float width)
        {
            float distance = Mathf.Abs(radius - at);
            float mask = Mathf.SmoothStep(width, width * 0.35f, distance);
            return Color.Lerp(color, inlay, mask * 0.85f);
        }

        private static float Noise(float x, float y)
        {
            int xi = Mathf.FloorToInt(x);
            int yi = Mathf.FloorToInt(y);
            float xf = x - xi;
            float yf = y - yi;
            float a = Hash(xi, yi);
            float b = Hash(xi + 1, yi);
            float c = Hash(xi, yi + 1);
            float d = Hash(xi + 1, yi + 1);
            float u = xf * xf * (3.0f - 2.0f * xf);
            float v = yf * yf * (3.0f - 2.0f * yf);
            return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
        }

        private static float Hash(int x, int y)
        {
            int value = x * 374761393 + y * 668265263;
            value = (value ^ (value >> 13)) * 1274126177;
            return ((value ^ (value >> 16)) & 0x7FFFFFFF) / (float)0x7FFFFFFF;
        }
    }
}
