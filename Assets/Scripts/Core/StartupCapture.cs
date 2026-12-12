using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace Shiguang.Core
{
    public sealed class StartupCapture : MonoBehaviour
    {
        // Capture only on explicit request from a debug run. ReadPixels and PNG
        // encoding otherwise stall the VR render thread ten seconds after launch.
        public void Capture(string fileName)
        {
            StartCoroutine(CaptureRoutine(fileName));
        }

        private IEnumerator CaptureRoutine(string fileName)
        {
            yield return new WaitForEndOfFrame();
            Camera camera = Camera.main;
            if (camera == null) yield break;
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture target = null;
            Texture2D texture = null;
            try
            {
                string path = Path.Combine(Application.persistentDataPath, fileName);
                target = RenderTexture.GetTemporary(1920, 1080, 24);
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                texture = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
                texture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Debug.Log("SHIGUANG_CAPTURE " + path);
            }
            catch (Exception error)
            {
                Debug.LogWarning("SHIGUANG_CAPTURE_FAILED " + error);
            }
            finally
            {
                if (camera != null) camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                if (target != null) RenderTexture.ReleaseTemporary(target);
                if (texture != null) Destroy(texture);
            }
        }
    }
}
