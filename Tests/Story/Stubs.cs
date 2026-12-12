// Minimal stand-ins for the Unity APIs used by this test suite.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UnityEngine
{
    public class SerializeField : Attribute
    {
    }

    public class Object
    {
        public static void Destroy(Object obj)
        {
            if (obj is GameObject go)
                go.transform.SetParent(null, false);
        }
    }

    public class GameObject : Object
    {
        public bool activeSelf = true;
        public string name;
        public RectTransform transform;
        public Dictionary<Type, Component> components = new();
        public GameObject(string name = "obj")
        {
            this.name = name;
            transform = new RectTransform
            {
                gameObject = this
            };
            components[typeof(RectTransform)] = transform;
        }

        public void SetActive(bool v)
        {
            activeSelf = v;
        }

        public T GetComponent<T>()
            where T : Component => components.Values.OfType<T>().FirstOrDefault();
        public T[] GetComponents<T>()
            where T : Component => components.Values.OfType<T>().ToArray();
        public T AddComponent<T>()
            where T : Component, new()
        {
            var component = new T
            {
                gameObject = this
            };
            components.Add(typeof(T), component);
            return component;
        }
    }

    public class Component : Object
    {
        GameObject owner;
        public GameObject gameObject { get => owner ??= new GameObject(); set => owner = value; }
        public Transform transform => gameObject.transform;

        public T GetComponent<T>()
            where T : Component => gameObject.GetComponent<T>();
        public T[] GetComponents<T>()
            where T : Component => gameObject.GetComponents<T>();
        public T GetComponentInChildren<T>()
            where T : Component => GetComponent<T>();
    }

    public class Transform : Component
    {
        public Transform parent;
        public Vector3 forward => new(0, 0, 1);
        public Vector3 InverseTransformPoint(Vector3 value) => value;
        public List<Transform> children = new();
        public Vector3 position, localPosition, localScale;
        public Quaternion rotation, localRotation;
        public void SetParent(Transform p, bool keep)
        {
            parent?.children.Remove(this);
            parent = p;
            parent?.children.Add(this);
        }

        public T[] GetComponentsInChildren<T>(bool includeInactive)
            where T : Component => GetComponents<T>().Concat(children.SelectMany(v => v.GetComponentsInChildren<T>(includeInactive))).ToArray();
        public int childCount => children.Count;

        public Transform GetChild(int index) => children[index];
        public void SetPositionAndRotation(Vector3 pos, Quaternion rot)
        {
            position = pos;
            rotation = rot;
        }
    }

    public class RectTransform : Transform
    {
        public Vector2 point, size;
    }

    public class Coroutine
    {
        Stack<IEnumerator> stack = new();
        public Coroutine(IEnumerator e)
        {
            stack.Push(e);
        }

        public bool Next()
        {
            while (stack.Count > 0)
            {
                var e = stack.Peek();
                if (!e.MoveNext())
                {
                    stack.Pop();
                    continue;
                }

                if (e.Current is IEnumerator seq)
                {
                    stack.Push(seq);
                    continue;
                }

                return true;
            }

            return false;
        }
    }

    public class MonoBehaviour : Component
    {
        List<Coroutine> jobs = new();
        public Coroutine StartCoroutine(IEnumerator e)
        {
            var c = new Coroutine(e);
            jobs.Add(c);
            if (!c.Next())
                jobs.Remove(c);
            return c;
        }

        public void StopAllCoroutines() => jobs.Clear();
        public void StopCoroutine(Coroutine c) => jobs.Remove(c);
        public void Tick(int count = 1)
        {
            for (int i = 0; i < count; i++)
                foreach (var j in jobs.ToArray())
                    if (jobs.Contains(j) && !j.Next())
                        jobs.Remove(j);
        }

        public T FindObjectOfType<T>()
            where T : class => null;
    }

    public class WaitForSeconds
    {
        public WaitForSeconds(float d)
        {
        }
    }

    public class WaitForSecondsRealtime
    {
        public WaitForSecondsRealtime(float d)
        {
        }
    }

    public class Time
    {
        public static float time, timeScale = 1, deltaTime = 0.1f, unscaledDeltaTime = .1f, unscaledTime;
    }

    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2 zero => default;

        public static Vector2 operator *(Vector2 a, float b) => new(a.x * b, a.y * b);
        public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);
        public float magnitude => MathF.Sqrt(x * x + y * y);
        public static implicit operator Vector3(Vector2 v) => new(v.x, v.y, 0);
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static Vector3 one => new(1, 1, 1);
        public static implicit operator Vector2(Vector3 v) => new(v.x, v.y);

        public static Vector3 operator *(Vector3 a, float f) => a;
        public static Vector3 operator +(Vector3 a, Vector3 b) => default;
        public static float Distance(Vector3 a, Vector3 b) => 1f;
    }

    public struct Ray
    {
        public Ray(Vector3 origin, Vector3 direction)
        {
        }
        public Vector3 GetPoint(float distance) => default;
    }

    public struct Plane
    {
        public Plane(Vector3 normal, Vector3 point)
        {
        }
        public bool Raycast(Ray ray, out float enter)
        {
            enter = 0;
            return false;
        }
    }

    public struct Vector4
    {
        public Vector4(float a, float b, float c, float d)
        {
        }
    }

    public struct Quaternion
    {
        public static Quaternion Euler(float x, float y, float z) => default;
        public static Quaternion operator *(Quaternion a, Quaternion b) => a;
    }

    public class Camera : Component
    {
        public static Camera main;
    }

    public struct Color
    {
        public float a;
        public Color(float r, float g, float b, float a = 1)
        {
            this.a = a;
        }

        public static Color clear => default;
        public static Color white => new(1, 1, 1);

        public static Color Lerp(Color a, Color b, float t) => a;
    }

    public struct Color32
    {
        public byte a;
        public static Color32 Lerp(Color32 a, Color32 b, float t) => a;
        public Color32(byte a, byte b, byte c, byte d)
        {
            this.a = d;
        }
    }

    public static class Debug
    {
        public static void Log(string m)
        {
        }

        public static void LogWarning(string m)
        {
            throw new Exception(m);
        }
    }

    public class AudioClip
    {
        public float length = 1;
        public void SetData(float[] a, int pos)
        {
        }

        public static AudioClip Create(string n, int a, int b, int c, bool d) => new();
    }

    public class AudioSource : Component
    {
        public AudioClip clip;
        public bool loop, playOnAwake;
        public float volume, spatialBlend;
        public bool isPlaying;
        public void Play()
        {
            isPlaying = true;
        }

        public void Stop()
        {
            isPlaying = false;
        }

        public void PlayOneShot(AudioClip clip)
        {
        }
    }

    public class Material
    {
        public Color color;
        public void EnableKeyword(string k)
        {
        }

        public void DisableKeyword(string k)
        {
        }
    }

    public class Renderer : Component
    {
        public Material material = new();
    }

    public class Light : Component
    {
        public float intensity;
    }

    public class Collider : Component
    {
        public bool enabled = true;
    }

    public class BoxCollider : Collider
    {
        public Vector3 size, center;
    }

    public class Mathf
    {
        public static float Sqrt(float v) => MathF.Sqrt(v);
        public static float Abs(float v) => MathF.Abs(v);
        public const float PI = MathF.PI;
        public static int FloorToInt(float v) => (int)MathF.Floor(v);
        public static int RoundToInt(float v) => (int)MathF.Round(v);
        public static float Sin(float v) => MathF.Sin(v);
        public static float Lerp(float a, float b, float t) => a + (b - a) * t;
        public static float Clamp01(float v) => Math.Clamp(v, 0, 1);
        public static float Clamp(float v, float a, float b) => Math.Clamp(v, a, b);
        public static int Clamp(int v, int a, int b) => Math.Clamp(v, a, b);
        public static float Max(float a, float b) => Math.Max(a, b);
        public static float Min(float a, float b) => Math.Min(a, b);
        public static int Max(int a, int b) => Math.Max(a, b);
        public static int Min(int a, int b) => Math.Min(a, b);
    }

    public static class JsonUtility
    {
        static JsonSerializerOptions opts = new()
        {
            IncludeFields = true
        };
        public static T FromJson<T>(string data) => JsonSerializer.Deserialize<T>(data, opts);
        public static string ToJson(object obj) => JsonSerializer.Serialize(obj, opts);
    }

    public class TextAsset
    {
        public string text;
        public byte[] bytes;
    }

    public class Resources
    {
        public static T Load<T>(string key)
            where T : class
        {
            string p = Path.Combine("..", "..", "Assets", "Resources", key);
            if (typeof(T) == typeof(TextAsset))
                return new TextAsset
                {
                    text = File.ReadAllText(p + ".json")
                }

                as T;
            if (File.Exists(p + ".png") || File.Exists(p + ".bytes"))
                return new Texture2D(1, 1, default, false) as T;
            throw new Exception("Missing resource: " + p);
        }

        public static void UnloadAsset(object obj)
        {
        }
    }

    public struct Rect
    {
        public Rect(float x, float y, float w, float h)
        {
        }
    }

    public enum TextureFormat
    {
        RGBA32
    }

    public enum HideFlags
    {
        DontSave
    }

    public enum SpriteMeshType
    {
        FullRect
    }

    public enum TextureWrapMode
    {
        Clamp
    }

    public enum FilterMode
    {
        Bilinear
    }

    public static class ImageConversion
    {
        public static bool LoadImage(Texture2D texture, byte[] data, bool markNonReadable) => true;
    }

    public class Texture2D : Object
    {
        public TextureWrapMode wrapMode;
        public FilterMode filterMode;
        public Texture2D(int w, int h, TextureFormat f, bool b)
        {
        }

        public void SetPixels32(Color32[] c)
        {
        }

        public void Apply()
        {
        }

        public HideFlags hideFlags;
    }

    public class Sprite
    {
        public static Sprite Create(Texture2D t, Rect r, Vector2 v, float f, uint d, SpriteMeshType m, Vector4 u) => new();
    }
}

namespace UnityEngine.UI
{
    public class RectMask2D : Component
    {
    }

    public class Image : Component
    {
        public float pixelsPerUnitMultiplier;
        public enum Type
        {
            Sliced
        }

        public Type type;
        public Sprite sprite;
        public Color color;
        public bool raycastTarget;
        public float fillAmount;
    }

    public class RawImage : Image
    {
        public Rect uvRect;
        public Texture2D texture;
    }
}

namespace TMPro
{
    public class TMP_Text : Component
    {
        public string text;
    }

    public class TMP_FontAsset
    {
    }

    public enum TextAlignmentOptions
    {
        Center,
        Left,
        TopLeft
    }
}

namespace Shiguang.Core
{
    public class ChapterMeta
    {
        public string id, title, accentHex, blurb, duration, scene;
        public int endingCount;
        public string[] tags;
    }

    public class ChapterContext
    {
    }

    public abstract class ChapterBase : MonoBehaviour
    {
        public abstract string ChapterId { get; }
        public abstract string Title { get; }
        public abstract string AccentHex { get; }
        public abstract ChapterMeta Meta { get; }

        public float progress;
        public string blob;
        public List<string> endings = new();
        public void SaveCheckpoint()
        {
            blob = Save();
        }

        public void ReportProgress(float v)
        {
            progress = v;
        }

        public void ReportEnding(string e)
        {
            endings.Add(e);
        }

        public virtual void Enter(ChapterContext ctx)
        {
        }

        public virtual void Exit()
        {
        }

        public virtual void Load(string data)
        {
        }

        public virtual string Save() => "";
        public void ReturnToShell()
        {
        }

        public virtual void Pause()
        {
        }

        public virtual void Resume()
        {
        }

        protected virtual void Update()
        {
        }
    }

    public class AppController
    {
        public static AppController Instance = null;
        public SaveStore Save;
    }

    public class SaveStore
    {
        public void SaveBlob(string id, string blob, string cp)
        {
        }
    }
}

namespace Shiguang.Ch01
{
    public class EchoConversationController
    {
        public void PlayPhase(string s)
        {
        }

        public void StopPlayback()
        {
        }

        public void AppendInquiry(string t, string v, string[] a)
        {
        }
    }

    public class EchoEndingController
    {
        public string shown;
        public void Show(string e)
        {
            shown = e;
        }
    }
}

namespace Shiguang.Ch02
{
    public class RadioPhone
    {
        public bool IsRinging;
        public void StartRinging()
        {
        }

        public void StopRinging()
        {
        }
    }

    public class RadioKnob
    {
        public event Action<float> ValueChanged;
        public void SetValue(float x)
        {
            ValueChanged?.Invoke(x);
        }
    }

    public class RadioSignalController
    {
        public event Action<string> SegmentCompleted;
        public string CurrentSegmentId;
        public float Frequency = 87, Volume = 5;
        public void SetFrequency(float f)
        {
            Frequency = f;
        }

        public void SetVolume(float f)
        {
            Volume = f;
        }

        public void SetPaused(bool v)
        {
        }

        public void SetPowered(bool v)
        {
        }

        public void PlaySpecific(string id)
        {
            CurrentSegmentId = id;
        }
    }
}

namespace Shiguang.Ch03
{
    public class FridayUI
    {
        public FridayButton Button(Transform root, string label, Vector2 pos, Vector2 size, Action click, string accent = "", float fs = 24, bool solid = true, string hover = "")
        {
            RectTransform rect = Panel(root, label, pos, size, accent);
            var b = rect.gameObject.AddComponent<FridayButton>();
            b.click = click;
            return b;
        }

        public FridayUI(TMP_FontAsset a, TMP_FontAsset b, TMP_FontAsset c)
        {
        }

        public static Color Color(string hex) => new(0, 0, 0);
        public RectTransform Panel(Transform parent, string name, Vector2 pos, Vector2 size, string clr = null)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            item.transform.point = pos;
            item.transform.size = size;
            if (clr != null)
                item.AddComponent<Image>();
            return item.transform;
        }

        public void Text(Transform parent, string text, Vector2 pos, Vector2 size, float fs, string color, TMP_FontAsset font, TextAlignmentOptions align)
        {
            Panel(parent, text, pos, size);
        }
    }

    public class FridayButton : Component
    {
        public Action click;
        public void Configure(Action a, Image i, TMP_Text text, Color c, Color h, Color t)
        {
            click = a;
            if (i != null)
                i.color = c;
        }

        public void SetInteractable(bool v)
        {
        }
        public void ConfigureGesture(Shiguang.Interaction.IVRGestureSurface surface)
        {
        }
    }
}
