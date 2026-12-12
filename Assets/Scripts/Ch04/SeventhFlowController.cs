using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch04
{
    public enum SeventhLeftView { CAD, Versions, Compare, Conflict, OldPlan, Interviews, Statement, Title, Plotter }
    public enum SeventhRightView { MailList, MailDetail, Platform, Submit, Receipt }
    public enum SeventhPhoneView { Zhou, Luo, Sms, Calendar }

    public sealed partial class SeventhFlowController : MonoBehaviour
    {
        [SerializeField] private SeventhChapterController chapter;
        [SerializeField] private SeventhSceneController scene;
        [SerializeField] private SeventhAudioController audio;
        [SerializeField] private TMP_Text leftContent;
        [SerializeField] private TMP_Text rightContent;
        [SerializeField] private TMP_Text phoneContent;
        [SerializeField] private TMP_FontAsset sans;
        [SerializeField] private TMP_FontAsset serif;
        [SerializeField] private TMP_FontAsset mono;
        [SerializeField] private GameObject endingPanel;
        [SerializeField] private TMP_Text endingText;
        [SerializeField] private TMP_Text subtitle;
        [SerializeField] private SeventhHud hud;
        private SeventhInterfaceContent content;
        private SeventhContent storyContent;
        private SeventhConversationData conversations;
        private SeventhMailData mail;
        private SeventhLeftView leftView;
        private SeventhRightView rightView;
        private SeventhPhoneView phoneView;
        private string activeConversation = "zhou_first";
        private string currentMail;
        private int documentPage;
        private int selectedCadModule = -1;
        private string currentHint;
        private bool[] submitChecks = new bool[2];
        private bool certificateReady;
        private bool visualRestored;
        private bool conversationBusy;
        private Coroutine endingRoutine;

        private SeventhSave State => chapter.State;

        private void Awake()
        {
            content = SeventhInterfaceContent.Load();
            storyContent = SeventhContent.Load();
            conversations = SeventhInterfaceContent.LoadConversations();
            mail = SeventhInterfaceContent.LoadMail();
            BuildScreens();
        }

        private void Start()
        {
            audio.Subtitle += SetSubtitle;
            audio.CallEnded += OnCallEnded;
            RestoreViews();
        }

        private void OnDestroy()
        {
            if (audio == null) return;
            audio.Subtitle -= SetSubtitle;
            audio.CallEnded -= OnCallEnded;
        }

        private void RestoreViews()
        {
            leftView = SeventhLeftView.CAD;
            rightView = State.submitted ? SeventhRightView.Receipt : SeventhRightView.MailList;
            phoneView = SeventhPhoneView.Zhou;
            selectedCadModule = -1;
            hud?.RestoreTime(State.playSeconds);
            visualRestored = State.courtyardMode == "restored" || State.courtyardMode == "new";
            RenderAll();
            if (State.ending != "none" && State.submitted)
            {
                ShowEndingCard();
                audio.EndChapter(State.ending.Substring(State.ending.Length - 1));
            }
            else
            {
                ShowMonologue("monologue_open");
                audio.PlayMusic("music_open");
            }
            RefreshHud();
        }

        public void OpenMail(string id)
        {
            currentMail = id;
            if (id == "luo_final") chapter.ReadLuoMail();
            rightView = SeventhRightView.MailDetail;
            RenderRight();
        }

        public void OpenAttachment(string id)
        {
            if (id == "luo_final")
            {
                chapter.FindMissingXref();
                leftView = SeventhLeftView.CAD;
                ShowMonologue("monologue_v8");
                audio.PlayMusic("music_discover");
                RenderLeft();
            }
            else if (id == "zhou_old")
            {
                OpenOldPlan();
            }
        }

        public void OpenVersionHistory()
        {
            chapter.FindV6();
            leftView = SeventhLeftView.Versions;
            RenderLeft();
        }

        public void CompareVersions()
        {
            leftView = SeventhLeftView.Compare;
            audio.PlayMusic("music_discover");
            RenderLeft();
        }

        public void MergeVersions()
        {
            if (State.compareConfirmed == null || !State.compareConfirmed.All(value => value))
            {
                ShowHintText("先逐条确认 v6 / v8 的三处差异，再合并。");
                return;
            }
            leftView = SeventhLeftView.Conflict;
            audio.PlaySfx("sfx_conflict_warn");
            RenderLeft();
        }

        public void PickRamp(int index)
        {
            if (index == 0)
            {
                bool assembled = State.cadPlaced != null && State.cadPlaced.Length == 3 && State.cadPlaced.All(value => value) && State.cadRampTurned;
                if (!assembled)
                {
                    ShowHintText("先把台阶 / 树池 / 长椅放回总平面，并把坡道转向西侧洞口。");
                    return;
                }
                chapter.SetCourtyardMode("restored", true);
                ShowHint("ramp_success");
                ShowMonologue("monologue_merge");
                leftView = SeventhLeftView.CAD;
            }
            else
            {
                chapter.SetCourtyardMode("restored", false);
                ShowHint(index == 1 ? "ramp_delete" : "ramp_above");
            }
            RenderLeft();
        }

        public void BindXref()
        {
            bool assembled = State.cadPlaced != null && State.cadPlaced.Length == 3 && State.cadPlaced.All(value => value) && State.cadRampTurned;
            if (!assembled)
            {
                ShowHintText("总平面还没完成：先把三个构件放回，并调整坡道方向。");
                return;
            }
            if (State.courtyardMode != "restored" || !State.mergedRamp)
            {
                ShowHintText("先做冲突检查，选“在院墙西侧开侧门，坡道沿墙外折入”。");
                return;
            }
            if (!visualRestored)
            {
                scene.RestoreCourtyard();
                visualRestored = true;
            }
            audio.PlaySfx("sfx_xref_restore");
            ShowHint("bind_success");
            RenderLeft();
        }

        public void UnloadXref()
        {
            chapter.SetCourtyardMode("glass");
            RenderLeft();
        }

        public void ToggleNewModule(int index)
        {
            if (index < 0 || index > 2) return;
            State.newModules[index] = !State.newModules[index];
            chapter.SaveProgress();
            RenderLeft();
        }

        public void GenerateNewCourtyard()
        {
            if (!State.newModules.All(value => value)) return;
            chapter.SetCourtyardMode("new");
            if (!visualRestored)
            {
                scene.NewCourtyard();
                visualRestored = true;
            }
            ShowHint("new_success");
            RenderLeft();
        }

        public void UseNewCourtyard()
        {
            if (State.cadPlaced == null || !State.cadPlaced.All(value => value))
            {
                ShowHintText("先把台阶 / 树池 / 长椅放回总平面，再把这个方案作为新院子。");
                return;
            }
            State.newModules[0] = State.newModules[1] = State.newModules[2] = true;
            GenerateNewCourtyard();
        }

        public string CurrentHint => currentHint;

        public void SelectCadModule(int index)
        {
            if (index < 0 || index > 2 || State.cadPlaced[index])
                return;
            selectedCadModule = selectedCadModule == index ? -1 : index;
            audio.PlaySfx("sfx_mouse_click");
            ShowHintText(selectedCadModule < 0
                ? "已取消选择。从底部构件托盘选择一个构件。"
                : "已选择 " + CadModuleName(index) + "：点击总平面上的对应虚线框放置。");
            RenderLeft();
        }

        public void PlaceCadModule(int zone)
        {
            if (zone < 0 || zone > 2 || State.cadPlaced[zone])
                return;
            if (!State.cadCourtyardLayer)
            {
                ShowHintText("先打开 COURTYARD_1998 图层，否则总平面上的庭院是冻结的。");
                return;
            }
            if (selectedCadModule < 0)
            {
                ShowHintText("先在底部构件托盘选择台阶 / 树池 / 长椅，再点总平面上的虚线框。");
                return;
            }
            if (selectedCadModule != zone)
            {
                audio.PlaySfx("sfx_conflict_warn");
                ShowHintText("位置冲突：" + CadModuleName(selectedCadModule) + " 不属于这个区域，重新选择构件。");
                return;
            }
            State.cadPlaced[zone] = true;
            selectedCadModule = -1;
            chapter.SaveProgress();
            audio.PlaySfx("sfx_acrylic_place");
            ShowHintText(zone == 0
                ? "台阶已就位。坡道方向还不对，用右侧「旋转坡道」把它转向西侧洞口。"
                : CadModuleName(zone) + " 已就位。继续把剩余构件放回总平面。");
            RenderLeft();
        }

        public void RotateCadRamp()
        {
            if (!State.cadPlaced[0])
            {
                ShowHintText("先把台阶放回总平面，再调整坡道方向。");
                return;
            }
            State.cadRampTurned = !State.cadRampTurned;
            chapter.SaveProgress();
            audio.PlaySfx("sfx_mouse_click");
            ShowHintText(State.cadRampTurned
                ? "坡道已转向西侧洞口，满足 1:12 坡度。接下来做冲突检查。"
                : "坡道方向不对：它会撞上院墙。再旋转一次。");
            RenderLeft();
        }

        public void ToggleCadLayer()
        {
            State.cadCourtyardLayer = !State.cadCourtyardLayer;
            chapter.SaveProgress();
            ShowHintText(State.cadCourtyardLayer
                ? "COURTYARD_1998 图层已打开，庭院构件可见。"
                : "COURTYARD_1998 图层已关闭。");
            RenderLeft();
        }

        public void ConfirmCompare(int index)
        {
            if (index < 0 || index >= State.compareConfirmed.Length || State.compareConfirmed[index])
                return;
            State.compareConfirmed[index] = true;
            chapter.FindV6();
            chapter.SaveProgress();
            audio.PlaySfx("sfx_mouse_click");
            ShowHintText("已确认第 " + (index + 1) + " 处差异。继续对照 v6 / v8。");
            RenderLeft();
        }

        public void FixRamp()
        {
            State.rampFixed = true;
            chapter.SaveProgress();
            audio.PlaySfx("sfx_font_fix");
            ShowHintText("无障碍坡道已修正为 18.4m，坡度 1:12，净高 2.2m。");
            RenderRight();
        }

        public void RefreshHud()
        {
            if (hud == null)
                return;
            bool discovered = State.sawOldPlan || State.foundMissingXref || State.readInterviews;
            bool assembled = State.cadPlaced != null && State.cadPlaced.Length == 3 && State.cadPlaced.All(value => value) && State.cadRampTurned;
            bool resolved = State.courtyardMode == "restored" || State.courtyardMode == "new" || State.courtyardMode == "glass";
            int done = (discovered ? 1 : 0) + (assembled ? 1 : 0) + (resolved ? 1 : 0) + (State.preflightPassed ? 1 : 0) + (State.submitted ? 1 : 0);
            string objective;
            if (!discovered) objective = "找到被删掉的院子：查旧方案、罗敏邮件或居民访谈";
            else if (!assembled) objective = "把台阶 / 树池 / 长椅放回总平面，并转向坡道";
            else if (!resolved) objective = "解决坡道与院墙的冲突，绑定外部参照";
            else if (!State.preflightPassed) objective = "修正坡道长度并完成平台自检";
            else if (!State.submitted) objective = "核对署名与说明，提交投标";
            else objective = "等待评审结果";
            hud.SetObjective("任务 " + done + "/5 · " + objective);
            hud.SetProgress(done, 5);
            hud.SetHint(currentHint);
        }

        private static string CadModuleName(int index)
        {
            return index == 0 ? "台阶" : index == 1 ? "树池" : "长椅";
        }

        private void ShowHintText(string value)
        {
            currentHint = value;
            SetSubtitle(value);
            hud?.SetHint(value);
        }

        public void OpenOldPlan()
        {
            chapter.OpenOldPlan();
            documentPage = 0;
            leftView = SeventhLeftView.OldPlan;
            ShowMonologue("monologue_old");
            audio.PlayMusic("music_discover");
            RenderLeft();
        }        public void NextDocument()
        {
            documentPage = (documentPage + 1) % 4;
            RenderLeft();
        }

        public void OpenInterviews()
        {
            chapter.ReadInterviews();
            leftView = SeventhLeftView.Interviews;
            RenderLeft();
        }

        public void OpenStatement()
        {
            leftView = SeventhLeftView.Statement;
            RenderLeft();
        }

        public void OpenTitleBlock()
        {
            leftView = SeventhLeftView.Title;
            RenderLeft();
        }

        public void SetAdvisor(int index)
        {
            string value = index == 0 ? "zhou" : index == 1 ? "blank" : "firm";
            chapter.SetAdvisor(value);
            RenderLeft();
        }

        public void SetProjectSource(int index)
        {
            string value = index == 0 ? "zhou" : index == 1 ? "team" : "blank";
            chapter.SetProjectSource(value);
            RenderLeft();
        }

        public void ToggleFragment(string id)
        {
            if (id == "B" && !State.sawOldPlan)
            {
                ShowHintText("这段“来源”需要先看 1998 旧图。正在为你打开旧图……");
                OpenOldPlan();
                return;
            }
            if (id == "D" && !State.readInterviews)
            {
                ShowHintText("这段“社区观察”需要先读居民访谈。正在为你打开访谈……");
                OpenInterviews();
                return;
            }
            bool selected = State.statementFragments.Contains(id);
            if (!selected && chapter.StatementCount + storyContent.FragmentLength(id) > 320)
            {
                ShowHintText("加入这段会超过 320 字上限，先取消一段较长的内容。");
                return;
            }
            chapter.ToggleStatementFragment(id);
            RenderLeft();
        }

        public void OpenPlotter()
        {
            leftView = SeventhLeftView.Plotter;
            RenderLeft();
        }

        public void ClearJam()
        {
            audio.PlaySfx("sfx_plotter_reverse");
            ShowHint("plotter_clear");
        }

        public void PrintProof()
        {
            chapter.SetPlotterChecked();
            audio.PlaySfx("sfx_paper_feed");
            RenderLeft();
        }

        public void FixFont()
        {
            chapter.SetFontFixed();
            audio.PlaySfx("sfx_font_fix");
            ShowHint("font_fix");
            RenderLeft();
        }

        public void Reply(string conversationId, int optionIndex)
        {
            if (conversationBusy) return;
            SeventhConversation conversation = conversations.conversations.FirstOrDefault(item => item.id == conversationId);
            if (conversation == null || optionIndex < 0 || optionIndex >= conversation.options.Length) return;
            StartCoroutine(ReplyRoutine(conversation, conversation.options[optionIndex]));
        }

        private IEnumerator ReplyRoutine(SeventhConversation conversation, SeventhOption option)
        {
            conversationBusy = true;
            AddPhoneMessage(conversation.id, "林可", option.text, true);
            RenderPhone();
            foreach (string reply in option.replies)
            {
                yield return new WaitForSeconds(Mathf.Clamp(0.6f + reply.Length * 0.02f, 0.6f, 1.4f));
                AddPhoneMessage(conversation.id, conversation.name, reply, false);
                RenderPhone();
            }
            ApplyConversationEffect(conversation.id, option.effect);
            if (conversation.id == "zhou_first") activeConversation = "zhou_voice";
            if (conversation.id == "luo_first") activeConversation = "luo_call";
            conversationBusy = false;
            chapter.SaveProgress();
            RenderPhone();
        }

        private void ApplyConversationEffect(string conversationId, string effect)
        {
            switch (conversationId)
            {
                case "zhou_first":
                    chapter.ReplyZhou(effect != "ignore");
                    audio.PlaySfx("sfx_msg_zhou");
                    break;
                case "luo_first":
                    chapter.SetPrincipalConflict();
                    chapter.SetLuoStance(effect);
                    audio.PlaySfx("sfx_msg_luo");
                    break;
                case "luo_call":
                    chapter.SetLuoStance(effect);
                    audio.PlayCall("M04-06");
                    break;
                case "zhou_voice":
                    if (effect == "zhou_call") audio.PlayCall("M04-05C");
                    break;
            }
        }

        public void OpenPhoneConversation(string id)
        {
            activeConversation = id;
            phoneView = id.StartsWith("zhou") ? SeventhPhoneView.Zhou : SeventhPhoneView.Luo;
            RenderPhone();
        }

        public void OpenSms()
        {
            phoneView = SeventhPhoneView.Sms;
            RenderPhone();
        }

        public void OpenCalendar()
        {
            phoneView = SeventhPhoneView.Calendar;
            RenderPhone();
        }

        public void PlayZhouVoice()
        {
            activeConversation = "zhou_voice";
            phoneView = SeventhPhoneView.Zhou;
            audio.PlayVoice("m04_05_zhou.wav");
            RenderPhone();
        }

        public void CallZhou()
        {
            audio.PlayCall("M04-05C");
        }

        public void CallLuo()
        {
            audio.PlayCall("M04-06");
        }

        private void AddPhoneMessage(string conversation, string sender, string text, bool mine)
        {
            State.phoneMessages = State.phoneMessages.Concat(new[]
            {
                new SeventhChatMessage { conversation = conversation, sender = sender, text = text, mine = mine }
            }).ToArray();
        }

        private void OnCallEnded(string conversation)
        {
            if (conversation == "M04-05C") chapter.SetZhouCall(true);
            chapter.SaveProgress();
            SetSubtitle(string.Empty);
            RenderPhone();
        }

        public void OpenPlatform()
        {
            rightView = SeventhRightView.Platform;
            audio.PlayMusic("music_preflight");
            RenderRight();
        }

        public void RunPreflight()
        {
            if (State.courtyardMode == "restored" && !State.rampFixed)
            {
                audio.PlaySfx("sfx_preflight_fail");
                ShowHintText("自检未通过：无障碍坡道长度 17.6m，需 18.4m。先在平台页修正坡道。");
                RenderRight();
                return;
            }
            bool passed = chapter.RunPreflight();
            audio.PlaySfx(passed ? "sfx_preflight_pass" : "sfx_preflight_fail");
            if (!passed) ShowHint("hint_preflight");
            else ShowHintText(content.Lines("preflight_pass").Replace("306 字", chapter.StatementCount + " 字"));
            RenderRight();
        }

        public void OpenSubmit()
        {
            if (State.courtyardMode == "restored" && !State.rampFixed)
            {
                RunPreflight();
                return;
            }
            if (!chapter.RunPreflight())
            {
                RunPreflight();
                return;
            }
            submitChecks = new bool[2];
            certificateReady = false;
            rightView = SeventhRightView.Submit;
            RenderRight();
        }

        public void ToggleSubmitCheck(int index)
        {
            if (index < 0 || index > 1) return;
            submitChecks[index] = !submitChecks[index];
            RenderRight();
        }

        public void UseCertificate()
        {
            certificateReady = true;
            RenderRight();
        }

        public void ConfirmSubmit()
        {
            if (!certificateReady || !submitChecks.All(value => value)) return;
            if (!chapter.ConfirmSubmit(true, true))
            {
                if (State.credit == "joint" && State.courtyardMode == "glass") ShowHint("glass_joint");
                else if (State.credit == "joint" && State.courtyardMode == "new") ShowHint("new_joint");
                else ShowHint("credit_mismatch");
                return;
            }
            scene.Submitted();
            rightView = SeventhRightView.Receipt;
            phoneView = SeventhPhoneView.Sms;
            RenderAll();
            endingRoutine = StartCoroutine(PlayEnding());
        }

        public void Withdraw()
        {
            bool emergency = State.withdrawals >= 2;
            if (!chapter.Withdraw(emergency)) return;
            CancelEnding();
            audio.PlaySfx("sfx_withdraw");
            rightView = SeventhRightView.Platform;
            phoneView = SeventhPhoneView.Sms;
            ShowHint("withdraw");
            RenderAll();
        }

        private void CancelEnding()
        {
            if (endingRoutine != null) StopCoroutine(endingRoutine);
            endingRoutine = null;
            endingPanel.SetActive(false);
            audio.StopCall();
            SetSubtitle(string.Empty);
            audio.PlayMusic("music_preflight");
            audio.RestoreRain();
            certificateReady = false;
            submitChecks = new bool[2];
        }

        public void ReviewSubmission()
        {
            if (!State.submitted) return;
            CancelEnding();
            chapter.ReviewSubmission();
            rightView = SeventhRightView.Submit;
            RenderRight();
        }

        private IEnumerator PlayEnding()
        {
            yield return new WaitForSeconds(3.0f);
            string ending = State.ending;
            scene.EndChapter(ending.Substring(ending.Length - 1).ToLowerInvariant());
            rightView = SeventhRightView.MailDetail;
            currentMail = "ending";
            RenderRight();
            yield return new WaitForSeconds(2.0f);
            if (ending == "E04-A") audio.PlayCall("E04-A");
            ShowEndingText(storyContent.Endings.endings.First(item => item.id == ending).luo);
            yield return new WaitForSeconds(ending == "E04-A" ? 20.0f : 4.0f);
            ShowEndingText(storyContent.Endings.endings.First(item => item.id == ending).zhou);
            yield return new WaitForSeconds(3.0f);
            SeventhEndingContent endingContent = storyContent.Endings.endings.First(item => item.id == ending);
            string monologue = endingContent.monologue + (State.courtyardMode == "glass" && !string.IsNullOrEmpty(endingContent.glassExtra) ? "\n" + endingContent.glassExtra : string.Empty);
            ShowEndingText(monologue);
            string voice = ending == "E04-A" ? "e04a_mono.wav" : ending == "E04-B" ? "e04b_mono.wav" : "e04c_mono.wav";
            audio.PlayVoice(voice);
            yield return new WaitForSeconds(5.0f);
            ShowEndingCard();
            endingRoutine = null;
        }

        private void ShowEndingCard()
        {
            SeventhEndingContent ending = storyContent.Endings.endings.First(item => item.id == State.ending);
            endingText.text = ending.title + "\n\n" + ending.card + "\n\n" + storyContent.Endings.back;
            endingPanel.SetActive(true);
        }

        private void ShowEndingText(string value)
        {
            endingPanel.SetActive(true);
            endingText.text = value;
        }

        private void ShowMonologue(string id)
        {
            currentHint = content.Lines(id);
            SetSubtitle(currentHint);
        }

        private void SetSubtitle(string value)
        {
            if (subtitle != null) subtitle.text = value;
            hud?.SetHint(value);
        }

        private void ShowHint(string id)
        {
            currentHint = content.Lines(id);
            SetSubtitle(currentHint);
        }
    }
}
