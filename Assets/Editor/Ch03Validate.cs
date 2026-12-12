using System;
using System.IO;
using System.Text;
using Shiguang.Ch03;
using Shiguang.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class Ch03Validate
    {
        private static void Report(string name)
        {
            GameObject go = GameObject.Find(name);
            if (go == null)
            {
                Debug.Log("CH03_CHECK MISSING " + name);
                return;
            }
            Bounds bounds = new Bounds();
            bool has = false;
            foreach (Renderer renderer in go.GetComponentsInChildren<Renderer>())
            {
                if (!has) { bounds = renderer.bounds; has = true; }
                else bounds.Encapsulate(renderer.bounds);
            }
            Debug.Log("CH03_CHECK " + name + " pos=" + go.transform.position.ToString("F4")
                + " rot=" + go.transform.eulerAngles.ToString("F3")
                + " size=" + (has ? bounds.size.ToString("F4") : "none")
                + " min=" + (has ? bounds.min.ToString("F4") : "none")
                + " max=" + (has ? bounds.max.ToString("F4") : "none"));
        }

        private static void ReportCanvas(GameObject go)
        {
            Canvas canvas = go.GetComponent<Canvas>();
            if (canvas == null) return;
            Transform t = canvas.transform;
            Debug.Log("CH03_CANVAS " + go.name + " center=" + t.position.ToString("F4")
                + " forward=" + t.forward.ToString("F3")
                + " right=" + t.right.ToString("F3")
                + " up=" + t.up.ToString("F3")
                + " scale=" + t.lossyScale.ToString("F5"));
            Transform root = t;
            while (root.parent != null && !root.name.StartsWith("CH03_"))
                root = root.parent;
            Debug.Log("CH03_CANVAS_ROOT " + go.name + " root=" + root.name + " rootPos=" + root.position.ToString("F4"));
            Vector3 toEye = (new Vector3(0.0f, 1.15f, 0.0f) - t.position).normalized;
            Debug.Log("CH03_CANVAS_FACING " + go.name + " dot=" + Vector3.Dot(t.forward, toEye).ToString("F3"));
        }

        private static void RaycastButtons()
        {
            Physics.SyncTransforms();
            Vector3 eye = new Vector3(0.0f, 1.15f, 0.0f);
            int hitCount = 0;
            int total = 0;
            foreach (VRPointerTarget target in UnityEngine.Object.FindObjectsOfType<VRPointerTarget>())
            {
                total++;
                BoxCollider box = target.GetComponent<BoxCollider>();
                if (box == null)
                {
                    Debug.Log("CH03_CLICK " + target.name + " NO_COLLIDER");
                    continue;
                }
                Vector3 center = box.bounds.center;
                Vector3 direction = (center - eye).normalized;
                float distance = Vector3.Distance(eye, center);
                if (Physics.Raycast(eye, direction, out RaycastHit hit, distance + 0.5f))
                {
                    bool ok = hit.collider == box;
                    if (ok) hitCount++;
                    Debug.Log("CH03_CLICK " + target.name + " ok=" + ok + " hit=" + hit.collider.name
                        + " distance=" + distance.ToString("F3"));
                }
                else
                {
                    Debug.Log("CH03_CLICK " + target.name + " MISS distance=" + distance.ToString("F3"));
                }
            }
            Debug.Log("CH03_CLICK_SUMMARY " + hitCount + "/" + total);
        }

        public static void ValidateAndRender()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Ch03_Friday.unity");
            Report("CH03_OfficeShell");
            Report("CH03_Desk");
            Report("CH03_Monitor_Center");
            Report("CH03_Monitor_Side");
            Report("CH03_Chair");
            Report("CH03_Plant");
            Report("World Orientation");
            foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
            {
                if (go.GetComponent<Canvas>() != null)
                    ReportCanvas(go);
            }
            RaycastButtons();

            GameObject title = GameObject.Find("Chapter Title");
            GameObject calibration = GameObject.Find("View Calibration");
            GameObject preview = GameObject.Find("Publish Preview");
            if (title != null) title.SetActive(true);
            if (calibration != null) calibration.SetActive(false);
            if (preview != null) preview.SetActive(false);
            Render("Build/ch03_panel_title.png", new Vector3(0.0f, 1.15f, 0.0f), Quaternion.identity, false, 60.0f, 1600, 1000);
            if (title != null) title.SetActive(false);
            if (calibration != null) calibration.SetActive(true);
            Render("Build/ch03_panel_calibration.png", new Vector3(0.0f, 1.15f, 0.0f), Quaternion.identity, false, 60.0f, 1600, 1000);
            if (title != null) title.SetActive(false);
            if (calibration != null) calibration.SetActive(false);
            if (preview != null) preview.SetActive(false);

            Render("Build/ch03_fixed_front.png", new Vector3(0.0f, 1.15f, 0.0f), Quaternion.identity, false, 60.0f, 1600, 1000);
            Render("Build/ch03_fixed_left.png", new Vector3(0.0f, 1.15f, 0.0f), Quaternion.Euler(0.0f, -51.0f, 0.0f), false, 60.0f, 1600, 1000);
            Render("Build/ch03_fixed_right.png", new Vector3(0.0f, 1.15f, 0.0f), Quaternion.Euler(0.0f, 51.0f, 0.0f), false, 60.0f, 1600, 1000);

            GameObject ceiling = GameObject.Find("Shell_Ceiling");
            GameObject grid = GameObject.Find("Shell_Ceiling_Grid");
            if (ceiling != null) ceiling.SetActive(false);
            if (grid != null) grid.SetActive(false);
            Render("Build/ch03_fixed_plan.png", new Vector3(5.8f, 8.0f, 3.0f), Quaternion.LookRotation(Vector3.down, Vector3.forward), true, 10.5f, 1600, 1200);
            if (ceiling != null) ceiling.SetActive(true);
            if (grid != null) grid.SetActive(true);
            Debug.Log("CH03_VALIDATE_DONE");
        }

        public static void ValidateContentAndEndings()
        {
            FridayContent content = JsonUtility.FromJson<FridayContent>(File.ReadAllText("Assets/Resources/Content/ch03_content.json"));
            if (content == null || content.posts.Length != 10 || content.homePosts.Length != 12)
                throw new Exception("CH03 content tables are incomplete");
            foreach (FridaySearchContent search in content.searches)
            {
                if (Array.IndexOf(search.postIds, "anonymous") < 0)
                    throw new Exception("Anonymous post missing from search: " + search.keyword);
            }
            ExpectClockAndDeadline();
            ExpectEnding(true, true, true, true, "someday");
            ExpectEnding(true, true, false, true, "ontime");
            ExpectEnding(true, true, true, false, "ontime");
            ExpectEnding(true, false, false, false, "overtime");
            ExpectEnding(false, true, true, true, "overtime");
            Debug.Log("CH03_LOGIC_OK searches=4 posts=10 homePosts=12 endingPaths=5");
        }

        private static void ExpectClockAndDeadline()
        {
            GameObject item = new GameObject("CH03 Deadline Validation");
            try
            {
                FridayChapterController chapter = item.AddComponent<FridayChapterController>();
                if (chapter.CurrentTime != "17:38:00") throw new Exception("CH03 opening time");
                chapter.SetClockSeconds(1290);
                if (chapter.CurrentTime != "17:59:30") throw new Exception("CH03 countdown time");
                foreach (int second in new[] { 1319, 1320, 1321 })
                {
                    chapter.Load(JsonUtility.ToJson(new FridaySave { clock = second, choiceA = 1, slotA = true, slotB = true, slotC = true }));
                    chapter.Publish();
                    if (!chapter.Published || chapter.State.ontime != (second < 1320)) throw new Exception("CH03 publication deadline");
                    string published = chapter.CurrentTime;
                    chapter.SetClockSeconds(second + 10);
                    if (chapter.PublishedAt != published) throw new Exception("CH03 publication timestamp");
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(item); }
        }

        private static void ExpectEnding(bool ontime, bool recognized, bool replied, bool saved, string expected)
        {
            GameObject item = new GameObject("CH03 Ending Validation");
            FridayChapterController chapter = item.AddComponent<FridayChapterController>();
            FridaySave save = new FridaySave
            {
                ontime = ontime,
                recognized = recognized,
                replied = replied,
                saved = saved
            };
            chapter.Load(JsonUtility.ToJson(save));
            chapter.Finish();
            if (chapter.State.ending != expected)
                throw new Exception("Ending mismatch: expected " + expected + ", got " + chapter.State.ending);
            UnityEngine.Object.DestroyImmediate(item);
        }

        private static void Render(string path, Vector3 position, Quaternion rotation, bool orthographic, float sizeOrFov, int width, int height)
        {
            GameObject cameraObject = new GameObject("CH03 Validation Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.12f, 0.12f, 0.14f);
            camera.nearClipPlane = 0.04f;
            camera.farClipPlane = 60.0f;
            camera.allowHDR = false;
            camera.allowMSAA = true;
            camera.orthographic = orthographic;
            if (orthographic) camera.orthographicSize = sizeOrFov;
            else camera.fieldOfView = sizeOrFov;
            cameraObject.transform.SetPositionAndRotation(position, rotation);

            RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 24);
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            Directory.CreateDirectory("Build");
            File.WriteAllBytes(path, texture.EncodeToPNG());
            camera.targetTexture = null;
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(renderTexture);
            UnityEngine.Object.DestroyImmediate(texture);
            UnityEngine.Object.DestroyImmediate(cameraObject);
            Debug.Log("CH03_RENDER " + path);
        }
    }
}
