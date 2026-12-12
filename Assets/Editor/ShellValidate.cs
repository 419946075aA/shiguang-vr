using System.IO;
using System.Linq;
using Shiguang.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class ShellValidate
    {
        private static readonly string[] Open = { "CH.10", "CH.03", "CH.11", "CH.07" };
        private static readonly string[] Hidden = { "CH.01", "CH.02", "CH.04" };

        public static void RebuildAndCapture()
        {
            ShiguangSetup.CreateAllScenes();
            Capture();
        }

        /// <summary>Rebuilds only the hall, which keeps art iteration to a couple of minutes.</summary>
        public static void ShellOnly()
        {
            ShiguangSetup.CreateShellScene();
            Capture();
        }

        public static void Capture()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Shell.unity");
            Camera camera = Camera.main;
            // Particle systems do not advance in edit mode, so step them once or the
            // renders would show the hall without its dust, galaxy and motes.
            foreach (ParticleSystem system in Object.FindObjectsOfType<ParticleSystem>())
                system.Simulate(1.0f, true, true, true);
            Debug.Log("SHELL_EXHIBITS " + Object.FindObjectsOfType<VRPointerTarget>().Length
                + " DUST " + Object.FindObjectsOfType<ParticleSystem>().Length);

            // A real ray from the player camera, not a presence check.
            foreach (string id in Open)
            {
                VRPointerTarget exhibit = GameObject.Find("Exhibit " + id)?.GetComponent<VRPointerTarget>();
                if (exhibit == null)
                {
                    Debug.LogError("SHELL_RAY_MISSING " + id);
                    continue;
                }
                Vector3 toExhibit = exhibit.transform.position - camera.transform.position;
                IVRPointerTarget hit = VRPointer.FindTarget(camera.transform.position, toExhibit.normalized, 8.0f, out RaycastHit selected);
                float readable = Vector3.Dot(exhibit.transform.right, camera.transform.right);
                Debug.Log("SHELL_RAY " + id + " hit=" + ReferenceEquals(hit, exhibit)
                    + " distance=" + selected.distance.ToString("F2")
                    + " listeners=" + exhibit.onClick.GetPersistentEventCount()
                    + " readable=" + readable.ToString("F2"));
            }

            foreach (string id in Hidden)
                Debug.Log("SHELL_HIDDEN " + id + " " + (GameObject.Find("Exhibit " + id) == null));

            string order = string.Join(",", Open
                .Select(id => GameObject.Find("Exhibit " + id))
                .Where(item => item != null)
                .OrderBy(item => camera.transform.InverseTransformPoint(item.transform.position).x)
                .Select(item => item.name.Replace("Exhibit ", string.Empty)));
            Debug.Log("SHELL_ORDER " + order + " expected=" + string.Join(",", Open));

            Render(camera, 60.0f, "Build/shell_archive_editor.png");
            Render(camera, 100.0f, "Build/shell_archive_wide.png");
            // In this rig a negative yaw turns the camera to its left.
            Render(camera, 75.0f, "Build/shell_archive_left.png", -70.0f);
            Render(camera, 75.0f, "Build/shell_archive_right.png", 70.0f);
            Render(camera, 95.0f, "Build/shell_archive_up.png", 0.0f, 28.0f);
            Render(camera, 95.0f, "Build/shell_archive_back.png", 180.0f);
            Debug.Log("SHELL_CAPTURE Build/shell_archive_editor.png Build/shell_archive_wide.png Build/shell_archive_left.png Build/shell_archive_right.png Build/shell_archive_up.png Build/shell_archive_back.png");
        }

        private static void Render(Camera camera, float fieldOfView, string path, float yaw = 0.0f, float pitch = 0.0f)
        {
            float original = camera.fieldOfView;
            Quaternion originalRotation = camera.transform.rotation;
            camera.fieldOfView = fieldOfView;
            camera.transform.rotation = originalRotation * Quaternion.Euler(pitch, yaw, 0.0f);
            RenderTexture target = RenderTexture.GetTemporary(1600, 1200, 24);
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            Texture2D image = new Texture2D(1600, 1200, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1600, 1200), 0, 0);
            image.Apply();
            Directory.CreateDirectory("Build");
            File.WriteAllBytes(path, image.EncodeToPNG());
            camera.targetTexture = null;
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(target);
            Object.DestroyImmediate(image);
            camera.fieldOfView = original;
            camera.transform.rotation = originalRotation;
        }
    }
}
