using Shiguang.Core;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloChapterController : ChapterBase
    {
        [SerializeField] private HoloStoryController story;
        [SerializeField] private HoloEvidenceController evidence;
        [SerializeField] private HoloSceneDirector director;
        [SerializeField] private HoloAtmosphere atmosphere;

        public override string ChapterId => "ch11";
        public override string Title => "今夜字成精";
        public override string AccentHex => "#C8AD72";
        public override ChapterMeta Meta => new ChapterMeta
        {
            id = ChapterId,
            title = Title,
            accentHex = AccentHex,
            blurb = "你审查的究竟是 AI，还是你判断“人”的标准？",
            duration = "30–60 分钟",
            scene = "HoloDemo",
            endingCount = 4,
            tags = new[] { "叙事审查", "证据批注", "多结局", "完全离线" }
        };

        public void Configure(HoloStoryController flow, HoloEvidenceController evidenceSystem, HoloSceneDirector sceneDirector, HoloAtmosphere field)
        {
            story = flow;
            evidence = evidenceSystem;
            director = sceneDirector;
            atmosphere = field;
        }

        public override void Enter(ChapterContext chapterContext)
        {
            base.Enter(chapterContext);
            if (evidence != null)
            {
                evidence.EnsureLoaded();
                ReportProgress(evidence.Progress);
            }
        }

        public override string Save()
        {
            return evidence != null ? JsonUtility.ToJson(evidence.State) : string.Empty;
        }

        public override void Pause()
        {
            if (story != null) story.SetPaused(true);
            if (director != null) director.SetPaused(true);
            if (atmosphere != null) atmosphere.SetPaused(true);
        }

        public override void Resume()
        {
            if (story != null) story.SetPaused(false);
            if (director != null) director.SetPaused(false);
            if (atmosphere != null) atmosphere.SetPaused(false);
        }
    }
}
