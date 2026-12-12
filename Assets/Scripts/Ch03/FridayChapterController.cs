using System;
using System.Collections.Generic;
using Shiguang.Core;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch03
{
    [Serializable]
    public sealed class FridayChatMessage
    {
        public string conversation;
        public string sender;
        public string text;
        public string voice;
        public bool mine;
    }

    [Serializable]
    public sealed class FridaySave
    {
        public int v = 2;
        public string checkpoint = "cp_enter";
        public float clock;
        public float playSeconds;
        public bool tutorialDone;
        public bool fileOpened;
        public bool readLaoZhou;
        public bool[] searched = new bool[4];
        public bool readTemplate;
        public int choiceA;
        public bool slotA;
        public bool slotBInitiated;
        public bool zhouSigned;
        public bool maSigned;
        public bool slotB;
        public int maRound = 1;
        public bool[] maTried = new bool[3];
        public bool maAsked;
        public bool maAnswered;
        public bool readStandup;
        public int wangRound = 1;
        public bool[] wangTried = new bool[3];
        public bool readITDoc;
        public bool wangOpened;
        public bool wangMoved;
        public bool slotC;
        public bool previewed;
        public bool published;
        public int pubTime = -1;
        public bool ontime;
        public bool readAnon;
        public bool recognized;
        public bool readPost9;
        public bool readPost10;
        public bool saved;
        public bool replyOpen;
        public int[] replyParts = new int[3];
        public bool replied;
        public bool replyReal;
        public bool fastForward;
        public bool timeUp;
        public bool lightsOff;
        public bool pcOff;
        public string ending = "none";
        public string endingVariant = "none";
        public bool countdownTriggered;
        public bool[] hintsShown = new bool[6];
        public List<FridayChatMessage> messages = new List<FridayChatMessage>();

        public void EnsureArrays()
        {
            if (searched == null || searched.Length != 4) searched = new bool[4];
            if (maTried == null || maTried.Length != 3) maTried = new bool[3];
            if (wangTried == null || wangTried.Length != 3) wangTried = new bool[3];
            if (replyParts == null || replyParts.Length != 3) replyParts = new int[3];
            if (hintsShown == null || hintsShown.Length != 6) hintsShown = new bool[6];
            messages ??= new List<FridayChatMessage>();
            messages.RemoveAll(m => m == null);
            if (choiceA < 1 || choiceA > 4) { slotA = false; choiceA = 0; }
            for (int i = 0; i < replyParts.Length; i++)
                if (replyParts[i] < 0 || replyParts[i] > 3) replyParts[i] = 0;
            if (maRound < 1 || maRound > 2) maRound = 1;
            if (wangRound < 1 || wangRound > 2) wangRound = 1;
            if (string.IsNullOrEmpty(ending)) ending = "none";
            if (string.IsNullOrEmpty(endingVariant)) endingVariant = "none";
        }
    }

    public sealed class FridayChapterController : ChapterBase
    {
        private readonly ChapterMeta meta = new ChapterMeta
        {
            id = "ch03",
            title = "周五 17:55",
            accentHex = "#8E7CF0",
            blurb = "三块屏幕，二十二分钟，一条必须在 18:00 前发出去的公告。",
            duration = "15–20 分钟",
            scene = "Ch03_Friday",
            endingCount = 3,
            tags = new[] { "轻喜剧日常", "多结局", "单一场景", "无需耳机" }
        };

        [SerializeField] private TMP_Text[] screenClocks;
        [SerializeField] private TMP_Text deskClock;
        [SerializeField] private OfficeSceneController office;
        [SerializeField] private FridayFlowController flow;
        private FridaySave state = new FridaySave();
        private bool paused;
        private bool entered;
        private int lastDisplayedSecond = -1;
        public const int Deadline = 22 * 60;
        public const int CountdownStart = Deadline - 30;

        public override string ChapterId => "ch03";
        public override string Title => "周五 17:55";
        public override string AccentHex => "#8E7CF0";
        public override ChapterMeta Meta => meta;
        public FridaySave State => state;
        public float ClockSeconds => state.clock;
        public bool Published => state.published;
        public bool AllSlots => state.slotA && state.slotB && state.slotC;
        public bool CanClose => state.timeUp;
        public string CurrentTime => FormatTime(Mathf.FloorToInt(state.clock));
        public string PublishedAt => FormatTime(Mathf.Max(0, state.pubTime));

        public override void Enter(ChapterContext context)
        {
            base.Enter(context);
            state.EnsureArrays();
            entered = true;
            Debug.Log("SHIGUANG_RECENTER_SKIPPED");
            flow?.RestoreFromSave();
        }

        public override void Pause()
        {
            paused = true;
        }

        public override void Resume()
        {
            paused = false;
        }

        public void Checkpoint(string checkpoint, float progress)
        {
            state.checkpoint = checkpoint;
            ReportProgress(progress);
            if (AppController.Instance != null)
                AppController.Instance.Save.SaveBlob(ChapterId, Save(), checkpoint);
        }

        public void Publish()
        {
            if (state.published || !AllSlots)
                return;
            state.published = true;
            state.pubTime = Mathf.FloorToInt(state.clock);
            state.ontime = !state.timeUp && state.pubTime < Deadline;
            Checkpoint("cp_published", 0.9f);
        }

        public void SetClockSeconds(float value)
        {
            state.clock = Mathf.Max(0.0f, value);
        }

        public void FastForward()
        {
            if (state.published && !state.timeUp && state.clock < CountdownStart)
            {
                state.fastForward = true;
                state.clock = CountdownStart;
            }
        }

        public void Recognize()
        {
            if (state.recognized)
                return;
            state.readAnon = true;
            state.recognized = true;
            office.Recognized();
        }

        public void Finish()
        {
            if (state.pcOff)
                return;
            state.pcOff = true;
            if (state.ontime && state.recognized && state.replied && state.saved)
                state.ending = "someday";
            else if (state.ontime && state.recognized)
                state.ending = "ontime";
            else
                state.ending = "overtime";
            state.endingVariant = state.ending == "overtime" ? (state.ontime ? "unrecognized" : "late") : state.ending;
            Checkpoint("cp_ending", 1.0f);
            ReportEnding(state.ending);
        }

        public override string Save()
        {
            return JsonUtility.ToJson(state);
        }

        public override void Load(string blob)
        {
            if (!string.IsNullOrEmpty(blob))
                state = JsonUtility.FromJson<FridaySave>(blob) ?? new FridaySave();
            state.EnsureArrays();
        }

        protected override void Update()
        {
            base.Update();
            if (!entered || paused || state.pcOff)
                return;
            float delta = Time.deltaTime;
            state.clock += delta;
            state.playSeconds += delta;
            if (!state.countdownTriggered && state.clock >= CountdownStart)
            {
                state.countdownTriggered = true;
                office.Countdown();
                flow?.HandleCountdown();
            }
            if (!state.timeUp && state.clock >= Deadline)
            {
                state.timeUp = true;
                state.lightsOff = true;
                office.TimeUp();
                flow?.HandleTimeUp();
            }
            int second = Mathf.FloorToInt(state.clock);
            if (second == lastDisplayedSecond) return;
            lastDisplayedSecond = second;
            office.SetTime(state.clock);
            string time = FormatTime(second);
            Color clockColor = FridayUI.Color(state.clock >= CountdownStart ? "E0863C" : "565C6E");
            foreach (TMP_Text clock in screenClocks)
            {
                if (clock == null)
                    continue;
                clock.text = time;
                clock.color = clockColor;
            }
            if (deskClock != null)
                deskClock.text = time.Substring(0, 5);
        }

        private static string FormatTime(int seconds)
        {
            // The story opens at 17:38 and gives the player 22 minutes.
            seconds += 18 * 3600 - Deadline;
            int hour = seconds / 3600 % 24;
            int minute = seconds % 3600 / 60;
            int second = seconds % 60;
            return hour.ToString("00") + ":" + minute.ToString("00") + ":" + second.ToString("00");
        }
    }
}
