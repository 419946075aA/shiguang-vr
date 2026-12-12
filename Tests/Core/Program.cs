using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Shiguang.Ch03;
using Shiguang.Core;
using Shiguang.Editor;
using Shiguang.Shell;
using TMPro;
using UnityEngine;

internal static class Program
{
    static int assertions;
    static void Check(bool ok, string description)
    {
        if (!ok) throw new InvalidOperationException(description);
        assertions++;
    }
    static SaveStore Load(string directory)
    {
        var store = new SaveStore(directory,true);
        store.Load();
        return store;
    }
    static void TestSaveAndHall(string directory)
    {
        string file = Path.Combine(directory,"save.json");
        var s = Load(directory);
        s.ReportProgress("ch03",0.7f,"cp_slotC");
        s.SaveBlob("ch03","partial");
        Check(!File.Exists(file), "changes batched until Flush");
        s.Flush();
        Check(File.Exists(file) && !File.Exists(file+".bak"), "one write for first frame");
        s.SaveChapter("ch03","done","cp_ending",1f,"ontime");
        s.GetChapter("ch03").playSeconds = 3665;
        s.ReportEnding("ch03","ontime");
        s.Flush();
        Check(Load(directory).GetChapter("ch03").endings.SequenceEqual(new[]{"ontime"}), "unique endings");
        Check(File.Exists(file+".bak"), "previous generation");
        File.Move(file,file+".tmp");
        s = Load(directory);
        Check(s.GetChapter("ch03").blob == "done" && File.Exists(file), "interrupted rename");
        File.WriteAllText(file, "{");
        File.WriteAllText(file+".tmp", "broken");
        s = Load(directory);
        Check(s.GetChapter("ch03").blob == "partial", "backup recovery");
        File.WriteAllText(file, "{\"version\":1,\"settings\":null,\"chapters\":[null,{\"id\":\"ch03\",\"endings\":null}]}");
        s = Load(directory);
        Check(s.Data.chapters.Count == 1 && s.Data.settings != null && s.GetChapter("ch03").endings.Length == 0, "legacy null fields");
        s.SaveChapter("ch03","done","cp_ending",1f,"ontime");
        s.GetChapter("ch03").playSeconds = 3665;
        s.SaveChapter("ch04","working","CP2",0.5f);
        s.Flush();
        var hall = new ShellController();
        AppController.Instance = new AppController { Save=s };
        var summary = new TMP_Text();
        var progress = new TMP_Text();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        void Bind(string name, TMP_Text target) => typeof(ShellController).GetField(name, flags).SetValue(hall,target);
        Bind("catalogSummary",summary); Bind("progress",progress); Bind("replayHint",new TMP_Text());
        typeof(ShellController).GetMethod("Awake",flags).Invoke(hall,null);
        typeof(ShellController).GetMethod("Start",flags).Invoke(hall,null);
        Check(progress.text.Contains("1 / 4") && progress.text.Contains("1 / 16") && progress.text.Contains("1 小时 1 分"),"hall statistics");
        Check(FridayUI.buttons.Count == 1,"only finished chapters can restart");
        var replay = FridayUI.buttons[0];
        replay.click();
        Check(s.GetChapter("ch03").completed && AppController.Instance.scene == null, "one click never clears");
        Time.unscaledTime = 6;
        replay.click();
        Check(s.GetChapter("ch03").completed, "confirmation expired");
        replay.click();
        Check(AppController.Instance.scene == "Ch03_Friday" && !s.GetChapter("ch03").completed, "replay route");
        Check(s.GetChapter("ch03").playSeconds == 3665 && s.GetChapter("ch03").endings.Length == 1, "collection and time retained");
        Check(s.GetChapter("ch04").blob == "working", "other chapter unaffected");
        s.ReportEnding("ch03","ontime");
        s.Flush();
        Check(Load(directory).GetChapter("ch03").completed, "already unlocked ending completes current run");
        AppController.Instance = null;
        string blocked = Path.Combine(directory,"blocked");
        File.WriteAllText(blocked, "test");
        var retry = Load(blocked);
        retry.SaveBlob("ch01","kept");
        retry.Flush();
        File.Delete(blocked);
        Time.unscaledTime += 6;
        retry.Flush();
        Check(Load(blocked).GetChapter("ch01").blob == "kept", "I/O retry");
    }

    static void TestFriday()
    {
        var c = new FridayChapterController();
        Check(c.CurrentTime == "17:38:00","prologue");
        c.SetClockSeconds(1290);
        Check(c.CurrentTime == "17:59:30","countdown");
        foreach (int t in new[]{1319,1320,1321})
        {
            c.Load(JsonUtility.ToJson(new FridaySave {slotA=true,choiceA=1,slotB=true,slotC=true,clock=t}));
            c.Publish();
            Check(c.State.ontime == (t<1320), "publish before 18:00");
            string old = c.CurrentTime;
            c.SetClockSeconds(t+60);
            c.FastForward();
            Check(c.PublishedAt==old && c.ClockSeconds==t+60,"fixed publication time and no rewind");
        }
        foreach (var choice in new[]{(true,true,true,true,"someday"),(true,true,false,true,"ontime"),(true,false,true,true,"overtime"),(false,true,true,true,"overtime")})
        {
            c.Load(JsonUtility.ToJson(new FridaySave{ontime=choice.Item1,recognized=choice.Item2,replied=choice.Item3,saved=choice.Item4}));
            c.Finish();
            Check(c.State.ending == choice.Item5, "Friday ending");
        }
        var state = new FridaySave{slotBInitiated=true,tutorialDone=true,fileOpened=true,wangOpened=true};
        state.messages.Add(new FridayChatMessage{conversation="group",sender="老周",text="各位，18:00 有个公告要发。"});
        c.Load(JsonUtility.ToJson(state));
        var flow = new FridayFlowController();
        flow.RestoreForTest(c);
        Check(c.State.zhouSigned && flow.DialogueForTest("ma")=="ma_r1","interrupted sign-off");
        Check(flow.HasSetForTest("zhou","zhou_sign") && flow.HasSetForTest("wang","wang_opening"),"missing message sets");
        int count=c.State.messages.Count;
        new FridayFlowController().RestoreForTest(c);
        Check(c.State.messages.Count==count, "restore is idempotent");
        c.State.maSigned = true;
        flow = new FridayFlowController();
        flow.RestoreForTest(c);
        Check(c.State.slotB && flow.DialogueForTest("ma")=="ma_answer","interrupted follow-up");
    }

    static void TestGradle(string dir)
    {
        string module=Path.Combine(dir,"unityLibrary");
        Directory.CreateDirectory(Path.Combine(module,"src/main"));
        var manifest=Path.Combine(module,"src/main/AndroidManifest.xml");
        File.WriteAllText(manifest,"<manifest xmlns:android='http://schemas.android.com/apk/res/android'><uses-permission android:name='android.permission.INTERNET'/><uses-permission android:name='keep'/></manifest>");
        string local=Path.Combine(dir,"local.properties");
        File.WriteAllText(local,"sdk.dir=/original\nother=42\n");
        Environment.SetEnvironmentVariable("SHIGUANG_ANDROID_SDK",null);
        var hook=new Ch03GradlePaths();
        hook.OnPostGenerateGradleAndroidProject(module);
        Check(File.ReadAllText(local)=="sdk.dir=/original\nother=42\n","Unity SDK preserved");
        Check(File.ReadAllText(manifest).Contains("keep")&&!File.ReadAllText(manifest).Contains("INTERNET"),"offline manifest");
        Directory.CreateDirectory(Path.Combine(dir,"platforms"));
        string aapt=Path.Combine(dir,"aapt2");
        File.WriteAllText(aapt,"test");
        Environment.SetEnvironmentVariable("SHIGUANG_ANDROID_SDK",dir);
        Environment.SetEnvironmentVariable("SHIGUANG_AAPT2",aapt);
        hook.OnPostGenerateGradleAndroidProject(module);
        hook.OnPostGenerateGradleAndroidProject(module);
        Check(File.ReadAllLines(local).Length==2 && File.ReadAllText(local).Contains("other=42") && !File.ReadAllText(local).Contains("/original"),"non-destructive SDK override");
        Check(File.ReadAllLines(Path.Combine(dir,"gradle.properties")).Single().EndsWith("aapt2"),"single AAPT2 override");
    }

    static void Main()
    {
        var directory=Directory.CreateTempSubdirectory("ShiguangTests-");
        try
        {
            TestSaveAndHall(directory.FullName);
            TestFriday();
            TestGradle(directory.FullName);
            SeventhValidate.ValidateContentAndEndings();
            Console.WriteLine($"PASS Core: {assertions} checks + CH04 SeventhValidate");
        }
        finally { directory.Delete(true); }
    }
}
