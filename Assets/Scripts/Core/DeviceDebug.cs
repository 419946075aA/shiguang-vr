using System.Collections;
using System.Linq;
using Shiguang.Ch01;
using Shiguang.Ch02;
using Shiguang.Ch03;
using Shiguang.Ch04;
using Shiguang.Ch10;
using Shiguang.Interaction;
using Shiguang.Shell;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Core
{
    public sealed class DeviceDebug : MonoBehaviour
    {
        private IEnumerator Start()
        {
            string mode = null;
#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            AndroidJavaObject intent = activity.Call<AndroidJavaObject>("getIntent");
            mode = intent.Call<string>("getStringExtra", "shiguang_autoplay");
#endif
            if (mode == "ch02")
            {
                yield return RunCh02();
                yield break;
            }
            if (mode == "ch04view")
            {
                yield return new WaitForSecondsRealtime(0.5f);
                AppController.Instance.EnterChapter("Ch04_SeventhVersion");
                yield break;
            }
            if (mode == "ch03view")
            {
                yield return new WaitForSecondsRealtime(0.5f);
                AppController.Instance.EnterChapter("Ch03_Friday");
                yield break;
            }
            if (mode == "ch07view")
            {
                yield return new WaitForSecondsRealtime(0.5f);
                AppController.Instance.EnterChapter("Ch07_SeventeenthObservation");
                yield break;
            }
            if (mode == "ch07shell")
            {
                yield return new WaitForSecondsRealtime(1.2f);
                ShellController shell = Object.FindObjectOfType<ShellController>();
                Debug.Log("SHIGUANG_DEBUG_CH07_SHELL " + (shell != null));
                if (shell != null)
                    shell.EnterCh07();
                yield break;
            }
            if (mode == "ch11shell")
            {
                yield return RunHoloShell();
                yield break;
            }
            if (mode == "shellclick")
            {
                yield return new WaitForSecondsRealtime(1.5f);
                VRPointerTarget exhibit = GameObject.Find("Exhibit CH.10")?.GetComponent<VRPointerTarget>();
                if (exhibit == null)
                {
                    Debug.LogError("SHIGUANG_SHELL_CLICK missing exhibit");
                    yield break;
                }
                exhibit.OnPointerClick(XRNode.RightHand);
                yield return new WaitForSecondsRealtime(3.0f);
                Debug.Log("SHIGUANG_SHELL_CLICK_CH10 " + (Object.FindObjectOfType<Ch10Chapter>() != null));
                Debug.Log("SHIGUANG_DEBUG_COMPLETE shellclick");
                yield break;
            }
            if (mode == "shellray" || mode == "shellclickall")
            {
                yield return RunShellAudit(mode == "shellclickall");
                yield break;
            }
            if (mode == "holostart")
            {
                yield return new WaitForSecondsRealtime(0.5f);
                AppController.Instance.Save.RestartChapter("ch11");
                AppController.Instance.EnterChapter("HoloDemo");
                yield break;
            }
            if (mode == "holoview")
            {
                yield return new WaitForSecondsRealtime(0.5f);
                AppController.Instance.EnterChapter("HoloDemo");
                yield break;
            }
            if (mode == "holo")
            {
                yield return RunHolo();
                yield break;
            }
            if (mode == "html")
            {
                yield return RunHtml();
                yield break;
            }
            if (mode == "ch10")
            {
                yield return RunCh10();
                yield break;
            }
            if (mode == "ch10gestures")
            {
                yield return RunCh10Gestures();
                yield break;
            }
            if (mode == "ch10album")
            {
                yield return RunCh10Album();
                yield break;
            }
            if (mode == "ch10view")
            {
                yield return new WaitForSecondsRealtime(0.5f);
                AppController.Instance.EnterChapter("Ch10_OldPhone");
                yield break;
            }
            if (mode == "ch10shell")
            {
                yield return new WaitForSecondsRealtime(1.2f);
                ShellController shell = Object.FindObjectOfType<ShellController>();
                Debug.Log("SHIGUANG_DEBUG_CH10_SHELL " + (shell != null));
                if (shell != null)
                    shell.EnterCh10();
                yield break;
            }
            if (mode == "ch04")
            {
                yield return RunCh04();
                yield break;
            }
            if (mode == "ch03")
            {
                yield return RunCh03();
                yield break;
            }
            if (mode != "ch01")
                yield break;
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.Save.RestartChapter("ch01");
            AppController.Instance.EnterChapter("Ch01_Echo");
            yield return new WaitForSecondsRealtime(2.5f);
            EchoTutorialController tutorial = Object.FindObjectOfType<EchoTutorialController>();
            tutorial.ViewProfile();
            Debug.Log("SHIGUANG_DEBUG_STEP profile");
            tutorial.PlayTutorialVoicemail();
            Debug.Log("SHIGUANG_DEBUG_STEP tutorial_voicemail");
            yield return new WaitForSecondsRealtime(24.0f);
            tutorial.SubmitDowngrade();
            Debug.Log("SHIGUANG_DEBUG_STEP act1");
            yield return new WaitForSecondsRealtime(3.0f);
            EchoWorkstationController workstation = Object.FindObjectOfType<EchoWorkstationController>();
            workstation.ViewLog();
            workstation.Compare();
            workstation.CompleteBoard();
            Debug.Log("SHIGUANG_DEBUG_STEP board");
            yield return new WaitForSecondsRealtime(4.0f);
            workstation.ReadTicket();
            Debug.Log("SHIGUANG_DEBUG_STEP ticket");
            yield return new WaitForSecondsRealtime(2.0f);
            workstation.PlayV3();
            Debug.Log("SHIGUANG_DEBUG_STEP v3");
            yield return new WaitForSecondsRealtime(12.0f);
            workstation.WitnessProbe();
            yield return new WaitForSecondsRealtime(15.0f);
            EchoFlowController flow = Object.FindObjectOfType<EchoFlowController>();
            flow.AskQuestion("Q1");
            flow.StartVerification();
            yield return new WaitForSecondsRealtime(4.0f);
            flow.AskQuestion("Q7");
            yield return new WaitForSecondsRealtime(5.0f);
            flow.ChooseTrust(0);
            Debug.Log("SHIGUANG_DEBUG_STEP verification");
            yield return WaitForFlag(() => flow.State.verifyPassed, "verify");
            flow.ToggleRecipient("regulator");
            flow.ToggleRecipient("press");
            flow.ToggleRecipient("zhou");
            flow.Deliver();
            Debug.Log("SHIGUANG_DEBUG_STEP delivered");
            yield return new WaitForSecondsRealtime(22.0f);
            flow.CloseCase(0);
            yield return new WaitForSecondsRealtime(2.0f);
            Object.FindObjectOfType<StartupCapture>()?.Capture("echo_ending.png");
            yield return new WaitForSecondsRealtime(1.0f);
            Debug.Log("SHIGUANG_DEBUG_ECHO_STATE probe=" + flow.State.probeSeen + " trust=" + flow.State.trust
                + " verify=" + flow.State.verifyPassed + " delivered=" + flow.State.delivered);
            Debug.Log("SHIGUANG_DEBUG_ENDING " + flow.State.ending);
            Debug.Log("SHIGUANG_DEBUG_COMPLETE ch01");
        }

        private static readonly string[] ShellOpen = { "CH.10", "CH.03", "CH.11", "CH.07" };
        private static readonly string[] ShellHidden = { "CH.01", "CH.02", "CH.04" };

        private static IEnumerator WaitForShell(string id)
        {
            float started = Time.realtimeSinceStartup;
            while (Object.FindObjectOfType<ShellController>() == null || AppController.Instance.IsSwitching)
            {
                if (Time.realtimeSinceStartup - started > 30.0f)
                    throw new System.Exception("SHIGUANG_SHELL_WAIT_TIMEOUT " + id);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(0.5f);
        }

        // Audits every open exhibit with a real ray. With enterEach it also clicks each
        // entrance, confirms the chapter loaded and returns to the hall, so all four
        // entrances are proven on the device instead of only CH.10.
        private IEnumerator RunShellAudit(bool enterEach)
        {
            yield return new WaitForSecondsRealtime(1.5f);
            foreach (string id in ShellOpen)
            {
                yield return WaitForShell(id);
                Camera camera = Camera.main;
                VRPointerTarget exhibit = GameObject.Find("Exhibit " + id)?.GetComponent<VRPointerTarget>();
                if (exhibit == null)
                {
                    Debug.LogError("SHIGUANG_SHELL_RAY_MISSING " + id);
                    continue;
                }
                Vector3 direction = (exhibit.transform.position - camera.transform.position).normalized;
                IVRPointerTarget hit = VRPointer.FindTarget(camera.transform.position, direction, 8.0f, out _);
                Debug.Log("SHIGUANG_SHELL_RAY " + id + " hit=" + ReferenceEquals(hit, exhibit)
                    + " listeners=" + exhibit.onClick.GetPersistentEventCount());
                if (!enterEach) continue;
                exhibit.OnPointerClick(XRNode.RightHand);
                float started = Time.realtimeSinceStartup;
                while (Object.FindObjectOfType<ChapterBase>() == null)
                {
                    if (Time.realtimeSinceStartup - started > 30.0f)
                        throw new System.Exception("SHIGUANG_SHELL_ENTER_TIMEOUT " + id);
                    yield return null;
                }
                yield return new WaitForSecondsRealtime(1.5f);
                Debug.Log("SHIGUANG_SHELL_ENTERED " + id + " " + Object.FindObjectOfType<ChapterBase>().GetType().Name);
                AppController.Instance.ReturnToShell();
                yield return new WaitForSecondsRealtime(1.0f);
            }
            yield return WaitForShell("audit");
            foreach (string id in ShellHidden)
                Debug.Log("SHIGUANG_SHELL_HIDDEN " + id + " " + (GameObject.Find("Exhibit " + id) == null));
            Camera shellCamera = Camera.main;
            string order = string.Join(",", ShellOpen
                .Select(id => GameObject.Find("Exhibit " + id))
                .Where(item => item != null)
                .OrderBy(item => shellCamera.transform.InverseTransformPoint(item.transform.position).x)
                .Select(item => item.name.Replace("Exhibit ", string.Empty)));
            Debug.Log("SHIGUANG_SHELL_ORDER " + order);
            Debug.Log("SHIGUANG_DEBUG_COMPLETE " + (enterEach ? "shellclickall" : "shellray"));
        }

        private void ClickHoloButton(string buttonName)
        {
            GameObject button = GameObject.Find(buttonName);
            if (button == null)
            {
                Debug.LogError("SHIGUANG_HOLO_BUTTON_MISSING " + buttonName);
                return;
            }
            button.GetComponent<VRPointerTarget>().OnPointerClick(XRNode.RightHand);
        }

        private IEnumerator RunHoloShell()
        {
            yield return new WaitForSecondsRealtime(0.8f);
            ShellController shell = Object.FindObjectOfType<ShellController>();
            if (shell == null)
            {
                Debug.LogError("SHIGUANG_CH11_SHELL missing shell");
                yield break;
            }
            shell.EnterCh11();
            yield return new WaitForSecondsRealtime(2.0f);
            HoloChapterController chapter = Object.FindObjectOfType<HoloChapterController>();
            HoloStoryController story = Object.FindObjectOfType<HoloStoryController>();
            Debug.Log("SHIGUANG_CH11_ENTER chapter=" + (chapter != null) + " story=" + (story != null));
            if (chapter == null) yield break;
            chapter.ReturnToShell();
            yield return new WaitForSecondsRealtime(1.5f);
            Debug.Log("SHIGUANG_CH11_RETURN shell=" + (Object.FindObjectOfType<ShellController>() != null));
            Debug.Log("SHIGUANG_DEBUG_COMPLETE ch11shell");
        }

        private IEnumerator RunHolo()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.Save.RestartChapter("ch11");
            AppController.Instance.EnterChapter("HoloDemo");
            yield return new WaitForSecondsRealtime(1.5f);
            HoloWindowController controller = Object.FindObjectOfType<HoloWindowController>();
            if (controller == null)
            {
                Debug.LogError("SHIGUANG_HOLO_ERROR no controller");
                yield break;
            }
            HoloIntroController intro = Object.FindObjectOfType<HoloIntroController>();
            if (intro != null && intro.IsVisible)
            {
                ClickHoloButton("Holo Intro Start");
                yield return new WaitForSecondsRealtime(1.4f);
            }
            controller.EmitEvidence();
            yield return null;
            Debug.Log("SHIGUANG_HOLO_BEFORE_TOGGLE");
            controller.ToggleMemory();
            Debug.Log("SHIGUANG_HOLO_AFTER_TOGGLE");
            yield return null;
            controller.ToggleMemory();
            Debug.Log("SHIGUANG_HOLO_TEST chips=" + controller.ActiveChips.Count);
            HoloStoryController story = Object.FindObjectOfType<HoloStoryController>();
            HoloEvidenceController evidence = Object.FindObjectOfType<HoloEvidenceController>();
            if (story != null && evidence != null)
            {
                ClickHoloButton("Holo Choice 0");
                yield return new WaitForSecondsRealtime(0.2f);
                Debug.Log("SHIGUANG_STORY_TEST gated_prologue=" + story.Act);
                ClickHoloButton("Evidence Tag 0");
                yield return new WaitForSecondsRealtime(1.0f);
                Debug.Log("SHIGUANG_STORY_TEST first=" + story.Act);
                story.ChooseB();
                yield return new WaitForSecondsRealtime(0.2f);
                Debug.Log("SHIGUANG_STORY_TEST gated_author=" + story.Act);
                ClickHoloButton("Evidence Next");
                ClickHoloButton("Evidence Tag 1");
                ClickHoloButton("Holo Choice 1");
                yield return new WaitForSecondsRealtime(1.0f);
                Debug.Log("SHIGUANG_STORY_TEST second=" + story.Act);
                HoloEvidenceController.EvidenceState restored = JsonUtility.FromJson<HoloEvidenceController.EvidenceState>(JsonUtility.ToJson(evidence.State));
                Debug.Log("SHIGUANG_EVIDENCE_TEST completed=" + restored.annotations.Length + " fact=" + restored.fact
                    + " understanding=" + restored.understanding + " checkpoint=" + restored.checkpoint);
            }
            HoloFullFlowController fullFlow = Object.FindObjectOfType<HoloFullFlowController>();
            if (fullFlow != null)
            {
                for (int guard = 0; guard < 60 && !fullFlow.IsEnding; guard++)
                {
                    string kind = fullFlow.CurrentKind;
                    fullFlow.Choose(0);
                    if (kind == "silence") yield return new WaitForSecondsRealtime(12.2f);
                    else if (kind == "memory") yield return new WaitForSecondsRealtime(4.2f);
                    else yield return new WaitForSecondsRealtime(0.55f);
                }
                Debug.Log("SHIGUANG_FULLFLOW_COMPLETE act=" + fullFlow.Act + " score=" + evidence.TotalScore);
                for (int verdict = 0; verdict < 4; verdict++)
                {
                    fullFlow.Begin(8, 4);
                    fullFlow.Choose(verdict);
                    yield return new WaitForSecondsRealtime(0.55f);
                    fullFlow.Choose(0);
                    yield return new WaitForSecondsRealtime(0.55f);
                    Debug.Log("SHIGUANG_ENDING_TEST verdict=" + evidence.State.verdict + " act=" + fullFlow.Act);
                }
            }
            Debug.Log("SHIGUANG_DEBUG_COMPLETE holo");
        }

        private IEnumerator RunHtml()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.EnterChapter("HtmlDemo");
            yield return new WaitForSecondsRealtime(1.5f);
            HtmlPanel panel = Object.FindObjectOfType<HtmlPanel>();
            if (panel == null)
            {
                Debug.LogError("SHIGUANG_HTML_ERROR no panel");
                yield break;
            }
            Debug.Log("SHIGUANG_HTML_PANEL ready=" + panel.Ready + " frames=" + panel.FrameCount + " error=" + panel.LastError);
            panel.DebugTouchPixels(new Vector2(270.0f, 162.5f));
            yield return new WaitForSecondsRealtime(1.0f);
            Debug.Log("SHIGUANG_HTML_TOUCH_STATE " + panel.GetJavascriptResult());
            panel.DebugTouchPixels(new Vector2(270.0f, 730.0f));
            yield return new WaitForSecondsRealtime(1.0f);
            Debug.Log("SHIGUANG_HTML_AFTER_CSS_TOUCH " + panel.GetJavascriptResult());
            panel.DebugSaveCapture("/storage/emulated/0/Android/data/com.shiguang.vr/files/html_demo.jpg");
            Debug.Log("SHIGUANG_DEBUG_COMPLETE html");
        }

        private IEnumerator RunCh10Album()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.Save.RestartChapter("ch10");
            AppController.Instance.EnterChapter("Ch10_OldPhone");
            yield return new WaitForSecondsRealtime(3.0f);
            Ch10Chapter chapter = Object.FindObjectOfType<Ch10Chapter>();
            Ch10Gesture gesture = Object.FindObjectOfType<Ch10Gesture>();
            if (chapter == null || gesture == null) yield break;
            chapter.OpenAlbumYear("uni");
            GameObject nextObject = GameObject.Find("Hit 下一页");
            FridayButton next = nextObject == null ? null : nextObject.GetComponent<FridayButton>();
            if (next != null)
            {
                Camera camera = Camera.main;
                Vector3 direction = (next.transform.position - camera.transform.position).normalized;
                Interaction.IVRPointerTarget hit = Interaction.VRPointer.FindTarget(camera.transform.position, direction, 5.0f, out _);
                Debug.Log("SHIGUANG_CH10_NEXT_RAY " + ReferenceEquals(hit, next));
                next.OnPointerClick(XRNode.RightHand);
                Debug.Log("SHIGUANG_CH10_NEXT_CLICK " + chapter.ScreenKey);
            }
            chapter.OpenAlbumYear("uni", 4);
            Debug.Log("SHIGUANG_CH10_ALBUM_PAGE " + chapter.ScreenKey);
            chapter.DebugAction("photo", "y", "uni", "i", "60");
            Debug.Log("SHIGUANG_CH10_ALBUM_MIDDLE " + chapter.ScreenKey);
            chapter.Back();
            gesture.BeginAt(Vector2.zero);
            gesture.DragTo(new Vector2(0, -65));
            gesture.End();
            Debug.Log("SHIGUANG_CH10_ALBUM_SWIPE " + chapter.ScreenKey);
            chapter.OpenAlbumYear("uni", 80);
            chapter.DebugAction("photo", "y", "uni", "i", "1202");
            gesture.BeginAt(Vector2.zero);
            gesture.DragTo(new Vector2(60, 0));
            gesture.End();
            Debug.Log("SHIGUANG_CH10_ALBUM_PREVIOUS " + chapter.ScreenKey);
            chapter.Back();
            Debug.Log("SHIGUANG_CH10_ALBUM_RETURN " + chapter.ScreenKey);
            Debug.Log("SHIGUANG_DEBUG_COMPLETE ch10album");
        }

        private IEnumerator RunCh10Gestures()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.Save.RestartChapter("ch10");
            AppController.Instance.EnterChapter("Ch10_OldPhone");
            yield return new WaitForSecondsRealtime(3.0f);
            Ch10Chapter chapter = Object.FindObjectOfType<Ch10Chapter>();
            Ch10Gesture gesture = Object.FindObjectOfType<Ch10Gesture>();
            if (chapter == null || gesture == null)
            {
                Debug.LogError("SHIGUANG_CH10_GESTURE missing controller");
                yield break;
            }
            Object.FindObjectOfType<StartupCapture>()?.Capture("ch10_home_hires.png");
            chapter.DebugAction("photo", "y", "high", "i", "0");
            gesture.BeginAt(Vector2.zero);
            gesture.DragTo(new Vector2(8, 9));
            Debug.Log("SHIGUANG_CH10_JITTER " + (!gesture.Dragged && chapter.ScreenKey == "photo_high_0"));
            gesture.End();
            gesture.BeginAt(Vector2.zero);
            gesture.DragTo(new Vector2(-60, 0));
            gesture.DragTo(new Vector2(-120, 0));
            Debug.Log("SHIGUANG_CH10_SWIPE " + (gesture.Dragged && chapter.ScreenKey == "photo_high_1"));
            gesture.End();
            gesture.BeginAt(Vector2.zero);
            gesture.DragTo(new Vector2(60, 0));
            Debug.Log("SHIGUANG_CH10_REVERSE " + (chapter.ScreenKey == "photo_high_0"));
            gesture.End();
            chapter.OpenScreen("sms_mom");
            gesture.BeginAt(Vector2.zero);
            gesture.DragTo(new Vector2(0, -65));
            Debug.Log("SHIGUANG_CH10_MESSAGES " + (chapter.ScreenKey == "sms_mom_older"));
            gesture.End();
            gesture.BeginAt(Vector2.zero);
            gesture.DragTo(new Vector2(0, 65));
            Debug.Log("SHIGUANG_CH10_MESSAGES_BACK " + (chapter.ScreenKey == "sms_mom"));
            gesture.End();
            chapter.OpenHome();
            yield return new WaitForSecondsRealtime(5.0f);
            Debug.Log("SHIGUANG_DEBUG_COMPLETE ch10gestures");
        }

        private IEnumerator RunCh10()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.Save.RestartChapter("ch10");
            AppController.Instance.EnterChapter("Ch10_OldPhone");
            yield return new WaitForSecondsRealtime(1.0f);
            Ch10Chapter chapter = Object.FindObjectOfType<Ch10Chapter>();
            if (chapter == null)
            {
                Debug.LogError("SHIGUANG_DEBUG_CH10 no chapter");
                yield break;
            }
            chapter.OpenTask("e2t1");
            Debug.Log("SHIGUANG_DEBUG_CH10_OPEN_NOT_READ " + !chapter.HasFlag("e2t1"));
            chapter.DebugAction("msg", "k", "e1t1");
            chapter.DebugAction("prof", "n", "陈晨");
            chapter.DebugAction("prof", "n", "妈妈");
            chapter.SetDecision("d1", "keep");
            chapter.DebugAction("dec", "id", "d2", "v", "send");
            yield return new WaitForSecondsRealtime(0.5f);
            Object.FindObjectOfType<StartupCapture>()?.Capture("ch10_opt_notice_device.png");
            chapter.CompleteEra();
            for (int i = 0; i < 6; i++) chapter.DebugAction("log", "i", i.ToString());
            chapter.SetDecision("d3", "keep");
            chapter.CompleteEra();
            chapter.DebugAction("msg", "k", "e3t1");
            chapter.DebugAction("smsStat", "", "");
            chapter.DebugAction("photo", "y", "high", "i", "70");
            chapter.DebugAction("photoNav", "d", "1");
            Debug.Log("SHIGUANG_DEBUG_CH10_PHOTO " + chapter.ScreenKey);
            chapter.DebugAction("photo", "y", "high", "i", "95");
            chapter.DebugAction("memoItem", "id", "m1");
            chapter.SetDecision("d4", "keep");
            chapter.SetDecision("d5", "keep");
            chapter.CompleteEra();
            chapter.DebugAction("voice", "", "");
            yield return new WaitForSecondsRealtime(2.0f);
            chapter.DebugAction("msg", "k", "e4t2");
            chapter.DebugAction("msg", "k", "e4t3");
            chapter.DebugAction("photo", "y", "uni", "i", "1202");
            chapter.SetDecision("d6", "keep");
            chapter.CompleteEra();
            chapter.DebugAction("mailItem", "id", "o1");
            chapter.DebugAction("mailItem", "id", "o3");
            chapter.DebugAction("msg", "k", "e5t2");
            chapter.DebugAction("msg", "k", "e5t3");
            chapter.DebugAction("wxStat", "", "");
            chapter.DebugAction("dec", "id", "d7", "v", "a");
            chapter.CompleteEra();
            chapter.ChooseFate("mom");
            chapter.Finish();
            yield return new WaitForSecondsRealtime(0.5f);
            Object.FindObjectOfType<StartupCapture>()?.Capture("ch10_opt_ending_device.png");
            Debug.Log("SHIGUANG_DEBUG_CH10_FLOW migrated=" + chapter.MigratedCount + " ending=" + chapter.DebugEndingId);
            Debug.Log("SHIGUANG_DEBUG_COMPLETE ch10");
        }

        private IEnumerator RunCh02()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.Save.RestartChapter("ch02");
            AppController.Instance.EnterChapter("Ch02_Radio");
            yield return new WaitForSecondsRealtime(3.0f);
            RadioChapterController chapter = Object.FindObjectOfType<RadioChapterController>();
            RadioFlowController flow = Object.FindObjectOfType<RadioFlowController>();
            RadioKnob tuning = null;
            RadioKnob volume = null;
            foreach (RadioKnob knob in Object.FindObjectsOfType<RadioKnob>())
            {
                if (knob.name == "COL_TuningKnob") tuning = knob;
                if (knob.name == "COL_VolumeKnob") volume = knob;
            }
            flow.OpenNotebook();
            flow.NextPage();
            flow.NextPage();
            flow.NextPage();
            flow.OpenBox();
            flow.OpenDrawer();
            flow.ReadProgram();
            flow.ReadCalendar();
            flow.PlaceLabel();
            for (int index = 0; index < 5; index++) flow.RubLabel();
            for (int index = 0; index < 4; index++) flow.ScrewRemoved(index);
            flow.HandleBackCover();
            flow.RemoveOldCapacitor();
            flow.InstallCapacitor();
            flow.DipSwab();
            for (int index = 0; index < 5; index++) flow.WipeContacts();
            flow.HandleBackCover();
            flow.InstallBattery(0);
            flow.InstallBattery(1);
            flow.CloseBatteryCover();
            Debug.Log("SHIGUANG_DEBUG_STEP radio_repaired");
            tuning.SetValue(91.2f);
            Debug.Log("SHIGUANG_DEBUG_STEP radio_A");
            yield return WaitForFlag(() => chapter.State.segA, "A");
            tuning.SetValue(96.8f);
            Debug.Log("SHIGUANG_DEBUG_STEP radio_B");
            yield return WaitForFlag(() => chapter.State.segB, "B");
            tuning.SetValue(103.5f);
            Debug.Log("SHIGUANG_DEBUG_STEP radio_C");
            yield return WaitForFlag(() => chapter.State.segC, "C");
            volume.SetValue(0.0f);
            flow.PressHiddenKey();
            Debug.Log("SHIGUANG_DEBUG_STEP radio_D");
            yield return WaitForFlag(() => chapter.State.segD, "D");
            flow.LoadBlankTape();
            flow.SelectWordcard(0, 0);
            flow.SelectWordcard(1, 2);
            flow.SelectWordcard(2, 1);
            flow.PressRecordKey();
            Debug.Log("SHIGUANG_DEBUG_STEP radio_record_rewind");
            yield return WaitForFlag(() => chapter.State.rewound, "rewind");
            for (int index = 0; index < 4; index++) flow.ScrewBack(index);
            flow.HandleBackCover();
            yield return new WaitForSecondsRealtime(3.0f);
            Object.FindObjectOfType<StartupCapture>()?.Capture("radio_ending.png");
            yield return new WaitForSecondsRealtime(1.0f);
            Debug.Log("SHIGUANG_DEBUG_RADIO_STATE power=" + chapter.State.powerOn + " A=" + chapter.State.segA
                + " B=" + chapter.State.segB + " C=" + chapter.State.segC + " D=" + chapter.State.segD
                + " recorded=" + chapter.State.recorded + " rewound=" + chapter.State.rewound);
            Debug.Log("SHIGUANG_DEBUG_ENDING " + chapter.State.ending);
            Debug.Log("SHIGUANG_DEBUG_COMPLETE ch02");
        }

        private static void ValidateForumHeader()
        {
            const string title = "《行政通知措辞模板（12 例）》";
            foreach (TMP_Text text in Object.FindObjectsOfType<TMP_Text>())
            {
                if (text.text != title)
                    continue;
                float top = text.rectTransform.anchoredPosition.y + text.rectTransform.rect.height * 0.5f;
                if (top > 333.0f)
                    throw new System.Exception("SHIGUANG_FORUM_HEADER_CLIPPED " + top);
                Debug.Log("SHIGUANG_FORUM_HEADER_OK top=" + top);
                return;
            }
            throw new System.Exception("SHIGUANG_FORUM_HEADER_MISSING");
        }

        private static void ValidateMaRound2Options()
        {
            string[] labels = { "站着开，18:00 站到 18:30，腿会酸。", "我帮你跟主管说。", "你不签，公告发不了。" };
            foreach (string label in labels)
            {
                GameObject item = GameObject.Find(label);
                if (item == null)
                    throw new System.Exception("SHIGUANG_ROUND2_OPTION_MISSING " + label);
                FridayButton button = item.GetComponent<FridayButton>();
                if (button == null || !button.IsInteractable)
                    throw new System.Exception("SHIGUANG_ROUND2_OPTION_DISABLED " + label);
            }
            Debug.Log("SHIGUANG_ROUND2_OPTIONS_OK 3/3");
        }

        private static IEnumerator WaitForFlag(System.Func<bool> predicate, string id)
        {
            float started = Time.realtimeSinceStartup;
            while (!predicate())
            {
                if (Time.realtimeSinceStartup - started > 300.0f)
                    throw new System.Exception("SHIGUANG_DEBUG_TIMEOUT " + id);
                yield return null;
            }
            Debug.Log("SHIGUANG_DEBUG_FLAG " + id);
        }

        private IEnumerator RunCh04()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.Save.RestartChapter("ch04");
            AppController.Instance.EnterChapter("Ch04_SeventhVersion");
            yield return new WaitForSecondsRealtime(2.5f);
            SeventhFlowController flow = Object.FindObjectOfType<SeventhFlowController>();
            flow.OpenMail("luo_final");
            flow.OpenAttachment("luo_final");
            flow.Reply("zhou_first", 1);
            yield return new WaitForSecondsRealtime(3.0f);
            flow.OpenVersionHistory();
            flow.CompareVersions();
            flow.OpenOldPlan();
            flow.MergeVersions();
            flow.PickRamp(0);
            flow.BindXref();
            flow.OpenTitleBlock();
            flow.SetAdvisor(0);
            flow.SetProjectSource(0);
            flow.OpenStatement();
            flow.ToggleFragment("A");
            flow.ToggleFragment("B");
            flow.ToggleFragment("E");
            flow.ToggleFragment("C");
            flow.OpenPlotter();
            flow.ClearJam();
            flow.PrintProof();
            flow.FixFont();
            flow.OpenPlatform();
            flow.RunPreflight();
            flow.OpenSubmit();
            flow.ToggleSubmitCheck(0);
            flow.ToggleSubmitCheck(1);
            flow.UseCertificate();
            flow.ConfirmSubmit();
            Debug.Log("SHIGUANG_DEBUG_STEP ch04_submitted");
            yield return new WaitForSecondsRealtime(35.0f);
            SeventhChapterController chapter = Object.FindObjectOfType<SeventhChapterController>();
            Debug.Log("SHIGUANG_DEBUG_CH04_STATE mode=" + chapter.State.courtyardMode + " credit=" + chapter.State.credit
                + " provenance=" + chapter.State.provenance + " count=" + chapter.StatementCount + " submitted=" + chapter.State.submitted);
            Debug.Log("SHIGUANG_DEBUG_ENDING " + chapter.State.ending);
            Object.FindObjectOfType<StartupCapture>()?.Capture("ch04_ending.png");
            yield return new WaitForSecondsRealtime(1.0f);
            Debug.Log("SHIGUANG_DEBUG_COMPLETE ch04");
        }

        private IEnumerator RunCh03()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            AppController.Instance.Save.RestartChapter("ch03");
            AppController.Instance.EnterChapter("Ch03_Friday");
            yield return new WaitForSecondsRealtime(2.5f);
            Debug.Log("SHIGUANG_CAMERA_ROT " + Camera.main.transform.eulerAngles + " POS " + Camera.main.transform.position);
            FridayFlowController flow = Object.FindObjectOfType<FridayFlowController>();
            flow.OpenDraftFile();
            yield return new WaitForSecondsRealtime(8.0f);
            flow.OpenTemplate();
            ValidateForumHeader();
            flow.CopyDraft(2);
            yield return new WaitForSecondsRealtime(2.0f);
            flow.ReadAnonymousPost();
            yield return new WaitForSecondsRealtime(2.0f);
            flow.SaveAnonymousPost();
            flow.ReplyAnonymousPost();
            flow.SelectReplyPart(0, 2);
            flow.SelectReplyPart(1, 2);
            flow.SelectReplyPart(2, 3);
            flow.SendReply(true);
            Debug.Log("SHIGUANG_DEBUG_STEP ch03_recognized_replied");
            flow.InitiateSign();
            yield return new WaitForSecondsRealtime(14.0f);
            flow.ChooseDialogue("ma", 0);
            yield return new WaitForSecondsRealtime(4.0f);
            flow.ChooseDialogue("ma", 2);
            yield return new WaitForSecondsRealtime(4.0f);
            flow.ChooseDialogue("ma", 1);
            yield return new WaitForSecondsRealtime(5.0f);
            ValidateMaRound2Options();
            flow.ChooseDialogue("ma", 0);
            yield return new WaitForSecondsRealtime(12.0f);
            flow.OpenSchedule();
            flow.OpenWangChat();
            yield return new WaitForSecondsRealtime(3.0f);
            flow.ChooseDialogue("wang", 0);
            yield return new WaitForSecondsRealtime(4.0f);
            flow.ChooseDialogue("wang", 0);
            yield return new WaitForSecondsRealtime(8.0f);
            flow.Preview();
            flow.PublishClick();
            flow.ConfirmPublish();
            Debug.Log("SHIGUANG_DEBUG_STEP ch03_published");
            yield return new WaitForSecondsRealtime(6.0f);
            flow.FastForward();
            yield return new WaitForSecondsRealtime(35.0f);
            Debug.Log("SHIGUANG_CAMERA_ROT_LATE " + Camera.main.transform.eulerAngles + " POS " + Camera.main.transform.position);
            flow.CloseComputer();
            yield return new WaitForSecondsRealtime(4.0f);
            Object.FindObjectOfType<StartupCapture>()?.Capture("ch03_ending.png");
            yield return new WaitForSecondsRealtime(1.0f);
            FridayChapterController chapter = Object.FindObjectOfType<FridayChapterController>();
            Debug.Log("SHIGUANG_DEBUG_STATE recognized=" + chapter.State.recognized + " saved=" + chapter.State.saved
                + " replied=" + chapter.State.replied + " slotB=" + chapter.State.slotB + " slotC=" + chapter.State.slotC
                + " published=" + chapter.State.published + " timeUp=" + chapter.State.timeUp);
            Debug.Log("SHIGUANG_DEBUG_ENDING " + chapter.State.ending + " " + chapter.State.endingVariant);
            Debug.Log("SHIGUANG_DEBUG_COMPLETE ch03");
        }
    }
}
