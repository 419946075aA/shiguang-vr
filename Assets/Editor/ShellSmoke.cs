using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class ShellSmoke
    {
        [MenuItem("拾光集/Shell/Smoke Start")]
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Shell.unity");
            Debug.Log("SHIGUANG_SHELL_EDITOR_ENTER");
            EditorApplication.delayCall += () =>
            {
                Debug.Log("SHIGUANG_SHELL_EDITOR_TICK");
                EditorApplication.ExitPlaymode();
                EditorApplication.Exit(0);
            };
            EditorApplication.EnterPlaymode();
        }
    }
}
