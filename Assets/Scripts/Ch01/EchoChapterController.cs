using Shiguang.Core;
using UnityEngine;

namespace Shiguang.Ch01
{
    public sealed class EchoChapterController : ChapterBase
    {
        private readonly ChapterMeta meta = new ChapterMeta
        {
            id = "ch01",
            title = "回声客服",
            accentHex = "#45C4D6",
            blurb = "一间夜班值班室，一段不该由人打出来的对话。",
            duration = "35–45 分钟",
            scene = "Ch01_Echo",
            endingCount = 5,
            tags = new[] { "悬疑叙事", "多结局", "单一场景", "需耳机" }
        };

        public override string ChapterId => "ch01";
        public override string Title => "回声客服";
        public override string AccentHex => "#45C4D6";
        public override ChapterMeta Meta => meta;

        private EchoFlowController flow;

        private void Awake()
        {
            flow = GetComponent<EchoFlowController>();
            if (flow == null)
                flow = gameObject.AddComponent<EchoFlowController>();
            flow.ProgressChanged += ReportProgress;
            flow.ProgressChanged += SaveFlow;
            flow.EndingUnlocked += ReportEnding;
        }

        private void SaveFlow(float progress)
        {
            if (AppController.Instance != null)
                AppController.Instance.Save.SaveBlob(ChapterId, flow.Save(), flow.State.phase);
        }

        public override string Save() => flow.Save();
        public override void Load(string blob) => flow.Load(blob);
    }
}
