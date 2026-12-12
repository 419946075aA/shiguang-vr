using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch02
{
    [Serializable]
    public sealed class RadioWordcardOption
    {
        public string text;
        public string female;
        public string male;
    }

    [Serializable]
    public sealed class RadioWordcardGroup
    {
        public RadioWordcardOption[] options;
    }

    [Serializable]
    public sealed class RadioWordcardData
    {
        public string prompt;
        public string skip;
        public RadioWordcardGroup[] groups;
    }

    [Serializable]
    public sealed class RadioEndingContent
    {
        public string id;
        public string title;
        public string[] lines;
        public string summary;
    }

    [Serializable]
    public sealed class RadioEndingData
    {
        public RadioEndingContent[] endings;
    }

    public sealed class RadioFlowController : MonoBehaviour
    {
        [SerializeField] private RadioChapterController chapter;
        [SerializeField] private TMP_Text storyText;
        [SerializeField] private TMP_Text pageText;
        [SerializeField] private TMP_Text goalText;
        [SerializeField] private GameObject wordcardRoot;
        [SerializeField] private GameObject skipButton;
        [SerializeField] private GameObject endingPanel;
        [SerializeField] private TMP_Text endingText;
        [SerializeField] private TMP_Text phoneText;
        [SerializeField] private Transform tinLid;
        [SerializeField] private Transform drawerAxis;
        [SerializeField] private Transform backCover;
        [SerializeField] private Collider backCoverCollider;
        [SerializeField] private Collider batteryCoverCollider;
        [SerializeField] private Transform oldCapacitor;
        [SerializeField] private Transform newCapacitor;
        [SerializeField] private Transform capacitorSocket;
        [SerializeField] private Transform blankTape;
        [SerializeField] private Transform tapeLabel;
        [SerializeField] private Transform[] screws;
        [SerializeField] private Transform[] batteryModels;
        [SerializeField] private Renderer contactRenderer;
        [SerializeField] private Renderer powerLed;
        [SerializeField] private Renderer dialBacklight;
        [SerializeField] private RadioPhone phone;
        [SerializeField] private RadioKnob volumeKnob;
        [SerializeField] private AudioSource phoneVoice;
        [SerializeField] private AudioSource playerVoice;
        [SerializeField] private AudioSource radioPlaybackVoice;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource ambienceDusk;
        [SerializeField] private AudioSource ambienceDawn;
        [SerializeField] private AudioClip vmMom;
        [SerializeField] private AudioClip callMom;
        [SerializeField] private AudioClip sfxPage;
        [SerializeField] private AudioClip sfxBox;
        [SerializeField] private AudioClip sfxDrawer;
        [SerializeField] private AudioClip sfxScrew;
        [SerializeField] private AudioClip sfxWipe;
        [SerializeField] private AudioClip sfxCapacitor;
        [SerializeField] private AudioClip sfxBattery;
        [SerializeField] private AudioClip sfxPower;
        [SerializeField] private AudioClip sfxTapeDoor;
        [SerializeField] private AudioClip sfxRecord;
        [SerializeField] private AudioClip sfxRewind;
        [SerializeField] private AudioClip sfxSms;
        [SerializeField] private AudioClip[] femaleCards;
        [SerializeField] private AudioClip[] maleCards;
        private RadioStoryContent content;
        private RadioWordcardData wordcards;
        private RadioEndingData endings;
        private int page;
        private bool restored;
        private bool recording;
        private bool rewindHeard;
        private float phoneEventTime;
        private Vector3 backCoverHome;
        private Quaternion backCoverRotation;
        private Vector3 drawerHome;
        private Quaternion tinHome;
        private Coroutine subtitleRoutine;
        private Material contactMaterial;

        private RadioSave State => chapter.State;

        private void Awake()
        {
            content = RadioStoryContent.Load();
            wordcards = JsonUtility.FromJson<RadioWordcardData>(Resources.Load<TextAsset>("Content/radio_wordcards").text);
            endings = JsonUtility.FromJson<RadioEndingData>(Resources.Load<TextAsset>("Content/radio_endings").text);
            if (backCover != null)
            {
                backCoverHome = backCover.localPosition;
                backCoverRotation = backCover.localRotation;
                // Older scenes only serialize the model transform. Both hit boxes are siblings.
                if (backCover.parent != null && (backCoverCollider == null || batteryCoverCollider == null))
                {
                    foreach (Collider hit in backCover.parent.GetComponentsInChildren<Collider>(true))
                    {
                        if (backCoverCollider == null && hit.gameObject.name == "COL_BackCover")
                            backCoverCollider = hit;
                        if (batteryCoverCollider == null && hit.gameObject.name == "COL_BatteryCover")
                            batteryCoverCollider = hit;
                    }
                }
            }
            if (drawerAxis != null) drawerHome = drawerAxis.localPosition;
            if (tinLid != null) tinHome = tinLid.localRotation;
            if (contactRenderer != null) contactMaterial = contactRenderer.material;
            if (endingPanel != null) endingPanel.SetActive(false);
        }

        private void Start()
        {
            RestoreFromSave();
        }

        private void Update()
        {
            UpdatePhone();
        }

        public void RestoreFromSave()
        {
            if (restored || content == null)
                return;
            restored = true;
            // Legacy checkpoints could persist "recorded" before playback had finished.
            if (State.recorded && !RecordingStageDone && !State.coverClosed)
                State.recorded = false;
            ApplyVisualState();
            RenderNotebook();
            if (State.coverClosed)
            {
                ShowEndingImmediate();
                return;
            }
            if (State.playSeconds == 0 && State.checkpoint == "cp_prologue")
            {
                PlayText("prologue");
                phoneEventTime = Time.time + 3.0f;
            }
        }

        public void OpenNotebook()
        {
            State.notebookOpened = true;
            State.pageRead[page] = true;
            Play(sfxPage);
            RenderNotebook();
            chapter.SaveState();
        }

        public void NextPage()
        {
            if (!State.notebookOpened)
                OpenNotebook();
            page = (page + 1) % 4;
            State.pageRead[page] = true;
            if (page == 1 && State.checkpoint == "cp_prologue")
                chapter.Checkpoint("cp_repair", 0.08f);
            else
                chapter.SaveState();
            Play(sfxPage);
            RenderNotebook();
        }

        public void OpenBox()
        {
            if (!State.boxOpened)
            {
                State.boxOpened = true;
                if (tinLid != null) tinLid.localRotation = tinHome * Quaternion.Euler(100.0f, 0.0f, 0.0f);
                Play(sfxBox);
                chapter.SaveState();
            }
        }

        public void OpenDrawer()
        {
            if (!State.drawerOpened)
            {
                State.drawerOpened = true;
                if (drawerAxis != null) drawerAxis.localPosition = drawerHome + new Vector3(0.0f, 0.0f, 0.25f);
                if (tapeLabel != null) tapeLabel.gameObject.SetActive(true);
                Play(sfxDrawer);
                chapter.SaveState();
            }
        }

        public void ReadProgram()
        {
            if (!State.boxOpened)
                return;
            State.clueProgram = true;
            ShowLines(new[] { content.clueProgram });
            chapter.SaveState();
        }

        public void ReadCalendar()
        {
            State.clueCalendar = true;
            ShowLines(new[] { content.clueCalendar });
            chapter.SaveState();
        }

        public void PlaceLabel()
        {
            if (!State.drawerOpened)
                return;
            State.labelPlaced = true;
            if (tapeLabel != null)
                tapeLabel.gameObject.SetActive(true);
            chapter.SaveState();
        }

        public void RubLabel()
        {
            if (!State.labelPlaced || State.clueLabel)
                return;
            State.pencilStrokes = Mathf.Min(5, State.pencilStrokes + 1);
            Play(sfxWipe);
            if (State.pencilStrokes >= 5)
            {
                State.clueLabel = true;
                ShowLines(new[] { content.clueLabel });
                PlayText("label");
            }
            chapter.SaveState();
        }

        public void ScrewRemoved(int index)
        {
            if (!State.pageRead[1] || State.coverRemoved || RecordingStageDone || State.screwsRemoved >= 4
                || index < 0 || index >= 4 || (State.removedMask & (1 << index)) != 0)
                return;
            State.removedMask |= 1 << index;
            State.screwsRemoved++;
            RefreshCoverTargets();
            if (screws != null && index < screws.Length && screws[index] != null)
                screws[index].gameObject.SetActive(false);
            Play(sfxScrew);
            chapter.SaveState();
        }

        public void ScrewBack(int index)
        {
            if (!RecordingStageDone || State.screwsBack >= 4
                || index < 0 || index >= 4 || (State.refittedMask & (1 << index)) != 0)
                return;
            State.refittedMask |= 1 << index;
            State.screwsBack++;
            RefreshCoverTargets();
            if (screws != null && index < screws.Length && screws[index] != null)
                screws[index].gameObject.SetActive(false);
            Play(sfxScrew);
            chapter.SaveState();
        }

        private void RefreshCoverTargets()
        {
            // These overlapping hit boxes must not occlude the screws, capacitor or contacts.
            bool canRemove = !State.coverBack && !State.coverRemoved && State.screwsRemoved >= 4;
            bool canReplace = State.coverRemoved && State.capacitorReplaced && State.contactsCleaned >= 5;
            bool canFinish = RecordingStageDone && State.screwsBack >= 4;
            if (backCoverCollider != null)
                backCoverCollider.enabled = !State.coverClosed && (canRemove || canReplace || canFinish);
            if (batteryCoverCollider != null)
                batteryCoverCollider.enabled = State.coverBack && State.batteriesIn && !State.powerOn && !State.coverClosed;
        }

        public void HandleBackCover()
        {
            if (RecordingStageDone && State.screwsBack >= 4)
            {
                chapter.Finish();
                RefreshCoverTargets();
                return;
            }
            if (!State.coverRemoved && !State.coverBack && State.screwsRemoved >= 4)
            {
                State.coverRemoved = true;
                if (backCover != null) backCover.localPosition = backCoverHome + new Vector3(0.0f, 0.12f, 0.0f);
                Play(sfxScrew);
            }
            else if (State.coverRemoved && State.capacitorReplaced && State.contactsCleaned >= 5)
            {
                State.coverRemoved = false;
                State.coverBack = true;
                if (backCover != null) backCover.localPosition = backCoverHome;
                Play(sfxPower);
            }
            RefreshCoverTargets();
            chapter.SaveState();
        }

        public void RemoveOldCapacitor()
        {
            if (!State.coverRemoved || State.capacitorRemoved)
                return;
            State.capacitorRemoved = true;
            if (oldCapacitor != null) oldCapacitor.gameObject.SetActive(false);
            Play(sfxCapacitor);
            chapter.SaveState();
        }

        public void InstallCapacitor()
        {
            if (!State.boxOpened || !State.capacitorRemoved || State.capacitorReplaced)
                return;
            State.capacitorReplaced = true;
            if (newCapacitor != null && capacitorSocket != null)
                newCapacitor.SetPositionAndRotation(capacitorSocket.position, capacitorSocket.rotation);
            Play(sfxCapacitor);
            chapter.SaveState();
        }

        public void DipSwab()
        {
            if (!State.drawerOpened)
                return;
            State.swabDipped = true;
            chapter.SaveState();
        }

        public void WipeContacts()
        {
            if (!State.swabDipped || !State.coverRemoved || !State.capacitorReplaced || State.contactsCleaned >= 5)
                return;
            State.contactsCleaned++;
            if (State.contactsCleaned == 5) RefreshCoverTargets();
            if (contactMaterial != null)
                contactMaterial.color = Color.Lerp(new Color(0.22f, 0.12f, 0.06f), new Color(0.78f, 0.48f, 0.18f), State.contactsCleaned / 5.0f);
            Play(sfxWipe);
            chapter.SaveState();
        }

        public void InstallBattery(int index)
        {
            if (!State.coverBack || index < 0 || index > 1 || State.batteries[index])
                return;
            State.batteries[index] = true;
            if (index < batteryModels.Length && batteryModels[index] != null)
                batteryModels[index].gameObject.SetActive(false);
            State.batteriesIn = State.batteries.All(value => value);
            RefreshCoverTargets();
            Play(sfxBattery);
            chapter.SaveState();
        }

        public void CloseBatteryCover()
        {
            if (State.batteriesIn)
            {
                chapter.PowerOn();
                RefreshCoverTargets();
                ApplyPowerVisuals();
                Play(sfxPower);
                RenderNotebook();
            }
        }

        public void LoadBlankTape()
        {
            if (!chapter.ThreeSegments || !State.drawerOpened || State.tapeBlankLoaded || RecordingStageDone)
                return;
            State.tapeBlankLoaded = true;
            if (blankTape != null) blankTape.gameObject.SetActive(false);
            Play(sfxTapeDoor);
            chapter.SaveState();
            RenderNotebook();
        }

        public void SelectWordcard(int group, int choice)
        {
            if (!State.tapeBlankLoaded || recording || RecordingStageDone || group < 0 || group > 2 || choice < 0 || choice > 2)
                return;
            State.wordChoices[group] = choice + 1;
            int clipIndex = group * 3 + choice;
            AudioClip clip = State.voice == "m" ? maleCards[clipIndex] : femaleCards[clipIndex];
            if (playerVoice != null && clip != null)
            {
                playerVoice.clip = clip;
                playerVoice.Play();
            }
            ShowLines(new[] { wordcards.groups[group].options[choice].text });
            chapter.SaveState();
        }

        public void PressHiddenKey()
        {
            if (!recording && !State.coverClosed && chapter.Signal.Volume <= 0.01f && State.pageRead[3] && !State.segD)
            {
                if (volumeKnob != null) volumeKnob.SetValue(5.0f);
                chapter.Signal.PlaySpecific("D");
                Play(sfxRecord);
            }
        }

        public void PressRecordKey()
        {
            // The short-hold callback may already have unmuted and started the hidden tape.
            if (recording || RecordingStageDone || chapter.Signal.Volume <= 0.01f || chapter.Signal.CurrentSegmentId == "D")
                return;
            if (!chapter.ReadyForRecording || State.wordChoices.Any(value => value < 1 || value > 3))
            {
                ShowLines(new[] { content.hints[5] });
                return;
            }
            StartCoroutine(RecordAndRewind());
        }

        public void SkipRecording()
        {
            if (!chapter.ThreeSegments || recording || RecordingStageDone)
                return;
            State.skipRecord = true;
            EnterTailStage();
        }

        public void OnSegmentCompleted(string id)
        {
            if (id == "E")
            {
                if (recording) rewindHeard = true;
                return;
            }
            PlayText(id);
            RenderNotebook();
        }

        public void ShowEnding()
        {
            Play(sfxSms);
            State.sms = true;
            chapter.SaveState();
            if (phoneText != null) phoneText.text = content.phoneSms;
            PlayText("sms");
            if (ambienceDawn != null)
            {
                ambienceDawn.volume = 0.0f;
                ambienceDawn.Play();
            }
            StartCoroutine(ShowEndingAfterDelay());
        }

        private IEnumerator RecordAndRewind()
        {
            recording = true;
            rewindHeard = false;
            RenderNotebook();
            Play(sfxRecord);
            yield return PlaySelectedVoice(false);
            PlayText("record");
            Play(sfxRewind);
            yield return new WaitForSeconds(1.2f);
            chapter.Signal.PlaySpecific("E");
            while (chapter.Signal.CurrentSegmentId == "E")
                yield return null;
            // Tuning or lowering the volume can interrupt playback without a completion event.
            if (!rewindHeard)
            {
                recording = false;
                RenderNotebook();
                ShowLines(new[] { "回放中断，请重新录音或跳过。" });
                yield break;
            }
            yield return PlaySelectedVoice(true);
            recording = false;
            State.recorded = true;
            State.rewound = true;
            EnterTailStage();
        }

        private IEnumerator PlaySelectedVoice(bool fromRadio)
        {
            for (int group = 0; group < 3; group++)
            {
                int choice = State.wordChoices[group] - 1;
                int clipIndex = group * 3 + choice;
                AudioClip clip = State.voice == "m" ? maleCards[clipIndex] : femaleCards[clipIndex];
                if (clip == null)
                    continue;
                AudioSource source = fromRadio ? radioPlaybackVoice : playerVoice;
                if (source != null)
                {
                    source.clip = clip;
                    source.Play();
                }
                ShowLines(new[] { wordcards.groups[group].options[choice].text });
                yield return new WaitForSeconds(clip.length + 0.3f);
            }
        }

        private void EnterTailStage()
        {
            for (int index = 0; index < screws.Length; index++)
            {
                if (screws[index] != null)
                    screws[index].gameObject.SetActive(true);
            }
            chapter.Checkpoint("cp_record", 0.9f);
            RenderNotebook();
        }

        private bool RecordingStageDone => State.rewound || State.skipRecord;

        private void UpdatePhone()
        {
            if (State.momCall != "none" || phoneEventTime <= 0.0f)
                return;
            float elapsed = Time.time - phoneEventTime;
            if (elapsed >= 0.0f && elapsed < 12.0f)
            {
                if (!phone.IsRinging)
                {
                    phone.StartRinging();
                    if (phoneText != null) phoneText.text = content.phonePickup;
                }
            }
            else if (elapsed >= 12.0f)
            {
                State.momCall = "missed";
                phone.StopRinging();
                if (phoneText != null) phoneText.text = content.phoneMissed;
                if (phoneVoice != null && vmMom != null)
                {
                    phoneVoice.clip = vmMom;
                    phoneVoice.Play();
                }
                chapter.SaveState();
            }
        }

        public void AnswerPhone()
        {
            if (State.momCall != "none")
                return;
            State.momCall = "answered";
            phone.StopRinging();
            if (phoneText != null) phoneText.text = content.phoneName;
            if (phoneVoice != null && callMom != null)
            {
                phoneVoice.clip = callMom;
                phoneVoice.Play();
            }
            PlayText("phone_answer");
            chapter.SaveState();
        }

        private void ApplyVisualState()
        {
            RefreshCoverTargets();
            if (tinLid != null && State.boxOpened) tinLid.localRotation = tinHome * Quaternion.Euler(100.0f, 0.0f, 0.0f);
            if (drawerAxis != null && State.drawerOpened) drawerAxis.localPosition = drawerHome + new Vector3(0.0f, 0.0f, 0.25f);
            if (backCover != null)
            {
                backCover.localPosition = State.coverRemoved ? backCoverHome + new Vector3(0.0f, 0.12f, 0.0f) : backCoverHome;
                backCover.localRotation = backCoverRotation;
            }
            if (oldCapacitor != null) oldCapacitor.gameObject.SetActive(!State.capacitorRemoved);
            if (newCapacitor != null && State.capacitorReplaced && capacitorSocket != null)
                newCapacitor.SetPositionAndRotation(capacitorSocket.position, capacitorSocket.rotation);
            for (int index = 0; index < screws.Length; index++)
            {
                if (screws[index] == null)
                    continue;
                int mask = RecordingStageDone ? State.refittedMask : State.removedMask;
                bool visible = (mask & (1 << index)) == 0;
                screws[index].gameObject.SetActive(visible);
            }
            for (int index = 0; index < batteryModels.Length; index++)
            {
                if (batteryModels[index] != null)
                    batteryModels[index].gameObject.SetActive(!State.batteries[index]);
            }
            if (blankTape != null) blankTape.gameObject.SetActive(!State.tapeBlankLoaded);
            if (tapeLabel != null) tapeLabel.gameObject.SetActive(State.drawerOpened || State.labelPlaced);
            ApplyPowerVisuals();
        }

        private void ApplyPowerVisuals()
        {
            SetEmission(powerLed, State.powerOn);
            SetEmission(dialBacklight, State.powerOn);
        }

        private void RenderNotebook()
        {
            if (pageText != null)
            {
                RadioTextSet current = content.Text("page_" + (page + 1));
                pageText.text = State.notebookOpened && current != null ? string.Join("\n", current.lines) : string.Empty;
            }
            if (goalText != null)
            {
                int goal = !State.powerOn ? 0 : !chapter.ThreeSegments ? 1 : !RecordingStageDone ? 2 : 3;
                goalText.text = content.goals[goal];
            }
            // Skip lives under the same canvas as the word cards, but needs no tape.
            bool offerRecording = chapter.ThreeSegments && !recording && !RecordingStageDone;
            if (skipButton != null) skipButton.SetActive(offerRecording);
            if (wordcardRoot == null) return;
            wordcardRoot.SetActive(offerRecording);
            if (!offerRecording) return;
            Transform panel = wordcardRoot.transform;
            for (int index = 0; index < panel.childCount; index++)
            {
                Transform child = panel.GetChild(index);
                if (child.GetComponent<RadioWordcardInput>() != null)
                    child.gameObject.SetActive(State.tapeBlankLoaded);
                TMP_Text title = child.GetComponent<TMP_Text>();
                if (title != null)
                    title.text = State.tapeBlankLoaded ? content.recordPrompt : "装入空白磁带后可以录音，也可以直接合上后盖。";
            }
        }

        private void PlayText(string id)
        {
            RadioTextSet set = content.Text(id);
            if (set != null)
                ShowLines(set.lines);
        }

        private void ShowLines(string[] lines)
        {
            if (subtitleRoutine != null)
                StopCoroutine(subtitleRoutine);
            subtitleRoutine = StartCoroutine(ShowLinesRoutine(lines));
        }

        private IEnumerator ShowLinesRoutine(string[] lines)
        {
            foreach (string line in lines)
            {
                if (storyText != null) storyText.text = line;
                yield return new WaitForSeconds(2.2f);
            }
            subtitleRoutine = null;
        }

        private IEnumerator ShowEndingAfterDelay()
        {
            float elapsed = 0.0f;
            while (elapsed < 2.0f)
            {
                elapsed += Time.deltaTime;
                if (ambienceDusk != null) ambienceDusk.volume = Mathf.Lerp(0.3f, 0.0f, elapsed / 2.0f);
                if (ambienceDawn != null) ambienceDawn.volume = Mathf.Lerp(0.0f, 0.3f, elapsed / 2.0f);
                yield return null;
            }
            ShowEndingImmediate();
        }

        private void ShowEndingImmediate()
        {
            RadioEndingContent ending = endings.endings.FirstOrDefault(item => item.id == State.ending) ?? endings.endings[0];
            if (endingText != null)
                endingText.text = ending.title + "\n\n" + string.Join("\n", ending.lines) + "\n\n" + ending.summary;
            if (endingPanel != null) endingPanel.SetActive(true);
        }

        private void Play(AudioClip clip)
        {
            if (sfxSource != null && clip != null)
                sfxSource.PlayOneShot(clip);
        }

        private static void SetEmission(Renderer renderer, bool enabled)
        {
            if (renderer == null)
                return;
            if (enabled) renderer.material.EnableKeyword("_EMISSION");
            else renderer.material.DisableKeyword("_EMISSION");
        }
    }
}
