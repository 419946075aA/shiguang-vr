// Host adapters for deterministic tests outside Unity. No rendering or real XR input.
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;
using TMPro;

namespace UnityEditor.Android { public interface IPostGenerateGradleAndroidProject { int callbackOrder { get; } void OnPostGenerateGradleAndroidProject(string path); } }
namespace UnityEngine
{
    public class SerializeField : Attribute {}
    public class Object { public static void DestroyImmediate(object value) {} }
    public class GameObject
    {
        public GameObject(string name = "") {}
        public T AddComponent<T>() where T : new() => new T();
        public void SetActive(bool active) {}
    }
    public class Coroutine {}
    public class MonoBehaviour
    {
        public GameObject gameObject = new GameObject();
        protected Coroutine StartCoroutine(IEnumerator routine) => new Coroutine();
        protected void StopCoroutine(Coroutine coroutine) {}
    }
    public class Canvas { public bool enabled; }
    public class CanvasGroup { public float alpha; public GameObject gameObject = new GameObject(); }
    public class Transform { public Transform parent; }
    public class RectTransform : Transform { public Vector3 position; }
    public struct Vector3 {}
    public struct Vector2 { public Vector2(float x, float y) {} }
    public struct Color {}
    public class WaitForSeconds { public WaitForSeconds(float delay) {} }
    public static class Application { public static string persistentDataPath; public static bool CanStreamedLevelBeLoaded(string scene) => true; }
    public static class Debug { public static void Log(string s) {} public static void LogWarning(string s) {} public static void LogError(string s) => throw new Exception(s); }
    public static class Time { public static float deltaTime = 0.01f, unscaledTime; }
    public static class Mathf
    {
        public static float Clamp01(float n) => Math.Clamp(n, 0, 1);
        public static float Clamp(float n, float min, float max) => Math.Clamp(n, min, max);
        public static int FloorToInt(float n) => (int)Math.Floor(n);
        public static int Max(int a, int b) => Math.Max(a,b);
        public static float Max(float a, float b) => Math.Max(a,b);
        public static float Lerp(float a, float b, float t) => a + (b-a)*Clamp01(t);
    }
    public class TextAsset { public string text; }
    public static class Resources
    {
        public static T Load<T>(string key) where T : TextAsset, new() =>
            new T { text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Resources", key + ".json")) };
    }
    public static class JsonUtility
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { IncludeFields = true };
        public static T FromJson<T>(string s) => JsonSerializer.Deserialize<T>(s, Options);
        public static string ToJson<T>(T value) => JsonSerializer.Serialize(value, Options);
    }
}
namespace TMPro
{
    public class TMP_FontAsset {}
    public class TMP_Text
    {
        public TMP_FontAsset font; public string text; public Color color;
        public Transform transform = new Transform(); public Canvas canvas;
    }
}
namespace Shiguang.Core
{
    public class ChapterContext {}
    public class ChapterMeta { public string id,title,accentHex,blurb,duration,scene; public int endingCount; public string[] tags; }
    public abstract class ChapterBase : MonoBehaviour
    {
        public abstract string ChapterId {get;} public abstract string Title {get;} public abstract string AccentHex {get;}
        public abstract ChapterMeta Meta { get; }
        protected virtual void Update() {} public virtual void Pause() {} public virtual void Resume() {}
        public virtual void Enter(ChapterContext ctx) {} public abstract void Load(string json); public abstract string Save();
        protected void ReportProgress(float p) {} protected void ReportEnding(string id) {}
    }
    public class AppController
    {
        public static AppController Instance; public SaveStore Save; public bool IsSwitching; public string scene;
        public void EnterChapter(string name) => scene = name;
    }
}
namespace Shiguang.Ch03
{
    public class FridayButton { public Action click; public string label; public void SetText(string text) => label = text; }
    public class FridayUI
    {
        public static List<FridayButton> buttons = new List<FridayButton>();
        public FridayUI(TMP_FontAsset a,TMP_FontAsset b,TMP_FontAsset c) {}
        public static Color Color(string s) => default;
        public FridayButton Button(Transform t,string label,Vector2 p,Vector2 size,Action click,string accent,float font,bool solid,string hover)
        {
            var button = new FridayButton { click = click, label = label };
            buttons.Add(button); return button;
        }
    }
    public class FridayScrollView { public bool Locked; public void ScrollToBottom() {} public bool IsFullyVisible(RectTransform t) => true; }
    public class OfficeSceneController
    {
        public void SetStage(int n) {} public void PlayFeedback(string id) {} public void SetLightsOffImmediate() {}
        public void Countdown() {} public void TimeUp() {} public void SetTime(float t) {}
        public void Recognized() {} public void LeaveAnonymousPost() {} public IEnumerator CloseScreens() { yield break; }
    }
    public static class CrossScreenFly { public static void Fly(RectTransform card, Vector3 target, Action done) => done(); }
    public sealed partial class FridayFlowController
    {
        public void RestoreForTest(FridayChapterController owner)
        {
            chapter = owner; office = new OfficeSceneController(); content = FridayContent.Load(); RestoreFromSave();
        }
        public string DialogueForTest(string id) => GetDialogueId(id);
        public bool HasSetForTest(string id,string set) => HasSet(id,set);
        private void BuildScreens() {} private void RenderAll() {} private void RenderCenter() {} private void RenderForum() {} private void RenderRight() {}
        private void ShowPreviewModal() {} private void ShowPublishModal() {} private void CloseModal() {}
        private void AddChatBubble(FridayChatMessage msg) {} private RectTransform CreateFlyingCard(string text, RectTransform source) => new RectTransform();
    }
}
