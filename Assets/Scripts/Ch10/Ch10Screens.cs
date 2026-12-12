using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Shiguang.Ch03;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shiguang.Ch10
{
    public sealed partial class Ch10Chapter
    {
        [Serializable]
        private sealed class HotspotData
        {
            public HotspotScreen[] screens;
        }

        [Serializable]
        private sealed class HotspotScreen
        {
            public string key;
            public Hotspot[] hotspots;
        }

        [Serializable]
        private sealed class Hotspot
        {
            public string act;
            public string text;
            public HotspotValues data;
            public int x;
            public int y;
            public int w;
            public int h;
        }

        [Serializable]
        private sealed class HotspotValues
        {
            public string act;
            public string v;
            public string i;
            public string t;
            public string id;
            public string c;
            public string y;
            public string n;
            public string k;
            public string d;
            public string st;
        }

        private FridayUI ui;
        private RawImage screenImage;
        private RectTransform hotspotRoot;
        private Ch10Gesture phoneGesture;
        private RectTransform phonePage;
        private RectTransform newPhonePage;
        private RectTransform timelinePage;
        private Dictionary<string, HotspotScreen> hotspotScreens;
        private readonly Dictionary<string, Texture2D> textureCache = new Dictionary<string, Texture2D>();
        private readonly HashSet<Texture2D> decodedTextures = new HashSet<Texture2D>();
        private readonly List<string> textureRecency = new List<string>();
        private Texture2D currentTexture;
        private RectTransform noticeRoot;
        private Coroutine noticeRoutine;
        private string photoYear = "high";
        private int photoIndex;
        private int albumPage;

        private void BuildScreens()
        {
            ui = new FridayUI(sans, serif, mono);
            phonePage = ui.Panel(phoneCanvas.transform, "CH10 Screenshot", Vector2.zero, new Vector2(410, 864), "05070A");
            RectTransform imageRect = ui.Panel(phonePage, "Screen", Vector2.zero, new Vector2(410, 864), null);
            screenImage = imageRect.gameObject.AddComponent<RawImage>();
            screenImage.raycastTarget = false;
            RectTransform gestureRect = ui.Panel(phonePage, "Touch Surface", Vector2.zero, new Vector2(410, 864), null);
            phoneGesture = gestureRect.gameObject.AddComponent<Ch10Gesture>();
            phoneGesture.Configure(this, gestureRect);
            BoxCollider gestureCollider = gestureRect.gameObject.AddComponent<BoxCollider>();
            gestureCollider.size = new Vector3(410, 864, 1);
            gestureCollider.center = new Vector3(0, 0, 8);
            FridayButton gestureButton = gestureRect.gameObject.AddComponent<FridayButton>();
            gestureButton.Configure(null, null, null, Color.clear, Color.clear, Color.clear);
            gestureButton.ConfigureGesture(phoneGesture);
            hotspotRoot = ui.Panel(phonePage, "Hotspots", Vector2.zero, new Vector2(410, 864), null);
            noticeRoot = ui.Panel(phonePage, "Notifications", new Vector2(0, 315), new Vector2(382, 124), null);

            newPhonePage = ui.Panel(newPhoneCanvas.transform, "CH10 New Phone", Vector2.zero, new Vector2(212, 410), "0B0F18");
            timelinePage = ui.Panel(timelineCanvas.transform, "CH10 Timeline", Vector2.zero, new Vector2(1280, 150), null);
            if (endingCanvas != null) endingCanvas.SetActive(false);
        }

        private int renderedEra = -1;
        private int renderedCount = -1;
        private int voiceRequest;

        private void RenderAll()
        {
            if (noticeRoutine != null) HideNotice();
            if (screen != "wx_mom_college_voice") voiceRequest++;
            RenderPhone();
            if (timelineCanvas != null) timelineCanvas.SetActive(!state.ended);
            if (newPhoneCanvas != null) newPhoneCanvas.SetActive(!state.ended);
            // The timeline and secondary phone only change on entering or migrating an era.
            int count = MigratedCount;
            if (renderedEra == state.era && renderedCount == count) return;
            renderedEra = state.era;
            renderedCount = count;
            RenderNewPhone();
            RenderTimeline();
            ApplyRoomState();
        }

        private Texture2D LoadPhoneTexture(string key)
        {
            if (textureCache.TryGetValue(key, out Texture2D cached))
            {
                textureRecency.Remove(key);
                textureRecency.Add(key);
                return cached;
            }
            Texture2D loaded = Resources.Load<Texture2D>("Ch10/phone/" + key);
            if (loaded == null)
            {
                TextAsset encoded = Resources.Load<TextAsset>("Ch10/phone/" + key);
                if (encoded == null) return null;
                loaded = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!ImageConversion.LoadImage(loaded, encoded.bytes, false))
                {
                    UnityEngine.Object.Destroy(loaded);
                    return null;
                }
                loaded.filterMode = FilterMode.Bilinear;
                decodedTextures.Add(loaded);
            }
            textureCache[key] = loaded;
            textureRecency.Add(key);
            const int cacheLimit = 12;
            if (textureRecency.Count > cacheLimit)
            {
                string oldest = textureRecency[0];
                textureRecency.RemoveAt(0);
                Texture2D evicted = textureCache[oldest];
                textureCache.Remove(oldest);
                if (currentTexture != evicted)
                {
                    if (decodedTextures.Remove(evicted)) UnityEngine.Object.Destroy(evicted);
                    else Resources.UnloadAsset(evicted);
                }
            }
            return loaded;
        }

        private void OnDestroy()
        {
            foreach (Texture2D texture in decodedTextures)
                if (texture != null) UnityEngine.Object.Destroy(texture);
            decodedTextures.Clear();
        }

        private void LoadHotspots()
        {
            hotspotScreens = new Dictionary<string, HotspotScreen>();
            TextAsset asset = Resources.Load<TextAsset>("Ch10/hotspots");
            if (asset == null) return;
            try
            {
                HotspotData data = JsonUtility.FromJson<HotspotData>(asset.text);
                if (data != null && data.screens != null)
                    foreach (HotspotScreen screenData in data.screens)
                        if (!string.IsNullOrEmpty(screenData.key))
                            hotspotScreens[screenData.key] = screenData;
                TextAsset albumAsset = Resources.Load<TextAsset>("Ch10/album_pages");
                if (albumAsset != null)
                {
                    HotspotData albumData = JsonUtility.FromJson<HotspotData>(albumAsset.text);
                    if (albumData != null && albumData.screens != null)
                        foreach (HotspotScreen screenData in albumData.screens)
                            if (!string.IsNullOrEmpty(screenData.key))
                                hotspotScreens[screenData.key] = screenData;
                }
                Debug.Log("CH10_HOTSPOTS " + hotspotScreens.Count);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("CH10_HOTSPOTS_FAILED " + exception.Message);
                hotspotScreens.Clear();
            }
        }

        private void RenderPhone()
        {
            if (phonePage == null) return;
            if (IsAlbumYearScreen(screen))
            {
                photoYear = screen.StartsWith("album_high") ? "high" : "uni";
                int marker = screen.IndexOf("_p", StringComparison.Ordinal);
                albumPage = marker < 0 ? 0 : Mathf.Max(0, Parse(screen.Substring(marker + 2)));
            }
            if (hotspotScreens == null) LoadHotspots();
            ClearChildren(hotspotRoot);
            Texture2D texture = LoadPhoneTexture(screen);
            if (texture == null)
            {
                Debug.LogWarning("CH10 missing screen " + screen);
                texture = LoadPhoneTexture("home");
            }
            currentTexture = texture;
            screenImage.texture = texture;
            screenImage.uvRect = new Rect(0, 0, 1, 1);

            if (screen.StartsWith("ending_"))
            {
                AddHotspotRect(new Vector2(0, -348), new Vector2(280, 54), "再看一遍", Restart);
                AddHotspotRect(new Vector2(0, 390), new Vector2(180, 28), "返回大厅", ReturnToShell, "1B232D");
                return;
            }

            if (hotspotScreens == null || !hotspotScreens.TryGetValue(screen, out HotspotScreen screenData))
            {
                AddHotspotRect(new Vector2(-160, 385), new Vector2(80, 30), "返回", Back);
                return;
            }
            bool logPage = screen.StartsWith("qq_log");
            bool laterLogs = logPage && (screen == "qq_log_3" || screen == "qq_log_4" || screen == "qq_log_5");
            bool hasLastPhoto = IsAlbumYearScreen(screen) && screenData.hotspots.Any(spot => spot.act == "photo" && spot.text == "最后一张");
            foreach (Hotspot spot in screenData.hotspots)
            {
                if (spot == null || string.IsNullOrEmpty(spot.act))
                    continue;
                if (IsAlbumYearScreen(screen) && spot.act == "photo" && (spot.y < 94 || spot.y + spot.h > 775) && spot.text != "最后一张")
                    continue;
                if (!Supported(spot.act))
                    continue;
                if (spot.act == "log" && (laterLogs || Parse(spot.data.i) >= 3)) continue;
                Vector2 position = new Vector2(spot.x + spot.w * 0.5f - 205.0f, 432.0f - (spot.y + spot.h * 0.5f));
                Vector2 size = new Vector2(Mathf.Max(12, spot.w), Mathf.Max(12, spot.h));
                if (spot.act == "migrate")
                {
                    int era = Parse(spot.data.i);
                    if (state.migrated[era])
                    {
                        AddHotspotRect(position, size, "已迁移 · 返回清单", OpenMigrate, "258469");
                        continue;
                    }
                    if (EraDone(era))
                    {
                        AddHotspotRect(position, size, spot.text, CompleteEra, "5B4FE0");
                        continue;
                    }
                }
                if (spot.act == "finish" && !string.IsNullOrEmpty(state.fate))
                {
                    AddHotspotRect(position, size, spot.text, Finish, "5B4FE0");
                    continue;
                }
                AddHotspotRect(position, size, spot.text, () => HandleSpot(spot));
            }

            if (IsAlbumYearScreen(screen) && !hasLastPhoto)
            {
                int last = photoYear == "high" ? 95 : 1202;
                AddHotspotRect(new Vector2(146, 364.5f), new Vector2(72, 29), "最后一张", () => OpenPhoto(photoYear, last), "575E75", true);
            }
            if (logPage) RenderLogControls(screenData, laterLogs);
            if (screen.StartsWith("migrate_"))
            {
                AddHotspotRect(new Vector2(0, -295), new Vector2(230, 46), "返回主屏", OpenHome, "575E75");
                if (MigratedCount == 5)
                    AddHotspotRect(new Vector2(0, -205), new Vector2(336, 48), "决定旧手机的去向", () => Navigate("fate"), "5B4FE0");
            }
            if (screen.StartsWith("era_"))
            {
                foreach (Hotspot spot in screenData.hotspots.Where(value => value.act == "jump"))
                {
                    if (string.IsNullOrEmpty(spot.data.t) || !HasFlag(spot.data.t))
                        continue;
                    Vector2 p = new Vector2(50 - 205.0f, 432.0f - (spot.y + spot.h * 0.5f));
                    Card(hotspotRoot, "Done", p, new Vector2(18, 18), "2A9D78");
                    Text(hotspotRoot, "✓", p, new Vector2(18, 18), 11, "FFFFFF", true);
                }
                foreach (Hotspot spot in screenData.hotspots.Where(value => value.act == "dec"))
                {
                    if (Decision(spot.data.id) != spot.data.v)
                        continue;
                    Vector2 p = new Vector2(spot.x + 18 - 205.0f, 432.0f - (spot.y + spot.h * 0.5f));
                    Card(hotspotRoot, "Chosen", p, new Vector2(18, 18), "2A9D78");
                    Text(hotspotRoot, "✓", p, new Vector2(18, 18), 10, "FFFFFF", true);
                }
            }

            if (IsAlbumYearScreen(screen)) RenderAlbumControls();

            if (screen == "fate" && !string.IsNullOrEmpty(state.fate))
            {
                foreach (Hotspot spot in screenData.hotspots.Where(value => value.act == "fate"))
                {
                    if (spot.data.v != state.fate) continue;
                    Vector2 p = new Vector2(spot.x + 20 - 205.0f, 432.0f - (spot.y + spot.h * 0.5f));
                    Card(hotspotRoot, "Fate", p, new Vector2(18, 18), "2A9D78");
                    Text(hotspotRoot, "✓", p, new Vector2(18, 18), 10, "FFFFFF", true);
                }
            }
        }

        // The bundled log screenshots all show the first three posts, including qq_log_3..5.
        // Only the fourth post has extra body text in the original hotspot data.
        private void RenderLogControls(HotspotScreen page, bool later)
        {
            int count = Enumerable.Range(0, 6).Count(index => HasFlag("log" + index));
            AddHotspotRect(new Vector2(100, 189), new Vector2(158, 38),
                (later ? "前 3 篇" : "后 3 篇") + "  ·  已读 " + count + "/6",
                () => Navigate(later ? "qq_log" : "qq_log_3"), "117DAD");
            if (!later)
            {
                foreach (Hotspot spot in page.hotspots.Where(value => value.act == "log" && Parse(value.data.i) < 3))
                    if (HasFlag("log" + spot.data.i))
                        Text(hotspotRoot, "已读", new Vector2(144, 408 - spot.y), new Vector2(60, 22), 12, "117DAD", true);
                return;
            }
            ui.Panel(hotspotRoot, "Log page 2", new Vector2(0, -125), new Vector2(384, 564), "F2F3F7");
            Hotspot fourth = page.hotspots.FirstOrDefault(value => value.act == "log" && value.data.i == "3");
            string body = fourth == null ? "" : string.Join("\n", fourth.text.Split('\n').Skip(4).Take(2));
            for (int index = 3; index < 6; index++)
            {
                int id = index;
                float y = 61 - (index - 3) * 186;
                bool read = HasFlag("log" + id);
                Card(hotspotRoot, "Log " + id, new Vector2(0, y), new Vector2(366, 170), "FFFFFF");
                string title = "第 " + (id + 1) + " 篇日志";
                if (id == 3 && fourth != null) title += " · " + fourth.text.Split('\n')[0];
                Text(hotspotRoot, title, new Vector2(0, y + 52), new Vector2(328, 30), 16, "171F2F", false);
                string detail = id == 3 ? body : read ? "阅读 1    ·    赞 1" : "查看阅读与点赞记录";
                Text(hotspotRoot, detail, new Vector2(0, y + 3), new Vector2(328, 56), 14, "24324A", false);
                if (read) Text(hotspotRoot, "妈妈 赞了这条", new Vector2(-72, y - 49), new Vector2(180, 26), 13, "A64A14", false);
                AddHotspotRect(new Vector2(100, y - 49), new Vector2(126, 40), read ? "已读" : "查看",
                    () => ReadLog(id), read ? "258469" : "117DAD");
            }
        }

        public void OpenAlbumYear(string year, int page = 0)
        {
            if (year != "high" && year != "uni") return;
            photoYear = year;
            int lastPage = (year == "high" ? 96 : 1203) / 15;
            albumPage = Mathf.Clamp(page, 0, lastPage);
            Navigate(albumPage == 0 ? "album_" + year : "album_" + year + "_p" + albumPage);
        }

        private void RenderAlbumControls()
        {
            int pageCount = (photoYear == "high" ? 96 : 1203) / 15 + 1;
            Text(hotspotRoot, (albumPage + 1) + " / " + pageCount + " 页 · 上下滑动", new Vector2(0, -337), new Vector2(270, 26), 12, "394353", true);
            AddHotspotRect(new Vector2(-132, -390), new Vector2(112, 42), "首页", () => OpenAlbumYear(photoYear), "575E75", true);
            AddHotspotRect(new Vector2(0, -390), new Vector2(112, 42), "上一页", () => OpenAlbumYear(photoYear, albumPage - 1), "575E75", true);
            AddHotspotRect(new Vector2(132, -390), new Vector2(112, 42), "下一页", () => OpenAlbumYear(photoYear, albumPage + 1), "5B4FE0", true);
        }

        private void ReadLog(int index)
        {
            if (index < 0 || index >= 6) return;
            MarkFlag("log" + index);
            if (Enumerable.Range(0, 6).All(id => HasFlag("log" + id)))
                ReadTask("e2t1", "六篇日志，六个赞。读者只有一个人。");
            else if (HasFlag("log1"))
                Hint("每一篇日志下面，都是妈妈点的赞。");
            Navigate("qq_log_" + index);
        }

        private static bool Supported(string act)
        {
            switch (act)
            {
                case "open":
                case "back":
                case "era":
                case "jump":
                case "migrate":
                case "dec":
                case "qqTab":
                case "albumYear":
                case "wxChat":
                case "smsMom":
                case "smsStat":
                case "smsBank":
                case "memo":
                case "memoItem":
                case "mail":
                case "mailItem":
                case "wxStat":
                case "wxOlder":
                case "smsOlder":
                case "prof":
                case "photo":
                case "photoNav":
                case "goFate":
                case "fate":
                case "finish":
                case "restart":
                case "log":
                case "msg":
                case "voice":
                case "chatImg":
                case "hintBtn":
                    return true;
                default:
                    return false;
            }
        }

        private void HandleSpot(Hotspot spot)
        {
            HotspotValues data = spot.data ?? new HotspotValues();
            switch (spot.act)
            {
                case "open":
                    if (data.v == "mig") OpenMigrate();
                    else if (data.v == "home") OpenHome();
                    else Navigate(data.v == "qq" ? "qq_board" : data.v);
                    break;
                case "back": Back(); break;
                case "era": OpenSegment(Parse(data.i)); break;
                case "jump": OpenTask(data.t); break;
                case "migrate": CompleteEra(); break;
                case "dec":
                    SetDecision(data.id, data.v);
                    Navigate("era_" + Mathf.Clamp(state.era, 0, 4) + "_base");
                    if (data.id == "d2" && data.v == "send")
                        ShowNotice("QQ · 陈晨", "是你啊。十几年了。", "23:12", () => Navigate("chen_reply"));
                    if (data.id == "d7" && (data.v == "a" || data.v == "b"))
                        ShowNotice("微信 · 妈妈", data.v == "a" ? "吃了吃了。妈不打扰你。" : "好，那就好。", "23:20", () => Navigate(data.v == "a" ? "mom_reply_a" : "mom_reply_b"));
                    break;
                case "qqTab": Navigate("qq_" + data.t); break;
                case "albumYear":
                    if (hotspotScreens != null && hotspotScreens.ContainsKey("album_" + data.y)) OpenAlbumYear(data.y);
                    else Hint("这一年的相册没有可预览的照片。");
                    break;
                case "wxChat":
                    Navigate(data.c == "mom" ? (state.era >= 4 ? "wx_mom_work" : "wx_mom_college") : "wx_" + data.c);
                    break;
                case "smsMom": Navigate("sms_mom"); break;
                case "smsStat": Navigate("sms_stat"); ReadTask("e3t2", "365 条，你回了 2 条。"); break;
                case "smsBank": Navigate("sms_bank"); break;
                case "memo": Navigate("memo"); break;
                case "memoItem":
                    Navigate("memo_" + data.id);
                    if (data.id == "m1") ReadTask("e3t4", "这条从来没有发出去。");
                    break;
                case "mail": Navigate("mail"); break;
                case "mailItem":
                    Navigate("mail_" + data.id);
                    if (data.id == "o1") ReadTask("e5t1", "2023 年 7 月 3 日。你的第一份工作。");
                    if (data.id == "o3")
                    {
                        MarkFlag("momMail");
                        Hint("妈不是要手机。她是想看看你从小到大的照片。");
                    }
                    break;
                case "wxStat": Navigate("wx_stat"); ReadTask("e5t4", "312 条。你一条也没有回。"); break;
                case "wxOlder": Navigate(state.era >= 4 ? "wx_mom_work_older" : "wx_mom_college"); break;
                case "smsOlder": Navigate(screen == "sms_mom" ? "sms_mom_older" : "sms_mom_all"); break;
                case "prof":
                    string profile = data.n == "陈晨" ? "prof_chen" : data.n == "妈妈" ? "prof_mom" : "prof_other";
                    Navigate(profile);
                    if (data.n == "陈晨") ReadTask("e1t2", "十三年了，她还在这个号上。昨天她还来看过你的空间。");
                    if (data.n == "妈妈") ReadTask("e1t3", "她给你留过 5 条，你一条也没回。");
                    break;
                case "photo": OpenPhoto(data.y, Parse(data.i)); break;
                case "photoNav": MovePhoto(Parse(data.d)); break;
                case "goFate": Navigate("fate"); break;
                case "fate": ChooseFate(data.v); break;
                case "finish": Finish(); break;
                case "restart": Restart(); break;
                case "log": ReadLog(Parse(data.i)); break;
                case "msg":
                    if (!string.IsNullOrEmpty(data.k)) ReadTask(data.k, "已读。已经记进这一段的迁移清单。");
                    break;
                case "voice":
                    if (screen == "wx_mom_college_voice") break;
                    if (!HasFlag("e4t1")) StartCoroutine(PlayVoice());
                    else Navigate("wx_mom_college_voice_done");
                    break;
                case "chatImg": Hint(data.c ?? "一张照片。"); break;
                case "hintBtn": Hint(HintText); break;
            }
        }

        public void DebugAction(string act, string field, string value, string secondField = null, string secondValue = null)
        {
            HotspotValues values = new HotspotValues();
            if (!string.IsNullOrEmpty(field)) typeof(HotspotValues).GetField(field)?.SetValue(values, value);
            if (!string.IsNullOrEmpty(secondField)) typeof(HotspotValues).GetField(secondField)?.SetValue(values, secondValue);
            HandleSpot(new Hotspot { act = act, data = values });
        }

        private void ReadTask(string id, string message)
        {
            if (HasFlag(id)) return;
            MarkFlag(id);
            Hint(message);
        }

        private IEnumerator PlayVoice()
        {
            Navigate("wx_mom_college_voice");
            int request = ++voiceRequest;
            Hint("正在播放语音转写……");
            yield return new WaitForSeconds(1.6f);
            if (request != voiceRequest || screen != "wx_mom_college_voice") yield break;
            ReadTask("e4t1", "她的声音很轻，像怕打扰你。");
            Navigate("wx_mom_college_voice_done");
        }

        private void OpenPhoto(string year, int index)
        {
            photoYear = string.IsNullOrEmpty(year) ? "high" : year;
            photoIndex = Mathf.Max(0, index);
            Navigate(PhotoKey());
            if (photoYear == "high" && photoIndex == 95) ReadTask("e3t3", "2019 年 6 月 9 日。高考结束那天。");
            if (photoYear == "uni" && photoIndex == 1202) ReadTask("e4t4", "2023 年 6 月 20 日。302 四个人站在最前面。");
        }

        private void MovePhoto(int delta)
        {
            int max = photoYear == "high" ? 95 : photoYear == "uni" ? 1202 : 60;
            photoIndex = Mathf.Clamp(photoIndex + delta, 0, max);
            Navigate(PhotoKey());
            if (photoYear == "high" && photoIndex == 95) ReadTask("e3t3", "2019 年 6 月 9 日。高考结束那天。");
            if (photoYear == "uni" && photoIndex == 1202) ReadTask("e4t4", "2023 年 6 月 20 日。302 四个人站在最前面。");
        }

        private string PhotoKey()
        {
            if (photoYear == "high" && photoIndex == 70) return "photo_high_lamp";
            if (photoYear == "high" && photoIndex == 95) return "photo_high_grad";
            if (photoYear == "uni" && photoIndex == 1202) return "photo_uni_grad";
            return "photo_" + photoYear + "_" + photoIndex;
        }

        private void ShowNotice(string app, string body, string time, Action action)
        {
            if (noticeRoot == null) return;
            ClearChildren(noticeRoot);
            noticeRoot.gameObject.SetActive(true);
            Image background = noticeRoot.GetComponent<Image>();
            if (background == null) background = noticeRoot.gameObject.AddComponent<Image>();
            background.sprite = Rounded;
            background.type = Image.Type.Sliced;
            background.color = new Color(0.055f, 0.085f, 0.13f, 0.98f);
            background.raycastTarget = action != null;
            Text(noticeRoot, app, new Vector2(-82, 43), new Vector2(210, 24), 13, "E8EDF4", false);
            Text(noticeRoot, time, new Vector2(145, 43), new Vector2(110, 22), 10, "8F9CAE", true);
            Text(noticeRoot, body, new Vector2(0, 5), new Vector2(344, 54), 13, "F4F0E6", false);
            Text(noticeRoot, action == null ? "" : "点击查看", new Vector2(135, -42), new Vector2(120, 20), 10, "9DB7E8", true);
            BoxCollider collider = noticeRoot.GetComponent<BoxCollider>();
            FridayButton button = noticeRoot.GetComponent<FridayButton>();
            if (action != null)
            {
                if (collider == null) collider = noticeRoot.gameObject.AddComponent<BoxCollider>();
                collider.enabled = true;
                collider.size = new Vector3(382, 124, 3);
                collider.center = new Vector3(0, 0, -4);
                if (button == null) button = noticeRoot.gameObject.AddComponent<FridayButton>();
                button.SetInteractable(true);
                button.Configure(() => { HideNotice(); action(); }, background, null, new Color(0.055f, 0.085f, 0.13f, 0.98f), new Color(0.12f, 0.18f, 0.25f, 1.0f), new Color(0.04f, 0.06f, 0.09f, 1.0f));
            }
            else
            {
                if (collider != null) collider.enabled = false;
                if (button != null) button.Configure(null, null, null, Color.clear, Color.clear, Color.clear);
            }
            if (noticeRoutine != null) StopCoroutine(noticeRoutine);
            noticeRoutine = StartCoroutine(NoticeTimeout());
        }

        private IEnumerator NoticeTimeout()
        {
            yield return new WaitForSeconds(8.0f);
            HideNotice();
        }

        private void HideNotice()
        {
            if (noticeRoutine != null) StopCoroutine(noticeRoutine);
            noticeRoutine = null;
            if (noticeRoot != null)
            {
                noticeRoot.gameObject.SetActive(false);
                ClearChildren(noticeRoot);
            }
        }

        private static int Parse(string value)
        {
            int result;
            return int.TryParse(value, out result) ? result : 0;
        }

        private void AddHotspotRect(Vector2 position, Vector2 size, string label, Action action, string color = null, bool foreground = false)
        {
            RectTransform rect;
            string objectName = "Hit " + label;
            if (string.IsNullOrEmpty(color))
            {
                rect = ui.Panel(hotspotRoot, objectName, position, size, null);
                Image image = rect.gameObject.AddComponent<Image>();
                image.color = new Color(1, 1, 1, 0.001f);
                image.raycastTarget = false;
            }
            else
            {
                rect = ui.Panel(hotspotRoot, objectName, position, size, color);
                Image image = rect.GetComponent<Image>();
                image.sprite = Rounded;
                image.type = Image.Type.Sliced;
                image.raycastTarget = true;
                Text(rect, label, Vector2.zero, size * 0.9f, Mathf.Clamp(size.y * 0.27f, 12, 18), "FFFFFF", true);
            }
            FridayButton button = rect.gameObject.AddComponent<FridayButton>();
            BoxCollider collider = rect.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(size.x, size.y, 3);
            if (foreground) collider.center = new Vector3(0, 0, -6);
            Color normal = string.IsNullOrEmpty(color) ? Color.clear : FridayUI.Color(color);
            Color hover = string.IsNullOrEmpty(color) ? new Color(1, 1, 1, 0.08f) : Color.Lerp(normal, Color.white, 0.16f);
            button.Configure(action, rect.GetComponent<Image>(), null, normal, hover, Color.clear);
            button.ConfigureGesture(phoneGesture);
        }

        private void RenderNewPhone()
        {
            if (newPhonePage == null) return;
            ClearChildren(newPhonePage);
            Card(newPhonePage, "Bg", Vector2.zero, new Vector2(212, 410), "0B0F18");
            Text(newPhonePage, "新手机", new Vector2(0, 180), new Vector2(190, 22), 13, "DFE6F5", true);
            Text(newPhonePage, MigratedCount + " / 5 段", new Vector2(0, 160), new Vector2(190, 16), 9, "7F8AA3", true);
            for (int index = 0; index < 5; index++)
            {
                bool done = state.migrated[index];
                Card(newPhonePage, "Item " + index, new Vector2(0, 115 - index * 43), new Vector2(180, 36), done ? "122419" : "151B27");
                Card(newPhonePage, "Dot " + index, new Vector2(-75, 115 - index * 43), new Vector2(12, 12), done ? "5FBF7F" : "3E4658");
                Text(newPhonePage, EraNames[index], new Vector2(-45, 115 - index * 43), new Vector2(100, 18), 10, done ? "9FC9AD" : "AAB4C8", false);
                Text(newPhonePage, done ? "已迁移" : (state.era == index ? "进行中" : "待迁移"), new Vector2(50, 115 - index * 43), new Vector2(60, 16), 8, done ? "5FBF7F" : "6F7A92", true);
            }
            Card(newPhonePage, "BarBg", new Vector2(0, -125), new Vector2(170, 4), "2A3440");
            Bar(newPhonePage, new Vector2(0, -125), new Vector2(170, 4), MigratedCount / 5.0f, "7F9BFF", "2A3440");
            Text(newPhonePage, "迁移软件 · 本机", new Vector2(0, -150), new Vector2(190, 16), 8, "6F7A92", true);
        }

        private void RenderTimeline()
        {
            if (timelinePage == null) return;
            ClearChildren(timelinePage);
            for (int index = 0; index < 5; index++)
            {
                bool done = state.migrated[index];
                bool cur = state.era == index && !done;
                Pill(timelinePage, EraNames[index], new Vector2(-330 + index * 150, 30), new Vector2(130, 38),
                    done ? "173126" : cur ? "3A2C1A" : "1B232D", done ? "7FD6A8" : cur ? "E0A35A" : "6F7B88");
            }
            Text(timelinePage, "迁移进度", new Vector2(-500, 30), new Vector2(160, 28), 18, "E8E6E1", false, serif);
        }

        private void Card(Transform parent, string name, Vector2 position, Vector2 size, string color)
        {
            RectTransform rect = ui.Panel(parent, name, position, size, color);
            Image image = rect.GetComponent<Image>();
            if (image != null)
            {
                image.sprite = Rounded;
                image.type = Image.Type.Sliced;
            }
        }

        private void Text(Transform parent, string value, Vector2 position, Vector2 size, float fontSize, string color, bool center, TMP_FontAsset font = null)
        {
            ui.Text(parent, value, position, size, fontSize, color, font ?? sans, center ? TextAlignmentOptions.Center : TextAlignmentOptions.Left);
        }

        private void Pill(Transform parent, string label, Vector2 position, Vector2 size, string background, string textColor)
        {
            RectTransform rect = ui.Panel(parent, label, position, size, background);
            Image image = rect.GetComponent<Image>();
            if (image != null)
            {
                image.sprite = Rounded;
                image.type = Image.Type.Sliced;
            }
            Text(rect, label, Vector2.zero, size * 0.9f, 12, textColor, true);
        }

        private void Bar(Transform parent, Vector2 position, Vector2 size, float value, string fillColor, string bgColor)
        {
            RectTransform bg = ui.Panel(parent, "BarBg", position, size, bgColor);
            ui.Panel(bg, "Fill", new Vector2((value - 1) * size.x * 0.5f, 0), new Vector2(size.x * value, size.y), fillColor).GetComponent<Image>().raycastTarget = false;
        }

        private static void ClearChildren(Transform root)
        {
            for (int index = root.childCount - 1; index >= 0; index--)
            {
                GameObject child = root.GetChild(index).gameObject;
                child.SetActive(false);
                UnityEngine.Object.Destroy(child);
            }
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
                    for (int x = 0; x < size; x++)
                    {
                        int dx = x < radius ? radius - x : x >= size - radius ? x - (size - radius - 1) : 0;
                        int dy = y < radius ? radius - y : y >= size - radius ? y - (size - radius - 1) : 0;
                        pixels[y * size + x] = dx * dx + dy * dy <= radius * radius ? white : clear;
                    }
                texture.SetPixels32(pixels);
                texture.Apply();
                texture.hideFlags = HideFlags.DontSave;
                rounded = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(18, 18, 18, 18));
                return rounded;
            }
        }
    }
}
