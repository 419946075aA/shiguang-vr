// Minimal stand-ins for the Unity APIs used by this test suite.
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using System;

namespace UnityEngine
{
    public class SerializeField : Attribute
    {
    }

    public class Transform
    {
        public Transform parent;
        public GameObject gameObject = new GameObject();
    }

    public class GameObject
    {
        public bool active = true;
        public void SetActive(bool v)
        {
            active = v;
        }
    }

    public class MonoBehaviour
    {
        public Transform transform = new Transform
        {
            parent = new Transform()
        };
        public GameObject gameObject = new GameObject();
        public T GetComponent<T>()
            where T : class => null;
        Stack<IEnumerator> current;
        public void StopAllCoroutines()
        {
            current = null;
        }

        public void StartCoroutine(IEnumerator ie)
        {
            current = new Stack<IEnumerator>();
            current.Push(ie);
            Tick();
        }

        public void Tick()
        {
            var stack = current;
            while (stack != null && stack == current && stack.Count != 0)
            {
                var top = stack.Peek();
                if (!top.MoveNext())
                {
                    stack.Pop();
                    continue;
                }

                if (top.Current is IEnumerator sub)
                {
                    stack.Push(sub);
                    continue;
                }

                break;
            }
        }
    }

    public class WaitForSecondsRealtime : IEnumerator
    {
        float remaining;
        public WaitForSecondsRealtime(float seconds)
        {
            remaining = seconds;
        }

        public bool MoveNext()
        {
            remaining -= Time.unscaledDeltaTime;
            return remaining > 0;
        }

        public void Reset()
        {
        }

        public object Current => null;
    }

    public static class Time
    {
        public static float unscaledDeltaTime = 0.01f;
    }

    public struct Color
    {
        public Color(float r, float g, float b, float a = 1)
        {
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
    }

    public static class Mathf
    {
        public static int Clamp(int f, int a, int b) => Math.Clamp(f, a, b);
        public static int Max(int a, int b) => Math.Max(a, b);
        public static int CeilToInt(float a) => (int)Math.Ceiling(a);
        public static float Clamp01(float a) => Math.Clamp(a, 0f, 1f);
    }

    public static class JsonUtility
    {
        static JsonSerializerOptions opts = new JsonSerializerOptions
        {
            IncludeFields = true
        };
        public static string ToJson(object data) => JsonSerializer.Serialize(data, opts);
        public static void FromJsonOverwrite(string json, object data)
        {
            var obj = JsonSerializer.Deserialize(json, data.GetType(), opts);
            foreach (var f in data.GetType().GetFields())
                f.SetValue(data, f.GetValue(obj));
        }
    }

    public static class Debug
    {
        public static void Log(string s)
        {
        }

        public static void LogWarning(string s)
        {
        }
    }
}

namespace TMPro
{
    public class TMP_Text : UnityEngine.MonoBehaviour
    {
        public string text;
    }
}

namespace UnityEngine.UI
{
    public class Image : UnityEngine.MonoBehaviour
    {
        public Color color;
    }
}

namespace Shiguang.Core
{
    public class SaveStore
    {
        public string blob;
        public string checkpoint;
        public float progress;
        public HashSet<string> endings = new HashSet<string>();
        public int writes;
        public SaveStore GetChapter(string id) => this;
        public void SaveChapter(string id, string b, string cp, float p, string ending = null)
        {
            blob = b;
            checkpoint = cp;
            progress = p;
            ++writes;
            if (ending != null)
                endings.Add(ending);
        }
    }

    public class AppController
    {
        public static AppController Instance = new AppController();
        public SaveStore Save = new SaveStore();
    }
}

namespace Shiguang.Interaction
{
    using UnityEngine;

    public class HoloChapterController
    {
        public void ReturnToShell()
        {
        }
    }

    public class HoloWindowController
    {
        public void EmitEvidence()
        {
        }
    }

    public class HoloWindow : MonoBehaviour
    {
        public TMPro.TMP_Text BodyText = new TMPro.TMP_Text();
        public void ShowImmediately()
        {
            gameObject.SetActive(true);
        }
    }

    public class HoloAtmosphere
    {
        public void SetMood(float a, float b, Color c)
        {
        }
    }

    public class HoloEnergyCore
    {
        public void SetMood(Color c, float a, float b)
        {
        }
    }

    public class HoloGalaxy
    {
        public void SetMood(Color c, float a, float b)
        {
        }
    }

    public class HoloMegastructure
    {
        public void SetMood(Color c, float a)
        {
        }
    }

    public class VRPointerTarget
    {
        public void ConfigureGraphic(UnityEngine.UI.Image i, Color c)
        {
        }
    }

    public class HoloSceneDirector
    {
        public string quote;
        public void Present(string s, float t)
        {
            quote = s;
        }
    }
}
