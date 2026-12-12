using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Shiguang.Interaction
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class HtmlPanel : MonoBehaviour, IVRPointerTarget, IVRDragTarget
    {
        [SerializeField] private RawImage target;
        [SerializeField, Tooltip("相对于 Assets/StreamingAssets/html/ 的入口文件")] private string relativeUrl = "demo/index.html";
        [SerializeField] private int pixelWidth = 1080;
        [SerializeField] private int pixelHeight = 1920;
        [SerializeField, Range(1, 30)] private float framesPerSecond = 12.0f;
        [SerializeField] private string editorPreviewResource = "Html/demo";
        [SerializeField] private bool interactive = true;
        [SerializeField] private bool flipY;

        private AndroidJavaObject surface;
        private Texture2D texture;
        private float nextCapture;
        private bool dragging;
        private bool initialized;

        public string RelativeUrl => relativeUrl;
        public int FrameCount { get; private set; }
        public bool Ready { get; private set; }
        public string LastError { get; private set; } = string.Empty;

        private void Start()
        {
            if (target == null) target = GetComponentInChildren<RawImage>();
            if (target == null)
            {
                LastError = "HtmlPanel 缺少 RawImage。";
                Debug.LogError("SHIGUANG_HTML_ERROR " + LastError);
                enabled = false;
                return;
            }
            target.uvRect = flipY ? new Rect(0, 1, 1, -1) : new Rect(0, 0, 1, 1);
#if UNITY_ANDROID && !UNITY_EDITOR
            InitializeAndroid();
#else
            target.texture = Resources.Load<Texture2D>(editorPreviewResource);
            Ready = target.texture != null;
            FrameCount = 1;
            Debug.Log("SHIGUANG_HTML_EDITOR_PREVIEW " + editorPreviewResource + " " + Ready);
#endif
        }

        private void InitializeAndroid()
        {
            try
            {
                AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
                surface = new AndroidJavaObject("com.shiguang.html.HtmlSurface", activity, pixelWidth, pixelHeight);
                texture = new Texture2D(pixelWidth, pixelHeight, TextureFormat.RGB24, false, false);
                initialized = true;
                Load(relativeUrl);
            }
            catch (Exception error)
            {
                LastError = error.Message;
                Debug.LogError("SHIGUANG_HTML_INIT_FAILED " + error);
            }
        }

        private void Update()
        {
            if (!initialized || surface == null || Time.unscaledTime < nextCapture) return;
            nextCapture = Time.unscaledTime + 1.0f / Mathf.Max(1.0f, framesPerSecond);
            CaptureFrame();
        }

        private void CaptureFrame()
        {
            try
            {
                byte[] bytes = surface.Call<byte[]>("capture");
                if (bytes == null || bytes.Length < 64) return;
                if (texture.LoadImage(bytes, false))
                {
                    target.texture = texture;
                    FrameCount++;
                    if (!Ready)
                    {
                        Ready = true;
                        Debug.Log("SHIGUANG_HTML_READY " + relativeUrl + " " + pixelWidth + "x" + pixelHeight);
                    }
                }
            }
            catch (Exception error)
            {
                LastError = error.Message;
                Debug.LogError("SHIGUANG_HTML_CAPTURE_FAILED " + error.Message);
            }
        }

        public void Load(string url)
        {
            string normalized = Normalize(url);
            if (string.IsNullOrEmpty(normalized))
            {
                LastError = "HTML 路径必须位于 StreamingAssets/html 内。";
                Debug.LogError("SHIGUANG_HTML_ERROR " + LastError);
                return;
            }
            relativeUrl = normalized;
#if UNITY_ANDROID && !UNITY_EDITOR
            if (initialized && surface != null)
            {
                Ready = false;
                surface.Call("loadUrl", "file:///android_asset/html/" + relativeUrl);
                nextCapture = 0.0f;
            }
#endif
        }

        public void Reload()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (initialized && surface != null) surface.Call("reload");
            nextCapture = 0.0f;
#endif
        }

        public void LoadHtml(string html, string baseUrl = "file:///android_asset/html/")
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (initialized && surface != null)
            {
                Ready = false;
                surface.Call("loadHtml", html, baseUrl);
                nextCapture = 0.0f;
            }
#endif
        }

        public string EvaluateJavascript(string script)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (initialized && surface != null)
            {
                surface.Call("evaluateJavascript", script);
                return surface.Call<string>("getJavascriptResult");
            }
#endif
            return string.Empty;
        }

        public string GetJavascriptResult()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (initialized && surface != null)
                return surface.Call<string>("getJavascriptResult");
#endif
            return string.Empty;
        }

        public void DebugSaveCapture(string path)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (initialized && surface != null)
                Debug.Log("SHIGUANG_HTML_SAVE " + surface.Call<bool>("saveCapture", path));
#endif
        }

        public void DebugTouchCssPixels(Vector2 pixel)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (initialized && surface != null) surface.Call("touchCss", pixel.x, pixel.y);
#endif
        }

        public void DebugTouchPixels(Vector2 pixel)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!initialized || surface == null) return;
            surface.Call("touch", 0, pixel.x, pixel.y);
            surface.Call("touch", 1, pixel.x, pixel.y);
            Debug.Log("SHIGUANG_HTML_TOUCH_PIXEL " + pixel.x + "," + pixel.y);
#endif
        }

        private static string Normalize(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            string normalized = url.Replace('\\', '/').TrimStart('/');
            if (normalized.Contains("..") || normalized.Contains("://")) return null;
            return normalized;
        }

        public void OnPointerEnter(XRNode node) { }
        public void OnPointerExit(XRNode node) { }

        public void OnPointerClick(XRNode node)
        {
            if (!interactive || dragging) return;
            if (TryUv(node, out Vector2 uv)) Touch(0, uv);
            if (TryUv(node, out uv)) Touch(1, uv);
        }

        public void OnDragStart(XRNode node, Transform controller)
        {
            if (!interactive) return;
            if (TryUv(controller, out Vector2 uv))
            {
                dragging = true;
                Touch(0, uv);
            }
        }

        public void OnDrag(XRNode node, Transform controller)
        {
            if (!interactive) return;
            if (TryUv(controller, out Vector2 uv)) Touch(2, uv);
        }

        public void OnDragEnd(XRNode node, Transform controller)
        {
            if (!interactive) return;
            if (TryUv(controller, out Vector2 uv)) Touch(1, uv);
            dragging = false;
        }

        private void Touch(int action, Vector2 uv)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!initialized || surface == null) return;
            float x = Mathf.Clamp01(uv.x) * pixelWidth;
            float y = Mathf.Clamp01(1.0f - uv.y) * pixelHeight;
            surface.Call("touch", action, x, y);
            if (action == 0) Debug.Log("SHIGUANG_HTML_TOUCH " + action + " " + x + "," + y);
#endif
        }

        private bool TryUv(Transform controller, out Vector2 uv)
        {
            return TryUv(controller.position, controller.forward, out uv);
        }

        private bool TryUv(XRNode node, out Vector2 uv)
        {
            Transform controller = GameObject.Find(node == XRNode.RightHand ? "Right Controller" : "Left Controller")?.transform;
            if (controller != null) return TryUv(controller, out uv);
            uv = Vector2.zero;
            return false;
        }

        private bool TryUv(Vector3 origin, Vector3 direction, out Vector2 uv)
        {
            uv = Vector2.zero;
            if (target == null) return false;
            Ray ray = new Ray(origin, direction);
            if (!GetComponent<Collider>().Raycast(ray, out RaycastHit hit, 10.0f)) return false;
            Vector3 local = target.rectTransform.InverseTransformPoint(hit.point);
            Rect rect = target.rectTransform.rect;
            uv = new Vector2(Mathf.Clamp01((local.x - rect.xMin) / rect.width), Mathf.Clamp01((local.y - rect.yMin) / rect.height));
            return true;
        }

        private void OnDestroy()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (surface != null)
            {
                surface.Call("destroy");
                surface.Dispose();
                surface = null;
            }
            if (texture != null) Destroy(texture);
#endif
        }
    }
}
