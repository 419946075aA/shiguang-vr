using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using Shiguang.Ch01;
using Shiguang.Ch02;
using Shiguang.Ch03;
using Shiguang.Ch07;
using Shiguang.Ch10;
using UnityEngine;

class Test
{
    const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    static void Set(object o, string k, object v) => o.GetType().GetField(k, flags).SetValue(o, v);
    static T Get<T>(object o, string k) => (T)o.GetType().GetField(k, flags).GetValue(o);
    static void Call(object o, string k) => o.GetType().GetMethod(k, flags).Invoke(o, null);
    static int tests;
    static void Check(bool ok, string reason)
    {
        if (!ok)
            throw new Exception(reason);
        tests++;
    }

    static void Echo()
    {
        for (int stage = 1; stage <= 3; stage++)
        {
            var flow = new EchoFlowController();
            flow.Load(JsonUtility.ToJson(new EchoFlowSave { verifyStarted = true, verifyStep = stage }));
            flow.Tick(3 - stage);
            Check(!flow.State.verifyPassed, "early verification");
            flow.Tick();
            Check(flow.State.verifyPassed, "blocked verification " + stage);
        }

        var f = new EchoFlowController();
        f.Load(JsonUtility.ToJson(new EchoFlowSave { verifyStarted = true, verifyStep = 1 }));
        f.Tick();
        f.Freeze();
        f.Tick(8);
        Check(!f.State.verifyPassed && f.State.ending == "freeze", "verification after ending");
        var end = new EchoEndingController();
        var resumed = new EchoFlowController();
        Set(resumed, "endingController", end);
        resumed.Load(f.Save());
        Check(end.shown == "freeze", "missing end panel");
        var phone = new EchoPhoneController();
        var chapter = new EchoFlowController();
        Set(phone, "flow", chapter);
        Set(phone, "callSource", new AudioSource());
        Set(phone, "r1Clip", new AudioClip());
        phone.Ring(1);
        Call(phone, "Answer");
        Call(phone, "FinishCall");
        phone.Ring(3);
        phone.Tick();
        Check(Get<int>(phone, "current") == 3 && !chapter.State.clue12, "stale callback terminated call 3");
        Call(phone, "Answer");
        Check(chapter.State.clue12, "missed clue");
        var audio = new EchoAudioDirector();
        var fan = new AudioSource();
        var back = new AudioSource();
        Set(audio, "flow", chapter);
        Set(audio, "rearFanSource", fan);
        Set(audio, "rearSource", back);
        Set(audio, "leftSource", new AudioSource());
        Set(audio, "vm2", new AudioClip());
        Set(audio, "vm3", new AudioClip());
        audio.PlayV3();
        Check(fan.isPlaying && back.isPlaying, "fan sound");
        audio.PlayV2();
        Check(!fan.isPlaying && !back.isPlaying, "looping fan on voicemail switch");
        Console.WriteLine("PASS CH01 verification steps 1–3, ending interruption/restore, early hangup isolation");
    }

    static (RadioChapterController c, RadioFlowController flow, Transform[] screws, GameObject label) Radio(string state = "")
    {
        var c = new RadioChapterController();
        var flow = new RadioFlowController();
        var screws = Enumerable.Range(0, 4).Select(i => (Transform)new GameObject().transform).ToArray();
        var label = new GameObject();
        Set(c, "signal", new RadioSignalController());
        Set(c, "flow", flow);
        Set(flow, "chapter", c);
        Set(flow, "screws", screws);
        Set(flow, "batteryModels", new Transform[2]);
        Set(flow, "tapeLabel", label.transform);
        Set(flow, "femaleCards", Enumerable.Range(0, 9).Select(_ => new AudioClip()).ToArray());
        Call(flow, "Awake");
        c.Load(state);
        flow.RestoreFromSave();
        return (c, flow, screws, label);
    }

    static void RadioTest()
    {
        var hit = Radio();
        var assembly = new GameObject("Radio");
        var cover = new GameObject("BackCover");
        var rear = new GameObject("COL_BackCover").AddComponent<BoxCollider>();
        var battery = new GameObject("COL_BatteryCover").AddComponent<BoxCollider>();
        foreach (var t in new[]
        {
            cover.transform,
            rear.transform,
            battery.transform
        }

        )
            t.SetParent(assembly.transform, false);
        Set(hit.flow, "backCover", cover.transform);
        Call(hit.flow, "Awake");
        Call(hit.flow, "ApplyVisualState");
        void Covers(bool b, bool bat, string phase) => Check(rear.enabled == b && battery.enabled == bat, "cover targets " + phase);
        Covers(false, false, "old scene discovery");
        hit.flow.NextPage();
        hit.flow.OpenDrawer();
        hit.flow.OpenBox();
        for (int i = 0; i < 4; i++)
            hit.flow.ScrewRemoved(i);
        Covers(true, false, "ready for removal");
        hit.flow.HandleBackCover();
        Covers(false, false, "capacitor");
        hit.flow.RemoveOldCapacitor();
        hit.flow.InstallCapacitor();
        hit.flow.DipSwab();
        for (int i = 0; i < 4; i++)
            hit.flow.WipeContacts();
        Covers(false, false, "cleaning");
        hit.flow.WipeContacts();
        Covers(true, false, "ready to replace");
        hit.flow.HandleBackCover();
        hit.flow.InstallBattery(0);
        Covers(false, false, "one battery");
        hit.flow.InstallBattery(1);
        Covers(false, true, "close battery compartment");
        var afterLoad = Radio(hit.c.Save());
        Set(afterLoad.flow, "backCoverCollider", rear);
        Set(afterLoad.flow, "batteryCoverCollider", battery);
        rear.enabled = true;
        battery.enabled = false;
        Call(afterLoad.flow, "ApplyVisualState");
        Covers(false, true, "serialized references after load");
        afterLoad.flow.CloseBatteryCover();
        Covers(false, false, "powered");
        afterLoad.c.State.segA = afterLoad.c.State.segB = afterLoad.c.State.segC = true;
        afterLoad.flow.SkipRecording();
        for (int i = 0; i < 4; i++)
            afterLoad.flow.ScrewBack(i);
        Covers(true, false, "last four screws");
        afterLoad.flow.HandleBackCover();
        Covers(false, false, "ending");
        var hidden = Radio(JsonUtility.ToJson(new RadioSave { powerOn = true, segA = true, segB = true, segC = true, tapeBlankLoaded = true, wordChoices = new[] { 1, 2, 3 } }));
        var knob = new RadioKnob();
        Set(hidden.flow, "volumeKnob", knob);
        knob.ValueChanged += hidden.c.Signal.SetVolume;
        hidden.c.State.pageRead[3] = true;
        knob.SetValue(0);
        hidden.flow.PressHiddenKey();
        hidden.flow.PressRecordKey();
        Check(hidden.c.Signal.Volume == 5 && hidden.c.Signal.CurrentSegmentId == "D" && !Get<bool>(hidden.flow, "recording"), "hidden segment interrupted by same long hold");
        hidden.c.Signal.CurrentSegmentId = null;
        hidden.flow.PressRecordKey();
        Check(Get<bool>(hidden.flow, "recording"), "recording after hidden tape");
        var a = Radio();
        a.flow.OpenDrawer();
        Check(a.label.activeSelf, "drawer label unreachable");
        a.flow.PlaceLabel();
        for (int i = 0; i < 5; i++)
            a.flow.RubLabel();
        Check(a.c.State.clueLabel, "pencil clue");
        a.flow.NextPage();
        a.flow.ScrewRemoved(3);
        a.flow.ScrewRemoved(3);
        a.flow.ScrewRemoved(1);
        var b = Radio(a.c.Save());
        Check(b.c.State.screwsRemoved == 2 && b.screws[0].gameObject.activeSelf && !b.screws[3].gameObject.activeSelf, "saved removal order");
        b.c.State.rewound = true;
        b.c.State.screwsRemoved = 4;
        b.c.State.removedMask = 15;
        b.flow.ScrewBack(2);
        b.flow.ScrewBack(2);
        var z = Radio(b.c.Save());
        Check(z.c.State.screwsBack == 1 && z.screws[0].gameObject.activeSelf && !z.screws[2].gameObject.activeSelf, "saved refit order");
        var old = Radio("{\"screwsRemoved\":2}");
        Check(!old.screws[1].gameObject.activeSelf && old.screws[2].gameObject.activeSelf, "legacy removal count");
        var noTape = Radio(JsonUtility.ToJson(new RadioSave { segA = true, segB = true, segC = true, drawerOpened = true }));
        var root = new GameObject();
        var skip = new GameObject();
        skip.transform.SetParent(root.transform, false);
        var choices = Enumerable.Range(0, 9).Select(_ => new GameObject()).ToArray();
        foreach (var g in choices)
        {
            g.AddComponent<RadioWordcardInput>();
            g.transform.SetParent(root.transform, false);
        }

        var title = new GameObject();
        title.transform.SetParent(root.transform, false);
        var text = title.AddComponent<TMPro.TMP_Text>();
        Set(noTape.flow, "wordcardRoot", root);
        Set(noTape.flow, "skipButton", skip);
        Call(noTape.flow, "RenderNotebook");
        Check(root.activeSelf && skip.activeSelf && choices.All(g => !g.activeSelf) && text.text.Contains("磁带"), "skip unavailable before tape");
        noTape.flow.SkipRecording();
        Check(noTape.c.State.skipRecord && !root.activeSelf && !skip.activeSelf, "skip without tape");
        noTape.flow.LoadBlankTape();
        Check(!noTape.c.State.tapeBlankLoaded, "late tape insert");
        var withTape = Radio(JsonUtility.ToJson(new RadioSave { segA = true, segB = true, segC = true, drawerOpened = true }));
        Set(withTape.flow, "wordcardRoot", root);
        Set(withTape.flow, "skipButton", skip);
        withTape.flow.LoadBlankTape();
        Check(root.activeSelf && skip.activeSelf && choices.All(g => g.activeSelf) && text.text.Contains("红键"), "word cards after tape");
        var saved = new RadioSave
        {
            powerOn = true,
            segA = true,
            segB = true,
            segC = true,
            recorded = true,
            tapeBlankLoaded = true,
            wordChoices = new[]
            {
                1,
                3,
                2
            }
        };
        var r = Radio(JsonUtility.ToJson(saved));
        Check(!r.c.State.recorded, "legacy interrupted recording");
        r.flow.PressRecordKey();
        r.flow.SkipRecording();
        Check(!r.c.State.skipRecord, "concurrent skip");
        r.flow.Tick(4);
        Check(r.c.Signal.CurrentSegmentId == "E", "E start");
        var retry = Radio(r.c.Save());
        retry.flow.SkipRecording();
        Check(retry.c.State.skipRecord, "resumed skip");
        r.c.Signal.CurrentSegmentId = null;
        r.flow.Tick();
        r.flow.PressRecordKey();
        r.flow.Tick(4);
        Check(r.c.Signal.CurrentSegmentId == "E", "E retry");
        r.c.Signal.CurrentSegmentId = null;
        r.flow.OnSegmentCompleted("E");
        r.flow.Tick(5);
        Check(r.c.State.recorded && r.c.State.rewound && r.c.progress == .9f, "record success");
        Console.WriteLine("PASS CH02 cover hit boxes, hidden tape hold, drawer and label, screw order and duplicates, v2 recovery, skip before tape insertion, interrupted and completed playback");
    }

    static void Night()
    {
        var st = new Ch07Save
        {
            scheduled = true,
            exposureStarted = true,
            frames = 4
        };
        var c = new Ch07Chapter();
        c.Load(JsonUtility.ToJson(st));
        Call(c, "Start");
        Check(c.State.frames == 5 && c.progress == .42f, "resume frame");
        c.Tick(3);
        Check(c.State.cloudAlarm && Get<int>(c, "tcsView") == 2, "alarm not raised");
        var d = new Ch07Chapter();
        d.Load(c.Save());
        Call(d, "Start");
        Check(Get<int>(d, "tcsView") == 2, "resume alarm");
        d.State.frame4Included = false;
        d.RunStack();
        Check(!d.State.stackDone, "premature stack");
        d.AbortExposure();
        d.RunStack();
        Check(d.State.stackDone && d.progress == .58f, "stack after abort");
        d.State.submitted = true;
        d.State.signature = "joint";
        d.State.conclusion = "real";
        d.State.cc = "hq";
        d.SetCc(1);
        Check(d.State.cc == "hq", "mutating accepted submission");
        d.State.airplaneOff = d.State.handover = true;
        d.CloseDome();
        d.FinishNight();
        d.Tick(5);
        Check(d.endings.SequenceEqual(new[] { "E07-A" }), "duplicate ending");
        var end = new Ch07Chapter();
        var panel = new GameObject();
        panel.SetActive(false);
        Set(end, "endingCanvas", panel);
        end.Load(d.Save());
        Call(end, "Start");
        Check(panel.activeSelf && end.progress == 1, "restore ending");
        end.Restart();
        Check(!panel.activeSelf && end.progress == .05f && !end.State.ended, "restart");
        var race = new Ch07Chapter();
        race.State.scheduled = true;
        race.StartExposure();
        race.FinishNight();
        race.Restart();
        race.Tick(10);
        Check(!race.State.cloudAlarm && race.State.frames == 0, "old coroutine changed new run");
        var g = new Ch07Chapter();
        foreach (string k in new[]
        {
            "tcsCanvas",
            "dataCanvas",
            "netCanvas",
            "scannerCanvas",
            "phoneCanvas",
            "intercomCanvas",
            "endingCanvas"
        }

        )
            Set(g, k, new GameObject());
        g.State.scheduled = true;
        g.State.exposureStarted = true;
        g.State.cloudAborted = true;
        g.State.frames = 7;
        g.State.revisionEvidence = g.State.plateEvidence = g.State.bookEvidence = g.State.compareEvidence = true;
        Call(g, "Awake");
        Call(g, "Start");
        bool Has(string key, string label) => Get<RectTransform>(g, key).children.Any(r => r.gameObject.name == label && r.GetComponent<FridayButton>() != null);
        Check(!Has("tcsPage", "关闭圆顶"), "dome before review");
        g.SetConclusion(0);
        g.SetSignature(1);
        g.SetCc(0);
        g.SubmitReview();
        Check(Has("tcsPage", "关闭圆顶") && Has("dataPage", "给下一班的交接.txt"), "review station refresh");
        g.OpenReview();
        Check(Has("netPage", "给 zhouqiming@ 写信"), "reopen accepted review");
        Check(Has("phonePage", "关闭飞行模式"), "airplane mode action");
        g.ToggleAirplane();
        Check(Has("phonePage", "打开飞行模式"), "phone toggle");
        Console.WriteLine("PASS CH07 partial exposure, cloud alarm/abort, stack guard, immutable review, dawn race and restart");
    }

    static Ch10Chapter Phone(string blob = "")
    {
        var c = new Ch10Chapter();
        foreach (string k in new[]
        {
            "phoneCanvas",
            "newPhoneCanvas",
            "timelineCanvas"
        }

        )
            Set(c, k, new GameObject());
        Call(c, "Awake");
        c.Load(blob);
        Call(c, "Start");
        return c;
    }

    static int clicks;
    static void Tap(Ch10Chapter c, int x, int y)
    {
        var root = Get<RectTransform>(c, "hotspotRoot");
        var buttons = root.children.Cast<RectTransform>().Where(r => r.gameObject.activeSelf && r.GetComponent<FridayButton>() != null && Math.Abs(r.point.x + 205 - x) < r.size.x * .5 && Math.Abs(432 - r.point.y - y) < r.size.y * .5).ToList();
        Check(buttons.Count == 1, c.ScreenKey + " at " + x + "," + y + " hits=" + buttons.Count);
        buttons.Single().GetComponent<FridayButton>().click();
        clicks++;
    }

    static void PhoneTest()
    {
        var c = Phone();
        void T(int x, int y) => Tap(c, x, y);
        void B(int steps = 1)
        {
            while (steps-- > 0)
                T(33, 68);
        }

        T(80, 800);
        T(205, 180);
        T(344, 245);
        T(200, 720);
        B();
        T(345, 300);
        T(149, 242);
        B();
        T(101, 242);
        B(2);
        T(210, 515);
        T(210, 638);
        T(210, 748);
        Check(c.MigratedCount == 1, "primary");
        T(205, 260);
        T(344, 245);
        Check(!c.HasFlag("e2t1"), "automatic log completion");
        T(150, 372);
        T(150, 558);
        T(150, 744);
        T(305, 243);
        T(305, 420);
        T(305, 606);
        Check(!c.HasFlag("e2t1"), "five logs counted as six");
        T(305, 792);
        Check(c.HasFlag("e2t1"), "last log");
        B();
        T(205, 410);
        T(205, 519);
        Check(c.MigratedCount == 2, "middle");
        c = Phone(c.Save());
        Check(Math.Abs(c.progress - .45f) < 1e-4 && c.ScreenKey == "migrate_2", "progress after load");
        T(205, 186);
        T(205, 748);
        Check(c.MigratedCount == 2 && c.State.era == 2, "prior migration repeated");
        T(205, 335);
        T(344, 245);
        T(286, 67);
        T(286, 67);
        T(89, 135);
        B(3);
        T(344, 291);
        T(352, 68);
        B(2);
        T(344, 337);
        T(352, 67);
        B(2);
        T(344, 383);
        T(205, 145);
        B(2);
        T(205, 552);
        T(205, 725);
        T(205, 780);
        Check(c.MigratedCount == 3, "high school");
        T(205, 411);
        T(344, 245);
        T(135, 175);
        B();
        c.Tick(2);
        Check(!c.HasFlag("e4t1") && c.ScreenKey == "era_3_base", "voice interrupt");
        T(344, 245);
        T(135, 175);
        c.Tick(2);
        B();
        T(344, 291);
        T(146, 107);
        B();
        T(344, 348);
        T(145, 678);
        B();
        T(344, 395);
        T(352, 67);
        B(2);
        T(205, 560);
        T(205, 665);
        Check(c.MigratedCount == 4, "university");
        T(205, 487);
        T(344, 245);
        T(205, 134);
        B(2);
        T(344, 291);
        T(99, 145);
        B();
        T(344, 337);
        T(286, 67);
        T(105, 710);
        B(2);
        T(344, 395);
        T(352, 68);
        B(2);
        T(205, 578);
        T(205, 741);
        Check(c.MigratedCount == 5 && c.ScreenKey == "fate", "work");
        T(62, 137);
        T(205, 637);
        Check(c.ScreenKey == "fate", "fate re-entry");
        T(205, 325);
        T(205, 435);
        Check(c.State.ending == "回信", "fate");
        c = Phone(c.Save());
        Check(c.progress == 1f && !Get<GameObject>(c, "timelineCanvas").activeSelf && c.ScreenKey == "ending_回信", "restore ending");
        T(205, 780);
        Check(c.progress == .03f && c.MigratedCount == 0 && Phone(c.blob).ScreenKey == "home", "restart");
        T(345, 256);
        T(205, 190);
        Check(c.ScreenKey == "album", "unavailable album");
        T(205, 375);
        T(75, 157);
        for (int i = 1; i <= 95; i++)
            T(375, 422);
        Check(c.ScreenKey == "photo_high_grad", "photo nav");
        B();
        Check(c.ScreenKey == "album_high", "photo history");
        var gesture = Get<Ch10Gesture>(c, "phoneGesture");
        T(75, 157);
        gesture.BeginAt(Vector2.zero);
        gesture.DragTo(new Vector2(8, 9));
        Check(!gesture.Dragged && c.ScreenKey == "photo_high_0", "touch jitter does not swipe");
        gesture.End();
        gesture.BeginAt(Vector2.zero);
        gesture.DragTo(new Vector2(-60, 0));
        gesture.DragTo(new Vector2(-120, 0));
        Check(gesture.Dragged && c.ScreenKey == "photo_high_1", "one horizontal swipe advances one photo");
        gesture.End();
        gesture.BeginAt(Vector2.zero);
        gesture.DragTo(new Vector2(60, 0));
        Check(c.ScreenKey == "photo_high_0", "reverse photo swipe");
        gesture.End();
        c.OpenScreen("sms_mom");
        gesture.BeginAt(Vector2.zero);
        gesture.DragTo(new Vector2(0, -65));
        Check(c.ScreenKey == "sms_mom_older", "vertical message swipe");
        gesture.End();
        gesture.BeginAt(Vector2.zero);
        gesture.DragTo(new Vector2(0, 65));
        Check(c.ScreenKey == "sms_mom", "reverse message swipe");
        gesture.End();
        c.OpenHome();
        gesture.BeginAt(Vector2.zero);
        gesture.DragTo(new Vector2(60, 0));
        Check(gesture.Dragged && c.ScreenKey == "home", "unsupported swipe stays put and counts as drag");
        gesture.End();
        var endings = new HashSet<string>();
        foreach (string reply in new[]
        {
            "a",
            "c"
        }

        )
            foreach (string fate in new[]
            {
                "keep",
                "mom",
                "sell"
            }

            )
            {
                c = Phone(JsonUtility.ToJson(new Ch10Save { era = 5, migrated = new[] { true, true, true, true, true }, decisions = new[] { "d7:" + reply }, fate = fate }));
                T(205, 435);
                endings.Add(c.State.ending);
            }

        Check(endings.Count == 6, "branch count");
        Console.WriteLine("PASS CH10 " + clicks + " coordinate taps on real hotspot data + generated controls, 5 eras, 6 endings, voice cancellation, photo navigation and save/restore");
    }

    static void AlbumPagingTest()
    {
        var c = Phone();
        c.OpenAlbumYear("uni");
        Tap(c, 337, 822);
        Check(c.ScreenKey == "album_uni_p1", "next button wins over covered photo");
        Tap(c, 205, 822);
        Check(c.ScreenKey == "album_uni", "previous button wins over covered photo");
        Tap(c, 337, 822);
        Tap(c, 73, 822);
        Check(c.ScreenKey == "album_uni", "home button wins over covered photo");
        c.OpenAlbumYear("uni", 4);
        Check(c.ScreenKey == "album_uni_p4", "university page navigation");
        Tap(c, 75, 157);
        Check(c.ScreenKey == "photo_uni_60", "middle photo opens real texture");
        c.Back();
        Check(c.ScreenKey == "album_uni_p4", "photo returns to source album page");
        Check(c.Swipe(0, -1) && c.ScreenKey == "album_uni_p5", "album swipe advances page");
        Check(c.Swipe(0, 1) && c.ScreenKey == "album_uni_p4", "album reverse swipe");
        c.OpenAlbumYear("uni", 80);
        Check(!c.Swipe(0, -1) && c.ScreenKey == "album_uni_p80", "last album page clamps");
        Tap(c, 352, 67);
        Check(c.ScreenKey == "photo_uni_grad" && c.HasFlag("e4t4"), "last page reaches graduation: " + c.ScreenKey + " flag=" + c.HasFlag("e4t4"));
        var gesture = Get<Ch10Gesture>(c, "phoneGesture");
        gesture.BeginAt(Vector2.zero);
        gesture.DragTo(new Vector2(60, 0));
        Check(c.ScreenKey == "photo_uni_1201", "graduation previous photo is continuous");
        gesture.End();
        c.Back();
        Check(c.ScreenKey == "album_uni_p80", "last page retained after viewer");
        c.OpenAlbumYear("high", 6);
        Tap(c, 352, 67);
        Check(c.ScreenKey == "photo_high_grad" && c.HasFlag("e3t3"), "high school final page");
        Console.WriteLine("PASS CH10 album paging, 1203 continuous photos, source-page return and graduation shortcuts");
    }

    static void Main()
    {
        Echo();
        RadioTest();
        Night();
        PhoneTest();
        AlbumPagingTest();
        Console.WriteLine("PASS " + tests + " assertions");
    }
}
