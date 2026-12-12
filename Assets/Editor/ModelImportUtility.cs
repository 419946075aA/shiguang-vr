using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shiguang.Editor
{
    public static class ModelImportUtility
    {
        private const string TextureRoot = "Assets/models/textures/";

        public static GameObject Spawn(string path, string name, Transform parent)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null)
                throw new FileNotFoundException("Model not imported: " + path);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            instance.name = name;
            instance.transform.SetParent(parent, false);
            Prepare(instance);
            return instance;
        }

        public static void Prepare(GameObject root)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer.name.StartsWith("COL_"))
                {
                    MeshFilter filter = renderer.GetComponent<MeshFilter>();
                    renderer.enabled = false;
                    if (filter != null && renderer.GetComponent<Collider>() == null)
                    {
                        MeshCollider collider = renderer.gameObject.AddComponent<MeshCollider>();
                        collider.sharedMesh = filter.sharedMesh;
                    }
                    continue;
                }
                Material[] materials = renderer.sharedMaterials;
                for (int index = 0; index < materials.Length; index++)
                {
                    if (materials[index] != null)
                        materials[index] = EnsureMaterial(materials[index].name.Replace(" (Instance)", string.Empty));
                }
                renderer.sharedMaterials = materials;
            }
        }

        private static Material EnsureMaterial(string name)
        {
            EnsureFolder("Assets", "Materials");
            EnsureFolder("Assets/Materials", "Models");
            string path = "Assets/Materials/Models/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = Color.white;
            Assign(material, "_MainTex", name + "_BaseColor.png", false);
            if (Assign(material, "_BumpMap", name + "_Normal.png", true))
                material.EnableKeyword("_NORMALMAP");
            if (Assign(material, "_MetallicGlossMap", name + "_MetallicSmoothness.png", false))
            {
                material.EnableKeyword("_METALLICGLOSSMAP");
                material.SetFloat("_GlossMapScale", 1.0f);
            }
            Assign(material, "_OcclusionMap", name + "_AO.png", false);
            if (Assign(material, "_EmissionMap", name + "_Emission.png", false) || name.StartsWith("glow_") || name.StartsWith("led_") || name == "amber_backlight")
            {
                material.EnableKeyword("_EMISSION");
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            if (name == "glass_window")
            {
                material.SetFloat("_Mode", 2.0f);
                material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.renderQueue = 3000;
                Color color = material.color;
                color.a = 0.12f;
                material.color = color;
            }
            EditorUtility.SetDirty(material);
            return material;
        }

        private static bool Assign(Material material, string property, string fileName, bool normal)
        {
            string path = TextureRoot + fileName;
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
                return false;
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                if (normal && importer.textureType != TextureImporterType.NormalMap)
                {
                    importer.textureType = TextureImporterType.NormalMap;
                    importer.SaveAndReimport();
                }
                else if (!normal && property != "_MainTex" && property != "_EmissionMap" && importer.sRGBTexture)
                {
                    importer.sRGBTexture = false;
                    importer.SaveAndReimport();
                }
            }
            material.SetTexture(property, texture);
            return true;
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
                AssetDatabase.CreateFolder(parent, name);
        }
    }
}
