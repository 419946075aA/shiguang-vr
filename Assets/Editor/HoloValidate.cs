using System.IO;
using System.Reflection;
using Shiguang.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class HoloValidate
    {
        [MenuItem("拾光集/Holo/Create And Render")]
        public static void CreateAndRender()
        {
            ShiguangSetup.CreateAllScenes();
            EditorSceneManager.OpenScene("Assets/Scenes/HoloDemo.unity");
            foreach (HoloAtmosphere atmosphere in Object.FindObjectsOfType<HoloAtmosphere>()) atmosphere.Build();
            foreach (HoloEnergyCore energy in Object.FindObjectsOfType<HoloEnergyCore>()) energy.Build();
            foreach (HoloGalaxy galaxy in Object.FindObjectsOfType<HoloGalaxy>()) galaxy.Build();
            foreach (HoloMegastructure mega in Object.FindObjectsOfType<HoloMegastructure>()) mega.Build();
            foreach (HoloRoomLighting lights in Object.FindObjectsOfType<HoloRoomLighting>()) lights.PreviewFull();
            foreach (HoloParticleField particles in Object.FindObjectsOfType<HoloParticleField>()) particles.Build();
            foreach (HoloStoryController story in Object.FindObjectsOfType<HoloStoryController>())
            {
                for (int act = 0; act < 10; act++)
                {
                    story.PreviewAct(act);
                    if (story.Act != act) throw new System.Exception("Holo act mismatch: " + act);
                }
                story.PreviewAct(0);
                Debug.Log("SHIGUANG_HOLO_STORY_VALIDATED acts=10");
            }
            foreach (HoloSceneDirector director in Object.FindObjectsOfType<HoloSceneDirector>()) director.PreviewComplete();
            HoloWindowController controller = Object.FindObjectOfType<HoloWindowController>();
            if (controller != null)
            {
                Invoke(controller, "Start");
                foreach (HoloWindow window in Object.FindObjectsOfType<HoloWindow>())
                {
                    Invoke(window, "Start");
                    if (window.WindowId == "memory")
                    {
                        window.Toggle();
                        Debug.Log("SHIGUANG_HOLO_EDITOR_TOGGLE " + window.IsOpen);
                        window.Toggle();
                        Debug.Log("SHIGUANG_HOLO_EDITOR_TOGGLE " + window.IsOpen);
                    }
                }
                controller.EmitEvidence();
            }
            foreach (HoloIntroController intro in Object.FindObjectsOfType<HoloIntroController>(true))
            {
                Invoke(intro, "Start");
                intro.PreviewIntro();
            }
            Render("Build/holo_intro.png");
            foreach (HoloIntroController intro in Object.FindObjectsOfType<HoloIntroController>(true)) intro.SkipForPreview();
            foreach (HoloSceneDirector director in Object.FindObjectsOfType<HoloSceneDirector>()) director.PreviewComplete();
            ValidatePointerTargets();
            Render("Build/holo_editor.png");
            RenderCover();
            HoloFullFlowController fullFlow = Object.FindObjectOfType<HoloFullFlowController>();
            if (fullFlow != null)
            {
                foreach (HoloWindow window in Object.FindObjectsOfType<HoloWindow>(true))
                    if (window.WindowId == "note") window.ShowImmediately();
                fullFlow.ShowEnding();
                foreach (HoloSceneDirector director in Object.FindObjectsOfType<HoloSceneDirector>()) director.PreviewComplete();
                Render("Build/holo_ending.png");
            }
            Debug.Log("SHIGUANG_HOLO_EDITOR_OK");
        }

        private static void ValidatePointerTargets()
        {
            Physics.SyncTransforms();
            VRPointerTarget[] targets = Object.FindObjectsOfType<VRPointerTarget>();
            int passed = 0;
            foreach (VRPointerTarget target in targets)
            {
                Collider collider = target.GetComponent<Collider>();
                if (collider == null) throw new System.Exception("Holo button has no collider: " + target.name);
                Vector3 origin = collider.bounds.center + Vector3.forward * 0.30f;
                IVRPointerTarget hit = VRPointer.FindTarget(origin, Vector3.back, 0.60f, out RaycastHit selected);
                if (hit != target)
                    throw new System.Exception("Holo pointer blocked: " + target.name + " hit=" + selected.collider.name);
                passed++;
            }
            Debug.Log("SHIGUANG_HOLO_POINTER_VALIDATED targets=" + passed);
        }

        private static void Render(string path)
        {
            GameObject cameraObject = new GameObject("Holo Render Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.027f, 0.063f, 0.114f);
            camera.nearClipPlane = 0.04f;
            camera.farClipPlane = 60.0f;
            camera.allowHDR = false;
            camera.transform.position = new Vector3(0.0f, 1.18f, 0.05f);
            camera.transform.rotation = Quaternion.Euler(0, 180, 0);
            camera.fieldOfView = 64.0f;
            RenderTexture texture = RenderTexture.GetTemporary(1600, 1000, 24);
            camera.targetTexture = texture;
            camera.Render();
            RenderTexture.active = texture;
            Texture2D image = new Texture2D(1600, 1000, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0);
            image.Apply();
            Directory.CreateDirectory("Build");
            File.WriteAllBytes(path, image.EncodeToPNG());
            camera.targetTexture = null;
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(texture);
            Object.DestroyImmediate(image);
            Object.DestroyImmediate(cameraObject);
        }

        private static void RenderCover()
        {
            GameObject note = GameObject.Find("Holo note");
            if (note != null) note.SetActive(false);
            GameObject mainObject = GameObject.Find("Holo main");
            HoloWindow main = mainObject != null ? mainObject.GetComponent<HoloWindow>() : null;
            if (main != null)
                foreach (VRPointerTarget target in main.GetComponentsInChildren<VRPointerTarget>()) target.gameObject.SetActive(false);
            const int width = 1189;
            const int height = 1600;
            GameObject cameraObject = new GameObject("Holo Cover Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.023f, 0.043f, 0.063f);
            camera.nearClipPlane = 0.04f;
            camera.farClipPlane = 60.0f;
            camera.allowHDR = false;
            camera.transform.position = new Vector3(0.0f, 1.28f, 0.10f);
            camera.transform.rotation = Quaternion.Euler(0, 180, 0);
            camera.fieldOfView = 56.0f;
            RenderTexture texture = RenderTexture.GetTemporary(width, height, 24);
            camera.targetTexture = texture;
            camera.Render();
            RenderTexture.active = texture;
            Texture2D image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            File.WriteAllBytes("Assets/Art/Shell/cover_ch11.jpg", image.EncodeToJPG(88));
            camera.targetTexture = null;
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(texture);
            Object.DestroyImmediate(image);
            Object.DestroyImmediate(cameraObject);
            AssetDatabase.ImportAsset("Assets/Art/Shell/cover_ch11.jpg", ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("SHIGUANG_HOLO_COVER_OK");
        }

        private static void Invoke(object target, string method)
        {
            MethodInfo info = target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (info != null) info.Invoke(target, null);
        }
    }
}
