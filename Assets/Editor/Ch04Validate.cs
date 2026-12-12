using System.IO;
using System.Reflection;
using Shiguang.Ch03;
using Shiguang.Ch04;
using UnityEditor;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class Ch04Validate
    {
        public static void ImportAndInspect()
        {
            foreach (string path in Directory.GetFiles("Assets/models/ch04_office", "*.fbx"))
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            foreach (string name in new[] { "CH04_OfficeShell", "CH04_LinDesk", "CH04_Monitor", "CH04_PhoneOnCharger", "CH04_ArchModel" })
                Inspect(name);
            Debug.Log("CH04_IMPORT_INSPECT_DONE");
        }

        public static void CreateAndRender()
        {
            ShiguangSetup.CreateAllScenes();
            RenderCurrent();
        }

        public static void TestCadFlow()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Ch04_SeventhVersion.unity");
            SeventhFlowController flow = Object.FindObjectOfType<SeventhFlowController>();
            SeventhChapterController chapter = Object.FindObjectOfType<SeventhChapterController>();
            if (flow != null)
            {
                typeof(SeventhFlowController).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(flow, null);
                typeof(SeventhFlowController).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(flow, null);
            }
            if (flow == null || chapter == null)
            {
                Debug.Log("CH04_CAD_MISSING");
                return;
            }
            flow.SelectCadModule(0);
            flow.PlaceCadModule(1);
            flow.PlaceCadModule(0);
            flow.RotateCadRamp();
            flow.SelectCadModule(1);
            flow.PlaceCadModule(1);
            flow.SelectCadModule(2);
            flow.PlaceCadModule(2);
            Debug.Log("CH04_CAD placed=" + string.Join(",", chapter.State.cadPlaced)
                + " ramp=" + chapter.State.cadRampTurned + " mode=" + chapter.State.courtyardMode);
            flow.PickRamp(0);
            flow.BindXref();
            Debug.Log("CH04_CAD_BIND mode=" + chapter.State.courtyardMode
                + " merged=" + chapter.State.mergedRamp
                + " xref=" + chapter.State.xrefBound
                + " hint=" + flow.CurrentHint);
            flow.FixRamp();
            Debug.Log("CH04_CAD_RAMP_FIXED " + chapter.State.rampFixed);
            flow.UseNewCourtyard();
            Debug.Log("CH04_CAD_NEW_MODE " + chapter.State.courtyardMode);
            flow.UnloadXref();
            Debug.Log("CH04_CAD_GLASS_MODE " + chapter.State.courtyardMode);
            Debug.Log("CH04_CAD_DONE");
        }

        public static void RenderCurrent()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Ch04_SeventhVersion.unity");
            SeventhFlowController flow = Object.FindObjectOfType<SeventhFlowController>();
            if (flow != null)
            {
                typeof(SeventhFlowController).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(flow, null);
                typeof(SeventhFlowController).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(flow, null);
            }
            GameObject title = GameObject.Find("Chapter Title");
            GameObject ending = GameObject.Find("Seventh Ending");
            if (title != null) title.SetActive(false);
            if (ending != null) ending.SetActive(false);
            Render("Build/ch04_editor_front.png", new Vector3(0.0f, 1.15f, 0.0f), Quaternion.Euler(0.0f, 180.0f, 0.0f), false, 60.0f);
            Render("Build/ch04_editor_left_ui.png", new Vector3(0.33f, 1.07f, -0.25f), Quaternion.Euler(0.0f, 180.0f, 0.0f), false, 35.0f);
            Render("Build/ch04_editor_right_ui.png", new Vector3(-0.33f, 1.07f, -0.25f), Quaternion.Euler(0.0f, 180.0f, 0.0f), false, 35.0f);
            if (flow != null)
            {
                flow.OpenMail("zhou_old");
                Render("Build/ch04_editor_mail_detail.png", new Vector3(-0.33f, 1.07f, -0.25f), Quaternion.Euler(0.0f, 180.0f, 0.0f), false, 35.0f);
                flow.OpenPlatform();
                Render("Build/ch04_editor_platform.png", new Vector3(-0.33f, 1.07f, -0.25f), Quaternion.Euler(0.0f, 180.0f, 0.0f), false, 35.0f);
            }
            Render("Build/ch04_editor_player.png", new Vector3(0.0f, 1.15f, -0.2f), Quaternion.Euler(0.0f, 180.0f, 0.0f), false, 80.0f);
            SeventhChapterController chapter = Object.FindObjectOfType<SeventhChapterController>();
            if (flow != null && chapter != null)
            {
                flow.OpenStatement();
                flow.ToggleFragment("A");
                flow.ToggleFragment("F");
                flow.ToggleFragment("B");
                flow.OpenStatement();
                flow.ToggleFragment("B");
                Debug.Log("CH04_STATEMENT count=" + chapter.StatementCount + " valid=" + chapter.StatementValid
                    + " selected=" + string.Join(",", chapter.State.statementFragments)
                    + " hint=" + flow.CurrentHint);
                Render("Build/ch04_editor_statement.png", new Vector3(0.33f, 1.07f, -0.25f), Quaternion.Euler(0.0f, 180.0f, 0.0f), false, 35.0f);
            }
            string[] ceilings = { "Shell_Ceiling", "Shell_CeilingGrid", "Shell_CeilingTrays", "Shell_ACVents" };
            foreach (string name in ceilings)
            {
                GameObject item = GameObject.Find(name);
                if (item != null) item.SetActive(false);
            }
            Render("Build/ch04_editor_plan.png", new Vector3(2.8f, 8.0f, 3.0f), Quaternion.LookRotation(Vector3.down, Vector3.forward), true, 10.5f);
            foreach (string name in ceilings)
            {
                GameObject item = GameObject.Find(name);
                if (item != null) item.SetActive(true);
            }
            foreach (string name in new[] { "CH04_LinDesk", "CH04_Monitor", "CH04_Monitor (1)", "CH04_OfficeShell", "CH04_WindowWall", "CH04_ArchModel", "CH04_PhoneOnCharger" })
            {
                GameObject item = GameObject.Find(name);
                if (item != null)
                    Debug.Log("CH04_LAYOUT " + name + " pos=" + item.transform.position + " rot=" + item.transform.eulerAngles);
            }
            foreach (Canvas canvas in Object.FindObjectsOfType<Canvas>())
            {
                Transform transform = canvas.transform;
                Vector3 toEye = (new Vector3(0.0f, 1.15f, 0.0f) - transform.position).normalized;
                Debug.Log("CH04_CANVAS " + canvas.name + " pos=" + transform.position + " forward=" + transform.forward
                    + " toEye=" + toEye + " dot=" + Vector3.Dot(transform.forward, toEye).ToString("F3")
                    + " scale=" + transform.lossyScale + " enabled=" + canvas.enabled);
            }
            RaycastButtons();
            Debug.Log("CH04_RENDER_DONE");
        }

        private static void RaycastButtons()
        {
            Physics.SyncTransforms();
            Vector3 eye = new Vector3(0.0f, 1.15f, 0.0f);
            int hits = 0;
            int total = 0;
            foreach (FridayButton button in Object.FindObjectsOfType<FridayButton>())
            {
                BoxCollider collider = button.GetComponent<BoxCollider>();
                if (collider == null) continue;
                total++;
                Vector3 center = collider.bounds.center;
                Vector3 direction = (center - eye).normalized;
                float distance = Vector3.Distance(eye, center);
                if (Physics.Raycast(eye, direction, out RaycastHit hit, distance + 0.1f))
                {
                    bool ok = hit.collider == collider;
                    if (ok) hits++;
                    Debug.Log("CH04_BUTTON " + button.name + " ok=" + ok + " hit=" + hit.collider.name + " distance=" + distance.ToString("F3"));
                }
                else
                {
                    Debug.Log("CH04_BUTTON " + button.name + " MISS distance=" + distance.ToString("F3"));
                }
            }
            Debug.Log("CH04_BUTTON_SUMMARY " + hits + "/" + total);
        }

        private static void Render(string path, Vector3 position, Quaternion rotation, bool orthographic, float sizeOrFov)
        {
            GameObject cameraObject = new GameObject("CH04 Validation Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.09f, 0.11f);
            camera.nearClipPlane = 0.04f;
            camera.farClipPlane = 60.0f;
            camera.orthographic = orthographic;
            if (orthographic) camera.orthographicSize = sizeOrFov;
            else camera.fieldOfView = sizeOrFov;
            cameraObject.transform.SetPositionAndRotation(position, rotation);
            RenderTexture renderTexture = RenderTexture.GetTemporary(1600, 1000, 24);
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;
            Texture2D texture = new Texture2D(1600, 1000, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            camera.targetTexture = null;
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(renderTexture);
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(cameraObject);
            Debug.Log("CH04_RENDER " + path);
        }

        private static void Inspect(string name)
        {
            string path = "Assets/models/ch04_office/" + name + ".fbx";
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null)
                throw new FileNotFoundException(path);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            Bounds bounds = new Bounds();
            bool hasBounds = false;
            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
            {
                if (renderer.name.StartsWith("COL_")) continue;
                if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; }
                else bounds.Encapsulate(renderer.bounds);
            }
            Debug.Log("CH04_MODEL " + name + " rootRot=" + instance.transform.localRotation.eulerAngles
                + " size=" + bounds.size.ToString("F4") + " center=" + bounds.center.ToString("F4"));
            foreach (Transform child in instance.transform)
                Debug.Log("CH04_CHILD " + name + "/" + child.name + " localPos=" + child.localPosition + " localRot=" + child.localRotation.eulerAngles);
            Object.DestroyImmediate(instance);
        }
    }
}
