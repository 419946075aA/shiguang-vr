using System;
using UnityEngine;

namespace Shiguang.Core
{
    [Serializable]
    public sealed class ChapterMeta
    {
        public string id;
        public string title;
        public string accentHex;
        public string blurb;
        public string duration;
        public string scene;
        public int endingCount;
        public string[] tags;
    }

    public sealed class ChapterContext
    {
        public SaveStore Save { get; }
        public Camera PlayerCamera { get; }

        public ChapterContext(SaveStore save, Camera playerCamera)
        {
            Save = save;
            PlayerCamera = playerCamera;
        }
    }

    public interface IChapter
    {
        string ChapterId { get; }
        string Title { get; }
        string AccentHex { get; }
        ChapterMeta Meta { get; }
        void Enter(ChapterContext context);
        void Exit();
        void Pause();
        void Resume();
        string Save();
        void Load(string blob);
        event Action<string> OnEndingUnlocked;
        event Action<float> OnProgressChanged;
    }
}
