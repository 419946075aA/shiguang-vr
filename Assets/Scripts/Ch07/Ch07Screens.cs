using System;
using System.Collections.Generic;
using System.Linq;
using Shiguang.Ch03;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shiguang.Ch07
{
    public sealed partial class Ch07Chapter
    {
        private void BuildScreens()
        {
            tcsPage = Page(tcsCanvas, "TCS Page", new Vector2(1920, 1080));
            dataPage = Page(dataCanvas, "Data Page", new Vector2(1920, 1080));
            netPage = Page(netCanvas, "Net Page", new Vector2(1920, 1080));
            scannerPage = Page(scannerCanvas, "Scanner Page", new Vector2(1280, 1024));
            phonePage = Page(phoneCanvas, "Phone Page", new Vector2(1080, 2400));
            intercomPage = Page(intercomCanvas, "Intercom Page", new Vector2(640, 360));
            if (endingCanvas != null)
            {
                ui.Button(endingCanvas.transform, "返回大厅", new Vector2(-260, -430), new Vector2(420, 90), ReturnToShell, "7FA7C9", 34, true);
                ui.Button(endingCanvas.transform, "再走一遍", new Vector2(260, -430), new Vector2(420, 90), Restart, "1B232D", 34, false);
                endingCanvas.SetActive(false);
            }
        }

        private RectTransform Page(GameObject canvas, string name, Vector2 size)
        {
            if (canvas == null) return null;
            return ui.Panel(canvas.transform, name, Vector2.zero, size, null);
        }

        private void RenderAll()
        {
            RenderTcs();
            RenderData();
            RenderNet();
            RenderScanner();
            RenderPhone();
            RenderIntercom();
            UpdateHud();
        }

        private void RenderTcs()
        {
            if (tcsPage == null) return;
            Clear(tcsPage);
            Backdrop(tcsPage, stackTexture, 0.10f);
            Card(tcsPage, "Top", new Vector2(0, 470), new Vector2(1800, 74), "070A0F");
            Text(tcsPage, "观测控制台 v3.2", new Vector2(-600, 478), new Vector2(600, 42), 30, "F0C96A", false, sans);
            Text(tcsPage, "云岭观测站 · TCS", new Vector2(470, 478), new Vector2(500, 36), 22, "98A6B2", false, sans);
            Pill(tcsPage, state.scheduled ? "导星 待机" : "导星 未锁", new Vector2(620, 360), new Vector2(170, 40), "101A22", state.scheduled ? "7FD6A8" : "E8B23A");
            Pill(tcsPage, state.cloudAlarm ? "云量 6/8 超限" : "云量 " + state.cloudLevel + "/8", new Vector2(790, 360), new Vector2(190, 40), state.cloudAlarm ? "2A1C18" : "101A22", state.cloudAlarm ? "D0483C" : "7FD6A8");
            Line(tcsPage, new Vector2(0, 430), new Vector2(1800, 1), "2A3540");

            if (tcsView == 0)
            {
                Card(tcsPage, "QueueCard", new Vector2(-500, 165), new Vector2(820, 510), "070C11");
                ui.Panel(tcsPage, "QueueAccent", new Vector2(-902, 165), new Vector2(4, 480), "F0C96A");
                Text(tcsPage, "今晚任务队列", new Vector2(-690, 370), new Vector2(500, 44), 32, "E8E6E1", false, serif);
                Text(tcsPage, "NIGHT PLAN / 6 TARGETS", new Vector2(-690, 335), new Vector2(400, 24), 15, "8B7A52", false);
                string[] rows =
                {
                    "1   GL-14            20:50     6×300s",
                    "2   GL-15            21:20     6×300s",
                    "3   GL-16            21:50     6×300s",
                    "4   GL-18            00:40     6×300s",
                    "5   M31 补拍         01:20     3×600s",
                    "6   巡天收尾 GL-17   未排入    —"
                };
                for (int index = 0; index < rows.Length; index++)
                {
                    string color = index == 5 ? "F0C96A" : "C8D0D8";
                    Text(tcsPage, rows[index], new Vector2(-500, 285 - index * 50), new Vector2(760, 36), 21, color, false, sans);
                }
                Card(tcsPage, "Sys", new Vector2(380, 250), new Vector2(560, 300), "0B1118");
                Text(tcsPage, "系统提示\n\nGL-17 天区今晚 22:10 过中天\n可用窗口 22:10–01:30\n云量 1/8（可用）", new Vector2(380, 250), new Vector2(480, 250), 24, "8FB7D4", false, sans);
                Card(tcsPage, "Cloud", new Vector2(650, 0), new Vector2(400, 160), "0B1118");
                Text(tcsPage, "云量计 · 过去 4h / 外推 2h", new Vector2(650, 50), new Vector2(340, 24), 16, "98A6B2", false);
                Bar(tcsPage, new Vector2(610, 15), new Vector2(300, 8), Mathf.Clamp01(state.cloudLevel / 8.0f), "7FD6A8", "26323C");
                Bar(tcsPage, new Vector2(610, -15), new Vector2(300, 8), Mathf.Clamp01((state.cloudLevel + 1) / 8.0f), "E8B23A", "26323C");
                Bar(tcsPage, new Vector2(610, -45), new Vector2(300, 8), 0.75f, "D0483C", "26323C");
                Text(tcsPage, "20:00 1/8      22:40 3/8      01:40 6/8", new Vector2(650, -75), new Vector2(340, 20), 13, "6F7B88", true);

                Btn(tcsPage, state.gl18Delayed ? "GL-18 已延后" : "GL-18 → 延后到明晚", new Vector2(-520, -120), new Vector2(620, 58), DelayGl18, "1B232D", true);
                Btn(tcsPage, state.gl17Moved ? "GL-17 已在第 3 位" : "GL-17 → 排到第 3 位", new Vector2(-520, -200), new Vector2(620, 58), MoveGl17, "1B232D", true);
                Btn(tcsPage, state.plan12 ? "曝光 = 12×300s" : "曝光 3×600s → 12×300s", new Vector2(-520, -280), new Vector2(620, 58), SetPlan12, "1B232D", true);
                Btn(tcsPage, "保存计划", new Vector2(330, -200), new Vector2(420, 72), SaveSchedule, "7FA7C9", true);
                Text(tcsPage, "等待期日常 " + InteractionCount + "/4 · 至少 2 项", new Vector2(-500, -70), new Vector2(600, 26), 17,
                    InteractionCount >= 2 ? "7FD6A8" : "E8B23A", false);
                Btn(tcsPage, "结束夜班", new Vector2(620, -330), new Vector2(320, 50), FinishNight, "1B232D", true);
                Text(tcsPage, state.scheduled ? "计划已写入 11/21 夜班" : "按现有排期，GL-17 会被挤到 00:40 之后。",
                    new Vector2(0, -390), new Vector2(1500, 44), 22, state.scheduled ? "8FBF9A" : "C9A46A", true);
            }
            else if (tcsView == 1)
            {
                Text(tcsPage, "GL-17 · 导星 / 曝光", new Vector2(-620, 380), new Vector2(800, 48), 32, "E8E6E1", false, serif);
                Text(tcsPage, "赤经 05h35m17s    赤纬 −05°23′\n指向误差 0.8″    导星 锁定\n云量 " + (state.cloudAlarm ? "6/8 超限" : "1/8 可用"), new Vector2(-620, 300), new Vector2(800, 130), 25, "C8D0D8", false, sans);
                Card(tcsPage, "Frames", new Vector2(300, 240), new Vector2(620, 280), "0B1118");
                Text(tcsPage, "帧  " + state.frames + " / 12", new Vector2(300, 300), new Vector2(520, 60), 40, "F0C96A", true, sans);
                Bar(tcsPage, new Vector2(300, 250), new Vector2(420, 12), Mathf.Clamp01(state.frames / 12.0f), "F0C96A", "2A3440");
                Text(tcsPage, state.cloudAborted ? "曝光已中止" : state.frames == 0 ? "等待开始" : state.frames >= 12 ? "曝光完成" : "曝光中 · 每帧 300s", new Vector2(300, 210), new Vector2(520, 50), 24, "8FB7D4", true, sans);
                if (state.frames == 0 || (!state.exposureStarted && !state.cloudAborted && !state.badExposure))
                    Btn(tcsPage, "开始导星 / 曝光", new Vector2(300, 70), new Vector2(460, 70), StartExposure, "7FA7C9", true);
                if (state.cloudAborted)
                    Text(tcsPage, "已中止，保留 7/12 帧。没有“重来”按钮。", new Vector2(-100, -90), new Vector2(1200, 50), 26, "C9A46A", true);
                if (state.badExposure)
                    Text(tcsPage, "12 帧完成，但后 5 帧被云遮住。", new Vector2(-100, -90), new Vector2(1200, 50), 26, "C9A46A", true);
                Btn(tcsPage, "去数据工作站", new Vector2(-620, -260), new Vector2(420, 60), () => { dataView = 4; RenderData(); }, "1B232D", true);
                if (state.submitted)
                {
                    Btn(tcsPage, "关闭圆顶", new Vector2(-620, -350), new Vector2(420, 60), CloseDome, "1B232D", true);
                    Btn(tcsPage, "进入天亮收尾", new Vector2(300, -350), new Vector2(420, 60), () => { tcsView = 3; RenderTcs(); }, "7FA7C9", true);
                }
                else
                    Btn(tcsPage, "结束夜班", new Vector2(620, -430), new Vector2(320, 50), FinishNight, "1B232D", true);
            }
            else if (tcsView == 2)
            {
                Card(tcsPage, "Alarm", new Vector2(0, 150), new Vector2(1600, 360), "231C1C");
                Text(tcsPage, "01:40  ·  云量超限", new Vector2(0, 250), new Vector2(1400, 60), 40, "D0483C", true, sans);
                Text(tcsPage, "云量计从 2/8 升到 6/8。已完成 7 帧，第 8 帧进行中。\n建议中止曝光。没有完美通关，只有 7 帧。",
                    new Vector2(0, 120), new Vector2(1400, 120), 27, "E8E6E1", true);
                Btn(tcsPage, "中止当前曝光，保留 7 帧", new Vector2(-360, -90), new Vector2(620, 70), AbortExposure, "D0483C", true);
                Btn(tcsPage, "继续曝光", new Vector2(360, -90), new Vector2(460, 70), ContinueExposure, "1B232D", true);
                Text(tcsPage, "系统：中止后指向保持，02:00 圆顶开始关闭。", new Vector2(0, -210), new Vector2(1400, 44), 22, "98A6B2", true);
            }
            else
            {
                Text(tcsPage, "天亮", new Vector2(0, 300), new Vector2(800, 60), 44, "E8E6E1", true, serif);
                Text(tcsPage, "05:40 云散，06:50 天光。关闭圆顶，把夜班交出去。", new Vector2(0, 210), new Vector2(1400, 50), 26, "C8D0D8", true);
                Btn(tcsPage, state.domeClosed ? "圆顶已关闭" : "关闭圆顶", new Vector2(0, 50), new Vector2(480, 70), CloseDome, "7FA7C9", true);
                Btn(tcsPage, "结束夜班", new Vector2(0, -60), new Vector2(480, 60), FinishNight, "1B232D", true);
            }
        }

        private void RenderData()
        {
            if (dataPage == null) return;
            Clear(dataPage);
            Backdrop(dataPage, stackTexture, 0.06f);
            Card(dataPage, "Top", new Vector2(0, 470), new Vector2(1800, 74), "080B0E");
            Text(dataPage, "图像查看器 2.4   /   堆叠工具 1.8", new Vector2(-480, 478), new Vector2(800, 42), 28, "BFD4E6", false, sans);
            Text(dataPage, "\\\\obs\\data\\2026\\1121\\", new Vector2(520, 478), new Vector2(620, 36), 21, "7F93A5", false, sans);
            Pill(dataPage, "证据 " + EvidenceCount + "/4", new Vector2(690, 360), new Vector2(140, 38), "0F1720", EvidenceCount >= 4 ? "7FD6A8" : "E8B23A");
            Pill(dataPage, state.stackDone ? "SNR 11.8" : "SNR --", new Vector2(840, 360), new Vector2(140, 38), "0F1720", state.stackDone ? "7FD6A8" : "6F7B88");
            Line(dataPage, new Vector2(0, 430), new Vector2(1800, 1), "26323C");
            Tabs(dataPage, new[] { "文件", "观测本", "底片", "查看器", "堆叠", "叠合" }, new[] { 0, 1, 2, 6, 4, 5 }, dataView,
                value => { dataView = value; RenderData(); });

            if (dataView == 0)
            {
                Text(dataPage, "共享盘  \\\\obs", new Vector2(-500, 335), new Vector2(600, 44), 30, "E8E6E1", false, serif);
                string[] files =
                {
                    "archive/scan/        胶片扫描件 001–030（017 缺失）",
                    "archive/book/1996/03/  1996 年 3 月观测本",
                    "users/zhouqm/未提交/   只读 · 师傅个人目录",
                    "data/2026/1121/        今晚原始帧",
                    "data/2026/1121/evidence/  证据篮"
                };
                for (int index = 0; index < files.Length; index++)
                {
                    string line = files[index];
                    Text(dataPage, line, new Vector2(-480, 280 - index * 64), new Vector2(900, 44), 21,
                        index == 2 ? "F0C96A" : "C8D0D8", false, sans);
                }
                Btn(dataPage, "打开 archive/scan", new Vector2(-620, -210), new Vector2(480, 60), OpenScanFolder, "1B232D", true);
                Btn(dataPage, "打开 archive/book", new Vector2(-100, -210), new Vector2(480, 60), OpenBook, "1B232D", true);
                Btn(dataPage, "打开 users/zhouqm", new Vector2(420, -210), new Vector2(480, 60), OpenPlateSource, "1B232D", true);
                Card(dataPage, "PreviewCard", new Vector2(560, 150), new Vector2(460, 380), "0B1218");
                RectTransform preview = ui.Panel(dataPage, "Preview", new Vector2(560, 165), new Vector2(380, 300), null);
                RawImage previewImage = preview.gameObject.AddComponent<RawImage>();
                previewImage.texture = stackTexture;
                previewImage.color = new Color(1, 1, 1, 0.85f);
                previewImage.raycastTarget = false;
                Text(dataPage, "GL17 · 1996 底片 / 2026 合成", new Vector2(560, -15), new Vector2(400, 30), 18, "7FA7C9", true);
                Text(dataPage, "证据篮  " + EvidenceCount + " / 4     ·     " + (state.stackDone ? "堆叠完成" : "待堆叠"), new Vector2(0, -340), new Vector2(1400, 44), 22, "8FBF9A", true, sans);
                if (state.submitted)
                    Btn(dataPage, state.handover ? "交接已写：下一班仍有人" : "给下一班的交接.txt", new Vector2(0, -430), new Vector2(700, 52), WriteHandover, "1B232D", true);
            }
            else if (dataView == 1)
            {
                Text(dataPage, "1996 年 3 月观测本 · 第 3 册 · p14", new Vector2(0, 380), new Vector2(1400, 46), 28, "E8E6E1", true, serif);
                Card(dataPage, "Paper", new Vector2(-180, 20), new Vector2(980, 640), "E8E1D2");
                Text(dataPage, "1996.3.14   视宁度 1.8   透明度 良\n目标 GL-17   曝光 3×600s\n\n暗弱源，位置 05h35m17s  −05°23′\n未确认，待复核。\n\n" + (state.bookEnhanced ? "17 号  待复核（勿清）\n（旁边有一处被擦掉的铅笔印）" : "（铅笔字迹很淡，需要增强）"),
                    new Vector2(-180, 20), new Vector2(880, 580), 28, state.bookEnhanced ? "4A4032" : "6F6556", false, serif);
                Btn(dataPage, state.bookEnhanced ? "已增强" : "旋转 / 增强", new Vector2(650, 170), new Vector2(360, 60), EnhanceBook, "1B232D", true);
                Btn(dataPage, "标记为证据", new Vector2(650, 80), new Vector2(360, 60), MarkBook, "7FA7C9", true);
                Btn(dataPage, "返回文件", new Vector2(650, -10), new Vector2(360, 52), () => { dataView = 0; RenderData(); });
            }
            else if (dataView == 2)
            {
                Text(dataPage, "\\\\obs\\archive\\scan\\", new Vector2(-600, 380), new Vector2(900, 44), 28, "E8E6E1", false, sans);
                for (int index = 0; index < 12; index++)
                {
                    int num = index + 1;
                    string label = num.ToString("000") + (num == 17 ? "  ✗ 0 字节" : "  ✓");
                    Text(dataPage, label, new Vector2(-600 + (index % 3) * 330, 300 - (index / 3) * 62), new Vector2(300, 40), 23,
                        num == 17 ? "D0483C" : "9FB4C4", false, sans);
                }
                Card(dataPage, "Detail", new Vector2(380, 130), new Vector2(620, 320), "231C1C");
                Text(dataPage, "017.tmp\n0 字节\n备注：扫描中断\n来源：\\\\obs\\users\\zhouqm\\未提交\\GL17_960314.tif",
                    new Vector2(380, 130), new Vector2(520, 280), 24, "E8E6E1", false, sans);
                Btn(dataPage, "查看 017 来源", new Vector2(380, -100), new Vector2(420, 60), OpenPlateSource, "7FA7C9", true);
                Btn(dataPage, "在查看器中打开 1996 底片", new Vector2(380, -185), new Vector2(420, 52), OpenViewer, "1B232D", true);
                Btn(dataPage, "返回文件", new Vector2(380, -260), new Vector2(420, 48), () => { dataView = 0; RenderData(); });
            }
            else if (dataView == 3)
            {
                Text(dataPage, "\\\\obs\\users\\zhouqm\\未提交\\", new Vector2(-500, 380), new Vector2(1000, 44), 26, "F0C96A", false, sans);
                Card(dataPage, "Note", new Vector2(-180, 120), new Vector2(900, 470), "E8E1D2");
                Text(dataPage, "给望舒.txt\n\n望舒：\n第 17 号我拍到了，没交。2003 年他们要清，我拦不住，就先自己留着。\n你要是哪天复核，别署我的名，也别跟站里吵。\n星星在那儿，不在纸上。\n\n——启明  2023.3.1",
                    new Vector2(-180, 120), new Vector2(800, 410), 26, "4A4032", false, serif);
                Btn(dataPage, "阅读 GL17_960314.tif 并复制底片", new Vector2(600, 150), new Vector2(460, 64), CopyPlate, "7FA7C9", true);
                Btn(dataPage, "阅读给望舒.txt", new Vector2(600, 60), new Vector2(460, 56), ReadNote, "1B232D", true);
                Btn(dataPage, "返回文件", new Vector2(600, -30), new Vector2(460, 52), () => { dataView = 0; RenderData(); });
            }
            else if (dataView == 4)
            {
                Text(dataPage, "堆叠工具 1.8 · GL-17", new Vector2(-600, 380), new Vector2(800, 46), 30, "E8E6E1", false, serif);
                int total = Mathf.Max(state.frames, 7);
                for (int index = 0; index < total; index++)
                {
                    int frame = index + 1;
                    bool bad = frame == 4;
                    bool included = !bad || state.frame4Included;
                    Text(dataPage, (included ? "● " : "○ ") + "GL17_" + frame.ToString("0000") + (bad ? "  ⚠ 拖线" : string.Empty),
                        new Vector2(-620 + (index % 4) * 350, 280 - (index / 4) * 62), new Vector2(330, 40), 22,
                        bad ? "D0483C" : included ? "C8D0D8" : "6F7B88", false, sans);
                }
                Btn(dataPage, state.frame4Included ? "取消勾选第 4 帧" : "第 4 帧已取消", new Vector2(-500, 40), new Vector2(420, 58), ToggleFrame4, "1B232D", true);
                Btn(dataPage, state.stackDone ? "堆叠完成" : "对齐 / 叠加", new Vector2(0, 40), new Vector2(420, 58), RunStack, "7FA7C9", true);
                Text(dataPage, state.stackDone ? "GL17_stack.fits · SNR 11.8 · 7 帧" : "帧数 " + state.frames + " · 剔除第 4 帧后叠加",
                    new Vector2(300, -60), new Vector2(700, 44), 24, state.stackDone ? "8FBF9A" : "C9A46A", true, sans);
                Btn(dataPage, "去叠合", new Vector2(0, -150), new Vector2(300, 56), () => { dataView = 5; RenderData(); });
            }
            else if (dataView == 5)
            {
                RenderOverlay();
            }
            else
            {
                RenderViewer();
            }
        }

        private void RenderViewer()
        {
            Text(dataPage, "图像查看器 2.4 · GL17_960314.tif", new Vector2(-450, 380), new Vector2(900, 44), 30, "E8E6E1", false, serif);
            Text(dataPage, "1996-03-14 · 4096×4096 · 负片扫描 · 只读", new Vector2(-450, 340), new Vector2(800, 28), 18, "7F93A5", false);
            RectTransform frame = Card(dataPage, "Viewer", new Vector2(-300, 35), new Vector2(860, 640), "05070A");
            frame.gameObject.AddComponent<RectMask2D>();
            RectTransform imageRect = ui.Panel(frame, "Image", Vector2.zero, new Vector2(760, 560), null);
            RawImage image = imageRect.gameObject.AddComponent<RawImage>();
            image.texture = state.viewerInverted ? platePositive : plateNegative;
            float contrast = 0.55f + state.viewerContrast / 200.0f;
            image.color = new Color(contrast, contrast, contrast, 1.0f);
            image.raycastTarget = false;
            imageRect.localScale = Vector3.one * (1.0f + (state.viewerZoom - 1) * 0.18f);
            imageRect.localRotation = Quaternion.Euler(0, 0, 90.0f * state.viewerRotation);
            if (state.marked)
                Text(frame, "＋", Vector2.zero, new Vector2(120, 120), 70, "F0C96A", true);
            Text(dataPage, "缩放 " + state.viewerZoom + "×   旋转 " + (state.viewerRotation * 90) + "°   对比度 " + state.viewerContrast + "%",
                new Vector2(420, 300), new Vector2(520, 40), 20, "BFD4E6", false);
            Btn(dataPage, state.viewerInverted ? "已反相" : "反相显示", new Vector2(420, 230), new Vector2(320, 44), ToggleViewerInvert, "1B232D", true);
            Btn(dataPage, "放大 +", new Vector2(260, 160), new Vector2(150, 44), () => ViewerZoom(1), "1B232D", true);
            Btn(dataPage, "缩小 −", new Vector2(430, 160), new Vector2(150, 44), () => ViewerZoom(-1), "1B232D", true);
            Btn(dataPage, "旋转 +90°", new Vector2(600, 160), new Vector2(180, 44), ViewerRotate, "1B232D", true);
            Btn(dataPage, "对比度 +", new Vector2(260, 95), new Vector2(150, 44), () => ViewerContrast(10), "1B232D", true);
            Btn(dataPage, "对比度 −", new Vector2(430, 95), new Vector2(150, 44), () => ViewerContrast(-10), "1B232D", true);
            Btn(dataPage, "叠加 2026", new Vector2(600, 95), new Vector2(180, 44), () => { if (state.stackDone) dataView = 5; else Hint("先完成堆叠，才有 2026 合成图。"); RenderData(); }, "1B232D", true);
            Btn(dataPage, "标记目标", new Vector2(260, 20), new Vector2(150, 44), MarkTarget, "7FA7C9", true);
            Btn(dataPage, "返回文件", new Vector2(600, 20), new Vector2(180, 44), () => { dataView = 0; RenderData(); }, "1B232D", true);
            Text(dataPage, state.aligned ? "对齐残差 0.4 px · 05h35m17s −05°23′" : "叠加后可微调到 (3,1) / 0.3°。",
                new Vector2(420, -80), new Vector2(500, 44), 19, state.aligned ? "8FBF9A" : "6F7B88", true);
        }

        private void RenderOverlay()
        {
            if (stackTexture == null || plateNegative == null || platePositive == null)
                CreateTextures();
            if (stackTexture == null)
                stackTexture = CreateStarField(false, true);
            if (plateNegative == null)
                plateNegative = CreateStarField(false, false);
            if (platePositive == null)
                platePositive = CreateStarField(true, false);
            Text(dataPage, "叠合 1996 / 2026", new Vector2(-650, 380), new Vector2(700, 46), 32, "E8E6E1", false, serif);
            if (!state.stackDone)
            {
                Text(dataPage, "先完成堆叠，才有 2026 合成图。", new Vector2(0, 80), new Vector2(1000, 50), 28, "C9A46A", true);
                Btn(dataPage, "去堆叠", new Vector2(0, -20), new Vector2(300, 60), () => { dataView = 4; RenderData(); });
                return;
            }
            RectTransform frame = Card(dataPage, "Images", new Vector2(-260, 40), new Vector2(900, 720), "05070A");
            RectTransform baseRect = ui.Panel(frame, "2026", new Vector2(0, 0), new Vector2(700, 700), null);
            RawImage baseImage = baseRect.gameObject.AddComponent<RawImage>();
            if (baseImage == null)
            {
                Debug.Log("CH07_RAWIMAGE_NULL");
                return;
            }
            baseImage.texture = stackTexture;
            baseImage.raycastTarget = false;
            RectTransform overRect = ui.Panel(frame, "1996", new Vector2(state.offsetX * 1.5f, state.offsetY * 1.5f), new Vector2(700, 700), null);
            RawImage overImage = overRect.gameObject.AddComponent<RawImage>();
            overImage.texture = state.overlayInverted ? platePositive : plateNegative;
            overImage.color = new Color(1, 1, 1, state.overlayOn ? state.opacity / 100f : 0.0f);
            overImage.raycastTarget = false;
            overRect.localRotation = Quaternion.Euler(0, 0, state.rotation * 0.1f);
            if (state.marked)
            {
                Text(frame, "＋", new Vector2(0, 0), new Vector2(120, 120), 70, "F0C96A", true);
                Text(frame, "05h35m17s  −05°23′", new Vector2(0, -350), new Vector2(600, 40), 22, "F0C96A", true, sans);
            }
            Text(dataPage, "对齐残差  " + (state.aligned ? "0.4 px" : "—"), new Vector2(640, 270), new Vector2(500, 48), 24, state.aligned ? "8FBF9A" : "C9A46A", false, sans);
            Btn(dataPage, state.overlayInverted ? "已反相" : "反相显示", new Vector2(640, 190), new Vector2(320, 52), InvertPlate, "1B232D", true);
            Btn(dataPage, state.overlayOn ? "已叠加" : "叠加 2026 底图", new Vector2(640, 120), new Vector2(320, 52), ToggleOverlay, "1B232D", true);
            Btn(dataPage, "不透明度 " + state.opacity + "%", new Vector2(640, 45), new Vector2(320, 48), () => AdjustOpacity(state.opacity < 50 ? 10 : -10), "1B232D", true);
            Btn(dataPage, "旋转 " + (state.rotation * 0.1f).ToString("0.0") + "°", new Vector2(640, -25), new Vector2(320, 48), () => AdjustRotation(state.rotation < 3 ? 1 : -1), "1B232D", true);
            Btn(dataPage, "偏移 X " + state.offsetX + "   Y " + state.offsetY, new Vector2(640, -95), new Vector2(320, 48), () => { AdjustX(state.offsetX < 3 ? 1 : -1); }, "1B232D", true);
            Btn(dataPage, "微调 Y", new Vector2(640, -165), new Vector2(320, 44), () => AdjustY(state.offsetY < 1 ? 1 : -1), "1B232D", true);
            Btn(dataPage, state.marked ? "已标记目标" : "标记目标", new Vector2(640, -245), new Vector2(320, 52), MarkTarget, "7FA7C9", true);
            Btn(dataPage, state.compareEvidence ? "已导出对比图" : "导出对比图", new Vector2(640, -315), new Vector2(320, 52), ExportCompare, "7FA7C9", true);
            Btn(dataPage, "去复核", new Vector2(640, -390), new Vector2(320, 48), () => { netView = 5; RenderNet(); }, "1B232D", true);
        }

        private void RenderNet()
        {
            if (state.submitted && netView == 5) netView = 6;
            if (netPage == null) return;
            Clear(netPage);
            Card(netPage, "Top", new Vector2(0, 470), new Vector2(1800, 74), "E4DED2");
            Text(netPage, "站务通 · 内网", new Vector2(-680, 478), new Vector2(500, 42), 28, "2A3440", false, serif);
            Text(netPage, state.submitted ? "清理任务已挂起" : "倒计时 47:38:12", new Vector2(650, 478), new Vector2(400, 36), 20, "9B4A3A", false, sans);
            Line(netPage, new Vector2(0, 430), new Vector2(1800, 2), "A99E8C");
            Pill(netPage, "OBS 局域网 · 无外网", new Vector2(700, 360), new Vector2(230, 36), "D8D0C2", "6C6357");
            Pill(netPage, "未读 1", new Vector2(850, 360), new Vector2(100, 36), "9B4A3A", "F4E8E2");
            Tabs(netPage, new[] { "收件箱", "日志", "复核" }, new[] { 0, 1, 5 }, netView,
                value => { netView = value; RenderNet(); }, true, -420, 230);

            if (netView == 0)
            {
                Card(netPage, "Rail", new Vector2(-790, 10), new Vector2(240, 780), "D8D0C2");
                Text(netPage, "文件夹", new Vector2(-790, 350), new Vector2(180, 32), 19, "6C6357", true);
                BtnLight(netPage, "收件箱  3", new Vector2(-790, 295), new Vector2(200, 46), () => { }, true);
                BtnLight(netPage, "已发送", new Vector2(-790, 235), new Vector2(200, 42), () => { });
                BtnLight(netPage, "罗敏", new Vector2(-790, 180), new Vector2(200, 42), () => { });
                BtnLight(netPage, "系统", new Vector2(-790, 125), new Vector2(200, 42), () => { });
                Text(netPage, "OBS 局域网\n1994—2026", new Vector2(-790, -250), new Vector2(190, 70), 17, "8B8070", true);
            }

            if (netView == 0)
            {
                if (mailPage == 0)
                {
                    MailRow(0, "总部档案组", "历史档案清理规则（第二批）", "12/18 08:02", "GL-17 被列入 48 小时清理清单", "cleanup", "档", true);
                    MailRow(1, "赵启元", "下月起无人值守，请做好交接", "12/16 15:40", "交接文档写好了吗？", "master", "赵", false);
                    MailRow(2, "陈守田（老陈）", "锅炉检修", "12/20 09:11", "又及：你们那屋最冷，多盖点。", "chen", "陈", false);
                }
                else
                {
                    MailRow(0, "小吴", "请教：手机能拍深空吗", "12/19 21:33", "她回了 800 字，这是唯一一封长信。", "wu", "吴", false);
                    MailRow(1, "周启明（旧邮件）", "关于第 17 号", "1996-03-15", "“等 2000 年口径更大的镜子再拍。”", "zhou_old", "周", false);
                    MailRow(2, "总部值班自动回执", "GL-17 复核回执", "06:00", "（结局 A 才会真正到达）", "hq", "总", false);
                }
                Card(netPage, "Reading", new Vector2(650, 110), new Vector2(540, 540), "F2EEE4");
                Pill(netPage, "阅读预览", new Vector2(650, 340), new Vector2(160, 34), "D8D0C2", "6C6357");
                if (mailPage == 0)
                {
                    Text(netPage, "总部档案组\n12/18 08:02\n\n历史档案清理规则（第二批）\n\nGL-17 巡天格 / 1996-03-14\n玻璃底片 1 张 / 扫描件缺失\n理由：日志显示为底片划痕\n处理：清理\n\n附件 清理清单_第二批.txt",
                        new Vector2(650, 120), new Vector2(460, 420), 22, "4A4032", false);
                    BtnLight(netPage, "打开清理清单", new Vector2(650, -110), new Vector2(300, 50), () => OpenMail("cleanup"), true);
                }
                else
                {
                    Text(netPage, "第 2 页 · 本章关键 6 封\n\n小吴：手机能拍深空吗？\n周启明：第 17 号我建议保留。\n总部：回执将在 06:00 到达。",
                        new Vector2(650, 120), new Vector2(460, 300), 22, "4A4032", false);
                    BtnLight(netPage, "打开小吴邮件", new Vector2(650, -110), new Vector2(300, 50), () => OpenMail("wu"), true);
                }
                Text(netPage, "共 23 封 · 本页 3 封 · 关键 6 封", new Vector2(-300, -390), new Vector2(700, 40), 20, "6C6357", true, sans);
                BtnLight(netPage, mailPage == 0 ? "下一页  ·  小吴 / 周启明 / 总部" : "上一页  ·  档案组 / 站长 / 老陈",
                    new Vector2(-180, -200), new Vector2(790, 44), OpenMoreMail);
            }
            else if (netView == 1)
            {
                Text(netPage, "观测日志系统 v1.9 · 历史检索", new Vector2(-560, 370), new Vector2(900, 44), 28, "2A3440", false, serif);
                Card(netPage, "Log", new Vector2(0, 150), new Vector2(1500, 380), "F2EEE4");
                Text(netPage, "1996-03-14 23:52  zhouqiming  提交\n视宁度 1.8 / 透明度 良 / 目标 GL-17\n曝光 3×600s\n备注：暗弱源，位置 05h35m17s −05°23′，未确认，待复核",
                    new Vector2(0, 170), new Vector2(1380, 300), 26, "4A4032", false, sans);
                BtnLight(netPage, "修订历史", new Vector2(-320, -100), new Vector2(380, 58), OpenRevision);
                Btn(netPage, "复核申请", new Vector2(120, -100), new Vector2(380, 58), () => { netView = 5; RenderNet(); }, "2A3440", true);
                Text(netPage, "1996 年的日志被 2003 年批量改过。原始观测本可能是唯一反证。", new Vector2(0, -210), new Vector2(1400, 44), 23, "6C6357", true);
            }
            else if (netView == 2)
            {
                RenderMailDetail();
            }
            else if (netView == 3)
            {
                Text(netPage, "修订历史 · 1996-03-14", new Vector2(-560, 370), new Vector2(900, 44), 28, "2A3440", false, serif);
                string[] rows =
                {
                    "1996-03-14 23:52   zhouqiming     提交      —",
                    "2003-11-06 10:14   archive_batch  修改备注  （空）",
                    "                   → 底片划痕，已排除"
                };
                for (int index = 0; index < rows.Length; index++)
                    Text(netPage, rows[index], new Vector2(-600, 280 - index * 60), new Vector2(1300, 42), 23, "4A4032", false, sans);
                Card(netPage, "Batch", new Vector2(0, -40), new Vector2(1400, 260), "E4DED2");
                Text(netPage, "archive_batch · 2003-11-06\n一次性修改 17 条备注：未确认 → 已排除，理由栏全空\n“本批为 2003 年档案整理时统一处理”",
                    new Vector2(0, -40), new Vector2(1280, 210), 24, "4A4032", false, sans);
                Btn(netPage, state.revisionEvidence ? "已导出" : "导出修订记录", new Vector2(-260, -290), new Vector2(420, 60), ExportRevision, "2A3440", true);
                Btn(netPage, "返回日志", new Vector2(260, -290), new Vector2(380, 58), () => { netView = 1; RenderNet(); });
            }
            else if (netView == 5)
            {
                Text(netPage, "GL-17 复核申请", new Vector2(-560, 370), new Vector2(900, 44), 28, "2A3440", false, serif);
                Text(netPage, "证据附件  " + EvidenceCount + " / 4\n修订记录 · 观测本 · 第 17 号底片 · 对比图\n坐标 05h35m17s −05°23′", new Vector2(-560, 280), new Vector2(800, 150), 22, "4A4032", false, sans);
                Text(netPage, "结论", new Vector2(-600, 140), new Vector2(200, 36), 22, "6C6357", false);
                Btn(netPage, state.conclusion == "real" ? "● 确认为真实天体（变源）" : "○ 确认为真实天体（变源）", new Vector2(-250, 80), new Vector2(600, 52), () => SetConclusion(0), "2A3440", state.conclusion == "real");
                Btn(netPage, state.conclusion == "unconfirmed" ? "● 仍无法确认" : "○ 仍无法确认", new Vector2(-250, 20), new Vector2(600, 48), () => SetConclusion(1), "2A3440", state.conclusion == "unconfirmed");
                Btn(netPage, state.conclusion == "flaw" ? "● 确认为瑕疵" : "○ 确认为瑕疵", new Vector2(-250, -40), new Vector2(600, 48), () => SetConclusion(2), "2A3440", state.conclusion == "flaw");
                Text(netPage, "署名", new Vector2(350, 140), new Vector2(200, 36), 22, "6C6357", false);
                Btn(netPage, "沈望舒", new Vector2(550, 80), new Vector2(320, 48), () => SetSignature(0), "2A3440", state.signature == "solo");
                Btn(netPage, "沈望舒、周启明（联合）", new Vector2(550, 20), new Vector2(320, 48), () => SetSignature(1), "2A3440", state.signature == "joint");
                Btn(netPage, "周启明（已故，补记）", new Vector2(550, -40), new Vector2(320, 48), () => SetSignature(2), "2A3440", state.signature == "zhou");
                Text(netPage, "抄送", new Vector2(-600, -120), new Vector2(200, 36), 22, "6C6357", false);
                Btn(netPage, "总部档案组", new Vector2(-250, -175), new Vector2(420, 48), () => SetCc(0), "2A3440", state.cc == "hq");
                Btn(netPage, "仅站内归档", new Vector2(220, -175), new Vector2(420, 48), () => SetCc(1), "2A3440", state.cc == "internal");
                Btn(netPage, "提交复核", new Vector2(0, -300), new Vector2(520, 66), SubmitReview, "7FA7C9", true);
                Text(netPage, state.submitted ? "已受理 #20261122-0017" : "提交后 48 小时倒计时挂起，清理任务暂停。",
                    new Vector2(0, -385), new Vector2(1300, 36), 21, state.submitted ? "3F7A58" : "6C6357", true);
            }
            else if (netView == 6)
            {
                Text(netPage, "复核申请 #20261122-0017", new Vector2(0, 300), new Vector2(1200, 50), 32, "2A3440", true, serif);
                Text(netPage, "已受理，清理任务已挂起。\n回执将在 06:00 卫星链路恢复后发出。\n\n站务通：发送按钮对 zhouqiming@ 亮起。",
                    new Vector2(0, 150), new Vector2(1200, 300), 26, "4A4032", true);
                Btn(netPage, "给 zhouqiming@ 写信", new Vector2(0, -80), new Vector2(520, 64), () => { netView = 7; RenderNet(); }, "2A3440", true);
            }
            else if (netView == 8)
            {
                Text(netPage, "更多邮件", new Vector2(-620, 370), new Vector2(600, 44), 30, "2A3440", false, serif);
                Text(netPage, "小吴  《请教：手机能拍深空吗》  12/19 21:33\n“不能。但你可以先用手机拍一张月亮。”\n\n周启明 → 当时站长  1996-03-15\n“第 17 号我建议保留，等 2000 年口径更大的镜子再拍。”\n\n站长回信  1996-03-18\n“老周，别犟，一格天区而已。”\n\n总部值班自动回执  仅在结局 A 出现。",
                    new Vector2(0, 150), new Vector2(1300, 420), 24, "4A4032", false);
                BtnLight(netPage, "返回收件箱", new Vector2(0, -260), new Vector2(380, 54), () => { netView = 0; RenderNet(); });
            }
            else
            {
                Text(netPage, "新建邮件 → zhouqiming@", new Vector2(-600, 370), new Vector2(900, 44), 28, "2A3440", false, serif);
                Text(netPage, "收件人：zhouqiming@（已停用，账号保留）\n主题：（无）", new Vector2(-600, 300), new Vector2(1000, 90), 22, "4A4032", false, sans);
                BtnLight(netPage, "① 师傅，第 17 号我拍到了。是真的。", new Vector2(0, 160), new Vector2(1200, 52), () => { state.zhouDraft = 0; SendZhou(0); });
                BtnLight(netPage, "② 师傅，你说得对，星星在那儿，不在纸上。我交上去了。", new Vector2(0, 90), new Vector2(1200, 52), () => { state.zhouDraft = 1; SendZhou(1); });
                BtnLight(netPage, "③ 师傅，我按规矩署名了。你别怪我。", new Vector2(0, 20), new Vector2(1200, 52), () => { state.zhouDraft = 2; SendZhou(2); });
                Text(netPage, state.zhouMailSent ? "该账号无人登录。邮件保留在服务器，直到账号被注销。服务器日志：已投递。" : "发送后不会有回音。",
                    new Vector2(0, -100), new Vector2(1300, 50), 23, state.zhouMailSent ? "3F7A58" : "6C6357", true);
                Btn(netPage, "返回收件箱", new Vector2(0, -300), new Vector2(380, 56), () => { netView = 0; RenderNet(); });
            }
        }

        private void RenderMailDetail()
        {
            Btn(netPage, "← 返回收件箱", new Vector2(-700, 370), new Vector2(300, 50), () => { netView = 0; RenderNet(); });
            if (selectedMail == "cleanup")
            {
                Text(netPage, "历史档案清理规则（第二批）", new Vector2(0, 300), new Vector2(1400, 50), 30, "2A3440", true, serif);
                Text(netPage, "总部档案组 · 12/18 08:02\n\n凡历史记录中标注为“未确认”且无后续复核的目标，自清单下发起 48 小时内未提交复核申请者，统一清理其底片与扫描件。\n\n附件第 17 项：\nGL-17 巡天格 / 1996-03-14 / 玻璃底片 1 张 / 扫描件缺失\n理由：日志显示为底片划痕 / 处理：清理",
                    new Vector2(0, 60), new Vector2(1400, 430), 24, "4A4032", false);
                Btn(netPage, "下载附件并申请复核", new Vector2(0, -250), new Vector2(560, 66), RequestReview, "9B4A3A", true);
            }
            else if (selectedMail == "master")
            {
                Text(netPage, "下月起无人值守，请做好交接", new Vector2(0, 300), new Vector2(1400, 50), 30, "2A3440", true, serif);
                Text(netPage, "赵启元 · 12/16 15:40\n\n小沈：下月起本站无人值守，远程排班。交接文档写好了吗？\n\n（她给站长的回信从来不超过三行。）",
                    new Vector2(0, 120), new Vector2(1400, 260), 24, "4A4032", false);
                BtnLight(netPage, "已列清单，明早提交。", new Vector2(0, -80), new Vector2(900, 52), () => ReplyMaster(0));
                BtnLight(netPage, "收到。", new Vector2(0, -150), new Vector2(900, 52), () => ReplyMaster(1));
                BtnLight(netPage, "这个站不该没人。", new Vector2(0, -220), new Vector2(900, 52), () => ReplyMaster(2));
                Text(netPage, "已回复：" + state.masterReply, new Vector2(0, -310), new Vector2(1000, 40), 22, "3F7A58", true);
            }
            else if (selectedMail == "wu")
            {
                Text(netPage, "请教：手机能拍深空吗", new Vector2(0, 300), new Vector2(1400, 50), 30, "2A3440", true, serif);
                Text(netPage, "小吴 · 12/19 21:33\n\n“沈姐，手机能拍深空吗？我看网上说可以。”\n\n她回了全章唯一一封长信：\n“不能。但你可以先用手机拍一张月亮，再拍一张圆顶。先学会记录，再谈深空。”",
                    new Vector2(0, 100), new Vector2(1400, 340), 24, "4A4032", false);
                BtnLight(netPage, "回复小吴（草稿）", new Vector2(0, -230), new Vector2(500, 52), () => Hint("已保存给小吴的草稿：先学会记录，再谈深空。"));
            }
            else if (selectedMail == "zhou_old")
            {
                Text(netPage, "关于第 17 号", new Vector2(0, 300), new Vector2(1400, 50), 30, "2A3440", true, serif);
                Text(netPage, "周启明 → 当时站长 · 1996-03-15\n\n站长：第 17 号我建议保留，等 2000 年口径更大的镜子再拍。\n\n回信 · 1996-03-18\n“老周，别犟，一格天区而已。”",
                    new Vector2(0, 100), new Vector2(1400, 320), 24, "4A4032", false);
                BtnLight(netPage, "把这段抄进交接备忘", new Vector2(0, -230), new Vector2(520, 52), () => Hint("已记下：第 17 号建议保留，等更大的镜子再拍。"));
            }
            else if (selectedMail == "hq")
            {
                Text(netPage, "总部值班自动回执", new Vector2(0, 300), new Vector2(1400, 50), 30, "2A3440", true, serif);
                Text(netPage, state.submitted
                        ? "06:00 卫星链路恢复。\n\n回执：#20261122-0017 已受理，GL-17 清理任务挂起。\n（结局 A 会由站长转发。）"
                        : "尚未到达。\n\n站内无外网，回执要等 06:00 卫星链路恢复。",
                    new Vector2(0, 100), new Vector2(1400, 320), 24, "4A4032", false);
            }
            else
            {
                Text(netPage, "锅炉检修", new Vector2(0, 300), new Vector2(1400, 50), 30, "2A3440", true, serif);
                Text(netPage, "陈守田（老陈）· 12/20 09:11\n\n小沈，锅炉检修，02:00–02:20 停暖。\n你们那屋最冷，多盖点。\n\n又及：别老吃压缩饼干。",
                    new Vector2(0, 120), new Vector2(1400, 300), 24, "4A4032", false);
                BtnLight(netPage, "接听内线（21:20）", new Vector2(0, -160), new Vector2(460, 58), () => { state.answeredChen = true; Hint("老陈：小沈，锅炉检修，两点到两点二十停暖。你们那屋最冷，多盖点。"); RenderNet(); });
                Text(netPage, state.answeredChen ? "已接听。02:00 暖气会真的停 20 分钟。" : "内线电话指示灯亮着。", new Vector2(0, -260), new Vector2(1200, 40), 22, "6C6357", true);
            }
        }

        private void RenderIntercom()
        {
            if (intercomPage == null) return;
            Clear(intercomPage);
            Card(intercomPage, "Top", new Vector2(0, 145), new Vector2(600, 54), "101820");
            Text(intercomPage, "内线电话 · OBS 三线", new Vector2(0, 152), new Vector2(540, 38), 26, "8FB7D4", true, serif);
            if (state.intercomRinging)
            {
                Card(intercomPage, "Call", new Vector2(0, 40), new Vector2(560, 130), "2A1C18");
                Text(intercomPage, "21:20  ·  来电：后勤", new Vector2(0, 70), new Vector2(500, 36), 24, "E08A4B", true);
                Text(intercomPage, "老陈", new Vector2(0, 30), new Vector2(300, 34), 22, "E8E6E1", true);
                Btn(intercomPage, "接听", new Vector2(-130, -85), new Vector2(220, 54), AnswerIntercom, "7FA7C9", true);
                Btn(intercomPage, "不接", new Vector2(130, -85), new Vector2(220, 54), DismissIntercom, "1B232D", true);
            }
            else if (state.answeredChen)
            {
                Text(intercomPage, "已接听 · 21:20\n老陈：锅炉检修，02:00–02:20 停暖。\n你们那屋最冷，多盖点。", new Vector2(0, 25), new Vector2(560, 150), 22, "C8D0D8", true);
            }
            else if (state.intercomDismissed)
            {
                Text(intercomPage, "未接来电 · 21:20 · 后勤", new Vector2(0, 20), new Vector2(560, 80), 24, "9AA1AD", true);
            }
            else
            {
                Text(intercomPage, "待机 · 21:20 会有来电", new Vector2(0, 20), new Vector2(560, 80), 24, "6F7B88", true);
            }
        }

        private void RenderScanner()
        {
            if (scannerPage == null) return;
            Clear(scannerPage);
            Card(scannerPage, "Top", new Vector2(0, 440), new Vector2(1200, 64), "101A18");
            Text(scannerPage, "ScanPro 3 · 底片库登记", new Vector2(0, 450), new Vector2(1000, 40), 28, "9FD8B8", true, sans);
            for (int index = 0; index < 30; index++)
            {
                int number = index + 1;
                if (number == 17)
                {
                    Btn(scannerPage, "017  未扫描", new Vector2(-240, 144), new Vector2(220, 44), OpenScanner017, "2A1C18", true);
                    continue;
                }
                Text(scannerPage, number.ToString("000") + "  已扫描",
                    new Vector2(-480 + (index % 5) * 240, 330 - (index / 5) * 62), new Vector2(220, 38), 20,
                    "7FA99A", false, sans);
            }
            Card(scannerPage, "Note", new Vector2(0, -270), new Vector2(1000, 170), "14201C");
            string note = state.scanner017Opened
                ? "017  未扫描\n备注：1996.3.14 待复核 未提交\n来源：\\\\obs\\users\\zhouqm\\未提交\\GL17_960314.tif"
                : "017  未扫描\n备注：1996.3.14 待复核 未提交\n点击 017 查看登记详情";
            Text(scannerPage, note, new Vector2(0, -260), new Vector2(900, 140), 22, "E8E6E1", true, sans);
            if (state.scannerScanAttempted)
                Text(scannerPage, "扫描中断 · 017 底片不在盒中", new Vector2(0, -395), new Vector2(800, 30), 20, "D0483C", true);
            else if (state.scannerScanPercent > 0)
            {
                Bar(scannerPage, new Vector2(0, -395), new Vector2(600, 8), state.scannerScanPercent / 100.0f, "9FD8B8", "26323C");
                Text(scannerPage, "扫描中 " + state.scannerScanPercent + "%", new Vector2(0, -360), new Vector2(400, 24), 18, "9FD8B8", true);
            }
            else if (state.scanner017Opened)
                Btn(scannerPage, "尝试扫描 017", new Vector2(0, -390), new Vector2(420, 44), StartScan017, "1B232D", true);
            if (state.scanner017Opened)
                Btn(scannerPage, state.plateSourceFound ? "来源已记录" : "记下来源路径", new Vector2(0, -460), new Vector2(420, 42), RecordScannerSource, "1B232D", true);
        }

        private void RenderPhone()
        {
            if (phonePage == null) return;
            Clear(phonePage);
            Card(phonePage, "Top", new Vector2(0, 1080), new Vector2(960, 160), "0B0E12");
            Text(phonePage, "沈望舒", new Vector2(-260, 1090), new Vector2(500, 50), 40, "E8E6E1", false, serif);
            Text(phonePage, state.airplaneOff ? "飞行模式关 · 已连接" : "飞行模式 · 无信号", new Vector2(-260, 1035), new Vector2(500, 36), 26, state.airplaneOff ? "E08A4B" : "6F7B88", false);
            Btn(phonePage, state.airplaneOff ? "打开飞行模式" : "关闭飞行模式", new Vector2(290, 1080), new Vector2(300, 56), ToggleAirplane, "1B232D", true);
            string[] phoneTabs = { "录音", "微信", "备忘" };
            int[] phoneViews = { 1, 2, 3 };
            for (int index = 0; index < phoneTabs.Length; index++)
            {
                int value = phoneViews[index];
                bool active = phoneView == value;
                Btn(phonePage, phoneTabs[index], new Vector2(-330 + index * 330, 980), new Vector2(200, 52),
                    () => { phoneView = value; RenderPhone(); }, active ? "7FA7C9" : "1B232D", true);
            }
            if (phoneView == 1)
            {
                PhoneRow("2023-03-02 师傅口述校准步骤  4′12″", 700, () => { state.heardVoice = true; Hint("……第十七号那格我没交，你以后要是拍到了，替我看看是不是真有。"); RenderPhone(); });
                PhoneRow("未命名  0′40″", 540, () => Hint("如果下一班没有人了，日志还是得有人写……"));
                PhoneRow("2022-12-17 圆顶外的风  1′05″", 380, () => Hint("风打在圆顶上。师傅在画面外笑了一声。"));
                PhoneRow("2023-03-05 追悼会  0′12″", 220, () => Hint("只有环境声。她把这条录音留了三年。"));
                Text(phonePage, state.heardVoice ? "师傅：第十七号那格我没交。你以后要是拍到了，替我看看是不是真有。" : "点开第一条录音，拖到 2′10″。",
                    new Vector2(0, -420), new Vector2(900, 180), 28, state.heardVoice ? "F0C96A" : "9AA1AD", true);
            }
            else if (phoneView == 2)
            {
                Card(phonePage, "Mom", new Vector2(0, 300), new Vector2(820, 220), "1A222C");
                Text(phonePage, "妈  三天前\n今年过年回不回家？", new Vector2(0, 300), new Vector2(720, 160), 30, "E8E6E1", true);
                if (state.motherSent)
                {
                    Text(phonePage, "已送达 · 07:05\n妈：回吧。妈给你留了房间。", new Vector2(0, -100), new Vector2(820, 160), 28, "8FBF9A", true);
                }
                else if (state.airplaneOff)
                {
                    Btn(phonePage, "重发草稿", new Vector2(0, -180), new Vector2(520, 64), ResendMother, "7FA7C9", true);
                    Text(phonePage, "草稿：今年回。给我留间屋。", new Vector2(0, -280), new Vector2(820, 60), 26, "9AA1AD", true);
                }
                else
                {
                    Btn(phonePage, state.motherDraft ? "草稿已保存" : "发送（无服务，保存草稿）", new Vector2(0, -180), new Vector2(600, 64), DraftMother, "1B232D", true);
                }
            }
            else if (phoneView == 3)
            {
                Text(phonePage, "交接清单（草稿）", new Vector2(0, 500), new Vector2(800, 50), 32, "E8E6E1", true, serif);
                Text(phonePage, "1. 圆顶随动检查\n2. 底片柜湿度\n3. GL-17 复核\n4. 给下一班的交接.txt\n5. ", new Vector2(0, 250), new Vector2(800, 400), 28, "C8D0D8", false);
                Btn(phonePage, "写第 5 条", new Vector2(0, -250), new Vector2(520, 56), () => Hint("第 5 条：如果下一班没有人了，日志还是得有人写。"), "1B232D", true);
            }
            else
            {
                Text(phonePage, "20:20\n云岭观测站\n\n最后一个有人夜班", new Vector2(0, 500), new Vector2(800, 300), 34, "E8E6E1", true, serif);
                Btn(phonePage, "语音备忘录", new Vector2(0, 200), new Vector2(520, 60), () => { phoneView = 1; RenderPhone(); }, "1B232D", true);
                Btn(phonePage, "微信", new Vector2(0, 120), new Vector2(520, 60), () => { phoneView = 2; RenderPhone(); }, "1B232D", true);
                Btn(phonePage, "备忘录", new Vector2(0, 40), new Vector2(520, 60), () => { phoneView = 3; RenderPhone(); }, "1B232D", true);
            }
        }

        private void PhoneRow(string label, float y, Action action)
        {
            Btn(phonePage, label, new Vector2(0, y), new Vector2(900, 80), action, "1B232D", true);
        }

        // ---------------------------------------------------------------- ui primitives

        private void MailRow(int index, string sender, string subject, string time, string preview, string id, string initial, bool unread)
        {
            float y = 240 - index * 120;
            RectTransform row = ui.Panel(netPage, "Mail " + id, new Vector2(-180, y), new Vector2(790, 112), "F2EEE4");
            StylePanel(row);
            FridayButton button = row.gameObject.AddComponent<FridayButton>();
            BoxCollider collider = row.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(790, 112, 3);
            button.Configure(() => OpenMail(id), row.GetComponent<UnityEngine.UI.Image>(), null,
                new Color(0.95f, 0.93f, 0.88f), new Color(0.88f, 0.85f, 0.79f), new Color(0.16f, 0.2f, 0.25f));
            ui.Panel(row, "Accent", new Vector2(-392, 0), new Vector2(5, 82), unread ? "9B4A3A" : "B8AE9E");
            Card(row, "Avatar", new Vector2(-350, 0), new Vector2(52, 52), "D8D0C2");
            Text(row, initial, new Vector2(-350, 0), new Vector2(52, 52), 22, "4A4032", true, serif);
            string line = sender + "    " + time + "\n" + subject + "\n" + preview;
            ui.Text(row, line, new Vector2(35, 0), new Vector2(700, 100), 18,
                unread ? "2A3440" : "4A4032", sans, TextAlignmentOptions.TopLeft);
        }

        private void MailCard(string sender, string subject, string time, string preview, string id)
        {
            string label = (id == "cleanup" && !state.ruleRead ? "● " : "  ") + sender + "    " + time + "\n" + subject + "\n" + preview;
            BtnLight(netPage, label, new Vector2(-180, 300 - (id == "cleanup" ? 0 : id == "master" ? 1 : 2) * 150), new Vector2(800, 126),
                () => OpenMail(id));
        }

        private void Tabs(Transform parent, string[] labels, int[] values, int current, Action<int> onSelect, bool light = false, float startX = -680, float spacing = 240)
        {
            for (int index = 0; index < labels.Length; index++)
            {
                int value = values[index];
                bool active = current == value;
                if (light)
                    BtnLight(parent, labels[index], new Vector2(startX + index * spacing, 405), new Vector2(210, 44), () => onSelect(value), active);
                else
                    Btn(parent, labels[index], new Vector2(startX + index * spacing, 405), new Vector2(210, 44),
                        () => onSelect(value), active ? "7FA7C9" : "1B232D", true);
            }
        }

        private RectTransform Card(Transform parent, string name, Vector2 position, Vector2 size, string color)
        {
            RectTransform rect = ui.Panel(parent, name, position, size, color);
            StylePanel(rect);
            return rect;
        }

        private static void StylePanel(RectTransform rect)
        {
            UnityEngine.UI.Image image = rect.GetComponent<UnityEngine.UI.Image>();
            if (image != null)
            {
                image.sprite = Rounded;
                image.type = UnityEngine.UI.Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = 1.0f;
            }
        }

        private void Pill(Transform parent, string label, Vector2 position, Vector2 size, string background, string textColor)
        {
            RectTransform rect = Card(parent, label, position, size, background);
            ui.Text(rect, label, Vector2.zero, size * 0.9f, 18, textColor, sans, TextAlignmentOptions.Center);
        }

        private void Bar(Transform parent, Vector2 position, Vector2 size, float value, string fillColor, string backgroundColor)
        {
            RectTransform bg = Card(parent, "Bar", position, size, backgroundColor);
            RectTransform fill = ui.Panel(bg, "Fill", new Vector2((value - 1.0f) * size.x * 0.5f, 0), new Vector2(size.x * value, size.y), fillColor);
            fill.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
        }

        private void Backdrop(Transform parent, Texture2D texture, float alpha)
        {
            RectTransform rect = ui.Panel(parent, "Star Backdrop", Vector2.zero, new Vector2(1920, 1080), null);
            RawImage image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.color = new Color(1, 1, 1, alpha);
            image.raycastTarget = false;
        }

        private static Sprite rounded;

        private static Sprite Rounded
        {
            get
            {
                if (rounded != null) return rounded;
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
                        pixels[y * size + x] = dx * dx + dy * dy <= radius * radius ? white : clear;
                    }
                }
                texture.SetPixels32(pixels);
                texture.Apply();
                texture.hideFlags = HideFlags.DontSave;
                rounded = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100.0f, 0,
                    SpriteMeshType.FullRect, new Vector4(18, 18, 18, 18));
                return rounded;
            }
        }

        private void Text(Transform parent, string value, Vector2 position, Vector2 size, float fontSize, string color, bool center, TMP_FontAsset font = null)
        {
            ui.Text(parent, value, position, size, fontSize, color, font ?? sans, center ? TextAlignmentOptions.Center : TextAlignmentOptions.Left);
        }

        private void Btn(Transform parent, string label, Vector2 position, Vector2 size, Action action, string accent = "7FA7C9", bool solid = false)
        {
            FridayButton button = ui.Button(parent, label, position, size, action, accent, 24.0f, solid, "26313D");
            StylePanel(button.GetComponent<RectTransform>());
            button.GetComponent<RectTransform>().GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
        }

        private void BtnLight(Transform parent, string label, Vector2 position, Vector2 size, Action action, bool solid = false)
        {
            FridayButton button = solid
                ? ui.Button(parent, label, position, size, action, "2A3440", 24.0f, true, "405268")
                : ui.Button(parent, label, position, size, action, "2A3440", 24.0f, false, "D8D0C2");
            StylePanel(button.GetComponent<RectTransform>());
            button.GetComponent<RectTransform>().GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
        }

        private void Line(Transform parent, Vector2 position, Vector2 size, string color)
        {
            ui.Panel(parent, "Line", position, size, color);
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

        // ---------------------------------------------------------------- textures

        private void CreateTextures()
        {
            plateNegative = CreateStarField(false, false);
            platePositive = CreateStarField(true, false);
            stackTexture = CreateStarField(false, true);
            skyTexture = CreateSky();
            if (windowImage != null)
                windowImage.texture = skyTexture;
        }

        private static Texture2D CreateStarField(bool positive, bool brightVariable)
        {
            const int size = 512;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            Color32 background = positive ? new Color32(214, 206, 190, 255) : new Color32(4, 6, 10, 255);
            Color32 ink = positive ? new Color32(34, 30, 24, 255) : new Color32(220, 230, 240, 255);
            Color32[] pixels = Enumerable.Repeat(background, size * size).ToArray();
            System.Random random = new System.Random(1707);
            for (int index = 0; index < 180; index++)
            {
                int x = random.Next(20, size - 20);
                int y = random.Next(20, size - 20);
                int radius = random.Next(0, 3) == 0 ? 2 : 1;
                Color32 color = ink;
                color.a = (byte)random.Next(90, 230);
                for (int dy = -radius; dy <= radius; dy++)
                    for (int dx = -radius; dx <= radius; dx++)
                        if (dx * dx + dy * dy <= radius * radius)
                            pixels[(y + dy) * size + x + dx] = color;
            }
            // the variable star at the authored coordinate
            int cx = 300;
            int cy = 250;
            for (int dy = -5; dy <= 5; dy++)
                for (int dx = -5; dx <= 5; dx++)
                {
                    if (dx * dx + dy * dy > 25) continue;
                    float t = 1.0f - Mathf.Sqrt(dx * dx + dy * dy) / 5.0f;
                    Color32 color = Color32.Lerp(background, brightVariable ? new Color32(255, 238, 190, 255) : ink, t * (brightVariable ? 1.0f : 0.55f));
                    pixels[(cy + dy) * size + cx + dx] = color;
                }
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        private static Texture2D CreateSky()
        {
            const int width = 1024;
            const int height = 512;
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            Color32[] pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                float t = y / (float)(height - 1);
                Color32 color = Color32.Lerp(new Color32(4, 8, 16, 255), new Color32(20, 36, 54, 255), t);
                for (int x = 0; x < width; x++)
                    pixels[y * width + x] = color;
            }
            System.Random random = new System.Random(1917);
            for (int index = 0; index < 160; index++)
            {
                int x = random.Next(40, width - 40);
                int y = random.Next(height / 3, height - 20);
                Color32 color = new Color32(200, 220, 240, (byte)random.Next(100, 230));
                pixels[y * width + x] = color;
            }
            // dome silhouette
            for (int x = 0; x < width; x++)
            {
                float dx = (x - width * 0.5f) / (width * 0.42f);
                int top = height - 20 - Mathf.RoundToInt(Mathf.Sqrt(Mathf.Max(0.0f, 1.0f - dx * dx)) * height * 0.62f);
                for (int y = 0; y < top; y++)
                    pixels[y * width + x] = new Color32(8, 12, 18, 255);
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }
    }
}
