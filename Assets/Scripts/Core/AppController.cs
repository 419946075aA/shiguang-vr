using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Shiguang.Core
{
    public sealed class AppController : MonoBehaviour
    {
        public static AppController Instance { get; private set; }
        public SaveStore Save { get; private set; }
        public IChapter CurrentChapter { get; private set; }
        public bool IsPaused { get; private set; }

        public bool IsSwitching => switching;
        private bool switching;
        private float uncountedTime;
        private float untilAutosave;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Save = new SaveStore(Application.persistentDataPath, deferWrites: true);
            Save.Load();
            Application.targetFrameRate = 90;
            QualitySettings.vSyncCount = 0;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance != this) return;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Save?.Flush(true);
            Instance = null;
        }

        public void EnterChapter(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
                throw new ArgumentException("Chapter scene is empty", nameof(sceneName));
            if (switching) return;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError("SHIGUANG_SCENE_MISSING " + sceneName);
                return;
            }
            switching = true;
            try
            {
                CurrentChapter?.Exit();
                Save.Flush(true);
                Time.timeScale = 1.0f;
                IsPaused = false;
                SceneManager.LoadScene(sceneName);
                CurrentChapter = null;
            }
            catch
            {
                switching = false;
                throw;
            }
        }

        public void ReturnToShell() => EnterChapter("Shell");

        private void Update()
        {
            if (switching || CurrentChapter == null || IsPaused) return;
            uncountedTime += Time.deltaTime;
            int seconds = Mathf.FloorToInt(uncountedTime);
            if (seconds > 0)
            {
                Save.GetChapter(CurrentChapter.ChapterId).playSeconds += seconds;
                uncountedTime -= seconds;
            }
            untilAutosave -= Time.deltaTime;
            if (untilAutosave <= 0f)
            {
                untilAutosave = 30f;
                SaveSnapshot();
            }
        }

        private void LateUpdate() => Save.Flush();

        private void SaveSnapshot()
        {
            if (CurrentChapter != null && !switching)
                Save.SaveBlob(CurrentChapter.ChapterId, CurrentChapter.Save());
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused || Instance != this) return;
            SaveSnapshot();
            Save.Flush(true);
        }

        private void OnApplicationQuit() => OnApplicationPause(true);

        public void SetPaused(bool paused)
        {
            if (CurrentChapter == null || IsPaused == paused)
                return;
            IsPaused = paused;
            if (paused)
                CurrentChapter.Pause();
            else
                CurrentChapter.Resume();
            Time.timeScale = paused ? 0.0f : 1.0f;
        }

        public void ReportProgress(string chapterId, float progress)
        {
            Save.ReportProgress(chapterId, progress);
        }

        public void ReportEnding(string chapterId, string ending)
        {
            Save.ReportEnding(chapterId, ending);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Additive) return;
            switching = false;
            uncountedTime = 0f;
            untilAutosave = 30f;
            Camera camera = Camera.main;
            CurrentChapter = UnityEngine.Object.FindObjectOfType<ChapterBase>();
            CurrentChapter?.Enter(new ChapterContext(Save, camera));
        }
    }
}
