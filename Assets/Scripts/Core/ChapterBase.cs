using System;
using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Core
{
    public abstract class ChapterBase : MonoBehaviour, IChapter
    {
        private InputDevice leftController;
        private bool menuWasPressed;
        private float nextDeviceRefresh;
        private ChapterContext context;

        public abstract string ChapterId { get; }
        public abstract string Title { get; }
        public abstract string AccentHex { get; }
        public abstract ChapterMeta Meta { get; }
        public event Action<string> OnEndingUnlocked;
        public event Action<float> OnProgressChanged;

        public virtual void Enter(ChapterContext chapterContext)
        {
            context = chapterContext;
            ChapterSave chapter = context.Save.GetChapter(ChapterId);
            try { Load(chapter.blob); }
            catch (ArgumentException error)
            {
                // A malformed chapter JSON should not prevent entering other stories.
                Debug.LogWarning("SHIGUANG_CHAPTER_LOAD_FAILED " + ChapterId + " " + error.Message);
                Load(string.Empty);
            }
        }

        public virtual void Exit()
        {
            context?.Save.SaveBlob(ChapterId, Save());
        }

        public virtual void Pause() { }
        public virtual void Resume() { }
        public virtual string Save() => string.Empty;
        public virtual void Load(string blob) { }

        public void ReturnToShell()
        {
            AppController.Instance.ReturnToShell();
        }

        protected void ReportProgress(float progress)
        {
            OnProgressChanged?.Invoke(progress);
            context?.Save.ReportProgress(ChapterId, progress);
        }

        protected void ReportEnding(string ending)
        {
            OnEndingUnlocked?.Invoke(ending);
            context?.Save.ReportEnding(ChapterId, ending);
        }

        protected void SaveCheckpoint()
        {
            context?.Save.SaveBlob(ChapterId, Save());
        }

        protected virtual void Update()
        {
            if (!leftController.isValid && Time.unscaledTime >= nextDeviceRefresh)
            {
                leftController = Interaction.Rig.GetController(XRNode.LeftHand);
                nextDeviceRefresh = Time.unscaledTime + 0.5f;
            }
            bool menu = false;
            if (leftController.isValid)
                leftController.TryGetFeatureValue(CommonUsages.menuButton, out menu);
            if (menu && !menuWasPressed)
                ReturnToShell();
            menuWasPressed = menu;
        }
    }
}
