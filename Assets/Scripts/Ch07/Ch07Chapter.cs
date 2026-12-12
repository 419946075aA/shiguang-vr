using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Shiguang.Ch03;
using Shiguang.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shiguang.Ch07
{
    [Serializable]
    public sealed class Ch07Save
    {
        public int v = 1;
        public float elapsed;
        public bool ruleRead;
        public bool reviewRequested;
        public bool logRead;
        public bool revisionRead;
        public bool revisionEvidence;
        public bool bookEnhanced;
        public bool bookEvidence;
        public bool scanOpened;
        public bool plateSourceFound;
        public bool zhouFolderOpened;
        public bool noteRead;
        public bool plateEvidence;
        public bool gl18Delayed;
        public bool gl17Moved;
        public bool plan12;
        public bool scheduled;
        public bool exposureStarted;
        public bool cloudAlarm;
        public bool cloudAborted;
        public bool badExposure;
        public bool heatOff;
        public bool dawn;
        public int frames;
        public bool frame4Included = true;
        public bool stackDone;
        public bool overlayInverted;
        public bool overlayOn;
        public bool aligned;
        public bool marked;
        public bool compareEvidence;
        public int viewerZoom = 1;
        public int viewerRotation;
        public int viewerContrast = 100;
        public bool viewerInverted;
        public int opacity = 100;
        public int rotation;
        public int offsetX;
        public int offsetY;
        public bool submitted;
        public bool zhouMailSent;
        public bool domeClosed;
        public bool handover;
        public bool airplaneOff;
        public bool motherSent;
        public bool motherDraft;
        public bool heardVoice;
        public bool answeredChen;
        public bool intercomRinging;
        public bool intercomDismissed;
        public bool scanner017Opened;
        public bool scannerScanAttempted;
        public bool scannerScanFailed;
        public int scannerScanPercent;
        public int cloudLevel = 1;
        public string masterReply = "未回复";
        public int zhouDraft;
        public bool ended;
        public string conclusion = "none";
        public string signature = "none";
        public string cc = "none";
        public string ending = "none";
    }

    /// <summary>
    /// CH.07《第十七号观测》的纵切片：控制室、TCS、数据工作站、内网机、
    /// 扫描仪、手机和核心证据链/叠合/复核/结局。场景与纹理均为程序化生成，
    /// 不依赖新的 Blender 资产。
    /// </summary>
    public sealed partial class Ch07Chapter : ChapterBase
    {
        [SerializeField] private TMP_FontAsset sans;
        [SerializeField] private TMP_FontAsset serif;
        [SerializeField] private TMP_FontAsset mono;
        [SerializeField] private GameObject tcsCanvas;
        [SerializeField] private GameObject dataCanvas;
        [SerializeField] private GameObject netCanvas;
        [SerializeField] private GameObject scannerCanvas;
        [SerializeField] private GameObject phoneCanvas;
        [SerializeField] private GameObject intercomCanvas;
        [SerializeField] private GameObject endingCanvas;
        [SerializeField] private TMP_Text hudObjective;
        [SerializeField] private TMP_Text hudHint;
        [SerializeField] private TMP_Text hudClock;
        [SerializeField] private Image hudFill;
        [SerializeField] private TMP_Text endingTitle;
        [SerializeField] private TMP_Text endingText;
        [SerializeField] private RawImage windowImage;
        [SerializeField] private Image windowFog;
        [SerializeField] private Light keyLight;
        [SerializeField] private Light lampLight;
        [SerializeField] private Light windowLight;
        [SerializeField] private AudioSource fanHum;
        [SerializeField] private AudioSource intercomRing;
        [SerializeField] private AudioSource alarmBeep;

        private readonly ChapterMeta meta = new ChapterMeta
        {
            id = "ch07",
            title = "第十七号观测",
            accentHex = "#7FA7C9",
            blurb = "替师傅把没交出去的那一格天区拍完。",
            duration = "约 25 分钟",
            scene = "Ch07_SeventeenthObservation",
            endingCount = 3,
            tags = new[] { "职业叙事", "多结局", "单一场景", "程序化素材" }
        };

        private Ch07Save state = new Ch07Save();
        private FridayUI ui;
        private RectTransform tcsPage;
        private RectTransform dataPage;
        private RectTransform netPage;
        private RectTransform scannerPage;
        private RectTransform phonePage;
        private RectTransform intercomPage;
        private int tcsView;
        private int dataView;
        private int netView;
        private int phoneView;
        private string selectedMail = string.Empty;
        private int mailPage;
        private string hint = "20:20，云岭观测站。最后一个夜班。";
        private float initialKey, initialLamp, initialWindow, initialFan;
        private int displayedMinute = -1;
        private bool scanning;
        private Texture2D plateNegative;
        private Texture2D platePositive;
        private Texture2D stackTexture;
        private Texture2D skyTexture;
        private bool exposureRunning;
        private AudioSource windSource;
        private AudioSource heaterSource;
        private AudioSource domeSource;
        private bool dawnSequenceStarted;

        public override string ChapterId => "ch07";
        public override string Title => "第十七号观测";
        public override string AccentHex => "#7FA7C9";
        public override ChapterMeta Meta => meta;
        public Ch07Save State => state;

        private void Awake()
        {
            ui = new FridayUI(sans, serif, mono);
            BuildScreens();
            CreateTextures();
            CreateAmbientAudio();
            if (keyLight != null) initialKey = keyLight.intensity;
            if (lampLight != null) initialLamp = lampLight.intensity;
            if (windowLight != null) initialWindow = windowLight.intensity;
            if (fanHum != null) initialFan = fanHum.volume;
        }

        private void Start()
        {
            tcsView = state.scheduled ? 1 : 0;
            if (state.heatOff) ApplyHeatOff();
            if (state.dawn || state.ended) ApplyDawn();
            if (state.ended)
            {
                ShowEnding();
                ReportProgress(1.0f);
                return;
            }
            if (state.submitted) netView = 6;
            if (state.intercomRinging) RingIntercom();
            if (state.scheduled && state.exposureStarted && !state.cloudAborted && !state.badExposure)
            {
                if (state.cloudAlarm) ShowCloudAlarm();
                else StartExposure();
            }
            if (!state.scannerScanAttempted && state.scannerScanPercent > 0)
                StartScan017();
            RenderAll();
            if (state.elapsed == 0 && !state.scheduled && !state.reviewRequested)
                Hint("20:20。入冬第一场强降温。今晚是 GL-17 今年唯一的窗口，也是本站最后一个有人夜班。");
            ReportProgress(CurrentProgress);
            TryDawn();
        }

        private float CurrentProgress => state.ended ? 1.0f : state.zhouMailSent ? 0.9f :
            state.submitted ? 0.85f : state.compareEvidence ? 0.72f : state.stackDone ? 0.58f :
            state.scheduled ? 0.42f : state.reviewRequested ? 0.12f : 0.05f;

        private void Checkpoint()
        {
            SaveCheckpoint();
            ReportProgress(CurrentProgress);
        }

        protected override void Update()
        {
            base.Update();
            if (state.ended || Time.timeScale == 0f) return;
            state.elapsed += Time.deltaTime;
            int minute = 20 * 60 + 20 + Mathf.FloorToInt(state.elapsed / 30f);
            if (hudClock != null && displayedMinute != minute)
            {
                displayedMinute = minute;
                hudClock.text = (minute / 60 % 24).ToString("00") + ":" + (minute % 60).ToString("00");
            }
            if (!state.intercomRinging && !state.answeredChen && !state.intercomDismissed
                && state.elapsed > 40.0f)
                RingIntercom();
            if (!state.heatOff && (state.cloudAborted || state.badExposure))
                ApplyHeatOff();
            if (!state.dawn && state.submitted && state.airplaneOff)
                ApplyDawn();
        }

        public override string Save() => JsonUtility.ToJson(state);

        public override void Load(string blob)
        {
            if (string.IsNullOrEmpty(blob))
                return;
            try
            {
                Ch07Save loaded = JsonUtility.FromJson<Ch07Save>(blob);
                if (loaded != null)
                    state = loaded;
            }
            catch (Exception)
            {
                state = new Ch07Save();
            }
        }

        public override void Exit()
        {
            base.Exit();
        }

        // ---------------------------------------------------------------- actions

        public void OpenMail(string id)
        {
            selectedMail = id;
            netView = 2;
            if (id == "cleanup") state.ruleRead = true;
            RenderNet();
        }

        public void OpenMoreMail()
        {
            mailPage = mailPage == 0 ? 1 : 0;
            netView = 0;
            RenderNet();
        }

        public void RequestReview()
        {
            state.reviewRequested = true;
            Hint("复核申请已登记。日志系统：复核申请需附证据，48 小时内有效。倒计时 47:38:12。");
            Checkpoint();
            netView = 1;
            RenderNet();
            UpdateHud();
        }

        public void RingIntercom()
        {
            if (state.answeredChen || state.intercomDismissed)
                return;
            state.intercomRinging = true;
            Hint("21:20，门边内线电话响了。来电显示：后勤。");
            if (intercomRing != null) intercomRing.Play();
            RenderIntercom();
        }

        public void AnswerIntercom()
        {
            state.intercomRinging = false;
            state.answeredChen = true;
            if (intercomRing != null) intercomRing.Stop();
            Hint("老陈：小沈，锅炉检修，两点到两点二十停暖。你们那屋最冷，多盖点。");
            RenderIntercom();
            RenderNet();
            UpdateHud();
        }

        public void DismissIntercom()
        {
            state.intercomRinging = false;
            state.intercomDismissed = true;
            if (intercomRing != null) intercomRing.Stop();
            Hint("你没接。21:20 的来电指示灯灭了。");
            RenderIntercom();
        }

        public void OpenScanner017()
        {
            state.scanner017Opened = true;
            Hint("ScanPro 3：017 未扫描。备注是周启明的字：1996.3.14 待复核 未提交。");
            RenderScanner();
        }

        public void RecordScannerSource()
        {
            state.plateSourceFound = true;
            state.zhouFolderOpened = true;
            Hint("已记下 017 的来源路径：\\\\obs\\users\\zhouqm\\未提交\\GL17_960314.tif。去数据工作站可以看到它。");
            RenderScanner();
        }

        public void StartScan017()
        {
            if (!state.scanner017Opened)
            {
                OpenScanner017();
                return;
            }
            if (state.scannerScanAttempted || scanning || state.ended)
                return;
            StartCoroutine(Scan017Routine());
        }

        private IEnumerator Scan017Routine()
        {
            scanning = true;
            Hint("ScanPro 3：开始扫描 017……");
            RenderScanner();
            for (int index = 1 + state.scannerScanPercent / 16; index <= 6; index++)
            {
                state.scannerScanPercent = index * 16;
                RenderScanner();
                yield return new WaitForSeconds(0.35f);
            }
            state.scannerScanPercent = 100;
            state.scannerScanAttempted = true;
            state.scannerScanFailed = true;
            scanning = false;
            Hint("扫描中断：017 底片不在盒中。登记备注仍是周启明的字：1996.3.14 待复核 未提交。");
            RenderScanner();
        }

        public void OpenLog()
        {
            state.logRead = true;
            netView = 1;
            RenderNet();
        }

        public void OpenRevision()
        {
            state.revisionRead = true;
            netView = 3;
            RenderNet();
        }

        public void OpenReview()
        {
            netView = 5;
            RenderNet();
        }

        public void ReplyMaster(int index)
        {
            state.masterReply = index == 0 ? "已列清单，明早提交。" : index == 1 ? "收到。" : "这个站不该没人。";
            Hint(index == 2 ? "站长回信明显变长，最后一句：……先把手上的事做完。" : "已回复站长。");
            RenderNet();
        }

        public int InteractionCount => (state.masterReply != "未回复" ? 1 : 0)
            + (state.answeredChen ? 1 : 0) + (state.heardVoice ? 1 : 0) + (state.motherDraft ? 1 : 0);

        public void DraftMother()
        {
            state.motherDraft = true;
            Hint("无服务，发送失败，已保存为草稿。草稿：今年回。给我留间屋。");
            RenderPhone();
            UpdateHud();
        }

        public void ExportRevision()
        {
            state.revisionEvidence = true;
            SaveCheckpoint();
            Hint("2003 年批量修订记录已导出到证据篮：17 条无理由修改。");
            RenderData();
            RenderNet();
            UpdateHud();
        }

        public void OpenBook()
        {
            dataView = 1;
            RenderData();
        }

        public void OpenViewer()
        {
            dataView = 6;
            RenderData();
        }

        public void ViewerZoom(int delta)
        {
            state.viewerZoom = Mathf.Clamp(state.viewerZoom + delta, 1, 4);
            RenderData();
        }

        public void ViewerRotate()
        {
            state.viewerRotation = (state.viewerRotation + 1) % 4;
            RenderData();
        }

        public void ViewerContrast(int delta)
        {
            state.viewerContrast = Mathf.Clamp(state.viewerContrast + delta, 50, 150);
            RenderData();
        }

        public void ToggleViewerInvert()
        {
            state.viewerInverted = !state.viewerInverted;
            RenderData();
        }

        public void EnhanceBook()
        {
            state.bookEnhanced = true;
            Hint("增强后，铅笔批注显现：17 号 待复核（勿清）。旁边还有一处被擦掉的铅笔印。");
            RenderData();
        }

        public void MarkBook()
        {
            if (!state.bookEnhanced)
            {
                Hint("先把观测本旋转到正向并增强对比度，才能定位批注。");
                return;
            }
            state.bookEvidence = true;
            SaveCheckpoint();
            if (netView == 5) RenderNet();
            Hint("已导出 1996-03-14_观测本_p14.png 到证据篮。");
            RenderData();
            UpdateHud();
        }

        public void OpenScanFolder()
        {
            state.scanOpened = true;
            dataView = 2;
            RenderData();
        }

        public void OpenPlateSource()
        {
            state.plateSourceFound = true;
            state.zhouFolderOpened = true;
            dataView = 3;
            Hint("017.tmp 的来源路径指向 \\\\obs\\users\\zhouqm\\未提交\\GL17_960314.tif。师傅当年自己留了底片。");
            RenderData();
        }

        public void ReadNote()
        {
            state.noteRead = true;
            Hint("望舒：第 17 号我拍到了，没交。2003 年他们要清，我拦不住，就先自己留着。别署我的名，也别跟站里吵。星星在那儿，不在纸上。");
            RenderData();
        }

        public void CopyPlate()
        {
            state.plateEvidence = true;
            SaveCheckpoint();
            if (netView == 5) RenderNet();
            Hint("GL17_960314.tif 已复制到证据篮，源文件保留。");
            RenderData();
            UpdateHud();
        }

        public void DelayGl18()
        {
            state.gl18Delayed = true;
            Hint("GL-18 已延后到明晚。今晚的窗口空出来了。");
            RenderTcs();
        }

        public void MoveGl17()
        {
            state.gl17Moved = true;
            Hint("GL-17 已拖到队列第 3 位。系统：天区 22:10 过中天。");
            RenderTcs();
        }

        public void SetPlan12()
        {
            state.plan12 = true;
            Hint("曝光改为 12×300s。提高信噪比，降低单帧风险。");
            RenderTcs();
        }

        public void SaveSchedule()
        {
            if (!state.gl18Delayed || !state.gl17Moved || !state.plan12)
            {
                Hint("排期还没完成：延后 GL-18、把 GL-17 排到第 3 位、曝光改为 12×300s。");
                return;
            }
            if (InteractionCount < 2)
            {
                Hint("等待期至少做两件日常：回站长 / 接老陈 / 听师傅录音 / 给母亲存草稿。当前 " + InteractionCount + "/4。");
                return;
            }
            state.scheduled = true;
            tcsView = 1;
            Hint("计划已写入 11/21 夜班。GL-17 起始 22:10，圆顶需在 21:55 前转向。");
            StartCoroutine(SweepDome());
            Checkpoint();
            RenderTcs();
            UpdateHud();
        }

        private IEnumerator SweepDome()
        {
            Hint("21:55，圆顶开始转向。窗玻璃上有一道冷光扫过去。");
            if (domeSource != null) domeSource.Play();
            float duration = 1.8f;
            float time = 0.0f;
            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                float sweep = Mathf.Sin(t * Mathf.PI);
                if (windowLight != null) windowLight.intensity = 0.35f + sweep * 0.8f;
                if (windowImage != null) windowImage.color = Color.Lerp(Color.white, new Color(1.0f, 0.82f, 0.62f), sweep * 0.45f);
                if (lampLight != null) lampLight.intensity = 2.2f - sweep * 0.35f;
                yield return null;
            }
            if (windowLight != null) windowLight.intensity = 0.35f;
            if (windowImage != null) windowImage.color = Color.white;
            if (lampLight != null) lampLight.intensity = 2.2f;
            if (domeSource != null) domeSource.Stop();
            Hint("圆顶指向 GL-17。导星误差 12″ → 0.8″。");
        }

        private void ApplyHeatOff()
        {
            state.heatOff = true;
            if (keyLight != null) keyLight.intensity = 0.06f;
            if (lampLight != null) lampLight.intensity = 1.0f;
            if (windowLight != null) windowLight.intensity = 0.15f;
            if (fanHum != null) fanHum.volume = 0.035f;
            if (heaterSource != null) heaterSource.volume = 0f;
            if (windSource != null) windSource.volume = 0.13f;
            if (windowImage != null) windowImage.color = new Color(0.78f, 0.84f, 0.95f, 1.0f);
            if (windowFog != null) windowFog.color = new Color(1, 1, 1, 0.32f);
            Hint("02:00，锅炉停了。暖气片的嘶嘶声突然消失，房间安静得只剩风扇。");
        }

        private void ApplyDawn()
        {
            state.dawn = true;
            if (keyLight != null) keyLight.intensity = 0.32f;
            if (lampLight != null) lampLight.intensity = 0.45f;
            if (windowLight != null) windowLight.intensity = 0.75f;
            if (windSource != null) windSource.volume = 0.035f;
            if (heaterSource != null) heaterSource.volume = 0.055f;
            if (windowImage != null) windowImage.color = new Color(0.78f, 0.86f, 1.0f, 1.0f);
            if (windowFog != null) windowFog.color = new Color(1, 1, 1, 0.04f);
            Hint("05:40 云散，窗外从墨蓝转成灰蓝。06:50 天光。");
        }

        private void CreateAmbientAudio()
        {
            windSource = CreateAmbientSource("CH07 Wind Loop", CreateWindSamples(), 0.10f);
            heaterSource = CreateAmbientSource("CH07 Heater Loop", CreateHeaterSamples(), 0.045f);
            domeSource = CreateAmbientSource("CH07 Dome Loop", CreateDomeSamples(), 0.035f);
            if (windSource != null) windSource.Play();
            if (heaterSource != null) heaterSource.Play();
        }

        private AudioSource CreateAmbientSource(string name, float[] samples, float volume)
        {
            GameObject item = new GameObject(name);
            item.transform.SetParent(transform, false);
            AudioSource source = item.AddComponent<AudioSource>();
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, 22050, false);
            clip.SetData(samples, 0);
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0.25f;
            source.volume = volume;
            return source;
        }

        private static float[] CreateWindSamples()
        {
            const int rate = 22050;
            float[] data = new float[rate * 8];
            System.Random random = new System.Random(17023);
            float low = 0.0f;
            for (int index = 0; index < data.Length; index++)
            {
                float white = (float)random.NextDouble() * 2.0f - 1.0f;
                low += (white - low) * 0.008f;
                float gust = 0.55f + 0.45f * Mathf.Sin(index / (float)rate * 0.35f);
                data[index] = low * 2.4f * gust;
            }
            FadeLoop(data, rate / 10);
            return data;
        }

        private static float[] CreateHeaterSamples()
        {
            const int rate = 22050;
            float[] data = new float[rate * 5];
            System.Random random = new System.Random(14021);
            float low = 0.0f;
            for (int index = 0; index < data.Length; index++)
            {
                float white = (float)random.NextDouble() * 2.0f - 1.0f;
                low += (white - low) * 0.45f;
                data[index] = (low - white * 0.25f) * 0.16f;
            }
            FadeLoop(data, rate / 8);
            return data;
        }

        private static float[] CreateDomeSamples()
        {
            const int rate = 22050;
            float[] data = new float[rate * 4];
            System.Random random = new System.Random(9017);
            for (int index = 0; index < data.Length; index++)
            {
                float sine = Mathf.Sin(index / (float)rate * 2.0f * Mathf.PI * 31.0f);
                float noise = (float)random.NextDouble() * 2.0f - 1.0f;
                data[index] = sine * 0.06f + noise * 0.012f;
            }
            FadeLoop(data, rate / 6);
            return data;
        }

        private static void FadeLoop(float[] data, int fade)
        {
            for (int index = 0; index < fade && index < data.Length; index++)
            {
                float t = index / (float)fade;
                data[index] *= t;
                data[data.Length - 1 - index] *= t;
            }
        }

        public void StartExposure()
        {
            if (!state.scheduled || exposureRunning || state.ended || state.cloudAlarm || state.cloudAborted || state.badExposure)
                return;
            state.exposureStarted = true;
            exposureRunning = true;
            StartCoroutine(ExposureRoutine());
        }

        private IEnumerator ExposureRoutine()
        {
            tcsView = 1;
            for (int index = 1 + Mathf.Clamp(state.frames, 0, 7); index <= 7; index++)
            {
                state.frames = index;
                Hint("曝光中 " + index + " / 12。导星误差 0.8″。");
                RenderTcs();
                yield return new WaitForSeconds(0.45f);
            }
            ShowCloudAlarm();
            SaveCheckpoint();
        }

        private void ShowCloudAlarm()
        {
            state.cloudAlarm = true;
            state.cloudLevel = 6;
            tcsView = 2;
            exposureRunning = false;
            if (alarmBeep != null) alarmBeep.Play();
            Hint("01:40，云量从 2/8 升到 6/8，超限。已完成 7 帧，第 8 帧进行中。");
            RenderTcs();
        }

        public void AbortExposure()
        {
            state.cloudAborted = true;
            state.badExposure = false;
            state.frames = 7;
            state.cloudLevel = 6;
            tcsView = 1;
            if (alarmBeep != null) alarmBeep.Stop();
            ApplyHeatOff();
            SaveCheckpoint();
            Hint("已中止，保留 7/12 帧，指向保持。没有“重来”按钮。");
            RenderTcs();
            UpdateHud();
        }

        public void ContinueExposure()
        {
            state.badExposure = true;
            state.cloudAborted = false;
            state.frames = 12;
            state.cloudLevel = 6;
            tcsView = 1;
            if (alarmBeep != null) alarmBeep.Stop();
            ApplyHeatOff();
            SaveCheckpoint();
            Hint("继续曝光完成 12 帧，但后 5 帧被云遮住。堆叠信噪比会下降。");
            RenderTcs();
            UpdateHud();
        }

        public void ToggleFrame4()
        {
            state.frame4Included = !state.frame4Included;
            RenderData();
        }

        public void RunStack()
        {
            if (state.frames < 6 || (!state.cloudAborted && !state.badExposure))
            {
                Hint("帧数不足，先完成/中止曝光。");
                return;
            }
            if (state.frame4Included)
            {
                Hint("第 4 帧有一条细斜线（卫星拖线）。先取消勾选第 4 帧。");
                return;
            }
            state.stackDone = true;
            Hint("对齐/叠加完成。输出 GL17_stack.fits，信噪比 4.1 → 11.8。");
            Checkpoint();
            dataView = 5;
            RenderData();
            UpdateHud();
        }

        public void InvertPlate()
        {
            state.overlayInverted = true;
            CheckOverlay();
            Hint("1996 负片已反相为正像。");
            RenderData();
        }

        public void ToggleOverlay()
        {
            state.overlayOn = true;
            CheckOverlay();
            Hint("已把 2026 合成图作为底图叠加。拉低不透明度并微调偏移。");
            RenderData();
        }

        public void AdjustOpacity(int delta)
        {
            state.opacity = Mathf.Clamp(state.opacity + delta, 0, 100);
            CheckOverlay();
            RenderData();
        }

        public void AdjustRotation(int delta)
        {
            state.rotation = Mathf.Clamp(state.rotation + delta, 0, 10);
            CheckOverlay();
            RenderData();
        }

        public void AdjustX(int delta)
        {
            state.offsetX = Mathf.Clamp(state.offsetX + delta, 0, 6);
            CheckOverlay();
            RenderData();
        }

        public void AdjustY(int delta)
        {
            state.offsetY = Mathf.Clamp(state.offsetY + delta, 0, 4);
            CheckOverlay();
            RenderData();
        }

        private void CheckOverlay()
        {
            state.aligned = state.overlayInverted && state.overlayOn
                && state.opacity == 50 && state.rotation == 3
                && state.offsetX == 3 && state.offsetY == 1;
            if (state.aligned)
                Hint("两张图的星点重合。对齐残差 0.4 像素。05h35m17s −05°23′ 出现一个变源。");
        }

        public void MarkTarget()
        {
            if (!state.aligned)
            {
                Hint("还没对齐：反相、叠加、不透明度 50%、旋转 0.3°、偏移 (3,1)。");
                return;
            }
            state.marked = true;
            Hint("已放置十字标记。可以导出对比图。");
            RenderData();
        }

        public void ExportCompare()
        {
            if (!state.aligned || !state.marked)
            {
                Hint("先对齐并标记目标，再导出对比图。");
                return;
            }
            state.compareEvidence = true;
            if (netView == 5) RenderNet();
            Hint("GL17_compare.png 已生成并加入证据篮，坐标自动填入复核申请。");
            Checkpoint();
            RenderData();
            UpdateHud();
        }

        public void SetConclusion(int index)
        {
            if (state.submitted) return;
            state.conclusion = index == 0 ? "real" : index == 1 ? "unconfirmed" : "flaw";
            RenderNet();
        }

        public void SetSignature(int index)
        {
            if (state.submitted) return;
            state.signature = index == 0 ? "solo" : index == 1 ? "joint" : "zhou";
            RenderNet();
        }

        public void SetCc(int index)
        {
            if (state.submitted) return;
            state.cc = index == 0 ? "hq" : "internal";
            RenderNet();
        }

        public int EvidenceCount => (state.revisionEvidence ? 1 : 0) + (state.bookEvidence ? 1 : 0)
            + (state.plateEvidence ? 1 : 0) + (state.compareEvidence ? 1 : 0);

        public void SubmitReview()
        {
            if (state.submitted) return;
            if (EvidenceCount < 4)
            {
                Hint("证据不足 " + EvidenceCount + "/4：修订记录、观测本、底片、对比图。");
                return;
            }
            if (state.conclusion == "none" || state.signature == "none" || state.cc == "none")
            {
                Hint("结论、署名方式、抄送必须各选一项。");
                return;
            }
            state.submitted = true;
            netView = 6;
            // Closing the dome and writing the handover become available on the other panels.
            RenderTcs();
            RenderData();
            Hint("复核申请 #20261122-0017 已受理，清理任务已挂起。回执将在 06:00 卫星链路恢复后发出。");
            Checkpoint();
            RenderNet();
            UpdateHud();
        }

        public void SendZhou(int preset)
        {
            if (!state.submitted)
            {
                Hint("先提交复核申请，发送按钮才会亮。");
                return;
            }
            state.zhouMailSent = true;
            string body = preset == 0 ? "师傅，第 17 号我拍到了。是真的。"
                : preset == 1 ? "师傅，你说得对，星星在那儿，不在纸上。我交上去了。"
                : "师傅，我按规矩署名了。你别怪我。";
            Hint("已发送给 zhouqiming@：" + body + "  服务器日志：已投递。该账号无人登录。");
            Checkpoint();
            netView = 6;
            RenderNet();
            UpdateHud();
        }

        public void CloseDome()
        {
            state.domeClosed = true;
            Hint("圆顶已关闭。03:10 的风声被关在门外。");
            RenderTcs();
            TryDawn();
        }

        public void WriteHandover()
        {
            state.handover = true;
            Hint("给下一班的交接.txt：最后一班，GL-17 已提交。");
            RenderData();
            TryDawn();
        }

        public void ToggleAirplane()
        {
            if (!state.submitted)
            {
                Hint("等复核提交后，再决定天亮时要不要打开信号。");
                return;
            }
            state.airplaneOff = !state.airplaneOff;
            Hint(state.airplaneOff ? "飞行模式已关闭。信号格出现，微信草稿旁出现“重发”。" : "飞行模式已打开。");
            if (state.airplaneOff && state.submitted)
                ApplyDawn();
            RenderPhone();
            TryDawn();
        }

        public void ResendMother()
        {
            if (!state.airplaneOff)
            {
                Hint("手机还在飞行模式，先关闭飞行模式。");
                return;
            }
            state.motherSent = true;
            Hint("消息已送达。07:05，母亲回复：回吧。妈给你留了房间。");
            RenderPhone();
            TryDawn();
        }

        private void TryDawn()
        {
            if (state.ended || dawnSequenceStarted)
                return;
            if (state.domeClosed && state.handover && state.airplaneOff)
                StartCoroutine(DawnSequence());
        }

        private IEnumerator DawnSequence()
        {
            dawnSequenceStarted = true;
            ApplyDawn();
            Hint("05:40，云散了。窗外从墨蓝转成灰蓝。");
            yield return new WaitForSeconds(2.4f);
            Hint("06:50，天光。圆顶外壳反光刺眼。");
            yield return new WaitForSeconds(2.4f);
            ResolveEnding();
        }

        public void FinishNight()
        {
            if (state.ended) return;
            ResolveEnding();
        }

        public string DebugEndingId => EndingId();

        private string EndingId()
        {
            if (state.submitted && state.conclusion == "real"
                && (state.signature == "joint" || state.signature == "zhou") && state.cc == "hq")
                return "E07-A";
            if (state.submitted && state.conclusion == "real" && state.cc == "internal")
                return "E07-B";
            return "E07-C";
        }

        private void ResolveEnding()
        {
            if (state.ended) return;
            StopAllCoroutines();
            intercomRing?.Stop();
            alarmBeep?.Stop();
            domeSource?.Stop();
            ApplyDawn();
            state.ended = true;
            state.ending = EndingId();
            Checkpoint();
            ReportEnding(state.ending);
            ShowEnding();
        }

        private void SetWorkstationsActive(bool active)
        {
            foreach (GameObject canvas in new[] { tcsCanvas, dataCanvas, netCanvas, scannerCanvas, phoneCanvas, intercomCanvas })
                if (canvas != null) canvas.SetActive(active);
        }

        private void ShowEnding()
        {
            string ending = state.ending;
            SetWorkstationsActive(false);
            if (endingCanvas != null)
                endingCanvas.SetActive(true);
            if (endingTitle != null)
                endingTitle.text = ending == "E07-A" ? "保留夜班" : ending == "E07-B" ? "安静归档" : "划痕";
            if (endingText != null)
            {
                string extra = string.Empty;
                if (state.masterReply == "这个站不该没人。")
                    extra += "\n\n站长转发回执时多写了一句：先把手上的事做完。";
                if (state.answeredChen)
                    extra += "\n\n06:50，老陈在门口递了一杯热水。";
                if (state.motherSent)
                    extra += "\n\n手机里母亲最后一条：回吧。妈给你留了房间。";
                if (ending == "E07-A")
                    endingText.text = "07:30，站务通收到总部自动回执，站长转发：\n\nGL-17 确认变源，巡天表第 17 格建议纳入长期监测；无人值守方案延至 2027 年 6 月。\n\n给下一班的交接.txt 最后一行自动变成：下一班：仍有人。" + extra;
                else if (ending == "E07-B")
                    endingText.text = "总部没有回音。日志系统里第 17 号状态变成“已复核，保留”。\n\n沈望舒合同到期下山。手机在 07:05 收到母亲第二条消息：回来吧，妈给你留了房间。" + extra;
                else
                    endingText.text = "48 小时后，\\\\obs\\archive\\scan\\017.tmp 被删除，剩余空间 +0。\n\n给下一班的交接.txt 仍然空着。\n\n星星还在那儿。只是没有人把它交上去。" + extra;
            }
            UpdateHud();
        }

        public void Restart()
        {
            StopAllCoroutines();
            scanning = exposureRunning = false;
            intercomRing?.Stop();
            alarmBeep?.Stop();
            domeSource?.Stop();
            state = new Ch07Save();
            SetWorkstationsActive(true);
            if (endingCanvas != null)
                endingCanvas.SetActive(false);
            tcsView = dataView = netView = phoneView = 0;
            selectedMail = string.Empty;
            mailPage = 0;
            dawnSequenceStarted = false;
            displayedMinute = -1;
            if (keyLight != null) keyLight.intensity = initialKey;
            if (lampLight != null) lampLight.intensity = initialLamp;
            if (windowLight != null) windowLight.intensity = initialWindow;
            if (fanHum != null) fanHum.volume = initialFan;
            if (windowImage != null) windowImage.color = Color.white;
            if (windowFog != null) windowFog.color = new Color(1, 1, 1, 0);
            if (windSource != null) windSource.volume = 0.10f;
            if (heaterSource != null) heaterSource.volume = 0.045f;
            Checkpoint();
            RenderAll();
            Hint("重新开始：20:20，云岭观测站。");
        }

        // ---------------------------------------------------------------- helpers

        public void Hint(string value)
        {
            hint = value;
            if (hudHint != null)
                hudHint.text = value;
            UpdateHud();
        }

        private void UpdateHud()
        {
            if (hudObjective != null)
            {
                string objective;
                if (!state.reviewRequested) objective = "读清理清单，申请 GL-17 复核";
                else if (!state.revisionEvidence) objective = "查 1996 日志，导出 2003 修订记录";
                else if (!state.bookEvidence) objective = "找到原始观测本并标记为证据";
                else if (!state.plateEvidence) objective = "找到第 17 号底片并复制";
                else if (!state.scheduled) objective = "把 GL-17 排进今晚";
                else if (!state.stackDone) objective = "完成曝光，堆叠第 4 帧以外的帧";
                else if (!state.compareEvidence) objective = "叠合 1996/2026，标记变源";
                else if (!state.submitted) objective = "写复核申请：结论 / 署名 / 抄送";
                else if (!state.zhouMailSent) objective = "给周启明的账号写最后一封信";
                else if (!(state.domeClosed && state.handover && state.airplaneOff)) objective = "天亮前收尾：圆顶 / 交接 / 手机";
                else objective = "天亮。";
                hudObjective.text = objective;
            }
            if (hudFill != null)
                hudFill.fillAmount = Mathf.Clamp01(ProgressValue());
            if (hudHint != null && !string.IsNullOrEmpty(hint))
                hudHint.text = hint;
        }

        private float ProgressValue()
        {
            int count = (state.reviewRequested ? 1 : 0) + (state.revisionEvidence ? 1 : 0)
                + (state.bookEvidence ? 1 : 0) + (state.plateEvidence ? 1 : 0)
                + (state.scheduled ? 1 : 0) + (state.stackDone ? 1 : 0)
                + (state.compareEvidence ? 1 : 0) + (state.submitted ? 1 : 0)
                + (state.zhouMailSent ? 1 : 0);
            return count / 9.0f;
        }
    }
}
