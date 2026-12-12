using System.Linq;
using Shiguang.Ch03;
using Shiguang.Core;
using TMPro;
using UnityEngine;

namespace Shiguang.Shell
{
    public sealed class ShellController : MonoBehaviour
    {
        [SerializeField] private TMP_Text catalogSummary;
        [SerializeField] private TMP_Text progress;
        [SerializeField] private TMP_Text replayHint;
        private ChapterCatalog catalog;
        private FridayButton pending;
        private string pendingTitle;
        private float confirmBefore;

        private void Awake()
        {
            catalog = new ChapterCatalog();
        }

        public void ConfigureTexts(TMP_Text summary, TMP_Text progressText, TMP_Text replayText)
        {
            if (summary != null) catalogSummary = summary;
            if (progressText != null) progress = progressText;
            if (replayText != null) replayHint = replayText;
        }

        private void Start()
        {
            SaveStore store = AppController.Instance.Save;
            CatalogChapter[] released = catalog.Chapters.Where(c => c.released).OrderBy(c => c.index).ToArray();
            if (catalogSummary != null)
                catalogSummary.text = $"共 {catalog.Slots} 个故事位置，已开放 {released.Length} 个。选择章节继续游玩。";
            if (progress == null || replayHint == null) return;

            int cleared = 0, endings = 0, total = 0, seconds = 0, replayCount = 0;
            var ui = new FridayUI(replayHint.font, replayHint.font, replayHint.font);
            foreach (CatalogChapter chapter in released)
            {
                total += chapter.endingCount;
                ChapterSave saved = store.Data.chapters.FirstOrDefault(c => c.id == chapter.id);
                if (saved == null) continue;
                int count = chapter.endings.Count(e => saved.endings.Contains(e.id));
                if (count > 0) cleared++;
                endings += count;
                seconds += Mathf.Max(0, saved.playSeconds);
                // Replay only a finished run. Never discard an in-progress checkpoint.
                if (!saved.completed || count == 0) continue;
                string label = $"CH.{chapter.index:00}  {chapter.title}   {count}/{chapter.endingCount}";
                FridayButton button = null;
                button = ui.Button(replayHint.transform.parent, label, new Vector2(0, 322 - replayCount * 104),
                    new Vector2(432, 86), () => Replay(chapter, button, label), "30281D", 22, true, "70532A");
                replayCount++;
            }

            replayHint.text = replayCount == 0 ? "通关后，可在这里重玩故事。" : "再次点击确认重玩，保留已收集的结局。";
            progress.text = $"已通关  {cleared} / {released.Length}\n收集结局  {endings} / {total}\n游玩时长  {seconds / 3600} 小时 {seconds / 60 % 60} 分";
        }

        private void Update()
        {
            if (pending != null && Time.unscaledTime > confirmBefore)
            {
                pending.SetText(pendingTitle);
                pending = null;
            }
        }

        private void Replay(CatalogChapter chapter, FridayButton button, string label)
        {
            AppController app = AppController.Instance;
            if (app.IsSwitching || !app.Save.GetChapter(chapter.id).completed) return;
            if (pending != button || Time.unscaledTime > confirmBefore)
            {
                if (pending != null) pending.SetText(pendingTitle);
                pending = button;
                pendingTitle = label;
                confirmBefore = Time.unscaledTime + 5f;
                button.SetText("确认从头重玩 · " + chapter.title);
                return;
            }
            if (!Application.CanStreamedLevelBeLoaded(chapter.scene)) return;
            app.Save.RestartChapter(chapter.id);
            Enter(chapter.id);
        }

        public void EnterCh01() => Enter("ch01");
        public void EnterCh02() => Enter("ch02");
        public void EnterCh03() => Enter("ch03");
        public void EnterCh04() => Enter("ch04");
        public void EnterCh07() => Enter("ch07");
        public void EnterCh10() => Enter("ch10");
        public void EnterCh11() => Enter("ch11");

        private void Enter(string id)
        {
            CatalogChapter chapter = catalog.Get(id);
            if (chapter != null && chapter.released)
            {
                Debug.Log("SHIGUANG_ENTER " + id);
                AppController.Instance.EnterChapter(chapter.scene);
            }
        }
    }
}
