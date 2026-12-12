using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Shiguang.Ch07;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class Ch07Validate
    {
        [MenuItem("拾光集/Validate CH07 Render")]
        public static void CreateAndRender()
        {
            ShiguangSetup.CreateAllScenes();
            RenderCurrent();
        }

        [MenuItem("拾光集/Validate CH07 Flow")]
        public static void TestFlow()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Ch07_SeventeenthObservation.unity");
            Ch07Chapter chapter = UnityEngine.Object.FindObjectOfType<Ch07Chapter>();
            if (chapter == null)
            {
                Debug.Log("CH07_MISSING");
                return;
            }
            Invoke(chapter, "Awake");
            Invoke(chapter, "Start");
            chapter.RingIntercom();
            chapter.AnswerIntercom();
            chapter.OpenScanner017();
            chapter.RecordScannerSource();
            chapter.OpenMail("cleanup");
            chapter.RequestReview();
            chapter.OpenLog();
            chapter.OpenRevision();
            chapter.ExportRevision();
            chapter.OpenBook();
            chapter.EnhanceBook();
            chapter.MarkBook();
            chapter.OpenScanFolder();
            chapter.OpenPlateSource();
            chapter.CopyPlate();
            chapter.DelayGl18();
            chapter.MoveGl17();
            chapter.SetPlan12();
            chapter.ReplyMaster(2);
            chapter.DraftMother();
            chapter.SaveSchedule();
            Debug.Log("CH07_FLOW evidence=" + chapter.EvidenceCount + " scheduled=" + chapter.State.scheduled
                + " frames=" + chapter.State.frames);
            chapter.StartExposure();
            Debug.Log("CH07_FLOW exposure_started=" + chapter.State.exposureStarted);
            chapter.State.frames = 7;
            chapter.State.cloudAlarm = true;
            chapter.AbortExposure();
            chapter.State.frame4Included = false;
            chapter.RunStack();
            chapter.InvertPlate();
            chapter.ToggleOverlay();
            for (int index = 0; index < 5; index++) chapter.AdjustOpacity(-10);
            for (int index = 0; index < 3; index++) chapter.AdjustRotation(1);
            for (int index = 0; index < 3; index++) chapter.AdjustX(1);
            chapter.AdjustY(1);
            chapter.MarkTarget();
            chapter.ExportCompare();
            chapter.SetConclusion(0);
            chapter.SetSignature(1);
            chapter.SetCc(0);
            chapter.SubmitReview();
            chapter.SendZhou(1);
            chapter.CloseDome();
            chapter.WriteHandover();
            chapter.ToggleAirplane();
            chapter.FinishNight();
            Debug.Log("CH07_FLOW_FINAL evidence=" + chapter.EvidenceCount + " submitted=" + chapter.State.submitted
                + " aligned=" + chapter.State.aligned + " ending=" + chapter.State.ending);
            Debug.Log("CH07_FLOW_DONE");
        }

        public static void TestEndings()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Ch07_SeventeenthObservation.unity");
            Ch07Chapter chapter = UnityEngine.Object.FindObjectOfType<Ch07Chapter>();
            if (chapter == null) return;
            Invoke(chapter, "Awake");
            chapter.State.submitted = true;
            chapter.State.conclusion = "real";
            chapter.State.signature = "joint";
            chapter.State.cc = "hq";
            Debug.Log("CH07_ENDING_A " + chapter.DebugEndingId);
            chapter.State.signature = "zhou";
            Debug.Log("CH07_ENDING_A_ZHOU " + chapter.DebugEndingId);
            chapter.State.signature = "solo";
            chapter.State.cc = "internal";
            Debug.Log("CH07_ENDING_B " + chapter.DebugEndingId);
            chapter.State.conclusion = "unconfirmed";
            Debug.Log("CH07_ENDING_C " + chapter.DebugEndingId);
        }


        public static void RenderStates()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Ch07_SeventeenthObservation.unity");
            Ch07Chapter chapter = UnityEngine.Object.FindObjectOfType<Ch07Chapter>();
            if (chapter == null)
                return;
            Invoke(chapter, "Awake");
            Invoke(chapter, "Start");
            GameObject title = GameObject.Find("CH07 Title");
            if (title != null) title.SetActive(false);
            chapter.State.frames = 7;
            chapter.State.cloudAborted = true;
            chapter.State.frame4Included = false;
            chapter.RunStack();
            chapter.InvertPlate();
            chapter.ToggleOverlay();
            for (int index = 0; index < 5; index++) chapter.AdjustOpacity(-10);
            for (int index = 0; index < 3; index++) chapter.AdjustRotation(1);
            for (int index = 0; index < 3; index++) chapter.AdjustX(1);
            chapter.AdjustY(1);
            chapter.MarkTarget();
            chapter.ExportCompare();
            chapter.State.revisionEvidence = true;
            chapter.State.bookEvidence = true;
            chapter.State.plateEvidence = true;
            Render("Build/ch07_editor_overlay.png", new Vector3(0.0f, 1.22f, -0.20f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 35.0f);
            chapter.OpenReview();
            Render("Build/ch07_editor_review.png", new Vector3(0.78f, 1.15f, -0.20f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 35.0f);
            chapter.SetConclusion(0);
            chapter.SetSignature(1);
            chapter.SetCc(0);
            chapter.SubmitReview();
            chapter.CloseDome();
            chapter.WriteHandover();
            chapter.ToggleAirplane();
            Render("Build/ch07_editor_ending.png", new Vector3(0.0f, 1.25f, -0.20f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 60.0f);
            Debug.Log("CH07_STATES_DONE ending=" + chapter.State.ending);
        }


        public static void RenderCurrent()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Ch07_SeventeenthObservation.unity");
            Ch07Chapter chapter = UnityEngine.Object.FindObjectOfType<Ch07Chapter>();
            if (chapter != null)
            {
                Invoke(chapter, "Awake");
                Invoke(chapter, "Start");
            }
            GameObject title = GameObject.Find("CH07 Title");
            if (title != null) title.SetActive(false);
            Render("Build/ch07_editor_front.png", new Vector3(0.0f, 1.15f, 0.0f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 75.0f);
            Render("Build/ch07_editor_tcs.png", new Vector3(-0.72f, 1.16f, -0.10f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 42.0f);
            Render("Build/ch07_editor_data.png", new Vector3(0.0f, 1.22f, -0.10f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 42.0f);
            if (chapter != null)
            {
                chapter.OpenViewer();
                Render("Build/ch07_editor_viewer.png", new Vector3(0.0f, 1.22f, -0.10f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 42.0f);
            }
            Render("Build/ch07_editor_net.png", new Vector3(0.72f, 1.16f, -0.10f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 42.0f);
            if (chapter != null)
            {
                chapter.OpenMoreMail();
                Render("Build/ch07_editor_net_more.png", new Vector3(0.72f, 1.16f, -0.10f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 42.0f);
                chapter.OpenMoreMail();
            }
            Render("Build/ch07_editor_phone.png", new Vector3(1.12f, 0.80f, 0.0f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 50.0f);
            Render("Build/ch07_editor_intercom.png", new Vector3(-1.72f, 1.42f, -0.30f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 40.0f);
            Render("Build/ch07_editor_scanner.png", new Vector3(1.55f, 1.12f, -0.30f), Quaternion.Euler(0.0f, 180.0f, 0.0f), 40.0f);
            Debug.Log("CH07_RENDER_DONE");
        }

        private static void Invoke(object target, string method)
        {
            MethodInfo info = target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (info != null)
                info.Invoke(target, null);
        }

        private static void Render(string path, Vector3 position, Quaternion rotation, float fieldOfView)
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                Debug.Log("CH07_CAMERA_MISSING");
                return;
            }
            GameObject temporary = new GameObject("CH07 Render Camera");
            Camera renderCamera = temporary.AddComponent<Camera>();
            renderCamera.CopyFrom(camera);
            renderCamera.transform.SetPositionAndRotation(position, rotation);
            renderCamera.fieldOfView = fieldOfView;
            renderCamera.clearFlags = CameraClearFlags.SolidColor;
            renderCamera.backgroundColor = new Color(0.02f, 0.03f, 0.04f);
            RenderTexture target = RenderTexture.GetTemporary(1600, 1000, 24);
            renderCamera.targetTexture = target;
            renderCamera.Render();
            RenderTexture.active = target;
            Texture2D texture = new Texture2D(1600, 1000, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0);
            texture.Apply();
            byte[] png = texture.EncodeToPNG();
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? "Build");
            File.WriteAllBytes(path, png);
            RenderTexture.active = null;
            renderCamera.targetTexture = null;
            RenderTexture.ReleaseTemporary(target);
            UnityEngine.Object.DestroyImmediate(texture);
            UnityEngine.Object.DestroyImmediate(temporary);
            Debug.Log("CH07_RENDER " + path);
        }
    }
}
