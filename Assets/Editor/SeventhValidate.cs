using System;
using Shiguang.Ch04;
using UnityEngine;

namespace Shiguang.Editor
{
    public static class SeventhValidate
    {
        public static void ValidateContentAndEndings()
        {
            SeventhContent content = SeventhContent.Load();
            if (content.Statements.fragments.Length != 6 || content.Endings.endings.Length != 3)
                throw new Exception("CH04 content tables are incomplete");
            ValidateEndingA();
            ValidateEndingB();
            ValidateEndingC();
            ValidateBlocks();
            ValidateWithdrawals();
            Debug.Log("CH04_LOGIC_OK endings=3 blockedPaths=3 withdrawals=3");
        }

        private static void ValidateEndingA()
        {
            SeventhChapterController chapter = Create();
            chapter.OpenOldPlan();
            chapter.SetCourtyardMode("restored", true);
            chapter.SetAdvisor("zhou");
            chapter.SetProjectSource("zhou");
            Add(chapter, "A", "B", "E", "C");
            chapter.SetFontFixed();
            Require(chapter.StatementCount == 314, "CH04 statement count should be 314");
            Require(chapter.RunPreflight(), "CH04 A preflight failed");
            Require(chapter.ConfirmSubmit(true, true) && chapter.State.ending == "E04-A", "CH04 A ending failed");
            UnityEngine.Object.DestroyImmediate(chapter.gameObject);
        }

        private static void ValidateEndingB()
        {
            SeventhChapterController chapter = Create();
            chapter.SetCourtyardMode("glass");
            chapter.ReadInterviews();
            Add(chapter, "C", "A", "E", "D");
            chapter.SetFontFixed();
            Require(chapter.RunPreflight(), "CH04 B preflight failed");
            Require(chapter.ConfirmSubmit(true, true) && chapter.State.ending == "E04-B", "CH04 B ending failed");
            UnityEngine.Object.DestroyImmediate(chapter.gameObject);
        }

        private static void ValidateEndingC()
        {
            SeventhChapterController chapter = Create();
            chapter.SetCourtyardMode("new");
            chapter.SetAdvisor("firm");
            chapter.SetProjectSource("team");
            chapter.ReadInterviews();
            Add(chapter, "D", "F", "A", "E");
            chapter.SetFontFixed();
            Require(chapter.RunPreflight(), "CH04 C preflight failed");
            Require(chapter.ConfirmSubmit(true, true) && chapter.State.ending == "E04-C", "CH04 C ending failed");
            UnityEngine.Object.DestroyImmediate(chapter.gameObject);
        }

        private static void ValidateBlocks()
        {
            SeventhChapterController ramp = Create();
            ramp.SetCourtyardMode("restored", false);
            Require(!ramp.RunPreflight(), "Missing ramp should block submission");
            UnityEngine.Object.DestroyImmediate(ramp.gameObject);

            SeventhChapterController credit = Create();
            credit.SetCourtyardMode("restored", true);
            credit.SetAdvisor("zhou");
            credit.SetProjectSource("zhou");
            credit.ReadInterviews();
            Add(credit, "A", "E", "C", "D");
            credit.SetFontFixed();
            Require(!credit.RunPreflight(), "Missing provenance should block joint credit");
            UnityEngine.Object.DestroyImmediate(credit.gameObject);

            SeventhChapterController newJoint = Create();
            newJoint.SetCourtyardMode("new");
            newJoint.SetAdvisor("zhou");
            newJoint.SetProjectSource("zhou");
            newJoint.OpenOldPlan();
            newJoint.ReadInterviews();
            Add(newJoint, "A", "B", "E", "C");
            newJoint.SetFontFixed();
            Require(!newJoint.RunPreflight(), "New courtyard with old-plan joint credit should block");
            UnityEngine.Object.DestroyImmediate(newJoint.gameObject);
        }

        private static void ValidateWithdrawals()
        {
            SeventhChapterController chapter = Create();
            chapter.OpenOldPlan();
            chapter.SetCourtyardMode("restored", true);
            chapter.SetAdvisor("zhou");
            chapter.SetProjectSource("zhou");
            Add(chapter, "A", "B", "E", "C");
            chapter.SetFontFixed();
            chapter.RunPreflight();
            chapter.ConfirmSubmit(true, true);
            Require(chapter.Withdraw() && !chapter.State.submitted && chapter.State.ending == "none", "First withdrawal failed");
            Require(chapter.RunPreflight() && chapter.ConfirmSubmit(true, true), "Resubmission failed");
            Require(chapter.Withdraw(), "Second withdrawal failed");
            chapter.RunPreflight();
            chapter.ConfirmSubmit(true, true);
            Require(chapter.Withdraw(true), "Emergency withdrawal failed");
            Require(!chapter.Withdraw(true), "Withdrawal beyond emergency allowance should fail");
            UnityEngine.Object.DestroyImmediate(chapter.gameObject);
        }

        private static SeventhChapterController Create()
        {
            GameObject item = new GameObject("CH04 Logic Validation");
            return item.AddComponent<SeventhChapterController>();
        }

        private static void Add(SeventhChapterController chapter, params string[] ids)
        {
            foreach (string id in ids)
                chapter.ToggleStatementFragment(id);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
                throw new Exception(message);
        }
    }
}
