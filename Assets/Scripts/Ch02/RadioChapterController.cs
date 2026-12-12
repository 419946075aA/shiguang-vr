using System;
using Shiguang.Core;
using UnityEngine;

namespace Shiguang.Ch02
{
    [Serializable]
    public sealed class RadioSave
    {
        public int v = 2;
        public string checkpoint = "cp_prologue";
        public bool notebookOpened;
        public bool[] pageRead = new bool[4];
        public bool boxOpened;
        public bool drawerOpened;
        public bool clueProgram;
        public bool clueCalendar;
        public bool clueLabel;
        public bool labelPlaced;
        public int pencilStrokes;
        public int screwsRemoved;
        public int removedMask;
        public bool coverRemoved;
        public bool capacitorRemoved;
        public bool capacitorReplaced;
        public bool swabDipped;
        public int contactsCleaned;
        public bool coverBack;
        public bool[] batteries = new bool[2];
        public bool batteriesIn;
        public bool powerOn;
        public bool segA;
        public bool segB;
        public bool segC;
        public bool segD;
        public bool tapeBlankLoaded;
        public int[] wordChoices = new int[3];
        public bool recorded;
        public bool rewound;
        public bool skipRecord;
        public int screwsBack;
        public int refittedMask;
        public bool coverClosed;
        public string ending = "none";
        public string voice = "f";
        public string momCall = "none";
        public bool sms;
        public float frequency = 87.0f;
        public float volume = 5.0f;
        public int playSeconds;

        public void EnsureArrays()
        {
            if (pageRead == null || pageRead.Length != 4) pageRead = new bool[4];
            if (batteries == null || batteries.Length != 2) batteries = new bool[2];
            if (wordChoices == null || wordChoices.Length != 3) wordChoices = new int[3];
            // Older saves only contain counts, and showed the first N screws as done.
            screwsRemoved = Mathf.Clamp(screwsRemoved, 0, 4);
            screwsBack = Mathf.Clamp(screwsBack, 0, 4);
            if (removedMask == 0) removedMask = (1 << screwsRemoved) - 1;
            if (refittedMask == 0) refittedMask = (1 << screwsBack) - 1;
            if (string.IsNullOrEmpty(ending)) ending = "none";
            if (string.IsNullOrEmpty(momCall)) momCall = "none";
        }
    }

    public sealed class RadioChapterController : ChapterBase
    {
        private readonly ChapterMeta meta = new ChapterMeta
        {
            id = "ch02",
            title = "外婆的收音机",
            accentHex = "#E08A4B",
            blurb = "修好一台没人会修的收音机，听见外婆年轻时候的声音。",
            duration = "15–20 分钟",
            scene = "Ch02_Radio",
            endingCount = 3,
            tags = new[] { "温馨叙事", "多结局", "单一场景", "需耳机" }
        };

        [SerializeField] private RadioSignalController signal;
        [SerializeField] private RadioKnob tuningKnob;
        [SerializeField] private RadioKnob volumeKnob;
        [SerializeField] private RadioFlowController flow;
        private RadioSave state = new RadioSave();
        private float playTime;

        public override string ChapterId => "ch02";
        public override string Title => "外婆的收音机";
        public override string AccentHex => "#E08A4B";
        public override ChapterMeta Meta => meta;
        public RadioSave State => state;
        public RadioSignalController Signal => signal;
        public bool ThreeSegments => state.segA && state.segB && state.segC;
        public bool ReadyForRecording => ThreeSegments && state.tapeBlankLoaded;

        private void Awake()
        {
            if (signal == null)
                signal = FindObjectOfType<RadioSignalController>();
            if (tuningKnob != null)
                tuningKnob.ValueChanged += signal.SetFrequency;
            if (volumeKnob != null)
                volumeKnob.ValueChanged += signal.SetVolume;
            signal.SegmentCompleted += OnSegmentCompleted;
            signal.SetPowered(false);
        }

        private void OnDestroy()
        {
            if (signal != null)
                signal.SegmentCompleted -= OnSegmentCompleted;
        }

        public override void Enter(ChapterContext context)
        {
            base.Enter(context);
            state.EnsureArrays();
            flow?.RestoreFromSave();
        }

        public override void Pause()
        {
            signal.SetPaused(true);
        }

        public override void Resume()
        {
            signal.SetPaused(false);
        }

        public void Checkpoint(string checkpoint, float progress)
        {
            state.checkpoint = checkpoint;
            ReportProgress(progress);
            if (AppController.Instance != null)
                AppController.Instance.Save.SaveBlob(ChapterId, Save(), checkpoint);
        }

        public void SaveState()
        {
            if (AppController.Instance != null)
                AppController.Instance.Save.SaveBlob(ChapterId, Save(), state.checkpoint);
        }

        public void PowerOn()
        {
            if (state.powerOn || !state.batteriesIn)
                return;
            state.powerOn = true;
            signal.SetPowered(true);
            Checkpoint("cp_power_on", 0.25f);
            Debug.Log("SHIGUANG_RADIO_POWER_ON");
        }

        public void Finish()
        {
            if (state.coverClosed)
                return;
            state.coverClosed = true;
            signal?.SetPowered(false);
            if (ThreeSegments && state.recorded && state.segD)
                state.ending = "full";
            else if (ThreeSegments && state.recorded)
                state.ending = "listen";
            else
                state.ending = "blank";
            Checkpoint("cp_ending", 1.0f);
            ReportEnding(state.ending);
            flow?.ShowEnding();
        }

        public override string Save()
        {
            if (signal != null)
            {
                state.frequency = signal.Frequency;
                state.volume = signal.Volume;
            }
            int elapsed = Mathf.FloorToInt(playTime);
            state.playSeconds += elapsed;
            playTime -= elapsed;
            return JsonUtility.ToJson(state);
        }

        public override void Load(string blob)
        {
            if (!string.IsNullOrEmpty(blob))
                state = JsonUtility.FromJson<RadioSave>(blob) ?? new RadioSave();
            state.EnsureArrays();
            signal?.SetPowered(state.powerOn && !state.coverClosed);
            if (tuningKnob != null)
                tuningKnob.SetValue(state.frequency);
            if (volumeKnob != null)
                volumeKnob.SetValue(state.volume);
        }

        protected override void Update()
        {
            base.Update();
            playTime += Time.deltaTime;
        }

        private void OnSegmentCompleted(string id)
        {
            if (state.coverClosed) return;
            if (id == "E")
            {
                flow?.OnSegmentCompleted(id);
                return;
            }
            bool alreadyHeard = (id == "A" && state.segA) || (id == "B" && state.segB)
                || (id == "C" && state.segC) || (id == "D" && state.segD);
            if (alreadyHeard)
            {
                flow?.OnSegmentCompleted(id);
                return;
            }
            if (id == "A") state.segA = true;
            if (id == "B") state.segB = true;
            if (id == "C") state.segC = true;
            if (id == "D") state.segD = true;
            int count = (state.segA ? 1 : 0) + (state.segB ? 1 : 0) + (state.segC ? 1 : 0);
            float progress = state.rewound || state.skipRecord ? 0.9f : Mathf.Min(0.7f, 0.25f + count * 0.15f);
            string checkpoint = count >= 3 ? "cp_record" : "cp_seg_" + id.ToLowerInvariant();
            Checkpoint(checkpoint, progress);
            flow?.OnSegmentCompleted(id);
            Debug.Log("SHIGUANG_RADIO_SEGMENT " + id);
        }
    }
}
