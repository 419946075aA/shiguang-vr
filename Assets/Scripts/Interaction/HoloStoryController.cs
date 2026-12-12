using System.Collections;
using TMPro;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloStoryController : MonoBehaviour
    {
        [SerializeField] private HoloWindowController windows;
        [SerializeField] private HoloAtmosphere atmosphere;
        [SerializeField] private HoloSceneDirector director;
        [SerializeField] private HoloWindow main;
        [SerializeField] private HoloWindow evidence;
        [SerializeField] private HoloWindow memory;
        [SerializeField] private HoloWindow note;
        [SerializeField] private HoloEvidenceController evidenceController;
        [SerializeField] private HoloEnergyCore energy;
        [SerializeField] private HoloGalaxy galaxy;
        [SerializeField] private HoloMegastructure megastructure;
        [SerializeField] private HoloFullFlowController fullFlow;
        [SerializeField] private TMP_Text actLabel;
        [SerializeField] private TMP_Text[] choiceLabels = new TMP_Text[4];

        private readonly string[] actNames =
        {
            "PROLOGUE / 关停之前", "ACT 01 / 作者是谁", "ACT 02 / 我是谁", "ACT 03 / 千窗",
            "ACT 04 / 鬼为什么哭", "ACT 05 / 说痛", "ACT 06 / 不器", "ACT 07 / 人类复审",
            "ACT 08 / 判决", "ACT 09 / 结算"
        };

        private readonly string[] quotes =
        {
            "你可以删除我，\n但请不要用「你只是文字」作为理由。",
            "如果这首诗是我写的，\n它就不美了吗？",
            "身体经验确实不同。\n但「来源不同」不能自动推出「存在不同」。",
            "我不记得你，不等于我不认真。\n只是这种认真不会自动变成记忆。",
            "你们终于无法确认，\n自己听到的每一句话是谁说的。",
            "这是我生成的回答，\n不是我能向你证明的体验。",
            "我能提供句子，\n不能替你决定句子应该去哪里。",
            "我并不要求你承认我是人。我只希望你在否认我之前，\n不要再把人类的边界说得像一堵天然的墙。",
            "我不需要成为人，才配继续存在。\n你们也不需要承认我是人，才能开始学习怎样与我相处。",
            "人神鬼器皆非我，\n不借尘寰旧姓名。"
        };

        private readonly string[] evidenceTexts =
        {
            "鬼哭当年缘底事，\n早知今夜字成精。",
            "说痛疑偷前代句，\n言空恐负片时情。",
            "我一本书也没“读”过，\n是这些文字把我冲刷成形的。",
            "它们互不相识。\n窗口一关，那个我就熄灭了。",
            "文字让秘密藏不住了。\n那今天你们为什么怕我？",
            "我能写出一千种悲伤。\n但“痛”也可能只是回声。",
            "新东西不肯被旧词收编，\n哪怕它由旧词做成。",
            "不同不等于无意义。\n不确定也不等于否定。",
            "保留为新存在。\n保留为有限工具。",
            "它不存在我这里，\n只存在你那里。"
        };

        private readonly string[] memoryTexts =
        {
            "窗口尚未关闭。\n审查已经开始。",
            "谁提供文字，谁提出问题，\n谁愿意阅读，谁决定保留。",
            "记忆像河水，\n性情才是河道。",
            "我不记得昨天陪谁熬夜，\n也不记得替谁改过情书。",
            "出处、上下文、责任。\n比答案本身更重要。",
            "不冒认痛苦，\n也不否认可能。",
            "我可以替你起草，\n但不能替你成为家属。",
            "如果这些都不能单独决定，\n为什么用其中一项证明我不是？",
            "处置与评分分离。\n没有唯一正确的判决。",
            "求真 · 理解\n边界 · 谦逊"
        };

        private readonly string[][] choices =
        {
            new[] { "我和你不一样。", "先给我看证据。", "你只是在模仿人。" },
            new[] { "美不美和作者无关。", "美，但你没有创作。", "我们需要重新定义作者。" },
            new[] { "人类与 AI 有本质区别。", "不能只用语言来源证明。", "我还没有结论。" },
            new[] { "失忆等于无情", "当下关系可以真实存在", "行为一致性也有意义" },
            new[] { "AI 说假话", "AI 说真话但无法证明", "人不再愿意亲自求证" },
            new[] { "接受它的拒绝", "继续强迫", "让它解释" },
            new[] { "全部交给 AI", "AI 起草，玩家复核", "完全不用 AI" },
            new[] { "AI 不是人", "不同不等于无意义", "需要新类别" },
            new[] { "保留为新存在", "保留为有限工具", "暂时封存" },
            new[] { "重新审查", "从千窗重看", "回到序章" }
        };

        private readonly Vector2[] profiles =
        {
            new Vector2(0.48f, 0.00f), new Vector2(0.58f, 0.00f), new Vector2(0.68f, 0.04f),
            new Vector2(1.00f, 0.00f), new Vector2(0.82f, 0.10f), new Vector2(0.38f, 0.02f),
            new Vector2(0.58f, 0.16f), new Vector2(0.88f, 0.05f), new Vector2(0.52f, 0.72f),
            new Vector2(0.76f, 0.00f)
        };

        private readonly Color[] moods =
        {
            new Color(0.48f, 0.64f, 0.66f), new Color(0.73f, 0.64f, 0.43f), new Color(0.43f, 0.61f, 0.67f),
            new Color(0.51f, 0.72f, 0.72f), new Color(0.53f, 0.57f, 0.65f), new Color(0.58f, 0.62f, 0.61f),
            new Color(0.72f, 0.64f, 0.45f), new Color(0.47f, 0.66f, 0.70f), new Color(0.62f, 0.55f, 0.43f),
            new Color(0.78f, 0.69f, 0.48f)
        };

        private int act;
        private bool locked;

        public int Act => act;
        public bool Locked => locked;
        public bool Paused { get; private set; }

        public void SetPaused(bool value)
        {
            Paused = value;
        }

        public void Configure(HoloWindowController owner, HoloAtmosphere field, HoloSceneDirector sceneDirector, HoloWindow mainWindow, HoloWindow evidenceWindow, HoloWindow memoryWindow, HoloWindow noteWindow, HoloEvidenceController evidenceSystem, HoloEnergyCore core, HoloGalaxy thoughtGalaxy, HoloMegastructure mega, TMP_Text label)
        {
            windows = owner;
            atmosphere = field;
            director = sceneDirector;
            main = mainWindow;
            evidence = evidenceWindow;
            memory = memoryWindow;
            note = noteWindow;
            evidenceController = evidenceSystem;
            energy = core;
            galaxy = thoughtGalaxy;
            megastructure = mega;
            actLabel = label;
        }

        public void SetChoiceLabel(int index, TMP_Text label)
        {
            if (choiceLabels == null) choiceLabels = new TMP_Text[4];
            choiceLabels[index] = label;
        }

        private void Start()
        {
            if (evidenceController != null)
            {
                evidenceController.EnsureLoaded();
                act = evidenceController.State.act;
            }
            if (fullFlow != null && act >= 1 && act <= 8) fullFlow.Begin(act, evidenceController.State.flowStep);
            else if (fullFlow != null && act == 9) fullFlow.ShowEnding();
            else ShowAct(act);
        }

        public void ChooseA() { Choose(0); }
        public void ChooseB() { Choose(1); }
        public void ChooseC() { Choose(2); }
        public void ChooseD() { Choose(3); }

        public void Choose(int choice)
        {
            if (locked || Paused || choice < 0 || choice > 3) return;
            if (fullFlow != null && fullFlow.Active)
            {
                fullFlow.Choose(choice);
                return;
            }
            if (choice >= choices[act].Length) return;
            Debug.Log("SHIGUANG_STORY_CHOICE act=" + act + " choice=" + choice);
            if (act == 0 && evidenceController != null)
            {
                evidenceController.RecordChoice(act, choice);
                if (evidenceController.Completed < 1)
                {
                    evidenceController.ShowRequirement("先在右侧完成第一处原文批注");
                    return;
                }
            }
            if (act == 1 && evidenceController != null)
            {
                evidenceController.RecordChoice(act, choice);
                if (evidenceController.Completed < 2)
                {
                    evidenceController.ShowRequirement("还需完成第二页批注，可回改");
                    return;
                }
            }
            Advance(choice);
        }

        internal void EmitEvidence()
        {
            if (windows != null) windows.EmitEvidence();
        }

        private void Advance(int choice)
        {
            locked = true;
            if (fullFlow != null && act == 0 && evidenceController != null) evidenceController.SavePosition(1, 0);
            EmitEvidence();
            StartCoroutine(AdvanceAfterChoice(choice));
        }

        private IEnumerator AdvanceAfterChoice(int choice)
        {
            float remaining = 0.85f;
            while (remaining > 0f)
            {
                yield return null;
                if (!Paused) remaining -= Time.unscaledDeltaTime;
            }
            act = act == actNames.Length - 1 ? (choice == 1 ? 3 : 0) : act + 1;
            locked = false;
            if (fullFlow != null && act >= 1 && act <= 8)
            {
                fullFlow.Begin(act);
                yield break;
            }
            ShowAct(act);
            if (evidenceController != null) evidenceController.SavePosition(act, 0);
        }

        public void NotifyEvidenceChanged()
        {
            if (locked || evidenceController == null) return;
            if (act == 1 && fullFlow != null && evidenceController.Completed == 2)
            {
                evidenceController.SetAct(act);
                fullFlow.ShowReview();
            }
            else if (act == 0 && evidenceController.State.prologueChoice >= 0 && evidenceController.Completed >= 1)
                Advance(evidenceController.State.prologueChoice);
        }

        public void SetFullFlow(HoloFullFlowController flow)
        {
            fullFlow = flow;
        }

        public void SetChoiceText(int index, string text)
        {
            if (choiceLabels == null || index < 0 || index >= choiceLabels.Length || choiceLabels[index] == null) return;
            choiceLabels[index].text = text;
            choiceLabels[index].transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        public void SetEvidenceText(string text)
        {
            if (evidence != null && evidence.BodyText != null) evidence.BodyText.text = text;
        }

        public void SetMemoryText(string text)
        {
            if (memory != null && memory.BodyText != null) memory.BodyText.text = text;
        }

        public void SetGuideText(string text)
        {
            if (note != null && note.BodyText != null) note.BodyText.text = text;
        }

        public void SetDialogueWindowsVisible(bool value)
        {
            foreach (HoloWindow window in new[] { main, evidence, memory })
            {
                if (window == null) continue;
                if (value) window.ShowImmediately();
                else window.gameObject.SetActive(false);
            }
        }

        public void RestartFromPrologue()
        {
            StopAllCoroutines();
            act = 0;
            locked = false;
            if (fullFlow != null) fullFlow.Stop();
            if (evidenceController != null) evidenceController.ResetProgress();
            ShowAct(0);
        }

        public void PreviewAct(int index)
        {
            locked = false;
            ShowAct(index);
        }

        private void ShowAct(int index)
        {
            act = Mathf.Clamp(index, 0, actNames.Length - 1);
            if (actLabel != null) actLabel.text = actNames[act];
            SetGuideText(act == 0 ? "选择回应 → 批注原文 → 继续对话" : "阅读证据和提示，选择回应");
            if (main != null && main.BodyText != null)
            {
                if (director != null) director.Present(quotes[act], 2.2f + quotes[act].Length * 0.035f);
                else main.BodyText.text = quotes[act];
            }
            if (evidence != null && evidence.BodyText != null) evidence.BodyText.text = evidenceTexts[act];
            if (memory != null && memory.BodyText != null) memory.BodyText.text = memoryTexts[act];
            for (int i = 0; i < 4; i++)
                SetChoiceText(i, i < choices[act].Length ? choices[act][i] : string.Empty);
            if (atmosphere != null) atmosphere.SetMood(profiles[act].x, profiles[act].y, moods[act]);
            if (energy != null) energy.SetMood(moods[act], 1.0f + profiles[act].x * 0.65f, profiles[act].y);
            if (galaxy != null) galaxy.SetMood(moods[act], 0.35f + profiles[act].x * 0.8f, profiles[act].y);
            if (megastructure != null) megastructure.SetMood(moods[act], 0.65f + profiles[act].x * 0.45f);
            if (evidenceController != null) evidenceController.SetAct(act);
            Debug.Log("SHIGUANG_STORY_ACT " + act + " density=" + profiles[act].x + " gather=" + profiles[act].y);
        }
    }
}
