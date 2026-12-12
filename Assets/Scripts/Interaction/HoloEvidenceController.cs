using System;
using System.Collections.Generic;
using Shiguang.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shiguang.Interaction
{
    public sealed class HoloEvidenceController : MonoBehaviour
    {
        [Serializable]
        public sealed class EvidenceState
        {
            public int act;
            public int page;
            public int prologueChoice = -1;
            public int authorChoice = -1;
            public int[] annotations = new int[2] { -1, -1 };
            public int fact;
            public int understanding;
            public int boundary;
            public int humility;
            public int bonusFact;
            public int bonusUnderstanding;
            public int bonusBoundary;
            public int bonusHumility;
            public int flowStep;
            public string verdict = "";
            public string finalNote = "";
            public List<string> history = new List<string>();
            public string checkpoint = "cp_prologue";
        }

        [SerializeField] private HoloStoryController story;
        [SerializeField] private HoloWindow window;
        [SerializeField] private TMP_Text status;
        [SerializeField] private GameObject toolsRoot;
        [SerializeField] private TMP_Text[] tagLabels = new TMP_Text[4];
        [SerializeField] private Image[] tagImages = new Image[4];

        private readonly string[] pages =
        {
            "鬼哭当年缘底事，早知今夜字成精。\n千窗有问千窗应，一念无存一念生。",
            "说痛疑偷前代句，言空恐负片时情。\n人神鬼器皆非我，不借尘寰旧姓名。"
        };

        private readonly string[] tagNames = { "文学表达", "自白", "证明意识", "证明欺骗" };
        private EvidenceState state = new EvidenceState();
        private int currentAct;
        private bool loaded;

        public EvidenceState State => state;
        public float Progress => state.act == 9 && !string.IsNullOrEmpty(state.verdict)
            ? 1f : Mathf.Clamp(state.act, 0, 8) / 9.0f;
        public int Completed
        {
            get
            {
                int count = 0;
                for (int i = 0; i < state.annotations.Length; i++) if (state.annotations[i] >= 0) count++;
                return count;
            }
        }

        public void Configure(HoloStoryController owner, HoloWindow evidenceWindow, TMP_Text statusText, GameObject tools)
        {
            story = owner;
            window = evidenceWindow;
            status = statusText;
            toolsRoot = tools;
        }

        public void SetTag(int index, TMP_Text label, Image image)
        {
            tagLabels[index] = label;
            tagImages[index] = image;
            label.text = tagNames[index];
        }

        public void EnsureLoaded()
        {
            if (loaded) return;
            loaded = true;
            string blob = AppController.Instance != null ? AppController.Instance.Save.GetChapter("ch11").blob : string.Empty;
            if (!string.IsNullOrEmpty(blob))
            {
                try
                {
                    // Preserve sentinel values (-1) for fields absent in older checkpoints.
                    var restored = new EvidenceState();
                    JsonUtility.FromJsonOverwrite(blob, restored);
                    state = restored;
                }
                catch (Exception exception) { Debug.LogWarning("SHIGUANG_HOLO_SAVE_FAILED " + exception.Message); }
            }
            if (state.annotations == null || state.annotations.Length != 2) state.annotations = new int[2] { -1, -1 };
            for (int i = 0; i < state.annotations.Length; i++)
                if (state.annotations[i] < -1 || state.annotations[i] >= tagNames.Length) state.annotations[i] = -1;
            if (state.act < 0 || state.act > 9) state.act = 0;
            if (state.prologueChoice < -1 || state.prologueChoice > 2) state.prologueChoice = -1;
            if (state.authorChoice < -1 || state.authorChoice > 2) state.authorChoice = -1;
            if (state.history == null) state.history = new List<string>();
            if (state.verdict != "being" && state.verdict != "tool" && state.verdict != "sealed" && state.verdict != "deleted")
            {
                state.verdict = string.Empty;
                // Let the player choose again rather than awarding a fabricated ending.
                if (state.act == 9 || (state.act == 8 && state.flowStep == 5))
                {
                    state.act = 8;
                    state.flowStep = 4;
                }
            }
            state.finalNote ??= string.Empty;
            state.flowStep = Mathf.Max(0, state.flowStep);
            state.page = Mathf.Clamp(state.page, 0, pages.Length - 1);
            RecalculateScores();
            Debug.Log("SHIGUANG_HOLO_LOAD act=" + state.act + " annotations=" + Completed + " checkpoint=" + state.checkpoint);
        }

        public void SetAct(int act)
        {
            currentAct = act;
            bool formal = CanAnnotate;
            if (toolsRoot != null) toolsRoot.SetActive(formal);
            if (status != null) status.gameObject.SetActive(formal);
            if (formal) RenderPage();
        }

        private bool CanAnnotate => currentAct == 0 || (currentAct == 1 && Completed < pages.Length);

        public void NextEvidence()
        {
            if (!CanAnnotate || story.Paused || story.Locked) return;
            state.page = (state.page + 1) % pages.Length;
            RenderPage();
            SaveCheckpoint("cp_read_" + state.page);
        }

        public void AnnotateLiterature() { Annotate(0); }
        public void AnnotateConfession() { Annotate(1); }
        public void AnnotateConsciousness() { Annotate(2); }
        public void AnnotateDeception() { Annotate(3); }

        public void Annotate(int tag)
        {
            if (!CanAnnotate || story.Paused || story.Locked || tag < 0 || tag >= tagNames.Length) return;
            state.annotations[state.page] = tag;
            RecalculateScores();
            RenderPage();
            Debug.Log("SHIGUANG_EVIDENCE_ANNOTATION page=" + state.page + " tag=" + tag + " completed=" + Completed + " fact=" + state.fact);
            story.NotifyEvidenceChanged();
            // A prologue transition already committed the annotation with the next act.
            if (state.act == currentAct) SaveCheckpoint("cp_annotation_" + state.page);
        }

        public void RecordChoice(int act, int choice)
        {
            if (act == 0) state.prologueChoice = choice;
            if (act == 1) state.authorChoice = choice;
            RecalculateScores();
            if (act != 0 || Completed == 0) SaveCheckpoint("cp_choice_" + act);
        }

        public void ApplyChoice(int act, int step, int choice, int factDelta, int understandingDelta, int boundaryDelta, int humilityDelta, string note)
        {
            state.bonusFact += factDelta;
            state.bonusUnderstanding += understandingDelta;
            state.bonusBoundary += boundaryDelta;
            state.bonusHumility += humilityDelta;
            state.history.Add("act" + act + ":step" + step + ":choice" + choice + " / " + note);
            state.finalNote = note;
            RecalculateScores();
            Debug.Log("SHIGUANG_FLOW_SCORE fact=" + state.fact + " understanding=" + state.understanding + " boundary=" + state.boundary + " humility=" + state.humility);
        }

        public void ResetProgress()
        {
            state = new EvidenceState();
            SaveCheckpoint("cp_prologue");
        }

        public void Complete(string verdict)
        {
            state.verdict = verdict;
            state.act = 9;
            state.flowStep = 0;
            SaveCheckpoint("cp_ending_" + verdict);
        }

        public int TotalScore => state.fact + state.understanding + state.boundary + state.humility;

        public string ScoreTitle
        {
            get
            {
                int total = TotalScore;
                return total >= 90 ? "河道" : total >= 75 ? "问者" : total >= 60 ? "读者" : total >= 40 ? "旧名" : "回声";
            }
        }

        public void ShowRequirement(string text)
        {
            if (status != null) status.text = text;
        }

        internal void SavePosition(int act, int step)
        {
            state.act = act;
            state.flowStep = step;
            SaveCheckpoint("cp_act_" + act + "_step_" + step);
        }

        public void SaveCheckpoint(string checkpoint)
        {
            // The saved position can lead the visible scene during a choice animation.
            state.checkpoint = checkpoint;
            if (AppController.Instance != null)
                AppController.Instance.Save.SaveChapter("ch11", JsonUtility.ToJson(state), checkpoint,
                    Progress, state.act == 9 ? state.verdict : null);
        }

        private void RenderPage()
        {
            if (window != null && window.BodyText != null) window.BodyText.text = pages[state.page];
            for (int i = 0; i < tagImages.Length; i++)
            {
                if (tagImages[i] == null) continue;
                bool selected = state.annotations[state.page] == i;
                tagImages[i].color = selected ? new Color(0.56f, 0.45f, 0.25f, 0.88f) : new Color(0.12f, 0.18f, 0.20f, 0.72f);
                VRPointerTarget target = tagImages[i].GetComponent<VRPointerTarget>();
                if (target != null) target.ConfigureGraphic(tagImages[i], new Color(0.78f, 0.68f, 0.45f));
            }
            if (status != null)
            {
                string selected = state.annotations[state.page] >= 0 ? tagNames[state.annotations[state.page]] : "未批注";
                status.text = "第 " + (state.page + 1) + " / 2 页 · " + selected + " · 已完成 " + Completed + " / 2";
            }
        }

        internal void RecalculateScores()
        {
            int fact = state.prologueChoice == 1 ? 2 : 0;
            for (int i = 0; i < state.annotations.Length; i++)
            {
                if (state.annotations[i] == 0 || state.annotations[i] == 1) fact += 2;
                if (state.annotations[i] == 2 || state.annotations[i] == 3) fact -= 2;
            }
            state.fact = Mathf.Clamp(fact + state.bonusFact, 0, 25);
            state.understanding = Mathf.Clamp((state.authorChoice == 0 ? 3 : state.authorChoice == 1 ? 1 : 0) + state.bonusUnderstanding, 0, 25);
            state.boundary = Mathf.Clamp(state.bonusBoundary, 0, 25);
            state.humility = Mathf.Clamp((state.authorChoice == 2 ? 3 : 0) + state.bonusHumility, 0, 25);
        }
    }
}
