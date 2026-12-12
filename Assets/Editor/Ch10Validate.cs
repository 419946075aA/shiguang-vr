using System.IO;
using System.Reflection;
using Shiguang.Ch10;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class Ch10Validate
    {
        public static void CaptureHome()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Ch10_OldPhone.unity");
            GameObject title = GameObject.Find("CH10 Title");
            if (title != null) title.SetActive(false);
            Ch10Chapter chapter = Object.FindObjectOfType<Ch10Chapter>();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(Ch10Chapter).GetMethod("Awake", flags).Invoke(chapter, null);
            typeof(Ch10Chapter).GetMethod("Start", flags).Invoke(chapter, null);
            Camera camera = Camera.main;
            Texture2D phone = Resources.Load<Texture2D>("Ch10/phone/home");
            Debug.Log("CH10_TEXTURE " + phone.width + "x" + phone.height + " mip=" + phone.mipmapCount + " filter=" + phone.filterMode + " format=" + phone.format + " bytes=" + UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(phone));
            RenderTexture target = RenderTexture.GetTemporary(1600, 1200, 24);
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            Texture2D image = new Texture2D(1600, 1200, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1600, 1200), 0, 0);
            image.Apply();
            Directory.CreateDirectory("Build");
            File.WriteAllBytes("Build/ch10_home_editor.png", image.EncodeToPNG());
            camera.targetTexture = null;
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(target);
            Object.DestroyImmediate(image);
            Debug.Log("CH10_CAPTURE Build/ch10_home_editor.png");
        }
    }
}
