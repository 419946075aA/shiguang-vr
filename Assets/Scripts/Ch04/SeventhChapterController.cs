using System;
using System.Linq;
using Shiguang.Core;
using UnityEngine;

namespace Shiguang.Ch04
{
    [Serializable]
    public sealed class SeventhChatMessage
    {
        public string conversation;
        public string sender;
        public string text;
        public bool mine;
    }

    [Serializable]
    public sealed class SeventhSave
    {
        public int v = 1;
        public string chapter = "ch04";
        public string checkpoint = "CP0";
        public string courtyardMode = "none";
        public string credit = "blank";
        public string provenance = "no";
        public bool mergedRamp;
        public bool xrefBound;
        public bool askedZhou;
        public bool zhouCall;
        public string luoStance = "none";
        public bool plotterChecked;
        public bool fontFixed;
        public bool submitted;
        public int withdrawals;
        public string statementType = "glass";
        public string advisor = "blank";
        public string projectSource = "blank";
        public string[] statementFragments = Array.Empty<string>();
        public bool[] newModules = new bool[3];
        public bool[] cadPlaced = new bool[3];
        public bool cadRampTurned;
        public bool cadCourtyardLayer = true;
        public bool[] compareConfirmed = new bool[3];
        public bool rampFixed;
        public SeventhChatMessage[] phoneMessages = Array.Empty<SeventhChatMessage>();
        public bool readLuoMail;
        public bool foundMissingXref;
        public bool foundV6;
        public bool sawOldPlan;
        public bool principalConflict;
        public bool preflightPassed;
        public bool fontIssue;
        public bool readInterviews;
        public bool draftSent;
        public string ending = "none";
        public int playSeconds;
    }

    public sealed class SeventhChapterController : ChapterBase
    {
        private readonly ChapterMeta meta = new ChapterMeta
        {
            id = "ch04",
            title = "第七版",
            accentHex = "#5B7C99",
            blurb = "有些名字，不是用来占地方的。",
            duration = "约 18 分钟",
            scene = "Ch04_SeventhVersion",
            endingCount = 3,
            tags = new[] { "职业叙事", "多结局", "单一场景", "有语音" }
        };

        private SeventhContent content;
        private SeventhSave state = new SeventhSave();
        private float playTime;

        public override string ChapterId => "ch04";
        public override string Title => "第七版";
        public override string AccentHex => "#5B7C99";
        public override ChapterMeta Meta => meta;
        public SeventhSave State => state;
        public int StatementCount
        {
            get
            {
                EnsureContent();
                return content.StatementCount(state.statementFragments);
            }
        }
        public bool StatementValid => StatementCount >= 280 && StatementCount <= 320;
        public bool CreditCompatible
        {
            get
            {
                if (state.credit == "joint" && state.provenance != "yes") return false;
                if (state.courtyardMode == "new" && state.credit == "joint") return false;
                if (state.courtyardMode == "glass" && state.credit == "joint") return false;
                return true;
            }
        }
        public bool TechnicalReady => state.xrefBound && state.fontFixed && StatementValid && CreditCompatible
            && (state.courtyardMode != "restored" || state.mergedRamp);

        private void Awake()
        {
            EnsureContent();
        }

        private void EnsureContent()
        {
            if (content == null)
                content = SeventhContent.Load();
        }

        protected override void Update()
        {
            base.Update();
            playTime += Time.deltaTime;
        }

        public void ReadLuoMail()
        {
            state.readLuoMail = true;
            if (state.askedZhou) Checkpoint("CP1", 0.30f);
            else SaveState();
        }

        public void ReplyZhou(bool replied)
        {
            state.askedZhou = replied;
            state.draftSent = replied;
            if (state.readLuoMail) Checkpoint("CP1", 0.30f);
            else SaveState();
        }

        public void FindMissingXref() => state.foundMissingXref = true;
        public void FindV6() => state.foundV6 = true;
        public void OpenOldPlan() => state.sawOldPlan = true;
        public void ReadInterviews() => state.readInterviews = true;
        public void SetPrincipalConflict() => state.principalConflict = true;
        public void SetLuoStance(string value) => state.luoStance = value;
        public void SetZhouCall(bool value) => state.zhouCall = value;

        public void SetCourtyardMode(string mode, bool sideDoor = false)
        {
            if (mode != "restored" && mode != "new" && mode != "glass")
                throw new ArgumentException("Unknown courtyard mode", nameof(mode));
            if (mode == "restored" && !sideDoor)
            {
                state.mergedRamp = false;
                SaveState();
                return;
            }
            state.courtyardMode = mode;
            state.mergedRamp = mode != "restored" || sideDoor;
            state.xrefBound = true;
            Checkpoint("CP2", 0.50f);
        }

        public void SetAdvisor(string value)
        {
            state.advisor = value;
            RecomputeCredit();
            SaveState();
        }

        public void SetProjectSource(string value)
        {
            state.projectSource = value;
            RecomputeCredit();
            SaveState();
        }

        public void ToggleStatementFragment(string id)
        {
            EnsureContent();
            if (id == "B" && !state.sawOldPlan) return;
            if (id == "D" && !state.readInterviews) return;
            if (content.Statements.fragments.All(item => item.id != id)) return;
            if (state.statementFragments.Contains(id))
                state.statementFragments = state.statementFragments.Where(item => item != id).ToArray();
            else if (state.statementFragments.Length < 5)
                state.statementFragments = state.statementFragments.Concat(new[] { id }).ToArray();
            state.statementType = content.StatementType(state.statementFragments);
            RecomputeCredit();
            if (StatementValid && state.credit != "blank") Checkpoint("CP3", 0.70f);
            else SaveState();
        }

        public void SetPlotterChecked()
        {
            state.plotterChecked = true;
            state.fontIssue = true;
            SaveState();
        }

        public void SetFontFixed()
        {
            state.fontFixed = true;
            SaveState();
        }

        public bool RunPreflight()
        {
            state.preflightPassed = TechnicalReady;
            if (state.preflightPassed) Checkpoint("CP4", 0.90f);
            else SaveState();
            return state.preflightPassed;
        }

        public bool ConfirmSubmit(bool accurate, bool consent)
        {
            if (!accurate || !consent || !state.preflightPassed || !TechnicalReady || state.submitted)
                return false;
            state.submitted = true;
            state.ending = CalculateEnding();
            Checkpoint("CP5", 1.0f);
            ReportEnding(state.ending);
            return true;
        }

        public bool Withdraw(bool emergency = false)
        {
            if (!state.submitted || state.withdrawals >= 2 && !emergency || state.withdrawals >= 3)
                return false;
            state.withdrawals++;
            state.submitted = false;
            state.preflightPassed = false;
            state.ending = "none";
            Checkpoint("CP4", 0.90f);
            return true;
        }

        public override string Save()
        {
            int seconds = Mathf.FloorToInt(playTime);
            state.playSeconds += seconds;
            playTime -= seconds;
            return JsonUtility.ToJson(state);
        }

        public override void Load(string blob)
        {
            if (!string.IsNullOrEmpty(blob))
                state = JsonUtility.FromJson<SeventhSave>(blob) ?? new SeventhSave();
            state.statementFragments ??= Array.Empty<string>();
            if (state.newModules == null || state.newModules.Length != 3) state.newModules = new bool[3];
            if (state.cadPlaced == null || state.cadPlaced.Length != 3) state.cadPlaced = new bool[3];
            if (state.compareConfirmed == null || state.compareConfirmed.Length != 3) state.compareConfirmed = new bool[3];
            state.phoneMessages ??= Array.Empty<SeventhChatMessage>();
        }

        public void SaveProgress()
        {
            SaveState();
        }

        public void ReviewSubmission()
        {
            state.submitted = false;
            state.preflightPassed = true;
            state.ending = "none";
            Checkpoint("CP4", 0.90f);
        }

        private string CalculateEnding()
        {
            if (state.courtyardMode == "restored" && state.credit == "joint" && state.provenance == "yes" && state.mergedRamp)
                return "E04-A";
            if (state.courtyardMode == "new" && (state.credit == "sole" || state.credit == "team"))
                return "E04-C";
            return "E04-B";
        }

        private void RecomputeCredit()
        {
            bool source = state.statementFragments.Contains("B");
            state.provenance = state.projectSource == "zhou" && source ? "yes" : "no";
            if (state.advisor == "zhou")
                state.credit = "joint";
            else if (state.advisor == "firm")
                state.credit = "team";
            else if (state.advisor == "blank" && state.projectSource == "blank")
                state.credit = "blank";
            else
                state.credit = "sole";
        }

        private void Checkpoint(string checkpoint, float progress)
        {
            state.checkpoint = checkpoint;
            ReportProgress(progress);
            SaveState();
        }

        private void SaveState()
        {
            if (AppController.Instance != null)
                AppController.Instance.Save.SaveBlob(ChapterId, Save(), state.checkpoint);
        }
    }
}
