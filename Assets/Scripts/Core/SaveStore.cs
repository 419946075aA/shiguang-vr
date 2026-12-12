using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Shiguang.Core
{
    [Serializable]
    public sealed class ShellSettings
    {
        public int master = 8;
        public int music = 6;
        public int voice = 9;
        public int sfx = 8;
        public string fontScale = "standard";
        public float windowScale = 1.0f;
        public bool subtitles = true;
        public string locomotion = "teleport";
        public bool comfortVignette = true;
        public float primaryWindowScale = 1.0f;
        public float primaryWindowYaw;
    }

    [Serializable]
    public sealed class ChapterSave
    {
        public string id;
        public float progress;
        public string lastCheckpoint;
        public string[] endings = Array.Empty<string>();
        public int playSeconds;
        public bool completed;
        public string blob;
    }

    [Serializable]
    public sealed class SaveData
    {
        public int version = 1;
        public ShellSettings settings = new ShellSettings();
        public bool onboardingDone;
        public List<ChapterSave> chapters = new List<ChapterSave>();
    }

    public sealed class SaveStore
    {
        private readonly string path;
        private readonly bool deferWrites;
        private bool dirty;
        private bool primaryValid;
        private float retryAt;
        public SaveData Data { get; private set; } = new SaveData();

        public SaveStore() : this(Application.persistentDataPath) { }

        public SaveStore(string directory, bool deferWrites = false)
        {
            path = Path.Combine(directory, "save.json");
            this.deferWrites = deferWrites;
        }

        public void Load()
        {
            Data = new SaveData();
            dirty = primaryValid = false;
            retryAt = 0f;
            foreach (string candidate in new[] { path, path + ".tmp", path + ".bak" })
            {
                if (!File.Exists(candidate)) continue;
                try
                {
                    SaveData loaded = JsonUtility.FromJson<SaveData>(File.ReadAllText(candidate));
                    if (loaded == null || loaded.chapters == null)
                        throw new InvalidDataException("Missing save data");
                    loaded.settings ??= new ShellSettings();
                    loaded.chapters.RemoveAll(c => c == null || string.IsNullOrEmpty(c.id));
                    foreach (ChapterSave chapter in loaded.chapters)
                    {
                        chapter.endings = (chapter.endings ?? Array.Empty<string>())
                            .Where(e => !string.IsNullOrWhiteSpace(e)).Distinct().ToArray();
                        chapter.progress = Mathf.Clamp01(chapter.progress);
                    }
                    Data = loaded;
                    primaryValid = candidate == path;
                    if (!primaryValid)
                    {
                        Debug.LogWarning("SHIGUANG_SAVE_RECOVERED " + Path.GetFileName(candidate));
                        // Keep the recovery file intact until the primary is usable again.
                        try
                        {
                            File.Copy(candidate, path, true);
                            primaryValid = true;
                        }
                        catch (Exception error) { Debug.LogWarning("SHIGUANG_SAVE_RESTORE_FAILED " + error.Message); }
                    }
                    return;
                }
                catch (Exception error)
                {
                    Debug.LogWarning("SHIGUANG_SAVE_LOAD_FAILED " + Path.GetFileName(candidate) + " " + error.Message);
                }
            }
        }

        private void Changed()
        {
            dirty = true;
            if (!deferWrites) Save();
        }

        public void Flush(bool force = false)
        {
            if (dirty && (force || Time.unscaledTime >= retryAt)) Save();
        }

        public void Save()
        {
            // Keep at least one complete generation on disk even if the app is stopped
            // between renames. Never rotate a damaged primary over a good backup.
            string temporary = path + ".tmp";
            string backup = path + ".bak";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                if (!primaryValid && File.Exists(temporary))
                {
                    // A prior promotion may have failed. Protect the only recovery file.
                    if (!File.Exists(backup)) File.Copy(temporary, backup);
                }
                File.WriteAllText(temporary, JsonUtility.ToJson(Data));
                if (File.Exists(path))
                {
                    if (primaryValid)
                    {
                        File.Delete(backup);
                        File.Move(path, backup);
                    }
                    else File.Delete(path);
                }
                primaryValid = false;
                File.Move(temporary, path);
                primaryValid = true;
                dirty = false;
                retryAt = 0f;
            }
            catch (Exception error)
            {
                if (retryAt == 0f) Debug.LogWarning("SHIGUANG_SAVE_WRITE_FAILED " + error.Message);
                dirty = true;
                retryAt = Time.unscaledTime + 5f;
            }
        }

        public ChapterSave GetChapter(string id)
        {
            ChapterSave chapter = Data.chapters.FirstOrDefault(item => item.id == id);
            if (chapter != null) return chapter;
            chapter = new ChapterSave { id = id };
            Data.chapters.Add(chapter);
            return chapter;
        }

        private static void SetProgress(ChapterSave chapter, float progress, string checkpoint)
        {
            chapter.progress = Mathf.Clamp01(progress);
            if (!string.IsNullOrEmpty(checkpoint)) chapter.lastCheckpoint = checkpoint;
            chapter.completed = chapter.progress >= 1f;
        }

        private static void Unlock(ChapterSave chapter, string ending)
        {
            if (string.IsNullOrEmpty(ending)) return;
            if (!chapter.endings.Contains(ending))
                chapter.endings = chapter.endings.Concat(new[] { ending }).ToArray();
            SetProgress(chapter, 1f, null);
        }

        public void SaveChapter(string id, string blob, string checkpoint, float progress, string ending = null)
        {
            ChapterSave chapter = GetChapter(id);
            chapter.blob = blob;
            SetProgress(chapter, progress, checkpoint);
            Unlock(chapter, ending);
            Changed();
        }

        public void ReportProgress(string id, float progress, string checkpoint = null)
        {
            SetProgress(GetChapter(id), progress, checkpoint);
            Changed();
        }

        public void ReportEnding(string id, string ending)
        {
            Unlock(GetChapter(id), ending);
            Changed();
        }

        public void SaveBlob(string id, string blob, string checkpoint = null)
        {
            ChapterSave chapter = GetChapter(id);
            chapter.blob = blob;
            if (!string.IsNullOrEmpty(checkpoint)) chapter.lastCheckpoint = checkpoint;
            Changed();
        }

        public void RestartChapter(string id)
        {
            ChapterSave chapter = GetChapter(id);
            chapter.blob = chapter.lastCheckpoint = string.Empty;
            SetProgress(chapter, 0f, null);
            Changed();
        }

        public void Clear()
        {
            Data = new SaveData();
            Save();
        }
    }
}
