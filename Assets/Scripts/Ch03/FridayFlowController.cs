using System;
using System.Collections;
using System.Linq;
using Shiguang.Core;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch03
{
    public sealed partial class FridayFlowController : MonoBehaviour
    {
        private enum ForumMode { Search, Post, Home, HomePost, Reply }

        [SerializeField] private FridayChapterController chapter;
        [SerializeField] private OfficeSceneController office;
        [SerializeField] private TMP_Text leftContent;
        [SerializeField] private TMP_Text centerContent;
        [SerializeField] private TMP_Text rightContent;
        [SerializeField] private TMP_Text deskClock;
        [SerializeField] private TMP_FontAsset sans;
        [SerializeField] private TMP_FontAsset serif;
        [SerializeField] private TMP_FontAsset mono;
        [SerializeField] private CanvasGroup endingPanel;
        [SerializeField] private TMP_Text endingTitle;
        [SerializeField] private TMP_Text endingText;
        [SerializeField] private TMP_Text endingId;

        private FridayContent content;
        private FridayUI ui;
        private RectTransform centerPage;
        private RectTransform leftPage;
        private RectTransform rightPage;
        private RectTransform centerBody;
        private RectTransform slotACard;
        private FridayScrollView chatScroll;
        private FridayScrollView forumScroll;
        private RectTransform lastFloor;
        private TMP_Text hint;
        private TMP_Text forumHint;
        private TMP_Text subtitle;
        private CanvasGroup subtitleGroup;
        private GameObject modal;
        private string currentConversation = "group";
        private string currentKeyword;
        private string currentPostId;
        private int currentHomePost = -1;
        private ForumMode forumMode;
        private bool dialogueBusy;
        private bool copying;
        private bool restored;
        private bool finishStarted;
        private bool rightSchedule;
        private float readTimer;
        private float lastProgressTime;
        private Coroutine monologueRoutine;
        private Coroutine fastForwardRoutine;

        private FridaySave State => chapter.State;

        private void Awake()
        {
            content = FridayContent.Load();
            ui = new FridayUI(sans, serif, mono);
            BuildScreens();
        }

        private void Start()
        {
            RestoreFromSave();
        }

        public void RestoreFromSave()
        {
            if (restored || content == null)
                return;
            restored = true;
            State.EnsureArrays();
            lastProgressTime = State.playSeconds;
            EnsureHistory();
            currentConversation = "group";
            forumMode = ForumMode.Search;
            RenderAll();
            if (State.timeUp)
                office.SetLightsOffImmediate();
            if (State.pcOff)
            {
                finishStarted = true;
                ShowEndingImmediate();
                return;
            }
            if (State.messages.Count == 0 || (!State.tutorialDone && State.checkpoint == "cp_enter"))
                StartCoroutine(RunOpening());
        }

        private void Update()
        {
            if (!restored || finishStarted)
                return;
            UpdateReadDetection();
            UpdateHints();
        }

        private IEnumerator RunOpening()
        {
            PlayMonologue("prologue");
            yield return new WaitForSeconds(3.0f);
            if (!State.tutorialDone)
            {
                foreach (string line in content.tutorial)
                {
                    if (State.messages.Any(m => m.conversation == "assistant" && m.text == line)) continue;
                    AppendMessage("assistant", content.assistantName, line);
                    yield return new WaitForSeconds(1.5f);
                }
                State.tutorialDone = true;
                SaveState();
            }
            yield return new WaitForSeconds(1.0f);
            if (!HasSet("group", "group_initial"))
                yield return PlayMessageSet("group", "group_initial", null);
        }

        public void OpenConversation(string id)
        {
            currentConversation = id;
            if (id == "wang")
                OpenWangChat();
            RenderCenter();
        }

        public void OpenDraftFile()
        {
            rightSchedule = false;
            if (!State.fileOpened)
            {
                State.fileOpened = true;
                chapter.Checkpoint("cp_file", 0.10f);
                NoteProgress();
                StartCoroutine(OpenLaoZhouAfterDelay());
            }
            RenderRight();
            RenderCenter();
        }

        private IEnumerator OpenLaoZhouAfterDelay()
        {
            yield return new WaitForSeconds(1.5f);
            currentConversation = "zhou";
            if (!HasSet("zhou", "zhou_initial"))
            {
                yield return PlayMessageSet("zhou", "zhou_initial", () =>
                {
                    State.readLaoZhou = true;
                    SaveState();
                    PlayMonologue("zhou");
                });
            }
            RenderCenter();
        }

        public void Search(int index)
        {
            if (index < 0 || index >= content.keywords.Length)
                return;
            LeaveAnonymousPost();
            currentKeyword = content.keywords[index];
            State.searched[index] = true;
            forumMode = ForumMode.Search;
            currentPostId = null;
            readTimer = 0.0f;
            SaveState();
            RenderForum();
        }

        public void GoToForum()
        {
            LeaveAnonymousPost();
            forumMode = ForumMode.Search;
            currentPostId = null;
            RenderForum();
        }

        public void OpenPost(string id)
        {
            FridayPostContent post = content.Post(id);
            if (post == null)
                return;
            if (id != "anonymous")
                LeaveAnonymousPost();
            currentPostId = id;
            forumMode = ForumMode.Post;
            readTimer = 0.0f;
            if (id == "template")
                State.readTemplate = true;
            if (id == "anonymous" && State.recognized)
                office.Recognized();
            SaveState();
            RenderForum();
        }

        public void OpenTemplate()
        {
            OpenPost("template");
        }

        public void ReadAnonymousPost()
        {
            OpenPost("anonymous");
        }

        public void CopyDraft(int choice = 2)
        {
            CopyDraft(choice, null);
        }

        private void CopyDraft(int choice, RectTransform source)
        {
            if (copying || State.published || choice < 1 || choice > 4)
                return;
            copying = true;
            RectTransform card = CreateFlyingCard(content.candidates[choice - 1], source);
            office.PlayFeedback("copy");
            Vector3 target = slotACard != null ? slotACard.position : rightPage.position;
            CrossScreenFly.Fly(card, target, () =>
            {
                if (State.published) { copying = false; return; }
                State.choiceA = choice;
                State.slotA = true;
                copying = false;
                chapter.Checkpoint("cp_slotA", 0.35f);
                NoteProgress();
                office.SetStage(1);
                RenderRight();
                RenderForum();
                ShowHint(content.copied);
                if (!HasSet("group", "choice_" + choice))
                    StartCoroutine(PlayMessageSet("group", "choice_" + choice, null));
            });
        }

        public void ChangeDraft()
        {
            if (State.published) return;
            State.slotA = false;
            State.choiceA = 0;
            SaveState();
            RenderRight();
            OpenTemplate();
        }

        public void InitiateSign()
        {
            if (State.slotBInitiated)
            {
                OpenConversation("ma");
                return;
            }
            State.slotBInitiated = true;
            SaveState();
            RenderRight();
            StartCoroutine(RunSignOpening());
        }

        private IEnumerator RunSignOpening()
        {
            yield return new WaitForSeconds(1.0f);
            currentConversation = "zhou";
            RenderCenter();
            if (!HasSet("zhou", "zhou_sign"))
                yield return PlayMessageSet("zhou", "zhou_sign", null);
            State.zhouSigned = true;
            State.slotB = State.zhouSigned && State.maSigned;
            SaveState();
            office.PlayFeedback("sign");
            RenderRight();
            yield return new WaitForSeconds(1.5f);
            currentConversation = "ma";
            State.maRound = 1;
            RenderCenter();
            if (!HasSet("ma", "ma_opening"))
                yield return PlayMessageSet("ma", "ma_opening", null);
            RenderCenter();
        }

        public void ChooseDialogue(string conversation, int optionIndex)
        {
            if (dialogueBusy)
                return;
            string dialogueId = GetDialogueId(conversation);
            FridayDialogue dialogue = content.Dialogue(dialogueId);
            if (dialogue == null || optionIndex < 0 || optionIndex >= dialogue.options.Length)
                return;
            if (dialogueId.EndsWith("r1") && IsTried(conversation, optionIndex))
                return;
            StartCoroutine(RunDialogueOption(conversation, dialogueId, optionIndex));
        }

        private IEnumerator RunDialogueOption(string conversation, string dialogueId, int optionIndex)
        {
            dialogueBusy = true;
            FridayDialogueOption option = content.Dialogue(dialogueId).options[optionIndex];
            AppendMessage(conversation, content.playerName, option.text, null, true);
            RenderCenter();
            foreach (string reply in option.replies)
            {
                yield return new WaitForSeconds(MessageDelay(reply));
                AppendMessage(conversation, content.ConversationName(conversation), reply);
                RenderCenter();
            }
            if (dialogueId == "ma_r1" && option.next == "ma_r1")
                State.maTried[optionIndex] = true;
            if (dialogueId == "wang_r1" && option.next == "wang_r1")
                State.wangTried[optionIndex] = true;
            ApplyDialogueEffect(option.effect);
            if (conversation == "ma" && !State.maAnswered && !State.maAsked)
            {
                if (option.next == "ma_r1") State.maRound = 1;
                if (option.next == "ma_r2") State.maRound = 2;
            }
            if (conversation == "wang" && !State.wangMoved)
            {
                if (option.next == "wang_r1") State.wangRound = 1;
                if (option.next == "wang_r2") State.wangRound = 2;
            }
            dialogueBusy = false;
            SaveState();
            RenderCenter();
            RenderRight();
        }

        private void ApplyDialogueEffect(string effect)
        {
            if (effect == "ma_signed")
            {
                State.maSigned = true;
                State.slotB = State.zhouSigned && State.maSigned;
                office.PlayFeedback("sign");
                chapter.Checkpoint("cp_slotB", 0.55f);
                NoteProgress();
                StartCoroutine(AskMaAfterDelay());
            }
            else if (effect == "ma_answered")
            {
                State.maAnswered = true;
                State.maAsked = false;
            }
            else if (effect == "wang_moved")
            {
                State.wangMoved = true;
                State.slotC = true;
                office.PlayFeedback("schedule");
                chapter.Checkpoint("cp_slotC", 0.75f);
                NoteProgress();
                StartCoroutine(PlayMessageSetAfterDelay("wang", "wang_moved", 2.0f));
            }
        }

        private IEnumerator AskMaAfterDelay()
        {
            yield return new WaitForSeconds(2.0f);
            if (!HasSet("ma", "ma_signed"))
                yield return PlayMessageSet("ma", "ma_signed", null);
            State.maAsked = true;
            SaveState();
            currentConversation = "ma";
            RenderCenter();
        }

        public void OpenSchedule()
        {
            rightSchedule = true;
            RenderRight();
        }

        public void OpenWangChat()
        {
            currentConversation = "wang";
            if (!State.wangOpened)
            {
                State.wangOpened = true;
                SaveState();
                StartCoroutine(PlayMessageSet("wang", "wang_opening", null));
            }
            RenderCenter();
        }

        public void MoveSchedule()
        {
            OpenWangChat();
        }

        public void Preview()
        {
            if (!chapter.AllSlots)
            {
                ShowMissingSlotHint();
                return;
            }
            State.previewed = true;
            SaveState();
            ShowPreviewModal();
        }

        public void PublishClick()
        {
            if (!chapter.AllSlots)
            {
                ShowMissingSlotHint();
                return;
            }
            ShowPublishModal();
        }

        public void ConfirmPublish()
        {
            if (!chapter.AllSlots || State.published)
                return;
            chapter.Publish();
            NoteProgress();
            CloseModal();
            office.SetStage(0);
            office.PlayFeedback("publish");
            RenderRight();
            RenderCenter();
            if (!HasSet("group", "group_published"))
                StartCoroutine(PlayMessageSet("group", "group_published", null));
        }

        public void CancelPublish()
        {
            CloseModal();
        }

        public void SaveAnonymousPost()
        {
            if (State.saved)
                return;
            State.saved = true;
            SaveState();
            PlayMonologue("saved");
            RenderForum();
        }

        public void ReplyAnonymousPost()
        {
            LeaveAnonymousPost();
            State.replyOpen = true;
            forumMode = ForumMode.Reply;
            SaveState();
            PlayMonologue("reply");
            RenderForum();
        }

        public void SelectReplyPart(int slot, int choice)
        {
            if (slot < 0 || slot > 2 || choice < 1 || choice > 3 || State.replied)
                return;
            State.replyParts[slot] = choice;
            SaveState();
            RenderForum();
        }

        public void SendReply(bool real)
        {
            if (State.replied || State.replyParts.Any(value => value == 0))
                return;
            State.replied = true;
            State.replyReal = real;
            State.replyOpen = false;
            forumMode = ForumMode.Post;
            currentPostId = "anonymous";
            office.Recognized();
            SaveState();
            RenderForum();
            ShowForumHint(content.replySent);
            StartCoroutine(PlayMessageSetAfterDelay("zhou", real ? "zhou_reply_real" : "zhou_reply_anonymous", 2.0f));
        }

        public void OpenLaoZhouHome()
        {
            LeaveAnonymousPost();
            forumMode = ForumMode.Home;
            currentPostId = null;
            RenderForum();
        }

        public void OpenHomePost(int index)
        {
            if (index < 0 || index >= content.homePosts.Length)
                return;
            currentHomePost = index;
            forumMode = ForumMode.HomePost;
            FridayHomePostContent post = content.homePosts[index];
            if (post.readFlag == "post9" && !State.readPost9)
            {
                State.readPost9 = true;
                PlayMonologue("post9");
            }
            if (post.readFlag == "post10" && !State.readPost10)
            {
                State.readPost10 = true;
                PlayMonologue("post10");
            }
            SaveState();
            RenderForum();
        }

        public void HandleCountdown()
        {
            AppendMessage("assistant", content.assistantName, content.countdown);
            RenderCenter();
            SaveState();
        }

        public void HandleTimeUp()
        {
            NoteProgress();
            StartCoroutine(PlayMessageSet("group", State.published ? "timeup_published" : "timeup_unpublished", null));
            PlayMonologue(State.published ? "timeup" : "late");
            RenderRight();
            RenderCenter();
            SaveState();
        }

        public void FastForward()
        {
            if (!State.published || State.timeUp || State.clock >= FridayChapterController.CountdownStart || fastForwardRoutine != null)
                return;
            fastForwardRoutine = StartCoroutine(RunFastForward());
        }

        private IEnumerator RunFastForward()
        {
            State.fastForward = true;
            NoteProgress();
            float start = State.clock;
            float elapsed = 0.0f;
            while (elapsed < 1.5f)
            {
                elapsed += Time.deltaTime;
                chapter.SetClockSeconds(Mathf.Max(State.clock, Mathf.Lerp(start, FridayChapterController.CountdownStart, elapsed / 1.5f)));
                yield return null;
            }
            chapter.SetClockSeconds(Mathf.Max(State.clock, FridayChapterController.CountdownStart));
            fastForwardRoutine = null;
            SaveState();
        }

        public void CloseComputer()
        {
            if (!chapter.CanClose || finishStarted)
                return;
            finishStarted = true;
            chapter.Finish();
            StartCoroutine(ShowEnding());
        }

        private IEnumerator ShowEnding()
        {
            yield return office.CloseScreens();
            PrepareEndingPanel();
            endingPanel.gameObject.SetActive(true);
            endingPanel.alpha = 0.0f;
            float elapsed = 0.0f;
            while (elapsed < 1.2f)
            {
                elapsed += Time.deltaTime;
                endingPanel.alpha = Mathf.Clamp01(elapsed / 1.2f);
                yield return null;
            }
            string[] lines = GetEndingLines();
            endingText.text = string.Empty;
            foreach (string line in lines)
            {
                endingText.text = string.IsNullOrEmpty(endingText.text) ? line : endingText.text + "\n" + line;
                yield return new WaitForSeconds(1.4f);
            }
        }

        private void ShowEndingImmediate()
        {
            PrepareEndingPanel();
            endingText.text = string.Join("\n", GetEndingLines());
            endingPanel.alpha = 1.0f;
            endingPanel.gameObject.SetActive(true);
            foreach (Canvas canvas in new[] { centerContent.canvas, leftContent.canvas, rightContent.canvas })
                canvas.enabled = false;
        }

        private void PrepareEndingPanel()
        {
            string id = State.ending == "overtime" ? "overtime_" + State.endingVariant : State.ending;
            FridayEndingContent ending = content.Ending(id) ?? content.Ending("overtime_late");
            endingTitle.text = ending.title;
            endingId.text = State.ending;
        }

        private string[] GetEndingLines()
        {
            string id = State.ending == "overtime" ? "overtime_" + State.endingVariant : State.ending;
            FridayEndingContent ending = content.Ending(id) ?? content.Ending("overtime_late");
            string[] lines = (string[])ending.lines.Clone();
            if (ending.id == "someday")
            {
                for (int index = 0; index < lines.Length; index++)
                {
                    if (string.IsNullOrEmpty(lines[index]))
                        lines[index] = State.replyReal ? ending.realLine : ending.anonymousLine;
                }
            }
            return lines;
        }

        private IEnumerator PlayMessageSetAfterDelay(string conversation, string setId, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!HasSet(conversation, setId))
                yield return PlayMessageSet(conversation, setId, null);
        }

        private IEnumerator PlayMessageSet(string conversation, string setId, Action completed)
        {
            FridayMessageSet set = content.Messages(setId);
            if (set == null)
                yield break;
            foreach (FridayMessageContent message in set.messages)
            {
                AppendMessage(conversation, message.sender, message.text, message.voice);
                yield return new WaitForSeconds(MessageDelay(message.text));
            }
            completed?.Invoke();
            SaveState();
            RenderCenter();
        }

        private void AppendMessage(string conversation, string sender, string text, string voice = null, bool mine = false)
        {
            FridayChatMessage message = new FridayChatMessage
            {
                conversation = conversation,
                sender = sender,
                text = text,
                voice = voice,
                mine = mine
            };
            State.messages.Add(message);
            if (conversation == currentConversation && chatScroll != null)
            {
                AddChatBubble(message);
                chatScroll.ScrollToBottom();
            }
            office.PlayFeedback("center");
        }

        private void EnsureHistory()
        {
            // Sign-off and follow-up messages run on coroutines. Re-entering a
            // scene destroys those coroutines, so restore their pending results too.
            if (State.tutorialDone && State.messages.Count == 0)
            {
                foreach (string line in content.tutorial)
                    AppendMessage("assistant", content.assistantName, line);
            }
            if (State.tutorialDone || State.fileOpened || State.slotA)
                AddSetInstant("group", "group_initial");
            if (State.fileOpened)
            {
                AddSetInstant("zhou", "zhou_initial");
                State.readLaoZhou = true;
            }
            if (State.slotA)
                AddSetInstant("group", "choice_" + State.choiceA);
            if (State.slotBInitiated)
            {
                AddSetInstant("zhou", "zhou_sign");
                State.zhouSigned = true;
                State.slotB = State.maSigned;
            }
            if (State.zhouSigned)
                AddSetInstant("ma", "ma_opening");
            if (State.maSigned)
            {
                AddSetInstant("ma", "ma_signed");
                State.maAsked = !State.maAnswered;
            }
            if (State.wangOpened)
                AddSetInstant("wang", "wang_opening");
            if (State.wangMoved)
                AddSetInstant("wang", "wang_moved");
            if (State.published)
                AddSetInstant("group", "group_published");
            if (State.replied)
                AddSetInstant("zhou", State.replyReal ? "zhou_reply_real" : "zhou_reply_anonymous");
            if (State.timeUp)
                AddSetInstant("group", State.published ? "timeup_published" : "timeup_unpublished");
        }

        private void AddSetInstant(string conversation, string setId)
        {
            FridayMessageSet set = content.Messages(setId);
            if (set == null || HasSet(conversation, setId))
                return;
            foreach (FridayMessageContent message in set.messages)
            {
                if (State.messages.Any(m => m.conversation == conversation && m.sender == message.sender && m.text == message.text))
                    continue;
                State.messages.Add(new FridayChatMessage
                {
                    conversation = conversation,
                    sender = message.sender,
                    text = message.text,
                    voice = message.voice
                });
            }
        }

        private bool HasSet(string conversation, string setId)
        {
            FridayMessageSet set = content.Messages(setId);
            if (set == null || set.messages.Length == 0)
                return true;
            FridayMessageContent last = set.messages[set.messages.Length - 1];
            return State.messages.Any(message => message.conversation == conversation && message.sender == last.sender && message.text == last.text);
        }

        private string GetDialogueId(string conversation)
        {
            if (conversation == "ma")
            {
                if (State.maAnswered || !State.zhouSigned || (State.maSigned && !State.maAsked))
                    return null;
                if (State.maAsked)
                    return "ma_answer";
                return State.maRound == 2 ? "ma_r2" : "ma_r1";
            }
            if (conversation == "wang")
            {
                if (State.wangMoved || !State.wangOpened)
                    return null;
                return State.wangRound == 2 ? "wang_r2" : "wang_r1";
            }
            return null;
        }

        private bool IsTried(string conversation, int index)
        {
            bool[] tried = conversation == "ma" ? State.maTried : State.wangTried;
            return tried != null && index >= 0 && index < tried.Length && tried[index];
        }

        private void UpdateReadDetection()
        {
            if (forumMode != ForumMode.Post || forumScroll == null || lastFloor == null)
            {
                readTimer = 0.0f;
                return;
            }
            FridayPostContent post = content.Post(currentPostId);
            if (post == null || string.IsNullOrEmpty(post.readFlag) || post.readFlag == "template" || IsPostRead(post.readFlag))
                return;
            if (!forumScroll.IsFullyVisible(lastFloor))
            {
                readTimer = 0.0f;
                return;
            }
            readTimer += Time.deltaTime;
            if (readTimer < 0.8f)
                return;
            SetPostRead(post.readFlag);
        }

        private void SetPostRead(string flag)
        {
            if (flag == "anonymous")
            {
                chapter.Recognize();
                forumScroll.Locked = true;
                PlayMonologue("recognized");
                RenderForum();
            }
            else if (flag == "standup")
            {
                State.readStandup = true;
                RenderCenter();
            }
            else if (flag == "it_doc")
            {
                State.readITDoc = true;
                RenderCenter();
            }
            SaveState();
        }

        private bool IsPostRead(string flag)
        {
            switch (flag)
            {
                case "anonymous": return State.recognized;
                case "standup": return State.readStandup;
                case "it_doc": return State.readITDoc;
                case "post9": return State.readPost9;
                case "post10": return State.readPost10;
                default: return false;
            }
        }

        private void LeaveAnonymousPost()
        {
            if (forumMode == ForumMode.Post && currentPostId == "anonymous")
                office.LeaveAnonymousPost();
        }

        private void UpdateHints()
        {
            float elapsed = State.playSeconds - lastProgressTime;
            if (elapsed < 90.0f)
                return;
            int index = -1;
            if (!State.fileOpened) index = 0;
            else if (!State.slotA) index = 1;
            else if (!State.slotB) index = 2;
            else if (!State.slotC) index = 3;
            else if (!State.published) index = 4;
            else if (!State.timeUp && !State.fastForward) index = 5;
            if (index < 0 || State.hintsShown[index])
                return;
            State.hintsShown[index] = true;
            AppendMessage("assistant", content.assistantName, content.hints[index]);
            SaveState();
            if (currentConversation == "assistant")
                RenderCenter();
        }

        private void NoteProgress()
        {
            lastProgressTime = State.playSeconds;
        }

        private void ShowMissingSlotHint()
        {
            if (!State.slotA) ShowHint(content.needText);
            else if (!State.slotB) ShowHint(content.needSignatures);
            else ShowHint(content.occupied);
            office.PlayFeedback("deny");
        }

        private void ShowHint(string value)
        {
            if (hint != null)
                hint.text = value;
        }

        private void ShowForumHint(string value)
        {
            if (forumHint != null)
                forumHint.text = value;
        }

        private void PlayMonologue(string id)
        {
            FridayTextSet set = content.Monologue(id);
            if (set == null)
                return;
            if (monologueRoutine != null)
                StopCoroutine(monologueRoutine);
            monologueRoutine = StartCoroutine(RunMonologue(set.lines));
        }

        private IEnumerator RunMonologue(string[] lines)
        {
            foreach (string line in lines)
            {
                subtitle.text = line;
                subtitleGroup.alpha = 0.0f;
                float elapsed = 0.0f;
                while (elapsed < 0.3f)
                {
                    elapsed += Time.deltaTime;
                    subtitleGroup.alpha = Mathf.Clamp01(elapsed / 0.3f);
                    yield return null;
                }
                yield return new WaitForSeconds(1.1f);
                subtitleGroup.alpha = 0.0f;
                yield return new WaitForSeconds(0.8f);
            }
            subtitle.text = string.Empty;
            monologueRoutine = null;
        }

        private void SaveState()
        {
            if (AppController.Instance != null)
                AppController.Instance.Save.SaveBlob("ch03", chapter.Save(), State.checkpoint);
        }

        private static float MessageDelay(string value)
        {
            return Mathf.Clamp(0.6f + (value?.Length ?? 0) * 0.02f, 0.8f, 1.6f);
        }
    }
}
