using System;
using System.Reflection;
using System.Linq;
using TMPro;
using UnityEngine;
using Shiguang.Interaction;
using Shiguang.Core;

class Test
{
    static SaveStore save => AppController.Instance.Save;

    static HoloStoryController story;
    static HoloEvidenceController evidence;
    static HoloFullFlowController flow;
    static HoloWindow main, note, poem, memory;
    static HoloSceneDirector director;
    static GameObject tools;
    static TMP_Text[] labels;
    static int tests;
    static void Check(bool valid, string message)
    {
        tests++;
        if (!valid)
            throw new Exception(message);
    }

    static void Reload()
    {
        story = new HoloStoryController();
        evidence = new HoloEvidenceController();
        flow = new HoloFullFlowController();
        main = new HoloWindow();
        note = new HoloWindow();
        poem = new HoloWindow();
        memory = new HoloWindow();
        tools = new GameObject();
        director = new HoloSceneDirector();
        story.Configure(new HoloWindowController(), null, director, main, poem, memory, note, evidence, null, null, null, null);
        flow.Configure(story, director, evidence, new HoloChapterController());
        story.SetFullFlow(flow);
        labels = Enumerable.Range(0, 4).Select(i => new TMP_Text()).ToArray();
        for (int i = 0; i < 4; i++)
            story.SetChoiceLabel(i, labels[i]);
        evidence.Configure(story, poem, new TMP_Text(), tools);
        typeof(HoloFullFlowController).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(flow, null);
        typeof(HoloStoryController).GetMethod("Start", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(story, null);
    }

    static void Wait(int frames = 60)
    {
        for (int i = 0; i < frames; i++)
        {
            story.Tick();
            flow.Tick();
        }
    }

    static void Main()
    {
        save.blob = "{\"annotations\":[8,-2],\"page\":1000,\"act\":11}";
        Reload();
        Check(story.Act == 0 && evidence.Completed == 0 && evidence.State.page == 1 && evidence.State.prologueChoice == -1, "invalid save normalization");
        save.blob = "{\"act\":9,\"verdict\":\"bad\"}";
        Reload();
        Check(flow.Act == 8 && flow.CurrentKind == "disposal" && evidence.Progress < 1f && save.endings.Count == 0, "invalid ending requires confirmation");
        save.blob = "";
        Reload();
        story.ChooseB();
        Check(story.Act == 0 && !story.Locked, "prologue gate");
        evidence.Annotate(0);
        Check(story.Locked && evidence.State.act == 1 && evidence.Completed == 1, "checkpoint during prologue");
        Reload();
        Check(story.Act == 1 && tools.active && labels.All(t => t.text == ""), "incomplete annotations");
        story.ChooseB();
        Wait();
        Check(flow.Step == 0 && evidence.State.history.Count == 0, "cannot skip second tag");
        story.SetPaused(true);
        evidence.NextEvidence();
        story.SetPaused(false);
        Check(evidence.State.page == 0, "paused evidence");
        evidence.NextEvidence();
        evidence.Annotate(1);
        Check(evidence.Completed == 2 && !tools.active && poem.BodyText.text.Contains("静夜思"), "first review text");
        evidence.NextEvidence();
        evidence.Annotate(3);
        Check(poem.BodyText.text.Contains("静夜思") && evidence.State.fact == 6, "annotations cannot overwrite review");
        int initialWrites = save.writes;
        story.ChooseC();
        story.ChooseC();
        Check(evidence.State.flowStep == 1 && evidence.State.fact == 9 && save.writes == initialWrites + 1, "single commit before delay");
        Reload();
        Check(flow.Step == 1 && evidence.State.fact == 9 && evidence.State.history.Count == 1, "resume without double score");
        evidence.SavePosition(1, 0);
        Reload();
        Check(flow.Step == 0 && evidence.State.fact == 6 && evidence.State.history.Count == 0, "legacy saved after scoring");
        int keptScore = 0, keptCount = 0, total = 0;
        for (int i = 0; !flow.IsEnding && i < 60; i++)
        {
            if (flow.Act == 6 && flow.Step == 0)
            {
                keptScore = evidence.TotalScore;
                keptCount = evidence.State.history.Count;
            }

            string kind = flow.CurrentKind;
            Check(save.progress < 1, "preending progress");
            story.ChooseA();
            if (kind == "memory")
            {
                Check(!main.gameObject.active, "memory closed");
                story.SetPaused(true);
                Wait(250);
                Check(!main.gameObject.active, "paused memory");
                story.SetPaused(false);
                Wait(150);
                Check(main.gameObject.active && director.quote.Contains("那") && flow.CurrentKind == "memory", "readable memory result");
                Wait(260);
            }
            else if (kind == "silence")
            {
                story.SetPaused(true);
                Wait(1050);
                story.SetPaused(false);
                Wait(950);
                Check(flow.CurrentKind == "silence" && !director.quote.Contains("马上好"), "pause freezes silence");
                Wait(100);
                Check(director.quote.Contains("马上好"), "silence result");
                Wait(200);
            }
            else if (kind == "consequence")
            {
                Check(save.progress == 1 && save.endings.Contains("being"), "ending atomic");
                Reload();
            }
            else
                Wait();
            total++;
        }

        Check(total == 36 && flow.IsEnding && flow.CurrentKind == "ending" && flow.Act == 9, "full path " + total);
        int endScore = evidence.TotalScore;
        story.ChooseB();
        Wait();
        Check(flow.Act == 6 && keptScore == evidence.TotalScore && keptCount == evidence.State.history.Count && evidence.State.verdict == "" && !note.BodyText.text.Contains("总分"), "act 6 rewind");
        Reload();
        Check(flow.Act == 6 && evidence.TotalScore == keptScore, "rewind persistent");
        for (int i = 0; !flow.IsEnding && i < 30; i++)
        {
            if (flow.CurrentKind == "disposal")
            {
                int previous = evidence.State.history.Count;
                story.ChooseB();
                Wait();
                story.ChooseB();
                Check(flow.CurrentKind == "disposal" && evidence.State.history.Count == previous && evidence.State.verdict == "", "disposal revision");
                story.ChooseD();
            }
            else
                story.ChooseA();
            Wait();
        }

        Check(flow.IsEnding && save.endings.Contains("deleted") && endScore == evidence.TotalScore, "replay end score");
        for (int j = 1; j <= 2; j++)
        {
            flow.Begin(8, 4);
            story.Choose(j);
            Wait();
            story.ChooseA();
            Wait();
            Check(flow.IsEnding && endScore == evidence.TotalScore, "alternative ending");
        }

        Check(save.endings.Count == 4, "all endings");
        story.ChooseA();
        Wait();
        Check(story.Act == 0 && !flow.Active && evidence.TotalScore == 0 && evidence.Completed == 0 && save.endings.Count == 4 && !note.BodyText.text.Contains("总分"), "prologue replay");
        story.ChooseA();
        evidence.Annotate(0);
        Wait(100);
        evidence.NextEvidence();
        evidence.Annotate(1);
        flow.Begin(5, 4);
        story.ChooseA();
        Wait(50);
        story.ChooseA();
        Wait(210);
        Check(flow.Act == 6, "silence skip");
        flow.Begin(3, 3);
        story.ChooseA();
        Wait(10);
        flow.Begin(4, 0);
        Wait(550);
        Check(main.gameObject.active && flow.Act == 4 && flow.Step == 0, "cancel memory on flow change");
        Console.WriteLine($"PASS {tests} checks, {total} interaction nodes, {save.endings.Count} endings, first five acts score={keptScore}, end score={endScore}");
    }
}
