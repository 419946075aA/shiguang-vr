using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Shiguang.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shiguang.Ch10
{
    [Serializable]
    public sealed class Ch10Save
    {
        public int v = 1;
        public int era;
        public bool[] migrated = new bool[5];
        public string[] flags = Array.Empty<string>();
        public string[] decisions = Array.Empty<string>();
        public string fate = string.Empty;
        public bool ended;
        public string ending = string.Empty;
    }

    public sealed partial class Ch10Chapter : ChapterBase
    {
        [SerializeField] private TMP_FontAsset sans;
        [SerializeField] private TMP_FontAsset serif;
        [SerializeField] private TMP_FontAsset mono;
        [SerializeField] private GameObject phoneCanvas;
        [SerializeField] private GameObject newPhoneCanvas;
        [SerializeField] private GameObject timelineCanvas;
        [SerializeField] private GameObject endingCanvas;
        [SerializeField] private TMP_Text endingTitle;
        [SerializeField] private TMP_Text endingText;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private Light keyLight;
        [SerializeField] private Light lampLight;
        [SerializeField] private AudioSource rainSource;

        private readonly ChapterMeta meta = new ChapterMeta
        {
            id = "ch10",
            title = "旧手机",
            accentHex = "#E0A35A",
            blurb = "六年的数据，和一句没回的话。",
            duration = "约 20 分钟",
            scene = "Ch10_OldPhone",
            endingCount = 6,
            tags = new[] { "家庭叙事", "多结局", "单一场景", "零难度" }
        };

        private Ch10Save state = new Ch10Save();
        private string screen = "home";
        private bool screenFromEra;
        private readonly Stack<string> navigation = new Stack<string>();

        public override string ChapterId => "ch10";
        public override string Title => "旧手机";
        public override string AccentHex => "#E0A35A";
        public override ChapterMeta Meta => meta;
        public Ch10Save State => state;
        public string ScreenKey => screen;
        public int MigratedCount => state.migrated.Count(value => value);
        private float CurrentProgress => state.ended ? 1.0f : MigratedCount == 0 ? 0.03f : 0.15f + MigratedCount * 0.15f;

        private void Awake()
        {
            BuildScreens();
            LoadHotspots();
        }

        private void Start()
        {
            if (currentTexture == null) RenderAll();
            Hint(screen == "home" ? "21:00。新手机刚拆封，旧手机里六年的东西要一段一段决定带不带过去。" : HintText);
            ReportProgress(CurrentProgress);
        }

        public override string Save() => JsonUtility.ToJson(state);

        public override void Load(string blob)
        {
            if (string.IsNullOrEmpty(blob))
                return;
            try
            {
                Ch10Save loaded = JsonUtility.FromJson<Ch10Save>(blob);
                if (loaded != null)
                    state = loaded;
            }
            catch (Exception)
            {
                state = new Ch10Save();
            }
            if (state.migrated == null || state.migrated.Length != 5)
                state.migrated = new bool[5];
            if (state.flags == null) state.flags = Array.Empty<string>();
            state.decisions = (state.decisions ?? Array.Empty<string>()).Where(entry => !string.IsNullOrEmpty(entry)).ToArray();
            state.era = MigratedCount;
            if (state.ended && string.IsNullOrEmpty(state.ending)) state.ending = EndingId;
            navigation.Clear();
            screenFromEra = false;
            screen = state.ended ? "ending_" + state.ending : MigratedCount >= 5 ? "fate" : "migrate_" + MigratedCount;
            if (MigratedCount == 0 && state.flags.Length == 0 && state.decisions.Length == 0 && !state.ended)
                screen = "home";
            RenderAll();
        }

        // ------------------------------------------------------------ state

        public bool HasFlag(string id) => state.flags.Contains(id);

        public void MarkFlag(string id)
        {
            if (HasFlag(id))
                return;
            state.flags = state.flags.Concat(new[] { id }).ToArray();
            SaveCheckpoint();
        }

        public string Decision(string id)
        {
            foreach (string entry in state.decisions)
            {
                int index = entry.IndexOf(':');
                if (index > 0 && entry.Substring(0, index) == id)
                    return entry.Substring(index + 1);
            }
            return string.Empty;
        }

        public void SetDecision(string id, string value)
        {
            state.decisions = state.decisions.Where(entry => !entry.StartsWith(id + ":")).Concat(new[] { id + ":" + value }).ToArray();
            SaveCheckpoint();
        }

        public bool EraDone(int era)
        {
            if (era < 0 || era >= 5)
                return false;
            return EraTasks[era].All(HasFlag) && EraDecisions[era].All(id => !string.IsNullOrEmpty(Decision(id)));
        }

        public bool HasReply => Decision("d7") == "a" || Decision("d7") == "b";

        public string EndingId
        {
            get
            {
                string fate = state.fate;
                if (fate == "mom") return HasReply ? "回信" : "寄出去的手机";
                if (fate == "keep") return HasReply ? "吃饭了吗" : "已读";
                return HasReply ? "以旧换新" : "格式化";
            }
        }

        // ------------------------------------------------------------ navigation

        public void OpenHome()
        {
            navigation.Clear();
            screen = "home";
            screenFromEra = false;
            RenderAll();
        }

        public void OpenMigrate()
        {
            navigation.Clear();
            state.era = MigratedCount;
            screen = "migrate_" + MigratedCount;
            screenFromEra = false;
            RenderAll();
        }

        public void OpenSegment(int era)
        {
            state.era = Mathf.Clamp(era, 0, 4);
            screenFromEra = true;
            Navigate("era_" + state.era + "_base");
        }

        public void OpenTask(string id)
        {
            screenFromEra = true;
            Navigate(TaskScreen(id));
        }

        private void Navigate(string key)
        {
            // Flipping through one album or log list should take a single Back action.
            bool sameView = (screen.StartsWith("photo_") && key.StartsWith("photo_"))
                || (IsAlbumYearScreen(screen) && IsAlbumYearScreen(key))
                || (screen.StartsWith("qq_log") && key.StartsWith("qq_log"))
                || (screen.StartsWith("wx_mom_college") && key.StartsWith("wx_mom_college"));
            if (screen != key && !sameView) navigation.Push(screen);
            screen = key;
            RenderAll();
        }

        public void OpenApp(string app)
        {
            MarkFlag(app);
            screenFromEra = false;
            switch (app)
            {
                case "app_migrate": OpenMigrate(); return;
                case "app_qq": Navigate("qq_board"); return;
                case "app_photo": Navigate("album"); return;
                case "app_wx": Navigate("wx"); return;
                case "app_sms": Navigate("sms"); return;
                case "app_memo": Navigate("memo"); return;
                case "app_mail": Navigate("mail"); return;
                default: Navigate("home"); return;
            }
        }

        public void Back()
        {
            if (screen.StartsWith("ending_")) return;
            if (screen == "fate" || screen.StartsWith("era_"))
            {
                OpenMigrate();
                return;
            }
            if (navigation.Count > 0)
                screen = navigation.Pop();
            else if (screen.StartsWith("migrate_"))
                screen = "home";
            else if (screenFromEra)
                screen = "era_" + Mathf.Clamp(state.era, 0, 4) + "_base";
            else
                screen = "home";
            RenderAll();
        }

        public void OpenScreen(string key)
        {
            Navigate(key);
        }

        private static bool IsAlbumYearScreen(string key)
        {
            return key != null && (key.StartsWith("album_high") || key.StartsWith("album_uni"));
        }

        public bool Swipe(int horizontal, int vertical)
        {
            if (vertical != 0 && IsAlbumYearScreen(screen))
            {
                int before = albumPage;
                OpenAlbumYear(photoYear, albumPage + (vertical < 0 ? 1 : -1));
                return albumPage != before;
            }
            if (horizontal < 0 && screen.StartsWith("photo_"))
            {
                MovePhoto(1);
                return true;
            }
            if (horizontal > 0 && screen.StartsWith("photo_"))
            {
                MovePhoto(-1);
                return true;
            }
            if ((horizontal < 0 || vertical < 0) && (screen == "qq_log" || screen == "qq_board" || screen == "sms_mom" || screen == "wx_mom_work"))
            {
                Navigate(screen == "qq_log" ? "qq_log_3" : screen == "qq_board" ? "qq_board_bottom" : screen == "sms_mom" ? "sms_mom_older" : "wx_mom_work_older");
                return true;
            }
            if ((horizontal > 0 || vertical > 0) && (screen == "qq_log_3" || screen == "qq_board_bottom" || screen == "sms_mom_older" || screen == "wx_mom_work_older"))
            {
                Navigate(screen == "qq_log_3" ? "qq_log" : screen == "qq_board_bottom" ? "qq_board" : screen == "sms_mom_older" ? "sms_mom" : "wx_mom_work");
                return true;
            }
            return false;
        }

        private static string TaskScreen(string id)
        {
            switch (id)
            {
                case "e1t1": return "qq_board_bottom";
                case "e1t2":
                case "e1t3": return "qq_board";
                case "e2t1": return "qq_log";
                case "e3t1": return "sms_mom";
                case "e3t2": return "sms_mom";
                case "e3t3": return "album_high";
                case "e3t4": return "memo";
                case "e4t1": return "wx_mom_college";
                case "e4t2": return "wx_302";
                case "e4t3": return "wx_ex";
                case "e4t4": return "album_uni";
                case "e5t1": return "mail";
                case "e5t2": return "sms_bank";
                case "e5t3": return "wx_mom_work";
                case "e5t4": return "wx_mom_work";
                default: return "home";
            }
        }

        public void CompleteEra()
        {
            int era = Mathf.Clamp(state.era, 0, 4);
            if (state.ended || state.migrated[era] || era != MigratedCount) return;
            if (!EraDone(era))
            {
                Hint("这一段还有没看的或没决定的事。");
                return;
            }
            state.migrated[era] = true;
            state.era = MigratedCount;
            navigation.Clear();
            SaveCheckpoint();
            ReportProgress(CurrentProgress);
            screenFromEra = false;
            if (state.era >= 5)
            {
                screen = "fate";
                Hint("五段都迁完了。旧手机还有最后一件要处理：它自己的去向。");
            }
            else
            {
                screen = "migrate_" + MigratedCount;
                Hint("「" + EraNames[era] + "」这一段迁过去了。房间又暗了一点。");
            }
            RenderAll();
            ShowNotice("数据迁移", "「" + EraNames[era] + "」已经在新手机里", "迁移完成", null);
        }

        public void ChooseFate(string value)
        {
            state.fate = value;
            SaveCheckpoint();
            screen = "fate";
            Hint("旧手机的去向：" + (value == "keep" ? "留着，放进抽屉" : value == "mom" ? "寄给妈妈" : "以旧换新，回收"));
            RenderAll();
        }

        public void Finish()
        {
            if (state.ended) return;
            if (MigratedCount < 5 || string.IsNullOrEmpty(state.fate))
            {
                Hint("五段都迁完，并决定旧手机去向后，才能结束。");
                return;
            }
            state.ended = true;
            state.ending = EndingId;
            SaveCheckpoint();
            screen = "ending_" + state.ending;
            ReportEnding(state.ending);
            ReportProgress(1.0f);
            HideNotice();
            RenderAll();
        }

        public string HintText
        {
            get
            {
                if (state.ended) return "旧手机屏幕熄灭了。";
                int migrated = MigratedCount;
                if (migrated >= 5 && string.IsNullOrEmpty(state.fate)) return "最后一件：旧手机要去哪里？";
                if (migrated >= 5) return "可以结束了。";
                int era = Mathf.Clamp(state.era, 0, 4);
                string task = EraTasks[era].FirstOrDefault(id => !HasFlag(id));
                if (!string.IsNullOrEmpty(task))
                    return "「" + EraNames[era] + "」：还有一件要看的东西。";
                if (!EraDone(era))
                    return "「" + EraNames[era] + "」：还要做一个决定。";
                return "回到「迁移」，把「" + EraNames[era] + "」这一段迁过去。";
            }
        }

        public void ApplyRoomState()
        {
            int migrated = MigratedCount;
            if (lampLight != null) lampLight.intensity = Mathf.Max(0.5f, 2.3f - migrated * 0.38f);
            if (keyLight != null) keyLight.intensity = Mathf.Max(0.03f, 0.14f - migrated * 0.018f);
            if (rainSource != null) rainSource.volume = Mathf.Min(0.3f, 0.10f + migrated * 0.025f);
        }

        public void Hint(string value)
        {
            if (hintText != null)
                hintText.text = value;
        }

        public void Restart()
        {
            StopAllCoroutines();
            HideNotice();
            state = new Ch10Save();
            navigation.Clear();
            screen = "home";
            screenFromEra = false;
            SaveCheckpoint();
            ReportProgress(CurrentProgress);
            RenderAll();
            Hint("21:00。重新开始。");
        }

        public string DebugEndingId => EndingId;

        private string EndingCopy()
        {
            string chen = Decision("d2") == "send"
                ? "你给陈晨发了「好久不见」。23:12，她回了：「是你啊。十几年了。」"
                : "陈晨昨天还来看过你的空间。你没有发消息。";
            string logs = Decision("d3") == "keep"
                ? "初中的六篇日志跟着到了新手机。妈妈赞过的那六个，现在还在。"
                : "初中的日志没有迁移。那六篇火星文和六个赞，留在了旧手机里。";
            string sms = Decision("d5") == "skip" ? "高三那 365 条短信没有迁移" : "高三那 365 条短信跟着到了新手机";
            string note = Decision("d4") == "del" ? "那条没发出去的话被你删掉了。" : "那条没发出去的话还在。";
            string ex = Decision("d6") == "keep"
                ? "和陈屿的聊天记录还在。最后一条仍然是「好。」"
                : "和陈屿的聊天记录删掉了。那句「好。」没有了。";
            string mom;
            if (Decision("d7") == "a")
                mom = "你回了「吃了。妈，你呢。」23:20，妈妈回：「吃了吃了。」隔了一会儿又发了一条：「妈不打扰你。」";
            else if (Decision("d7") == "b")
                mom = "你回了「妈，我很好。」23:20，妈妈回：「好，那就好。」";
            else
                mom = "你没有回。23:40，妈妈又发了一条：「吃饭了吗。」";
            string fate = state.fate == "mom"
                ? "三天后，快递到了老家。妈妈在微信里说：「满满，旧手机收到了。妈天天看。」"
                : state.fate == "keep"
                    ? "旧手机被你放进了抽屉。屏幕右上角那道裂痕还在。"
                    : "旧手机寄出去回收了。评估价 320 元。数据无法找回。";
            return chen + "\n\n" + logs + "\n\n" + sms + "，" + note + "\n\n" + ex + "\n\n" + mom + "\n\n" + fate;
        }

        // ------------------------------------------------------------ data

        public static readonly string[] EraNames = { "小学", "初中", "高中", "大学", "工作" };
        public static readonly string[] EraSpans = { "2008 — 2013", "2013 — 2016", "2016 — 2019", "2019 — 2023", "2023 — 2026" };
        public static readonly string[] EraApps = { "QQ 空间", "QQ 空间日志", "短信 · 相册 · 备忘录", "微信 · 相册", "邮件 · 短信 · 微信" };
        public static readonly string[][] EraTasks =
        {
            new[] { "e1t1", "e1t2", "e1t3" },
            new[] { "e2t1" },
            new[] { "e3t1", "e3t2", "e3t3", "e3t4" },
            new[] { "e4t1", "e4t2", "e4t3", "e4t4" },
            new[] { "e5t1", "e5t2", "e5t3", "e5t4" }
        };
        public static readonly string[][] EraDecisions =
        {
            new[] { "d1", "d2" },
            new[] { "d3" },
            new[] { "d4", "d5" },
            new[] { "d6" },
            new[] { "d7" }
        };
    }
}
