using System;
using System.Collections.Generic;
using System.Linq;
using Shiguang.Ch03;
using Shiguang.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shiguang.Ch04
{
    public sealed partial class SeventhFlowController
    {
        [SerializeField] private Texture2D planTexture;
        [SerializeField] private Texture2D photoTexture;
        [SerializeField] private Texture2D interviewTexture;
        private FridayUI ui;
        private RectTransform leftPage;
        private RectTransform rightPage;
        private RectTransform phonePage;
        private static Sprite roundedSprite;

        public static void ConfigureHandset(Transform handset)
        {
            if (handset == null || handset.name != "Grab_Phone") return;
            if (handset.GetComponent<GrabbableObject>() == null)
                handset.gameObject.AddComponent<GrabbableObject>();
            if (handset.GetComponent<Collider>() != null) return;
            // Use local bounds. A world-aligned box on the rotated model would
            // intercept rays before they reach the buttons on the screen.
            MeshFilter mesh = handset.GetComponent<MeshFilter>();
            BoxCollider box = handset.gameObject.AddComponent<BoxCollider>();
            if (mesh != null && mesh.sharedMesh != null)
            {
                box.center = mesh.sharedMesh.bounds.center;
                box.size = mesh.sharedMesh.bounds.size;
            }
            else box.size = new Vector3(0.068f, 0.008f, 0.15f);
        }

        private void BuildScreens()
        {
            ConfigureHandset(phoneContent.canvas.transform.parent);
            ui = new FridayUI(sans, serif, mono);
            leftPage = RoundPanel(leftContent.canvas.transform, "CH04 Left Page", Vector2.zero, new Vector2(1920, 1080), "0D1218");
            rightPage = RoundPanel(rightContent.canvas.transform, "CH04 Right Page", Vector2.zero, new Vector2(1920, 1080), "0D1218");
            phonePage = RoundPanel(phoneContent.canvas.transform, "CH04 Phone Page", Vector2.zero, new Vector2(1080, 2400), "0D1218");
            // The two monitors are angled inward and their inner bezels can occlude
            // the far edges of the opposite screen.  Keep the actual UI inside a
            // safe area instead of drawing to the 1920 px edge.
            leftPage.localScale = Vector3.one * 0.90f;
            rightPage.localScale = Vector3.one * 0.90f;
            phonePage.localScale = Vector3.one * 0.94f;
            leftContent.gameObject.SetActive(false);
            rightContent.gameObject.SetActive(false);
            phoneContent.gameObject.SetActive(false);
            BuildEndingButtons();
        }

        private void BuildEndingButtons()
        {
            if (endingPanel == null)
                return;
            endingPanel.SetActive(true);
            StyledButton(endingPanel.transform, "重新查看方案", new Vector2(-330, -430), new Vector2(560, 90), ReviewSubmission, "1B232D", "E8E6E1", 30, false, "26313D");
            StyledButton(endingPanel.transform, "返回章节选择", new Vector2(330, -430), new Vector2(560, 90), chapter.ReturnToShell, "5B7C99", "FFFFFF", 30, true);
            endingPanel.SetActive(false);
        }

        private void RenderAll()
        {
            RenderLeft();
            RenderRight();
            RenderPhone();
            RefreshHud();
        }

        private void RenderLeft()
        {
            if (leftPage == null) return;
            Clear(leftPage);
            switch (leftView)
            {
                case SeventhLeftView.Versions: RenderVersions(); break;
                case SeventhLeftView.Compare: RenderCompare(); break;
                case SeventhLeftView.Conflict: RenderConflict(); break;
                case SeventhLeftView.OldPlan: RenderOldPlan(); break;
                case SeventhLeftView.Interviews: RenderInterviews(); break;
                case SeventhLeftView.Statement: RenderStatement(); break;
                case SeventhLeftView.Title: RenderTitleBlock(); break;
                case SeventhLeftView.Plotter: RenderPlotter(); break;
                default: RenderCad(); break;
            }
            RefreshHud();
        }

        private void RenderCad()
        {
            Card(leftPage, "TopBar", new Vector2(0, 470), new Vector2(1780, 74), "0E1319");
            Text(leftPage, "筑图 2024", new Vector2(-650, 478), new Vector2(220, 38), 20, "5B7C99", false, mono);
            Text(leftPage, "白沙社区图书馆 · 第七版", new Vector2(-320, 478), new Vector2(800, 42), 30, "E8E6E1", false, serif);
            Text(leftPage, "任务 " + ObjectiveDone() + "/5", new Vector2(520, 478), new Vector2(180, 36), 22, "9AA1AD", false);
            Text(leftPage, "已保存", new Vector2(720, 478), new Vector2(140, 36), 20, "4CAF7A", false);

            Card(leftPage, "Rail", new Vector2(-810, 20), new Vector2(190, 760), "0E1319");
            string[] rail = { "图纸", "版本", "冲突", "图签", "旧图", "绘图仪" };
            Action[] railActions =
            {
                () => { leftView = SeventhLeftView.CAD; RenderLeft(); },
                OpenVersionHistory,
                OpenConflict,
                OpenTitleBlock,
                OpenOldPlan,
                OpenPlotter
            };
            for (int index = 0; index < rail.Length; index++)
            {
                int item = index;
                StyledButton(leftPage, rail[index], new Vector2(-810, 300 - index * 105), new Vector2(168, 70),
                    railActions[index], item == 0 ? "5B7C99" : "1B232D", item == 0 ? "FFFFFF" : "E8E6E1", 26, item == 0, "26313D");
            }
            StyledButton(leftPage, "居民访谈", new Vector2(-810, -350), new Vector2(168, 56), OpenInterviews, "1B232D", "9AA1AD", 21, false, "26313D");
            StyledButton(leftPage, "设计说明", new Vector2(-810, -420), new Vector2(168, 56), OpenStatement, "1B232D", "9AA1AD", 21, false, "26313D");

            Card(leftPage, "Sheet", new Vector2(-60, 20), new Vector2(1180, 700), "10161D");
            Text(leftPage, "总平面 · 庭院修复", new Vector2(-400, 328), new Vector2(430, 42), 26, "E8E6E1", false, serif);
            Text(leftPage, "1:100  /  A1", new Vector2(300, 328), new Vector2(260, 34), 20, "6F7B88", false, mono);
            Text(leftPage, "N ↑", new Vector2(455, 275), new Vector2(80, 40), 22, "6F7B88", true, mono);
            for (int index = 1; index < 8; index++)
                Line(leftPage, new Vector2(-60 - 590 + index * 148, 15), new Vector2(1, 620), "1A2530");
            for (int index = 1; index < 5; index++)
                Line(leftPage, new Vector2(-60, -330 + index * 130), new Vector2(1180, 1), "1A2530");
            Line(leftPage, new Vector2(-560, 40), new Vector2(2, 560), "2E3F4F");
            Text(leftPage, "院墙", new Vector2(-595, 290), new Vector2(100, 32), 18, "6F7B88", true);
            Text(leftPage, "西侧洞口", new Vector2(-535, -62), new Vector2(130, 30), 18, "4CAF7A", true);
            Line(leftPage, new Vector2(-470, -38), new Vector2(100, 4), State.cadRampTurned ? "4CAF7A" : "D0483C");
            Text(leftPage, "坡道 18.4m / 1:12", new Vector2(-470, -100), new Vector2(240, 30), 17,
                State.cadRampTurned ? "4CAF7A" : "D0483C", true);
            Text(leftPage, "入口", new Vector2(430, -300), new Vector2(100, 30), 18, "6F7B88", true);

            CadZone("台阶", 0, new Vector2(-420, 100), new Vector2(280, 220));
            CadZone("树池", 1, new Vector2(-40, 190), new Vector2(260, 220));
            CadZone("长椅", 2, new Vector2(330, 80), new Vector2(260, 220));

            StyledButton(leftPage, (State.cadCourtyardLayer ? "图层 ON" : "图层 OFF") + "  COURTYARD_1998",
                new Vector2(330, 330), new Vector2(320, 48), ToggleCadLayer,
                State.cadCourtyardLayer ? "5B7C99" : "2A3440", "FFFFFF", 20, State.cadCourtyardLayer, "6C8FB0");

            if (State.cadPlaced[0])
            {
                StyledButton(leftPage, State.cadRampTurned ? "坡道已转向" : "旋转坡道",
                    new Vector2(330, -160), new Vector2(240, 58), RotateCadRamp,
                    State.cadRampTurned ? "173126" : "5B7C99", State.cadRampTurned ? "7FD6A8" : "FFFFFF", 22, !State.cadRampTurned);
                Text(leftPage, State.cadRampTurned ? "坡道：西侧洞口 / 1:12" : "坡道：撞上院墙，需要转向",
                    new Vector2(330, -205), new Vector2(300, 40), 18, State.cadRampTurned ? "4CAF7A" : "D0483C", true);
            }

            Text(leftPage, "构件托盘", new Vector2(-560, -230), new Vector2(300, 36), 24, "9AA1AD", false);
            for (int index = 0; index < 3; index++)
            {
                int module = index;
                bool placed = State.cadPlaced[index];
                bool selected = selectedCadModule == index;
                StyledButton(leftPage, placed ? "● " + CadModuleName(index) : CadModuleName(index) + "  ×1",
                    new Vector2(-420 + index * 380, -285), new Vector2(290, 74),
                    () => SelectCadModule(module),
                    placed ? "173126" : selected ? "243447" : "1B232D",
                    placed ? "7FD6A8" : selected ? "FFFFFF" : "E8E6E1",
                    24, selected, "26313D").SetInteractable(!placed);
            }

            Text(leftPage, currentHint ?? "从底部构件托盘选择一个构件，再点总平面上的虚线框。",
                new Vector2(0, -400), new Vector2(1500, 64), 23, "E8B23A", true);

            Card(leftPage, "Inspector", new Vector2(735, 20), new Vector2(310, 760), "0E1319");
            Text(leftPage, "本次修复", new Vector2(735, 340), new Vector2(260, 40), 28, "E8E6E1", true, serif);
            Text(leftPage, "庭院构件", new Vector2(735, 290), new Vector2(260, 34), 20, "6F7B88", false);
            for (int index = 0; index < 3; index++)
            {
                bool placed = State.cadPlaced[index];
                Text(leftPage, (placed ? "● " : "○ ") + CadModuleName(index) + (placed ? "  已就位" : "  待放置"),
                    new Vector2(735, 245 - index * 44), new Vector2(270, 38), 22, placed ? "4CAF7A" : "9AA1AD", false);
            }
            Text(leftPage, "坡道方向", new Vector2(735, 95), new Vector2(260, 34), 20, "6F7B88", false);
            Text(leftPage, State.cadRampTurned ? "西侧洞口" : "未对准", new Vector2(735, 56), new Vector2(260, 38), 22,
                State.cadRampTurned ? "4CAF7A" : "D0483C", false);

            bool ready = State.cadPlaced.All(value => value) && State.cadRampTurned;
            StyledButton(leftPage, ready ? "绑定外部参照" : "先完成总平面",
                new Vector2(735, -30), new Vector2(260, 70), BindXref,
                ready ? "5B7C99" : "1B232D", ready ? "FFFFFF" : "6F7B88", 23, ready).SetInteractable(ready);
            StyledButton(leftPage, "冲突检查", new Vector2(735, -120), new Vector2(260, 64),
                OpenConflict, "1B232D", "E8E6E1", 22, false, "26313D");
            StyledButton(leftPage, "版本比较", new Vector2(735, -200), new Vector2(260, 58),
                CompareVersions, "1B232D", "E8E6E1", 21, false, "26313D");
            StyledButton(leftPage, "改用新院子", new Vector2(735, -280), new Vector2(260, 58),
                UseNewCourtyard, "1B232D", "9AA1AD", 20, false, "26313D");
            StyledButton(leftPage, "保留玻璃盒（卸载参照）", new Vector2(735, -348), new Vector2(260, 50),
                UnloadXref, "1B232D", "9AA1AD", 18, false, "26313D");
            Text(leftPage, content.versionLabel, new Vector2(735, -410), new Vector2(300, 40), 17, "6F7B88", true);

            Line(leftPage, new Vector2(0, -450), new Vector2(1780, 1), "22303C");
            Text(leftPage, "X 104.2   Y -3.8    |    COURTYARD_1998    |    已保存    |    1:100",
                new Vector2(0, -480), new Vector2(1700, 34), 18, "6F7B88", false, mono);
        }

        private void CadZone(string label, int index, Vector2 position, Vector2 size)
        {
            bool placed = State.cadPlaced[index];
            bool selected = selectedCadModule == index;
            string caption = placed ? "● " + label + "\n已放置" : label + "\n虚线框 · 点击放置";
            StyledButton(leftPage, caption, position, size, () => PlaceCadModule(index),
                placed ? "173126" : selected ? "243447" : "1A222C",
                placed ? "7FD6A8" : "E8E6E1",
                24, false, "26313D").SetInteractable(!placed);
        }

        private void OpenConflict()
        {
            leftView = SeventhLeftView.Conflict;
            RenderLeft();
        }

        private void RenderVersions()
        {
            ViewHeader("版本历史");
            FridayScrollView scroll = ui.Scroll(leftPage, "Versions", new Vector2(0, 20), new Vector2(1500, 620), "141A22");
            foreach (SeventhVersion version in content.versions)
            {
                RectTransform item = scroll.AddItem(version.name, 112);
                Text(item, version.name, new Vector2(-210, 26), new Vector2(900, 42), 26, "E8E6E1", true);
                Text(item, version.time + " / " + version.author + " / " + version.note, new Vector2(0, -26), new Vector2(1250, 42), 21, "9AA1AD", false);
            }
            Button(leftPage, "版本比较", new Vector2(0, -390), new Vector2(420, 68), CompareVersions, "5B7C99", true);
        }

        private void RenderCompare()
        {
            ViewHeader("v6 / v8 差异比较");
            int count = Mathf.Min(3, content.compare.Length);
            int confirmed = 0;
            for (int index = 0; index < count; index++)
            {
                int item = index;
                bool found = State.compareConfirmed[index];
                if (found) confirmed++;
                StyledButton(leftPage, (found ? "● " : "○ ") + content.compare[index],
                    new Vector2(0, 250 - index * 120), new Vector2(1450, 92),
                    () => ConfirmCompare(item),
                    found ? "173126" : "1B232D", found ? "7FD6A8" : "E8E6E1", 23, false, "26313D");
            }
            Text(leftPage, "已确认 " + confirmed + " / " + count + " 处差异", new Vector2(0, -155),
                new Vector2(900, 50), 26, confirmed == count ? "4CAF7A" : "E8B23A", true);
            Button(leftPage, "合并到当前版本", new Vector2(0, -260), new Vector2(460, 72),
                MergeVersions, confirmed == count ? "5B7C99" : "2A3440", confirmed == count);
            Button(leftPage, "1998 年旧方案.pdf", new Vector2(0, -355), new Vector2(460, 62), OpenOldPlan);
        }

        private void RenderConflict()
        {
            ViewHeader("冲突检查");
            string[] options = { "在院墙西侧开侧门，坡道沿墙外折入", "删除坡道，恢复原院墙", "把坡道架在院墙上" };
            for (int index = 0; index < options.Length; index++)
            {
                int option = index;
                Button(leftPage, options[index], new Vector2(0, 240 - index * 130), new Vector2(1450, 96), () => PickRamp(option), index == 0 ? "5B7C99" : "1B232D", index == 0);
            }
            Text(leftPage, "提示：坡道长度 18.4m，坡度 1:12；不要拆掉 1998 年的院子。",
                new Vector2(0, -180), new Vector2(1300, 60), 23, "9AA1AD", true);
            Button(leftPage, "返回图纸", new Vector2(0, -320), new Vector2(380, 64), () => { leftView = SeventhLeftView.CAD; RenderLeft(); });
        }

        private void RenderOldPlan()
        {
            ViewHeader("1998_社区图书馆_周启明_未建成.pdf");
            string[] ids = { "old_plan_cover", "old_plan_note", "old_plan_review", "old_plan_photo" };
            if (documentPage == 1)
                Image(leftPage, planTexture, new Vector2(0, 10), new Vector2(1120, 700));
            else if (documentPage == 3)
            {
                Image(leftPage, photoTexture, new Vector2(-330, 20), new Vector2(600, 680));
                Text(leftPage, content.Lines(ids[documentPage]), new Vector2(390, 20), new Vector2(620, 520), 30, "E8E6E1", false);
            }
            else
                Text(leftPage, content.Lines(ids[documentPage]), new Vector2(0, 30), new Vector2(1370, 590), 32, "E8E6E1", false);
            Button(leftPage, "翻页", new Vector2(300, -420), new Vector2(340, 64), NextDocument);
            Button(leftPage, "返回设计说明", new Vector2(-300, -420), new Vector2(340, 64), OpenStatement, "5B7C99", true);
        }

        private void RenderInterviews()
        {
            ViewHeader("居民访谈");
            FridayScrollView scroll = ui.Scroll(leftPage, "Interviews", new Vector2(0, 20), new Vector2(1500, 620), "141A22");
            for (int index = 1; index <= 3; index++)
                Text(scroll.AddItem("Interview", 230), content.Lines("interview_" + index), Vector2.zero, new Vector2(1360, 200), 27, "E8E6E1", false);
            Button(leftPage, "设计说明", new Vector2(0, -410), new Vector2(400, 64), OpenStatement);
        }

        private void RenderStatement()
        {
            ViewHeader("设计说明");
            int total = chapter.StatementCount;
            bool valid = chapter.StatementValid;
            Text(leftPage, total + " / 280–320 字（不含标点）", new Vector2(0, 340), new Vector2(1400, 50), 27,
                valid ? "4CAF7A" : total < 280 ? "E8B23A" : "D0483C", true);
            Text(leftPage, "选中 " + State.statementFragments.Length + " 段 / 上限 5 段   ·   点锁定项会直接打开对应资料",
                new Vector2(0, 300), new Vector2(1400, 36), 19, "6F7B88", true);
            SeventhStatementFragment[] fragments = storyContent.Statements.fragments;
            for (int index = 0; index < fragments.Length; index++)
            {
                SeventhStatementFragment fragment = fragments[index];
                string id = fragment.id;
                bool selected = State.statementFragments.Contains(id);
                bool locked = (id == "B" && !State.sawOldPlan) || (id == "D" && !State.readInterviews);
                int length = storyContent.FragmentLength(id);
                string label = (selected ? "● " : "○ ") + fragment.name + "   +" + length + " 字"
                    + (locked ? (id == "B" ? "（需先看旧图）" : "（需先读访谈）") : string.Empty);
                StyledButton(leftPage, label, new Vector2(-450 + index % 3 * 450, 220 - index / 3 * 100), new Vector2(420, 78),
                    () => ToggleFragment(id),
                    selected ? "173126" : locked ? "2A2418" : "1B232D",
                    selected ? "7FD6A8" : locked ? "E8B23A" : "E8E6E1",
                    23, false, "26313D");
            }

            if (!valid)
            {
                string actionLabel;
                string actionId;
                if (total < 280)
                {
                    SeventhStatementFragment best = fragments
                        .Where(item => !State.statementFragments.Contains(item.id))
                        .OrderBy(item => Mathf.Abs(280 - (total + storyContent.FragmentLength(item.id))))
                        .FirstOrDefault();
                    actionLabel = best == null ? "没有可加入的段落" : "还差 " + (280 - total) + " 字 · 推荐加入「" + best.name + "」 +" + storyContent.FragmentLength(best.id);
                    actionId = best?.id;
                }
                else
                {
                    SeventhStatementFragment longest = fragments
                        .Where(item => State.statementFragments.Contains(item.id))
                        .OrderByDescending(item => storyContent.FragmentLength(item.id))
                        .FirstOrDefault();
                    actionLabel = longest == null ? "字数超出，先取消一段" : "超出 " + (total - 320) + " 字 · 去掉「" + longest.name + "」 -" + storyContent.FragmentLength(longest.id);
                    actionId = longest?.id;
                }
                if (!string.IsNullOrEmpty(actionId))
                    StyledButton(leftPage, actionLabel, new Vector2(0, 30), new Vector2(760, 50),
                        () => ToggleFragment(actionId), "23303B", "E8B23A", 21, false, "2E3D4C");
            }
            else
                Text(leftPage, "字数合格，可以提交。", new Vector2(0, 30), new Vector2(800, 44), 23, "4CAF7A", true);

            string preview = storyContent.Statements.initial + "\n\n" + string.Join("\n\n", fragments.Where(item => State.statementFragments.Contains(item.id)).Select(item => item.text));
            FridayScrollView scroll = ui.Scroll(leftPage, "Statement", new Vector2(0, -195), new Vector2(1450, 330), "141A22");
            Text(scroll.AddItem("Text", 760), preview, Vector2.zero, new Vector2(1340, 720), 24, "E8E6E1", false);
            Button(leftPage, "提交", new Vector2(0, -445), new Vector2(320, 54), OpenPlatform, valid ? "5B7C99" : "2A3440", valid);
        }

        private void RenderTitleBlock()
        {
            ViewHeader("图签 / 署名");
            Text(leftPage, "设计人：林可    /    协作：衡远建筑事务所", new Vector2(0, 390), new Vector2(1200, 44), 24, "9AA1AD", true);
            Text(leftPage, "设计顾问", new Vector2(-480, 300), new Vector2(400, 40), 26, "E8E6E1", true);
            Text(leftPage, "项目来源", new Vector2(-480, 80), new Vector2(400, 40), 26, "E8E6E1", true);
            for (int index = 0; index < 3; index++)
            {
                int option = index;
                StyledButton(leftPage, content.advisorOptions[index], new Vector2(-450 + index * 440, 210), new Vector2(400, 68),
                    () => SetAdvisor(option), State.advisor == (index == 0 ? "zhou" : index == 1 ? "blank" : "firm") ? "173126" : "1B232D",
                    State.advisor == (index == 0 ? "zhou" : index == 1 ? "blank" : "firm") ? "7FD6A8" : "E8E6E1", 22, false, "26313D");
                StyledButton(leftPage, content.sourceOptions[index], new Vector2(-450 + index * 440, -10), new Vector2(400, 80),
                    () => SetProjectSource(option), State.projectSource == (index == 0 ? "zhou" : index == 1 ? "team" : "blank") ? "173126" : "1B232D",
                    State.projectSource == (index == 0 ? "zhou" : index == 1 ? "team" : "blank") ? "7FD6A8" : "E8E6E1", 22, false, "26313D");
            }
            Text(leftPage, chapter.CreditCompatible ? "图签与报名表一致" : "署名与作品说明缺少来源关联，评审可能质询。",
                new Vector2(0, -220), new Vector2(1200, 50), 25, chapter.CreditCompatible ? "4CAF7A" : "E8B23A", true);
        }

        private void RenderPlotter()
        {
            ViewHeader("绘图仪队列");
            Text(leftPage, content.plotterTasks[0] + "\n" + content.plotterTasks[1], new Vector2(0, 300), new Vector2(1350, 160), 26, "E8E6E1", true);
            Button(leftPage, "远程反向退纸", new Vector2(-420, 150), new Vector2(460, 68), ClearJam);
            Button(leftPage, "打印 A3 校样", new Vector2(420, 150), new Vector2(460, 68), PrintProof, "5B7C99", true);
            if (State.plotterChecked)
            {
                Text(leftPage, content.Lines("proof"), new Vector2(0, -60), new Vector2(1300, 280), 26, "E8E6E1", false);
                Button(leftPage, "字体替换", new Vector2(0, -340), new Vector2(400, 64), FixFont);
            }
        }

        private void RenderRight()
        {
            if (rightPage == null) return;
            Clear(rightPage);
            switch (rightView)
            {
                case SeventhRightView.MailDetail: RenderMailDetail(); break;
                case SeventhRightView.Platform: RenderPlatform(); break;
                case SeventhRightView.Submit: RenderSubmit(); break;
                case SeventhRightView.Receipt: RenderReceipt(); break;
                default: RenderMailList(); break;
            }
            RefreshHud();
        }

        private void RenderMailList()
        {
            Card(rightPage, "MailTop", new Vector2(0, 470), new Vector2(1780, 74), "0E1319");
            Text(rightPage, "邮件", new Vector2(-730, 478), new Vector2(220, 42), 30, "E8E6E1", false, serif);
            Text(rightPage, "收件箱", new Vector2(620, 478), new Vector2(200, 38), 22, "5B7C99", false);
            StyledButton(rightPage, "平台", new Vector2(790, 478), new Vector2(100, 42), OpenPlatform, "1B232D", "E8E6E1", 19, false, "26313D");
            Card(rightPage, "Folders", new Vector2(-735, 20), new Vector2(240, 760), "0E1319");
            string[] folders = { "收件箱  3", "已发送", "罗敏", "系统" };
            for (int index = 0; index < folders.Length; index++)
            {
                int item = index;
                StyledButton(rightPage, folders[index], new Vector2(-735, 300 - index * 80), new Vector2(210, 58),
                    () => { if (item == 1) { rightView = SeventhRightView.Platform; RenderRight(); } },
                    item == 0 ? "5B7C99" : "1B232D", item == 0 ? "FFFFFF" : "9AA1AD", 21, item == 0);
            }
            List<SeventhMail> items = new List<SeventhMail> { mail.mail[0], mail.mail[1] };
            if (State.luoStance != "none") items.Add(mail.mail[2]);
            for (int index = 0; index < items.Count; index++)
            {
                SeventhMail item = items[index];
                bool unread = index == 0 || (item.id == "luo_final" && !State.readLuoMail);
                string preview = item.body.Length > 44 ? item.body.Substring(0, 44) + "…" : item.body;
                string caption = (unread ? "● " : "  ") + item.sender + "    " + TimeText(item.time) + "\n" + item.subject + "\n" + preview;
                StyledButton(rightPage, caption, new Vector2(120, 280 - index * 150), new Vector2(1180, 126),
                    () => OpenMail(item.id), unread ? "1B2835" : "151C24", "E8E6E1", 22, false, "24303B");
            }
            if (items.Count == 0)
                Text(rightPage, "收件箱为空。", new Vector2(120, 280), new Vector2(800, 50), 24, "9AA1AD", true);
            Card(rightPage, "MailBrief", new Vector2(120, -250), new Vector2(1180, 210), "10161D");
            Text(rightPage, "投标截止  12/05 08:00    ·    未读 " + (State.luoStance == "none" ? "1" : "2") + "    ·    附件 1 份",
                new Vector2(120, -190), new Vector2(1100, 38), 21, "E8B23A", false);
            Text(rightPage, "今晚的路径", new Vector2(120, -245), new Vector2(300, 34), 22, "5B7C99", false);
            Text(rightPage, "找到 1998 年的院子  →  绑定外部参照  →  解决冲突  →  自检  →  提交",
                new Vector2(120, -300), new Vector2(1100, 80), 22, "E8E6E1", false);
        }

        private void RenderMailDetail()
        {
            if (currentMail == "ending")
            {
                Card(rightPage, "EndingMail", new Vector2(0, 0), new Vector2(1450, 780), "151C24");
                Text(rightPage, storyContent.Endings.endings.First(item => item.id == State.ending).mail, new Vector2(0, 20), new Vector2(1320, 700), 26, "E8E6E1", false);
                return;
            }
            SeventhMail item = mail.mail.FirstOrDefault(entry => entry.id == currentMail) ?? mail.mail[0];
            StyledButton(rightPage, "← 返回收件箱", new Vector2(-700, 450), new Vector2(280, 54),
                () => { rightView = SeventhRightView.MailList; RenderRight(); }, "1B232D", "E8E6E1", 20, false, "26313D");
            Card(rightPage, "MailHeader", new Vector2(80, 350), new Vector2(1500, 130), "141C25");
            Text(rightPage, item.sender + "  →  " + item.recipient, new Vector2(-220, 375), new Vector2(850, 38), 24, "9AA1AD", false);
            Text(rightPage, TimeText(item.time), new Vector2(540, 375), new Vector2(220, 38), 20, "6F7B88", false, sans);
            Text(rightPage, item.subject, new Vector2(80, 235), new Vector2(1450, 50), 30, "E8E6E1", false, serif);
            FridayScrollView scroll = ui.Scroll(rightPage, "Mail", new Vector2(80, -40), new Vector2(1470, 520), "141A22");
            Text(scroll.AddItem("Body", 360), item.body, new Vector2(0, -70), new Vector2(1340, 300), 26, "E8E6E1", false);
            Card(rightPage, "Attachment", new Vector2(80, -380), new Vector2(1270, 100), "1B232D");
            Text(rightPage, "附件：" + item.attachment, new Vector2(-250, -400), new Vector2(800, 42), 24, "E8E6E1", false);
            Button(rightPage, "打开附件", new Vector2(500, -380), new Vector2(280, 62), () => OpenAttachment(item.id), "5B7C99", true);
        }

        private void RenderPlatform()
        {
            Card(rightPage, "PlatformTop", new Vector2(0, 470), new Vector2(1780, 74), "0E1319");
            Text(rightPage, "临川勘察设计招投标平台", new Vector2(-420, 478), new Vector2(700, 42), 26, "E8E6E1", false, serif);
            Text(rightPage, "白沙社区图书馆 · 第七版", new Vector2(320, 478), new Vector2(480, 36), 20, "9AA1AD", false);
            Button(rightPage, "返回收件箱", new Vector2(725, 470), new Vector2(250, 56),
                () => { rightView = SeventhRightView.MailList; RenderRight(); });
            string[] steps = { "资料", "绑定", "冲突", "自检", "提交" };
            for (int index = 0; index < steps.Length; index++)
            {
                bool done = index == 0 || (index == 1 && State.xrefBound) || (index == 2 && State.courtyardMode != "none") || (index == 3 && State.preflightPassed) || (index == 4 && State.submitted);
                Pill(rightPage, steps[index], new Vector2(-520 + index * 260, 380), new Vector2(220, 50), done ? "173126" : "1B232D", done ? "7FD6A8" : "6F7B88");
            }
            string[] labels = { "01_总平面图_A1.pdf", "06_设计说明_A1.pdf", "报名表.pdf", "字体", "文件大小" };
            bool[] states = { State.xrefBound, chapter.StatementValid, chapter.CreditCompatible, State.fontFixed, true };
            for (int index = 0; index < labels.Length; index++)
            {
                string status = index == 4 ? "接近上限" : states[index] ? "通过" : "未通过";
                string detail = index == 4 ? "186MB / 200MB" : states[index] ? "通过" : "未通过";
                Card(rightPage, "Check" + index, new Vector2(0, 285 - index * 86), new Vector2(1450, 68), "141C25");
                Text(rightPage, status + "   " + labels[index], new Vector2(-350, 285 - index * 86), new Vector2(700, 40), 22,
                    index == 4 ? "E8B23A" : states[index] ? "4CAF7A" : "D0483C", false);
                Text(rightPage, detail, new Vector2(520, 285 - index * 86), new Vector2(300, 38), 20,
                    index == 4 ? "E8B23A" : states[index] ? "4CAF7A" : "D0483C", false);
            }
            if (State.courtyardMode == "restored" && !State.rampFixed)
            {
                Card(rightPage, "RampCheck", new Vector2(0, -180), new Vector2(1450, 120), "231C1C");
                Text(rightPage, "未通过   无障碍坡道   17.6m / 需 18.4m   坡度 1:10 → 1:12",
                    new Vector2(-350, -160), new Vector2(700, 40), 22, "D0483C", false);
                Button(rightPage, "修正坡道", new Vector2(520, -180), new Vector2(280, 64), FixRamp, "5B7C99", true);
            }
            Button(rightPage, "开始自检", new Vector2(-520, -330), new Vector2(380, 66), RunPreflight, "5B7C99", true);
            Button(rightPage, "同步图签", new Vector2(-100, -330), new Vector2(380, 66), OpenTitleBlock);
            Button(rightPage, "字体替换", new Vector2(320, -330), new Vector2(380, 66), FixFont);
            Button(rightPage, "提交投标", new Vector2(0, -430), new Vector2(600, 72), OpenSubmit,
                State.preflightPassed ? "D0483C" : "2A3440", State.preflightPassed);
            if (State.submitted)
                Button(rightPage, "撤回投标", new Vector2(520, -430), new Vector2(300, 64), Withdraw);
        }

        private void RenderSubmit()
        {
            Card(rightPage, "SubmitTop", new Vector2(0, 470), new Vector2(1780, 74), "0E1319");
            Text(rightPage, "确认投标", new Vector2(0, 478), new Vector2(1000, 46), 30, "E8E6E1", true, serif);
            string advisor = State.advisor == "zhou" ? content.advisorOptions[0] : State.advisor == "firm" ? content.advisorOptions[2] : content.advisorOptions[1];
            string source = State.projectSource == "zhou" ? content.sourceOptions[0] : State.projectSource == "team" ? content.sourceOptions[1] : content.sourceOptions[2];
            Card(rightPage, "Summary", new Vector2(0, 300), new Vector2(1500, 130), "141C25");
            Text(rightPage, "主创：林可    /    设计顾问：" + advisor + "    /    项目来源：" + source,
                new Vector2(0, 325), new Vector2(1400, 40), 22, "E8E6E1", false);
            Text(rightPage, "图签顾问 / 报名表顾问 / 项目来源 / 说明来源段落",
                new Vector2(0, 275), new Vector2(1400, 36), 20, "9AA1AD", false);
            for (int index = 0; index < 2; index++)
            {
                int check = index;
                StyledButton(rightPage, (submitChecks[index] ? "● " : "○ ") + content.confirmations[index],
                    new Vector2(0, 130 - index * 110), new Vector2(1350, 80),
                    () => ToggleSubmitCheck(check), submitChecks[index] ? "173126" : "1B232D",
                    submitChecks[index] ? "7FD6A8" : "E8E6E1", 22, false, "26313D");
            }
            Button(rightPage, "使用已保存证书", new Vector2(0, -120), new Vector2(520, 66), UseCertificate, certificateReady ? "4CAF7A" : "5B7C99", certificateReady);
            Button(rightPage, "取消", new Vector2(-280, -280), new Vector2(340, 62), OpenPlatform);
            Button(rightPage, "确认投标", new Vector2(280, -280), new Vector2(340, 62), ConfirmSubmit, certificateReady ? "D0483C" : "2A3440", certificateReady);
        }

        private void RenderReceipt()
        {
            Card(rightPage, "Receipt", new Vector2(0, 70), new Vector2(1450, 700), "141C25");
            Text(rightPage, content.Lines("receipt"), new Vector2(0, 80), new Vector2(1300, 540), 28, "E8E6E1", false);
            Button(rightPage, "查看投标文件", new Vector2(-460, -340), new Vector2(420, 66), OpenPlatform);
            Button(rightPage, "撤回投标", new Vector2(0, -340), new Vector2(420, 66), Withdraw);
            Button(rightPage, "返回桌面", new Vector2(460, -340), new Vector2(420, 66), () => { rightView = SeventhRightView.MailList; RenderRight(); });
        }

        private void RenderPhone()
        {
            if (phonePage == null) return;
            Clear(phonePage);
            string[] tabs = { "周启明", "罗敏", "短信", "日历" };
            for (int index = 0; index < tabs.Length; index++)
            {
                int tab = index;
                bool selected = tab == (int)phoneView;
                StyledButton(phonePage, tabs[index], new Vector2(-360 + index * 240, 900), new Vector2(220, 64),
                    () => { if (tab == 0) OpenPhoneConversation("zhou_first"); else if (tab == 1) OpenPhoneConversation("luo_first"); else if (tab == 2) OpenSms(); else OpenCalendar(); },
                    selected ? "5B7C99" : "1B232D", selected ? "FFFFFF" : "9AA1AD", 26, selected);
            }
            if (phoneView == SeventhPhoneView.Sms)
            {
                Text(phonePage, content.Lines("sms_receipt"), new Vector2(0, 200), new Vector2(820, 800), 44, "E8E6E1", false);
                return;
            }
            if (phoneView == SeventhPhoneView.Calendar)
            {
                Text(phonePage, content.Lines(State.zhouCall ? "calendar_call" : "calendar"), new Vector2(0, 200), new Vector2(820, 800), 44, "E8E6E1", false);
                return;
            }
            SeventhConversation conversation = conversations.conversations.FirstOrDefault(item => item.id == activeConversation) ?? conversations.conversations[0];
            Card(phonePage, "PhoneTop", new Vector2(0, 1080), new Vector2(960, 180), "0E1319");
            Text(phonePage, "林", new Vector2(-400, 1080), new Vector2(90, 90), 42, "5B7C99", true);
            Text(phonePage, conversation.name, new Vector2(-280, 1100), new Vector2(500, 52), 42, "E8E6E1", false, serif);
            Text(phonePage, "在线 · 23:40", new Vector2(-280, 1045), new Vector2(500, 36), 28, "4CAF7A", false);
            FridayScrollView scroll = ui.Scroll(phonePage, "Messages", new Vector2(0, 180), new Vector2(930, 1250), "0F151C");
            foreach (string line in conversation.initial)
                AddPhoneBubble(scroll, conversation.name, line, false);
            foreach (SeventhChatMessage message in State.phoneMessages.Where(item => item.conversation == conversation.id))
                AddPhoneBubble(scroll, message.sender, message.text, message.mine);
            scroll.ScrollToBottom();
            if (conversation.id == "zhou_voice")
                PhoneButton(phonePage, "▶  语音 18″", new Vector2(0, -610), new Vector2(620, 90), PlayZhouVoice);
            for (int index = 0; index < conversation.options.Length; index++)
            {
                int option = index;
                PhoneButton(phonePage, conversation.options[index].text, new Vector2(0, -740 - index * 120), new Vector2(860, 100),
                    () => Reply(conversation.id, option), !conversationBusy);
            }
            if (conversation.id == "luo_call")
                PhoneButton(phonePage, "语音通话", new Vector2(0, -1120), new Vector2(620, 96), CallLuo);
        }

        private void AddPhoneBubble(FridayScrollView scroll, string sender, string value, bool mine)
        {
            int lines = Mathf.Max(1, Mathf.CeilToInt(value.Length / 16.0f));
            RectTransform item = scroll.AddItem("Message", 90 + lines * 58);
            Card(item, "Bubble", new Vector2(mine ? 90 : -90, 0), new Vector2(720, 64 + lines * 58), mine ? "23303B" : "1A222C");
            Text(item, sender, new Vector2(mine ? 300 : -330, lines * 26), new Vector2(180, 34), 24, "6F7B88", false);
            Text(item, value, new Vector2(mine ? 80 : -90, -8), new Vector2(620, lines * 58 + 40), 32, mine ? "DCE6F2" : "E8E6E1", false);
        }

        private void ViewHeader(string title, bool back = true)
        {
            Card(leftPage, "ViewTop", new Vector2(0, 470), new Vector2(1780, 74), "0E1319");
            if (back)
                StyledButton(leftPage, "← 返回图纸", new Vector2(-700, 478), new Vector2(240, 52),
                    () => { leftView = SeventhLeftView.CAD; RenderLeft(); }, "1B232D", "E8E6E1", 20, false, "26313D");
            Text(leftPage, title, new Vector2(0, 478), new Vector2(1000, 46), 30, "E8E6E1", true, serif);
        }

        private void Card(Transform parent, string name, Vector2 position, Vector2 size, string color)
        {
            RoundPanel(parent, name, position, size, color);
        }

        private RectTransform RoundPanel(Transform parent, string name, Vector2 position, Vector2 size, string color)
        {
            RectTransform rect = ui.Panel(parent, name, position, size, color);
            UnityEngine.UI.Image image = rect.GetComponent<UnityEngine.UI.Image>();
            if (image != null)
            {
                image.sprite = Rounded;
                image.type = UnityEngine.UI.Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = 1.0f;
            }
            Outline outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = Hex("26313D");
            outline.effectDistance = new Vector2(1.0f, -1.0f);
            return rect;
        }

        private FridayButton StyledButton(Transform parent, string label, Vector2 position, Vector2 size, Action action,
            string background, string textColor, float fontSize, bool solid = false, string hover = null)
        {
            RectTransform rect = RoundPanel(parent, label, position, size, background);
            FridayButton button = rect.gameObject.AddComponent<FridayButton>();
            BoxCollider collider = rect.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(size.x, size.y, 3.0f);
            TMP_Text text = ui.Text(rect, label, Vector2.zero, size * 0.92f, fontSize, textColor, sans, TextAlignmentOptions.Center);
            text.margin = new Vector4(8, 4, 8, 4);
            Color normal = Hex(background);
            Color hoverColor = Hex(string.IsNullOrEmpty(hover) ? (solid ? "6C8FB0" : "26313D") : hover);
            button.Configure(action, rect.GetComponent<UnityEngine.UI.Image>(), text, normal, hoverColor, Hex(textColor));
            return button;
        }

        private void Pill(Transform parent, string label, Vector2 position, Vector2 size, string background, string textColor)
        {
            RectTransform rect = RoundPanel(parent, label, position, size, background);
            ui.Text(rect, label, Vector2.zero, size * 0.9f, 20, textColor, sans, TextAlignmentOptions.Center);
        }

        private void Line(Transform parent, Vector2 position, Vector2 size, string color)
        {
            ui.Panel(parent, "Line", position, size, color);
        }

        private TMP_Text Text(Transform parent, string value, Vector2 position, Vector2 size, float fontSize, string color, bool center, TMP_FontAsset font = null)
        {
            return ui.Text(parent, value, position, size, fontSize, color ?? "E8E6E1", font ?? sans, center ? TextAlignmentOptions.Center : TextAlignmentOptions.Left);
        }

        private TMP_Text Text(Transform parent, string value, Vector2 position, Vector2 size, float fontSize, bool center)
        {
            return Text(parent, value, position, size, fontSize, "E8E6E1", center, null);
        }

        private FridayButton Button(Transform parent, string label, Vector2 position, Vector2 size, Action action, string accent = "5B7C99", bool solid = false)
        {
            return StyledButton(parent, label, position, size, action,
                solid ? accent : "1B232D", solid ? "FFFFFF" : "E8E6E1", 24, solid);
        }

        private FridayButton PhoneButton(Transform parent, string label, Vector2 position, Vector2 size, Action action, bool enabled = true)
        {
            FridayButton button = StyledButton(parent, label, position, size, action, "1B232D", "E8E6E1", 34, false, "26313D");
            button.SetInteractable(enabled);
            return button;
        }

        private void Image(Transform parent, Texture2D texture, Vector2 position, Vector2 size)
        {
            RectTransform rect = RoundPanel(parent, "Document", position, size, "F4F2EC");
            RawImage image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
        }

        private int ObjectiveDone()
        {
            bool discovered = State.sawOldPlan || State.foundMissingXref || State.readInterviews;
            bool assembled = State.cadPlaced != null && State.cadPlaced.Length == 3 && State.cadPlaced.All(value => value) && State.cadRampTurned;
            bool resolved = State.courtyardMode == "restored" || State.courtyardMode == "new" || State.courtyardMode == "glass";
            return (discovered ? 1 : 0) + (assembled ? 1 : 0) + (resolved ? 1 : 0) + (State.preflightPassed ? 1 : 0) + (State.submitted ? 1 : 0);
        }

        private static Color Hex(string hex)
        {
            return FridayUI.Color(hex);
        }

        private static string TimeText(string value)
        {
            return (value ?? string.Empty)
                .Replace("年", "/")
                .Replace("月", "/")
                .Replace("日", string.Empty)
                .Replace("  ", " ")
                .Trim();
        }

        private static Sprite Rounded
        {
            get
            {
                if (roundedSprite != null)
                    return roundedSprite;
                const int size = 64;
                const int radius = 14;
                Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                Color32 clear = new Color32(255, 255, 255, 0);
                Color32 white = new Color32(255, 255, 255, 255);
                Color32[] pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        int dx = x < radius ? radius - x : x >= size - radius ? x - (size - radius - 1) : 0;
                        int dy = y < radius ? radius - y : y >= size - radius ? y - (size - radius - 1) : 0;
                        bool inside = dx * dx + dy * dy <= radius * radius;
                        pixels[y * size + x] = inside ? white : clear;
                    }
                }
                texture.SetPixels32(pixels);
                texture.Apply();
                texture.hideFlags = HideFlags.DontSave;
                roundedSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100.0f, 0,
                    SpriteMeshType.FullRect, new Vector4(18, 18, 18, 18));
                return roundedSprite;
            }
        }

        private static void Clear(Transform root)
        {
            for (int index = root.childCount - 1; index >= 0; index--)
            {
                GameObject child = root.GetChild(index).gameObject;
                child.SetActive(false);
                UnityEngine.Object.Destroy(child);
            }
        }
    }
}
