using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shiguang.Ch03
{
    public sealed partial class FridayFlowController
    {
        private void BuildScreens()
        {
            Canvas centerCanvas = centerContent.canvas;
            Canvas leftCanvas = leftContent.canvas;
            Canvas rightCanvas = rightContent.canvas;
            foreach (Canvas canvas in new[] { centerCanvas, leftCanvas, rightCanvas })
            {
                if (canvas.GetComponent<CanvasGroup>() == null)
                    canvas.gameObject.AddComponent<CanvasGroup>();
            }
            Vector2 centerSize = centerCanvas.GetComponent<RectTransform>().sizeDelta;
            Vector2 sideSize = leftCanvas.GetComponent<RectTransform>().sizeDelta;
            centerContent.gameObject.SetActive(false);
            leftContent.gameObject.SetActive(false);
            rightContent.gameObject.SetActive(false);

            RectTransform centerTabs = ui.Panel(centerCanvas.transform, "App Tabs", Vector2.zero, centerSize);
            for (int index = 0; index < content.centerTabs.Length; index++)
                ui.Text(centerTabs, content.centerTabs[index], new Vector2(-480.0f + index * 150.0f, 496.0f), new Vector2(140.0f, 52.0f), 24.0f, "565C6E", sans, TextAlignmentOptions.Center);
            RectTransform leftTabs = ui.Panel(leftCanvas.transform, "Forum Tabs", Vector2.zero, sideSize);
            for (int index = 0; index < content.leftTabs.Length; index++)
                ui.Text(leftTabs, content.leftTabs[index], new Vector2(-350.0f + index * 160.0f, 372.0f), new Vector2(150.0f, 48.0f), 20.0f, "565C6E", sans, TextAlignmentOptions.Center);
            RectTransform rightTabs = ui.Panel(rightCanvas.transform, "Workbench Tabs", Vector2.zero, sideSize);
            for (int index = 0; index < content.rightTabs.Length; index++)
                ui.Text(rightTabs, content.rightTabs[index], new Vector2(-350.0f + index * 190.0f, 372.0f), new Vector2(180.0f, 48.0f), 19.0f, "565C6E", sans, TextAlignmentOptions.Center);

            centerPage = ui.Panel(centerCanvas.transform, "Dida Page", Vector2.zero, centerSize);
            leftPage = ui.Panel(leftCanvas.transform, "Forum Page", Vector2.zero, sideSize);
            rightPage = ui.Panel(rightCanvas.transform, "Workbench Page", Vector2.zero, sideSize);
            centerBody = ui.Panel(centerPage, "Conversation", Vector2.zero, centerSize);
            RectTransform subtitlePanel = ui.Panel(centerPage, "Monologue", new Vector2(0.0f, -385.0f), new Vector2(1500.0f, 110.0f), "E7E1FC");
            subtitleGroup = subtitlePanel.gameObject.AddComponent<CanvasGroup>();
            subtitleGroup.alpha = 0.0f;
            subtitle = ui.Text(subtitlePanel, string.Empty, Vector2.zero, new Vector2(1420.0f, 90.0f), 30.0f, "5F4FC7", serif, TextAlignmentOptions.Center);

            if (deskClock != null)
            {
                Transform clockPanel = deskClock.transform.parent;
                if (clockPanel.GetComponent<FridayButton>() == null)
                {
                    RectTransform rect = clockPanel.GetComponent<RectTransform>();
                    BoxCollider collider = clockPanel.gameObject.AddComponent<BoxCollider>();
                    collider.size = new Vector3(rect.sizeDelta.x, rect.sizeDelta.y, 3.0f);
                    FridayButton button = clockPanel.gameObject.AddComponent<FridayButton>();
                    button.Configure(FastForward, clockPanel.GetComponent<Image>(), deskClock,
                        FridayUI.Color("1C1E24"), FridayUI.Color("1C1E24"), FridayUI.Color("E7E1FC"));
                }
            }
            if (endingPanel != null)
                endingPanel.gameObject.SetActive(false);
        }

        private void RenderAll()
        {
            RenderCenter();
            RenderForum();
            RenderRight();
        }

        private void RenderCenter()
        {
            if (centerBody == null)
                return;
            Clear(centerBody);
            for (int index = 0; index < content.conversations.Length; index++)
            {
                FridayConversationContent conversation = content.conversations[index];
                string id = conversation.id;
                FridayButton button = ui.Button(centerBody, conversation.name,
                    new Vector2(-770.0f, 345.0f - index * 108.0f), new Vector2(350.0f, 94.0f),
                    () => OpenConversation(id), id == currentConversation ? "5F4FC7" : "565C6E", 24.0f, id == currentConversation);
                button.SetInteractable(true);
            }
            ui.Text(centerBody, content.ConversationName(currentConversation), new Vector2(-20.0f, 445.0f), new Vector2(1080.0f, 64.0f), 30.0f, "1E2230", sans, TextAlignmentOptions.Center);
            ui.Button(centerBody, content.groupFile, new Vector2(785.0f, 270.0f), new Vector2(310.0f, 130.0f), OpenDraftFile, "5F4FC7", 21.0f);
            int goalIndex = !State.fileOpened ? 0 : !State.slotA ? 1 : !chapter.AllSlots ? 2 : !State.published ? 3 : 4;
            ui.Text(centerBody, content.goal, new Vector2(785.0f, 90.0f), new Vector2(300.0f, 50.0f), 24.0f, "5F4FC7", sans, TextAlignmentOptions.Center);
            ui.Text(centerBody, content.goals[goalIndex], new Vector2(785.0f, -50.0f), new Vector2(300.0f, 190.0f), 22.0f, "565C6E", sans, TextAlignmentOptions.Top);

            chatScroll = ui.Scroll(centerBody, "Messages", new Vector2(-20.0f, 50.0f), new Vector2(1100.0f, 680.0f));
            List<FridayChatMessage> messages = State.messages.Where(message => message.conversation == currentConversation).ToList();
            foreach (FridayChatMessage message in messages)
                AddChatBubble(message);
            RenderDialogueOptions();
            if (chapter.CanClose)
                ui.Button(centerBody, content.close, new Vector2(775.0f, -440.0f), new Vector2(320.0f, 76.0f), CloseComputer, "8E7CF0", 24.0f, true);
            chatScroll.ScrollToBottom();
        }

        private void AddChatBubble(FridayChatMessage message)
        {
            bool system = message.sender == "系统";
            int lines = Mathf.Max(1, Mathf.CeilToInt((message.text?.Length ?? 0) / 42.0f));
            if (!string.IsNullOrEmpty(message.voice))
                lines++;
            float height = 56.0f + lines * 34.0f;
            RectTransform item = chatScroll.AddItem("Message", height);
            if (system)
            {
                ui.Text(item, message.text, Vector2.zero, new Vector2(1020.0f, height - 12.0f), 21.0f, "8B90A0", sans, TextAlignmentOptions.Center);
                return;
            }
            float width = 1000.0f;
            float x = message.mine ? 35.0f : -35.0f;
            RectTransform bubble = ui.Panel(item, "Bubble", new Vector2(x, 0.0f), new Vector2(width, height - 10.0f), message.mine ? "8E7CF0" : "FFFFFF");
            string color = message.mine ? "FFFFFF" : "1E2230";
            if (!message.mine)
                ui.Text(bubble, message.sender, new Vector2(-430.0f, height * 0.5f - 28.0f), new Vector2(130.0f, 30.0f), 18.0f, "8B90A0", sans, TextAlignmentOptions.Left);
            string value = string.IsNullOrEmpty(message.voice) ? message.text : message.voice + "\n" + message.text;
            ui.Text(bubble, value, new Vector2(0.0f, string.IsNullOrEmpty(message.voice) ? 0.0f : -12.0f), new Vector2(920.0f, height - 24.0f), 23.0f, color, sans,
                message.mine ? TextAlignmentOptions.Right : TextAlignmentOptions.Left);
        }

        private void RenderDialogueOptions()
        {
            string dialogueId = GetDialogueId(currentConversation);
            FridayDialogue dialogue = content.Dialogue(dialogueId);
            if (dialogue == null)
                return;
            ui.Text(centerBody, content.chooseReply, new Vector2(-20.0f, -330.0f), new Vector2(1080.0f, 34.0f), 20.0f, "8B90A0", sans, TextAlignmentOptions.Center);
            bool vertical = dialogueId.EndsWith("r2");
            for (int index = 0; index < dialogue.options.Length; index++)
            {
                int optionIndex = index;
                FridayDialogueOption option = dialogue.options[index];
                Vector2 position = vertical ? new Vector2(-20.0f, -382.0f - index * 58.0f) : new Vector2(-390.0f + index * 370.0f, -425.0f);
                Vector2 size = vertical ? new Vector2(1100.0f, 54.0f) : new Vector2(350.0f, 132.0f);
                string tag = option.tag;
                bool showTag = !string.IsNullOrEmpty(tag) && ((currentConversation == "ma" && State.readStandup) || (currentConversation == "wang" && State.readITDoc));
                string label = option.text + (showTag ? "\n" + tag : string.Empty);
                FridayButton button = ui.Button(centerBody, label, position, size, () => ChooseDialogue(currentConversation, optionIndex), "5F4FC7", vertical ? 19.0f : 20.0f);
                bool triedInRoundOne = dialogueId.EndsWith("r1") && IsTried(currentConversation, index);
                button.SetInteractable(!dialogueBusy && !triedInRoundOne);
            }
        }

        private void RenderForum()
        {
            if (leftPage == null)
                return;
            Clear(leftPage);
            forumScroll = null;
            lastFloor = null;
            forumHint = ui.Text(leftPage, string.Empty, new Vector2(0.0f, -374.0f), new Vector2(1200.0f, 40.0f), 19.0f, "5F4FC7", sans, TextAlignmentOptions.Center);
            switch (forumMode)
            {
                case ForumMode.Post: RenderPost(); break;
                case ForumMode.Home: RenderHome(); break;
                case ForumMode.HomePost: RenderHomePost(); break;
                case ForumMode.Reply: RenderReply(); break;
                default: RenderSearch(); break;
            }
        }

        private void RenderSearch()
        {
            ui.Text(leftPage, content.searchPlaceholder, new Vector2(-390.0f, 290.0f), new Vector2(500.0f, 58.0f), 24.0f, "8B90A0");
            for (int index = 0; index < content.keywords.Length; index++)
            {
                int keywordIndex = index;
                bool selected = content.keywords[index] == currentKeyword;
                ui.Button(leftPage, content.keywords[index], new Vector2(-430.0f + index * 285.0f, 235.0f), new Vector2(260.0f, 62.0f),
                    () => Search(keywordIndex), "8E7CF0", 22.0f, selected);
            }
            forumScroll = ui.Scroll(leftPage, "Search Results", new Vector2(0.0f, -82.0f), new Vector2(1340.0f, 540.0f));
            if (string.IsNullOrEmpty(currentKeyword))
                return;
            List<FridayPostContent> results = content.Search(currentKeyword).ToList();
            if (results.Count == 0)
            {
                ui.Text(forumScroll.AddItem("Empty", 100.0f), content.emptySearch, Vector2.zero, new Vector2(1200.0f, 80.0f), 22.0f, "8B90A0", sans, TextAlignmentOptions.Center);
                return;
            }
            foreach (FridayPostContent post in results)
            {
                string id = post.id;
                RectTransform item = forumScroll.AddItem(post.title, 104.0f);
                ui.Button(item, string.Empty, Vector2.zero, new Vector2(1320.0f, 100.0f), () => OpenPost(id), "8E7CF0", 20.0f);
                ui.Text(item, post.title, new Vector2(-55.0f, 20.0f), new Vector2(1190.0f, 44.0f), 25.0f, "1E2230", serif);
                ui.Text(item, post.meta, new Vector2(-55.0f, -24.0f), new Vector2(1190.0f, 34.0f), 18.0f, "8B90A0", mono);
            }
        }

        private void RenderPost()
        {
            FridayPostContent post = content.Post(currentPostId);
            if (post == null)
            {
                forumMode = ForumMode.Search;
                RenderSearch();
                return;
            }
            ui.Button(leftPage, content.searchPlaceholder, new Vector2(-530.0f, 280.0f), new Vector2(270.0f, 58.0f), GoToForum, "5F4FC7", 20.0f);
            ui.Text(leftPage, post.title, new Vector2(85.0f, 280.0f), new Vector2(1050.0f, 58.0f), 28.0f, "1E2230", serif, TextAlignmentOptions.Center);
            ui.Text(leftPage, post.meta, new Vector2(85.0f, 225.0f), new Vector2(1050.0f, 36.0f), 18.0f, "8B90A0", mono, TextAlignmentOptions.Center);
            forumScroll = ui.Scroll(leftPage, "Post Floors", new Vector2(0.0f, -70.0f), new Vector2(1340.0f, 550.0f));
            for (int index = 0; index < post.floors.Length; index++)
            {
                FridayFloorContent floor = post.floors[index];
                int lines = Mathf.Max(1, Mathf.CeilToInt(floor.text.Length / 46.0f));
                float height = Mathf.Max(106.0f, 78.0f + lines * 30.0f);
                RectTransform item = forumScroll.AddItem((index + 1) + "L", height);
                if (floor.unsuitable)
                    ui.Button(item, string.Empty, Vector2.zero, new Vector2(1320.0f, height - 4.0f), () => ShowForumHint(content.unsuitable), "8B90A0", 20.0f);
                else
                    ui.Panel(item, "Floor", Vector2.zero, new Vector2(1320.0f, height - 4.0f), floor.choice > 0 ? "FFFFFF" : "F2EFE8");
                ui.Text(item, (index + 1) + "L", new Vector2(-610.0f, height * 0.5f - 26.0f), new Vector2(60.0f, 34.0f), 18.0f, "8B90A0", mono, TextAlignmentOptions.Center);
                if (floor.laoHome)
                    ui.Button(item, content.laoName, new Vector2(-495.0f, height * 0.5f - 26.0f), new Vector2(130.0f, 38.0f), OpenLaoZhouHome, "5F4FC7", 18.0f);
                else
                    ui.Text(item, floor.author, new Vector2(-180.0f, height * 0.5f - 26.0f), new Vector2(820.0f, 36.0f), 19.0f, "565C6E");
                ui.Text(item, floor.text, new Vector2(-55.0f, -12.0f), new Vector2(floor.choice > 0 ? 960.0f : 1160.0f, height - 62.0f), 21.0f, floor.unsuitable ? "565C6E" : "1E2230");
                if (floor.choice > 0)
                {
                    int choice = floor.choice;
                    ui.Button(item, content.copyDraft, new Vector2(510.0f, -10.0f), new Vector2(235.0f, 56.0f),
                        () => CopyDraft(choice, item), "5F4FC7", 19.0f);
                }
                if (post.id == "anonymous" && index == 3)
                {
                    lastFloor = item;
                    ui.Button(item, State.saved ? content.saved : content.save, new Vector2(540.0f, height * 0.5f - 28.0f), new Vector2(160.0f, 44.0f),
                        SaveAnonymousPost, "3FA97A", 18.0f, State.saved);
                }
            }
            if (post.id == "anonymous" && State.replied)
            {
                string author = State.replyReal ? content.replyRealAuthors[0] : content.replyRealAuthors[1];
                string reply = BuildReplyPreview();
                RectTransform item = forumScroll.AddItem("5L", 120.0f);
                ui.Panel(item, "Floor", Vector2.zero, new Vector2(1320.0f, 116.0f), "E7E1FC");
                ui.Text(item, "5L", new Vector2(-610.0f, 32.0f), new Vector2(60.0f, 34.0f), 18.0f, "8B90A0", mono, TextAlignmentOptions.Center);
                ui.Text(item, author, new Vector2(-180.0f, 32.0f), new Vector2(820.0f, 36.0f), 19.0f, "565C6E");
                ui.Text(item, reply, new Vector2(-40.0f, -20.0f), new Vector2(1180.0f, 60.0f), 21.0f, "1E2230");
            }
            if (!string.IsNullOrEmpty(post.fold))
                ui.Text(forumScroll.AddItem("Fold", 62.0f), post.fold, Vector2.zero, new Vector2(1200.0f, 54.0f), 19.0f, "8B90A0", sans, TextAlignmentOptions.Center);
            if (post.id == "anonymous")
            {
                RectTransform actions = forumScroll.AddItem("Reply", 76.0f);
                ui.Button(actions, content.reply, Vector2.zero, new Vector2(240.0f, 56.0f), ReplyAnonymousPost, "5F4FC7", 20.0f);
                forumScroll.Locked = State.recognized;
            }
            if (post.readFlag != "anonymous")
                lastFloor = forumScroll.Items[Mathf.Min(post.floors.Length - 1, forumScroll.Items.Count - 1)];
        }

        private void RenderHome()
        {
            ui.Button(leftPage, content.searchPlaceholder, new Vector2(-530.0f, 280.0f), new Vector2(270.0f, 58.0f), GoToForum, "5F4FC7", 20.0f);
            ui.Text(leftPage, content.laoName, new Vector2(-430.0f, 270.0f), new Vector2(200.0f, 64.0f), 34.0f, "1E2230", serif, TextAlignmentOptions.Center);
            ui.Text(leftPage, content.homeDepartment + " · " + content.homeYears, new Vector2(-40.0f, 280.0f), new Vector2(500.0f, 44.0f), 22.0f, "565C6E", sans, TextAlignmentOptions.Center);
            ui.Text(leftPage, content.homeStats, new Vector2(-40.0f, 232.0f), new Vector2(500.0f, 36.0f), 19.0f, "8B90A0", mono, TextAlignmentOptions.Center);
            ui.Text(leftPage, content.homeSignature, new Vector2(450.0f, 270.0f), new Vector2(360.0f, 60.0f), 26.0f, "565C6E", serif, TextAlignmentOptions.Center);
            forumScroll = ui.Scroll(leftPage, "Lao Zhou Posts", new Vector2(0.0f, -82.0f), new Vector2(1340.0f, 540.0f));
            for (int index = 0; index < content.homePosts.Length; index++)
            {
                int postIndex = index;
                FridayHomePostContent post = content.homePosts[index];
                RectTransform item = forumScroll.AddItem(post.title, 84.0f);
                ui.Button(item, string.Empty, Vector2.zero, new Vector2(1320.0f, 80.0f), () => OpenHomePost(postIndex), "8E7CF0", 20.0f);
                ui.Text(item, post.title, new Vector2(-155.0f, 0.0f), new Vector2(910.0f, 62.0f), 23.0f, "1E2230", serif);
                ui.Text(item, post.meta, new Vector2(455.0f, 0.0f), new Vector2(300.0f, 60.0f), 17.0f, "8B90A0", mono, TextAlignmentOptions.Right);
            }
        }

        private void RenderHomePost()
        {
            if (currentHomePost < 0 || currentHomePost >= content.homePosts.Length)
                return;
            FridayHomePostContent post = content.homePosts[currentHomePost];
            ui.Button(leftPage, content.laoName, new Vector2(-550.0f, 280.0f), new Vector2(220.0f, 58.0f), OpenLaoZhouHome, "5F4FC7", 20.0f);
            ui.Text(leftPage, post.title, new Vector2(100.0f, 280.0f), new Vector2(1000.0f, 62.0f), 28.0f, "1E2230", serif, TextAlignmentOptions.Center);
            ui.Text(leftPage, post.meta, new Vector2(100.0f, 225.0f), new Vector2(1000.0f, 36.0f), 18.0f, "8B90A0", mono, TextAlignmentOptions.Center);
            forumScroll = ui.Scroll(leftPage, "Lao Zhou Post", new Vector2(0.0f, -65.0f), new Vector2(1280.0f, 540.0f));
            foreach (string line in post.lines)
                ui.Text(forumScroll.AddItem("Paragraph", 110.0f), line, Vector2.zero, new Vector2(1160.0f, 90.0f), 25.0f, "1E2230", serif);
        }

        private void RenderReply()
        {
            ui.Button(leftPage, content.reply, new Vector2(-550.0f, 280.0f), new Vector2(220.0f, 58.0f), ReadAnonymousPost, "5F4FC7", 20.0f);
            string[][] groups = { content.replyNames, content.replySentences, content.replyEndings };
            for (int slot = 0; slot < 3; slot++)
            {
                int partSlot = slot;
                for (int choice = 0; choice < 3; choice++)
                {
                    int partChoice = choice + 1;
                    bool selected = State.replyParts[slot] == partChoice;
                    ui.Button(leftPage, groups[slot][choice], new Vector2(-430.0f + choice * 430.0f, 220.0f - slot * 120.0f), new Vector2(400.0f, 86.0f),
                        () => SelectReplyPart(partSlot, partChoice), "8E7CF0", slot == 0 && choice == 2 ? 18.0f : 21.0f, selected);
                }
            }
            ui.Text(leftPage, BuildReplyPreview(), new Vector2(0.0f, -175.0f), new Vector2(1260.0f, 100.0f), 27.0f, "1E2230", serif, TextAlignmentOptions.Center);
            bool complete = State.replyParts.All(value => value > 0);
            FridayButton real = ui.Button(leftPage, content.replyReal, new Vector2(-240.0f, -290.0f), new Vector2(360.0f, 68.0f), () => SendReply(true), "8E7CF0", 22.0f, true);
            FridayButton anonymous = ui.Button(leftPage, content.replyAnonymous, new Vector2(240.0f, -290.0f), new Vector2(360.0f, 68.0f), () => SendReply(false), "5F4FC7", 22.0f);
            real.SetInteractable(complete);
            anonymous.SetInteractable(complete);
        }

        private string BuildReplyPreview()
        {
            string[] parts = new string[3];
            string[][] groups = { content.replyNames, content.replySentences, content.replyEndings };
            for (int index = 0; index < 3; index++)
                parts[index] = State.replyParts[index] > 0 ? groups[index][State.replyParts[index] - 1] : "＿＿＿＿";
            return parts[0] + "，" + parts[1] + "。" + parts[2] + "。";
        }

        private void RenderRight()
        {
            if (rightPage == null)
                return;
            Clear(rightPage);
            modal = null;
            if (rightSchedule)
            {
                RenderSchedule();
                return;
            }
            ui.Text(rightPage, content.draftCrumb, new Vector2(0.0f, 300.0f), new Vector2(1240.0f, 36.0f), 18.0f, "8B90A0", sans, TextAlignmentOptions.Center);
            ui.Text(rightPage, content.draftTitle, new Vector2(-40.0f, 272.0f), new Vector2(1100.0f, 54.0f), 30.0f, "1E2230", serif, TextAlignmentOptions.Center);
            ui.Text(rightPage, content.draftStatus, new Vector2(580.0f, 272.0f), new Vector2(120.0f, 44.0f), 19.0f, "565C6E", sans, TextAlignmentOptions.Center);

            slotACard = ui.Panel(rightPage, "Slot A", new Vector2(0.0f, 142.0f), new Vector2(1280.0f, 164.0f), State.slotA ? "FFFFFF" : "E9E4D9");
            ui.Text(slotACard, content.slotATitle, new Vector2(-480.0f, 52.0f), new Vector2(240.0f, 38.0f), 22.0f, "1E2230");
            ui.Text(slotACard, State.slotA ? content.filledSlot : content.emptySlot, new Vector2(480.0f, 52.0f), new Vector2(220.0f, 38.0f), 19.0f, State.slotA ? "3FA97A" : "8B90A0", sans, TextAlignmentOptions.Right);
            string body = State.slotA ? content.bodyPrefix + content.candidates[State.choiceA - 1] : content.needText;
            ui.Text(slotACard, body, new Vector2(-55.0f, -15.0f), new Vector2(970.0f, 82.0f), 20.0f, State.slotA ? "1E2230" : "8B90A0");
            FridayButton draft = ui.Button(slotACard, State.slotA ? content.change : content.findTemplate, new Vector2(490.0f, -24.0f), new Vector2(250.0f, 62.0f),
                State.slotA ? (Action)ChangeDraft : GoToForum, "5F4FC7", 19.0f);
            draft.SetInteractable(!State.published);

            RectTransform slotB = ui.Panel(rightPage, "Slot B", new Vector2(0.0f, -56.0f), new Vector2(1280.0f, 178.0f), State.slotB ? "DFF2E9" : "FFFFFF");
            ui.Text(slotB, content.slotBTitle, new Vector2(-480.0f, 58.0f), new Vector2(240.0f, 38.0f), 22.0f, "1E2230");
            ui.Text(slotB, content.zhouSignRow + "　" + (State.zhouSigned ? content.signed : content.pending), new Vector2(-100.0f, 12.0f), new Vector2(780.0f, 42.0f), 21.0f, State.zhouSigned ? "3FA97A" : "565C6E");
            ui.Text(slotB, content.maSignRow + "　" + (State.maSigned ? content.signed : content.pending), new Vector2(-100.0f, -42.0f), new Vector2(780.0f, 42.0f), 21.0f, State.maSigned ? "3FA97A" : "565C6E");
            FridayButton sign = ui.Button(slotB, content.sign, new Vector2(480.0f, -15.0f), new Vector2(250.0f, 66.0f), InitiateSign, "5F4FC7", 20.0f);
            sign.SetInteractable(!State.slotB);

            RectTransform slotC = ui.Panel(rightPage, "Slot C", new Vector2(0.0f, -248.0f), new Vector2(1280.0f, 144.0f), State.slotC ? "DFF2E9" : "FBE9D8");
            ui.Text(slotC, content.slotCTitle, new Vector2(-480.0f, 40.0f), new Vector2(240.0f, 38.0f), 22.0f, "1E2230");
            ui.Text(slotC, State.slotC ? content.available : content.occupied, new Vector2(-80.0f, -18.0f), new Vector2(650.0f, 56.0f), 25.0f, State.slotC ? "3FA97A" : "E0863C", mono, TextAlignmentOptions.Center);
            ui.Button(slotC, content.schedule, new Vector2(480.0f, -10.0f), new Vector2(250.0f, 62.0f), OpenSchedule, State.slotC ? "3FA97A" : "E0863C", 20.0f);

            string status = State.published
                ? (State.ontime ? content.published : content.publishedLate).Replace("{time}", chapter.PublishedAt)
                : chapter.AllSlots ? content.slotsComplete : content.slotsIncomplete;
            hint = ui.Text(rightPage, status, new Vector2(-120.0f, -338.0f), new Vector2(980.0f, 48.0f), 19.0f, chapter.AllSlots ? "3FA97A" : "565C6E", sans, TextAlignmentOptions.Center);
            FridayButton preview = ui.Button(rightPage, content.preview, new Vector2(-250.0f, -376.0f), new Vector2(250.0f, 56.0f), Preview, "5F4FC7", 20.0f);
            FridayButton publish = ui.Button(rightPage, content.publish, new Vector2(250.0f, -376.0f), new Vector2(250.0f, 56.0f), PublishClick, "8E7CF0", 20.0f, true);
            preview.SetInteractable(chapter.AllSlots && !State.published);
            publish.SetInteractable(chapter.AllSlots && !State.published);
        }

        private void RenderSchedule()
        {
            ui.Button(rightPage, content.rightTabs[1], new Vector2(-520.0f, 280.0f), new Vector2(260.0f, 58.0f), () => { rightSchedule = false; RenderRight(); }, "5F4FC7", 20.0f);
            ui.Text(rightPage, content.scheduleCrumb, new Vector2(120.0f, 300.0f), new Vector2(900.0f, 36.0f), 18.0f, "8B90A0", sans, TextAlignmentOptions.Center);
            ui.Text(rightPage, content.scheduleDate, new Vector2(120.0f, 240.0f), new Vector2(900.0f, 50.0f), 28.0f, "1E2230", serif, TextAlignmentOptions.Center);
            ui.Text(rightPage, content.scheduleLegend, new Vector2(0.0f, 205.0f), new Vector2(1100.0f, 38.0f), 19.0f, "565C6E", sans, TextAlignmentOptions.Center);
            for (int index = 0; index < content.scheduleTicks.Length; index++)
            {
                float x = -600.0f + index * 300.0f;
                ui.Panel(rightPage, "Tick", new Vector2(x, 65.0f), new Vector2(3.0f, 46.0f), "B7AF9F");
                ui.Text(rightPage, content.scheduleTicks[index], new Vector2(x, 25.0f), new Vector2(150.0f, 40.0f), 19.0f, "8B90A0", mono, TextAlignmentOptions.Center);
            }
            ui.Panel(rightPage, "Timeline", new Vector2(0.0f, 65.0f), new Vector2(1200.0f, 3.0f), "B7AF9F");
            if (State.slotC)
                ui.Text(rightPage, content.scheduleFree, new Vector2(150.0f, 125.0f), new Vector2(270.0f, 150.0f), 23.0f, "3FA97A", sans, TextAlignmentOptions.Center);
            string block = content.scheduleBlockTitle + "\n" + content.scheduleBlockOwner + "\n" + (State.slotC ? content.scheduleBlockMoved : content.scheduleBlockConflict);
            ui.Button(rightPage, block, new Vector2(State.slotC ? 450.0f : 150.0f, 125.0f), new Vector2(280.0f, 160.0f), OpenWangChat, "E0863C", 20.0f);
            hint = ui.Text(rightPage, content.scheduleHint, new Vector2(0.0f, -180.0f), new Vector2(1200.0f, 80.0f), 21.0f, "565C6E", sans, TextAlignmentOptions.Center);
        }

        private void ShowPreviewModal()
        {
            CloseModal();
            modal = CreateModal("Notice Preview").gameObject;
            ui.Text(modal.transform, content.draftTitle, new Vector2(0.0f, 220.0f), new Vector2(1220.0f, 66.0f), 32.0f, "1E2230", serif, TextAlignmentOptions.Center);
            ui.Text(modal.transform, content.bodyPrefix + content.candidates[State.choiceA - 1], new Vector2(0.0f, 70.0f), new Vector2(1120.0f, 180.0f), 25.0f, "1E2230", serif, TextAlignmentOptions.Center);
            ui.Text(modal.transform, content.previewSignatures + "\n" + content.previewEffective + "\n" + content.publisher,
                new Vector2(0.0f, -105.0f), new Vector2(1100.0f, 140.0f), 22.0f, "565C6E", sans, TextAlignmentOptions.Center);
            ui.Button(modal.transform, content.cancel, new Vector2(-230.0f, -290.0f), new Vector2(330.0f, 70.0f), CancelPublish, "8B90A0", 22.0f);
            ui.Button(modal.transform, content.publish, new Vector2(230.0f, -290.0f), new Vector2(330.0f, 70.0f), PublishClick, "8E7CF0", 22.0f, true);
        }

        private void ShowPublishModal()
        {
            CloseModal();
            modal = CreateModal("Publish Confirmation").gameObject;
            ui.Text(modal.transform, content.confirmTitle, new Vector2(0.0f, 130.0f), new Vector2(1000.0f, 90.0f), 36.0f, "1E2230", serif, TextAlignmentOptions.Center);
            ui.Text(modal.transform, content.confirmBody, new Vector2(0.0f, 10.0f), new Vector2(1120.0f, 100.0f), 25.0f, "565C6E", sans, TextAlignmentOptions.Center);
            ui.Button(modal.transform, content.cancel, new Vector2(-240.0f, -190.0f), new Vector2(350.0f, 76.0f), CancelPublish, "8B90A0", 22.0f);
            ui.Button(modal.transform, content.confirmPublish, new Vector2(240.0f, -190.0f), new Vector2(350.0f, 76.0f), ConfirmPublish, "8E7CF0", 22.0f, true);
        }

        private RectTransform CreateModal(string name)
        {
            RectTransform rect = ui.Panel(rightPage, name, Vector2.zero, new Vector2(1440.0f, 810.0f), "F2EFE8");
            rect.localPosition = new Vector3(0.0f, 0.0f, -3.0f);
            BoxCollider collider = rect.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(1440.0f, 810.0f, 1.0f);
            collider.center = new Vector3(0.0f, 0.0f, 2.0f);
            FridayButton blocker = rect.gameObject.AddComponent<FridayButton>();
            blocker.Configure(null, rect.GetComponent<Image>(), null,
                FridayUI.Color("F2EFE8"), FridayUI.Color("F2EFE8"), FridayUI.Color("565C6E"));
            return rect;
        }

        private void CloseModal()
        {
            if (modal == null)
                return;
            modal.SetActive(false);
            Destroy(modal);
            modal = null;
        }

        private RectTransform CreateFlyingCard(string value, RectTransform source)
        {
            RectTransform card = ui.Panel(leftPage, "Draft Card", Vector2.zero, new Vector2(600.0f, 120.0f), "E7E1FC");
            if (source != null)
            {
                card.position = source.position;
                card.rotation = source.rotation;
            }
            ui.Text(card, value, Vector2.zero, new Vector2(560.0f, 100.0f), 20.0f, "5F4FC7", sans, TextAlignmentOptions.Center);
            return card;
        }

        private static void Clear(Transform root)
        {
            for (int index = root.childCount - 1; index >= 0; index--)
            {
                GameObject child = root.GetChild(index).gameObject;
                child.SetActive(false);
                Destroy(child);
            }
        }
    }
}
