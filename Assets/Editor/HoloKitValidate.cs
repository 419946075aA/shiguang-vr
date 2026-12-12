using System.IO;
using UnityEditor;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class HoloKitValidate
    {
        [MenuItem("拾光集/Holo/Measure Kenney Models")]
        public static void Measure()
        {
            foreach (string path in Directory.GetFiles("Assets/models/hearing_room", "*.fbx"))
            {
                GameObject instance = ModelImportUtility.Spawn(path, Path.GetFileNameWithoutExtension(path), null);
                Bounds bounds = new Bounds(instance.transform.position, Vector3.zero);
                foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                Debug.Log("KENNEY_BOUNDS " + instance.name + " " + bounds.size + " center=" + bounds.center + " rootRot=" + instance.transform.localEulerAngles);
                Object.DestroyImmediate(instance);
            }
        }
    }
}
