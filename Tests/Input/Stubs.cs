// Minimal stand-ins for the Unity APIs used by this test suite.
using System;
using System.Linq;
using System.Collections.Generic;
using Q = System.Numerics.Quaternion;
using V = System.Numerics.Vector3;

namespace UnityEngine
{
    public class SerializeField : Attribute
    {
    }

    public class RequireComponent : Attribute
    {
        public RequireComponent(Type t)
        {
        }
    }

    public class Component
    {
        public GameObject gameObject;
        public string name => gameObject.name;
        public Transform transform => gameObject.transform;

        public T GetComponent<T>() => gameObject.GetComponent<T>();
        public T[] GetComponents<T>() => gameObject.components.OfType<T>().ToArray();
        public T GetComponentInParent<T>(bool includeInactive = false)
        {
            Transform t = transform;
            while (t != null)
            {
                var value = t.GetComponent<T>();
                if (value != null)
                    return value;
                t = t.parent;
            }

            return default;
        }
    }

    public class Behaviour : Component
    {
        public bool enabled = true;
        public bool isActiveAndEnabled => enabled && gameObject.activeInHierarchy;
    }

    public class MonoBehaviour : Behaviour
    {
    }

    public class GameObject
    {
        public List<Component> components = new List<Component>();
        public string name;
        public bool activeSelf = true;
        public bool activeInHierarchy => activeSelf && (transform.parent == null || transform.parent.gameObject.activeInHierarchy);

        public Transform transform;
        public GameObject(string s, params Type[] types)
        {
            name = s;
            transform = types.Contains(typeof(RectTransform)) ? (Transform)AddComponent<RectTransform>() : AddComponent<Transform>();
        }

        public void SetActive(bool b) => activeSelf = b;
        public T GetComponent<T>() => components.OfType<T>().FirstOrDefault();
        public T AddComponent<T>()
            where T : Component, new()
        {
            var t = new T
            {
                gameObject = this
            };
            components.Add(t);
            return t;
        }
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

        public static Vector2 operator *(Vector2 v, float f) => new Vector2(v.x * f, v.y * f);
        public static implicit operator Vector3(Vector2 v) => new Vector3(v.x, v.y, 0);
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

        public static Vector3 back => new Vector3(0, 0, -1);
        public static Vector3 up => new Vector3(0, 1, 0);
        public static Vector3 one => new Vector3(1, 1, 1);
        public Vector3 normalized => sqrMagnitude < 1e-10f ? default : V.Normalize(this);
        public float sqrMagnitude => x * x + y * y + z * z;

        public static implicit operator V(Vector3 v) => new V(v.x, v.y, v.z);
        public static implicit operator Vector3(V v) => new Vector3(v.X, v.Y, v.Z);
        public static Vector3 operator +(Vector3 a, Vector3 b) => (V)a + (V)b;
        public static Vector3 operator -(Vector3 a, Vector3 b) => (V)a - (V)b;
        public static Vector3 operator -(Vector3 a) => -(V)a;
        public static Vector3 operator *(Vector3 a, float b) => (V)a * b;
        public static Vector3 ProjectOnPlane(Vector3 v, Vector3 axis) => v - axis * (Dot(v, axis) / axis.sqrMagnitude);
        public static float Dot(Vector3 a, Vector3 b) => V.Dot(a, b);
        public static float SignedAngle(Vector3 a, Vector3 b, Vector3 axis) => MathF.Atan2(V.Dot(V.Cross(a, b), axis.normalized), Dot(a, b)) * Mathf.Rad2Deg;
        public static Vector3 ClampMagnitude(Vector3 v, float f) => v.sqrMagnitude > f * f ? v.normalized * f : v;
        public static float Distance(Vector3 a, Vector3 b) => V.Distance(a, b);
    }

    public struct Quaternion
    {
        Q q;
        public float z => q.Z;
        public float w => q.W;

        public static implicit operator Quaternion(Q q) => new Quaternion
        {
            q = q
        };
        public static Quaternion Inverse(Quaternion q) => Q.Inverse(q.q);
        public static Quaternion AngleAxis(float angle, Vector3 axis) => Q.CreateFromAxisAngle(axis.normalized, angle / Mathf.Rad2Deg);
        public static Quaternion operator *(Quaternion a, Quaternion b) => a.q * b.q;
        public static Vector3 operator *(Quaternion a, Vector3 v) => V.Transform(v, a.q);
        public static Quaternion LookRotation(Vector3 dir, Vector3 axis) => Q.Identity;
        public static Quaternion RotateTowards(Quaternion a, Quaternion b, float d) => a;
    }

    public enum Space
    {
        Self
    }

    public class Transform : Component
    {
        public Transform parent;
        public Vector3 position, localScale = Vector3.one;
        public Vector3 localPosition { get => position; set => position = value; }

        public Quaternion rotation = Q.Identity;
        public Quaternion localRotation { get => rotation; set => rotation = value; }
        public Vector3 forward => rotation * (Vector3)V.UnitZ;
        public Vector3 right => rotation * (Vector3)V.UnitX;

        public Vector3 InverseTransformPoint(Vector3 p) => Quaternion.Inverse(rotation) * (p - position);
        public Vector3 TransformPoint(Vector3 p) => position + rotation * p;
        public Vector3 TransformDirection(Vector3 p) => rotation * p;
        public void SetPositionAndRotation(Vector3 p, Quaternion r)
        {
            position = p;
            rotation = r;
        }

        public void SetParent(Transform p, bool keep)
        {
            parent = p;
        }

        public void Rotate(Vector3 axis, float delta, Space s) => rotation = rotation * Quaternion.AngleAxis(delta, axis);
    }

    public class Camera : Behaviour
    {
        public static Camera main;
    }

    public struct Rect
    {
        public float height, width;
        public bool Contains(Vector3 point) => Math.Abs(point.x) <= width / 2 && Math.Abs(point.y) <= height / 2;
    }

    public class RectTransform : Transform
    {
        public Vector2 sizeDelta, pivot, anchorMin, anchorMax, anchoredPosition;
        public Rect rect => new Rect
        {
            height = sizeDelta.y,
            width = sizeDelta.x
        };
    }

    public class AudioSource : Behaviour
    {
        public bool loop;
        public void Play()
        {
        }

        public void Stop()
        {
        }
    }

    public class Rigidbody : Component
    {
        public bool isKinematic;
    }

    public class Collider : Component
    {
    }

    public class BoxCollider : Collider
    {
        public Vector3 size, center;
    }

    public class Material
    {
        public Color color;
    }

    public class Renderer : Component
    {
        public bool enabled;
        public Material material = new Material();
    }

    public class LineRenderer : Renderer
    {
        public int positionCount;
        public bool useWorldSpace;
        public float startWidth, endWidth;
        public void SetPosition(int i, Vector3 p)
        {
        }
    }

    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a = 1)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }

        public static Color white => new Color(1, 1, 1);

        public static Color Lerp(Color a, Color b, float t) => b;
    }

    public static class ColorUtility
    {
        public static bool TryParseHtmlString(string s, out Color c)
        {
            c = default;
            return true;
        }
    }

    public static class Debug
    {
        public static void Log(string s)
        {
        }
    }

    public static class Time
    {
        public static float unscaledTime, deltaTime, time;
    }

    public static class Mathf
    {
        public const float Rad2Deg = 180f / MathF.PI;
        public static float DeltaAngle(float a, float b) => MathF.IEEERemainder(b - a, 360f);
        public static float Atan2(float a, float b) => MathF.Atan2(a, b);
        public static float Abs(float x) => MathF.Abs(x);
        public static float Max(float a, float b) => MathF.Max(a, b);
        public static float Round(float x) => MathF.Round(x);
        public static float Clamp(float v, float a, float b) => Math.Clamp(v, a, b);
        public static bool Approximately(float a, float b) => Math.Abs(a - b) < 0.00001;
    }

    public struct Ray
    {
        public Vector3 origin, d;
        public Ray(Vector3 o, Vector3 d)
        {
            origin = o;
            this.d = d;
        }

        public Vector3 GetPoint(float f) => origin + d * f;
    }

    public struct Plane
    {
        Vector3 n, p;
        public Plane(Vector3 n, Vector3 p)
        {
            this.n = n;
            this.p = p;
        }

        public bool Raycast(Ray r, out float dist)
        {
            dist = Vector3.Dot(p - r.origin, n) / Vector3.Dot(r.d, n);
            return float.IsFinite(dist) && dist > 0;
        }
    }

    public struct RaycastHit
    {
        public Collider collider;
        public float distance;
        public Vector3 point;
    }

    public enum QueryTriggerInteraction
    {
        Collide
    }

    public static class Physics
    {
        public static RaycastHit[] samples = Array.Empty<RaycastHit>();
        public static int calls;
        public static int RaycastNonAlloc(Vector3 o, Vector3 d, RaycastHit[] hits, float len, int mask, QueryTriggerInteraction q)
        {
            calls++;
            var n = Math.Min(hits.Length, samples.Length);
            Array.Copy(samples, hits, n);
            return n;
        }
    }
}

namespace UnityEngine.Events
{
    public class UnityEvent
    {
        public event Action fn;
        public void Invoke() => fn?.Invoke();
    }
}

namespace UnityEngine.UI
{
    public class Graphic : MonoBehaviour
    {
        public Color color;
        public bool raycastTarget;
    }

    public class Image : Graphic
    {
    }

    public class RectMask2D : Behaviour
    {
    }
}

namespace UnityEngine.XR
{
    public enum XRNode
    {
        LeftHand = 4,
        RightHand = 5
    }

    [Flags]
    public enum InputDeviceCharacteristics
    {
        Controller = 1,
        HandTracking = 2
    }

    public struct InputDevice
    {
        public bool isValid;
        public InputDeviceCharacteristics characteristics;
        public bool TryGetFeatureValue(int x, out float f)
        {
            f = x == 1 ? InputDevices.trigger : InputDevices.grip;
            return true;
        }

        public bool TryGetFeatureValue(string x, out bool f)
        {
            f = InputDevices.tracked;
            return true;
        }

        public void SendHapticImpulse(int i, float x, float t)
        {
        }
    }

    public static class CommonUsages
    {
        public const int trigger = 1, grip = 2;
        public const string isTracked = "tracked";
    }

    public static class InputDevices
    {
        public static float trigger, grip;
        public static bool tracked = true;
        public static InputDevice GetDeviceAtXRNode(XRNode node) => new InputDevice
        {
            isValid = true,
            characteristics = InputDeviceCharacteristics.Controller
        };
    }
}

namespace TMPro
{
    public enum TextAlignmentOptions
    {
        Left,
        Center
    }

    public enum TextOverflowModes
    {
        Overflow
    }

    public class TMP_FontAsset
    {
    }

    public class TMP_Text : UnityEngine.MonoBehaviour
    {
        public string text;
        public UnityEngine.Color color;
    }

    public class TextMeshProUGUI : TMP_Text
    {
        public TMP_FontAsset font;
        public float fontSize;
        public TextAlignmentOptions alignment;
        public bool raycastTarget, enableWordWrapping;
        public TextOverflowModes overflowMode;
    }
}

namespace UnityEngine
{
    // 2022.3 API already used by unmodified GrabbableObject.
    public static class VersionBridge
    {
        public static void SetLocalPositionAndRotation(this Transform transform, Vector3 p, Quaternion r)
        {
            transform.localPosition = p;
            transform.localRotation = r;
        }
    }
}
