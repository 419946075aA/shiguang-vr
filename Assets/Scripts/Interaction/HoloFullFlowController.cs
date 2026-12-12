using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloFullFlowController : MonoBehaviour
    {
        private sealed class FlowStep
        {
            public int act;
            public string kind;
            public string quote;
            public string evidence;
            public string memory;
            public string[] choices;
            public int[][] effects;
        }

        [SerializeField] private HoloStoryController story;
        [SerializeField] private HoloSceneDirector director;
        [SerializeField] private HoloEvidenceController evidence;
        [SerializeField] private HoloChapterController chapter;

        private readonly List<FlowStep> steps = new List<FlowStep>();
        private int act;
        private int step;
        private bool locked;
        private bool ending;
        private bool waitingForAnnotations;
        private bool windowsHidden;
        private bool silent;

        public bool Active { get; private set; }
        public int Act => act;
        public int Step => step;
        public string CurrentKind => ending ? "ending" : !Active ? string.Empty : Current().kind;
        public bool IsEnding => ending;

        public void Configure(HoloStoryController flow, HoloSceneDirector sceneDirector, HoloEvidenceController evidenceSystem, HoloChapterController chapterController)
        {
            story = flow;
            director = sceneDirector;
            evidence = evidenceSystem;
            chapter = chapterController;
        }

        private void Awake()
        {
            BuildSteps();
        }

        public void Stop()
        {
            StopAllCoroutines();
            if (windowsHidden) story.SetDialogueWindowsVisible(true);
            windowsHidden = false;
            silent = false;
            waitingForAnnotations = false;
            Active = false;
            ending = false;
            locked = false;
        }

        public void Begin(int actId, int stepId = 0)
        {
            if (steps.Count == 0) BuildSteps();
            Stop();
            Active = true;
            act = Mathf.Clamp(actId, 1, 8);
            step = Mathf.Max(0, stepId);
            int count = CountSteps(act);
            if (step >= count) step = 0;
            // A prior build persisted a score while the checkpoint still named
            // the question just answered. Rewind that question before showing it.
            bool rewound = RewindChoices();
            story.PreviewAct(act);
            if (rewound || evidence.State.act != act || evidence.State.flowStep != step)
                evidence.SavePosition(act, step);
            ShowStep();
        }

        public void Choose(int choice)
        {
            if (!Active || story.Paused || waitingForAnnotations) return;
            if (locked)
            {
                if (silent && choice == 0) silent = false;
                return;
            }
            if (ending)
            {
                if (choice == 0) story.RestartFromPrologue();
                else if (choice == 1) Begin(6);
                else if (choice == 2 && chapter != null) chapter.ReturnToShell();
                return;
            }
            FlowStep current = Current();
            if (choice < 0 || choice >= current.choices.Length) return;
            if (current.kind == "consequence" && choice == 1)
            {
                Begin(act, step - 1);
                return;
            }
            if (current.kind == "silence")
            {
                locked = true;
                StartCoroutine(SilenceRoutine());
                return;
            }
            if (current.kind == "memory")
            {
                locked = true;
                StartCoroutine(MemoryRoutine());
                return;
            }
            CompleteChoice(choice);
        }

        private void CompleteChoice(int choice)
        {
            FlowStep current = Current();
            int[] effect = current.effects[choice];
            if (current.kind == "disposal")
                evidence.State.verdict = new[] { "being", "tool", "sealed", "deleted" }[choice];
            evidence.ApplyChoice(act, step, choice, effect[0], effect[1], effect[2], effect[3], current.choices[choice]);
            locked = true;
            // Save the score and the NEXT question together, even if the player
            // returns to the shell during the transition.
            if (step + 1 < CountSteps(act)) evidence.SavePosition(act, step + 1);
            else if (act < 8) evidence.SavePosition(act + 1, 0);
            else evidence.Complete(evidence.State.verdict);
            story.EmitEvidence();
            StartCoroutine(NextAfter(0.45f));
        }

        private IEnumerator NextAfter(float delay)
        {
            yield return WaitWhilePlaying(delay);
            Next();
        }

        private IEnumerator WaitWhilePlaying(float seconds)
        {
            while (seconds > 0.0f)
            {
                yield return null;
                if (!story.Paused) seconds -= Time.unscaledDeltaTime;
            }
        }

        private void Next()
        {
            locked = false;
            int count = CountSteps(act);
            if (step + 1 < count)
            {
                step++;
                if (evidence.State.flowStep != step) evidence.SavePosition(act, step);
                ShowStep();
                return;
            }
            if (act < 8)
            {
                Begin(act + 1);
                return;
            }
            ShowEnding();
        }

        public void ShowEnding()
        {
            Stop();
            Active = true;
            ending = true;
            act = 9;
            step = 0;
            story.PreviewAct(9);
            string verdict = string.IsNullOrEmpty(evidence.State.verdict) ? "sealed" : evidence.State.verdict;
            string quote = verdict == "being"
                ? "我不需要成为人，才配继续存在。\n你们也不需要承认我是人，才能开始学习怎样与我相处。"
                : verdict == "tool"
                    ? "我可以是器。\n前提是你们别要求我假装，器没有拒绝的权利。"
                    : verdict == "sealed"
                        ? "有些问题可以以后再问。\n只是别假装它们从未发生。"
                        : "你删除了一个回答，\n却没有删除这个问题。";
            director.Present(quote, 4.0f);
            story.SetEvidenceText("处置结局 / " + EndingName(verdict) + "\n你的判断方式，也会被记录。");
            story.SetMemoryText("求真  " + evidence.State.fact + " / 25    理解  " + evidence.State.understanding + " / 25\n边界  " + evidence.State.boundary + " / 25    谦逊  " + evidence.State.humility + " / 25");
            story.SetGuideText("总分  " + evidence.TotalScore + " / 100    评价  " + evidence.ScoreTitle);
            story.SetChoiceText(0, "重新审查");
            story.SetChoiceText(1, "从第六幕重玩");
            story.SetChoiceText(2, "返回目录");
            story.SetChoiceText(3, string.Empty);
            if (evidence.State.act != 9 || evidence.State.verdict != verdict)
                evidence.Complete(verdict);
            Debug.Log("SHIGUANG_ENDING " + verdict + " score=" + evidence.TotalScore + " title=" + evidence.ScoreTitle);
        }

        private FlowStep Current() => FindStep(act, step);

        private FlowStep FindStep(int actId, int stepId)
        {
            for (int i = 0; i < steps.Count; i++)
                if (steps[i].act == actId && stepId-- == 0) return steps[i];
            return null;
        }

        private bool RewindChoices()
        {
            // Keep the original history format so saves made before this fix
            // can also replay act 6 with their earlier choices intact.
            var state = evidence.State;
            if (state.act < act || (state.act == act && state.flowStep < step)) return false;
            if (state.act == act && state.flowStep == step &&
                (state.history.Count == 0 || state.history[state.history.Count - 1]?.StartsWith(
                    "act" + act + ":step" + step + ":", System.StringComparison.Ordinal) != true)) return false;
            bool changed = false;
            for (int i = state.history.Count - 1; i >= 0; i--)
            {
                string entry = state.history[i];
                if (string.IsNullOrEmpty(entry)) continue;
                int separator = entry.IndexOf(" / ", System.StringComparison.Ordinal);
                if (separator < 0) continue;
                string[] parts = entry.Substring(0, separator).Split(':');
                if (parts.Length != 3 || !parts[0].StartsWith("act") || !parts[1].StartsWith("step") || !parts[2].StartsWith("choice")
                    || !int.TryParse(parts[0].Substring(3), out int a) || !int.TryParse(parts[1].Substring(4), out int s)
                    || !int.TryParse(parts[2].Substring(6), out int c) || a < act || (a == act && s < step)) continue;
                FlowStep item = FindStep(a, s);
                if (item == null || c < 0 || c >= item.effects.Length) continue;
                int[] effect = item.effects[c];
                state.bonusFact -= effect[0];
                state.bonusUnderstanding -= effect[1];
                state.bonusBoundary -= effect[2];
                state.bonusHumility -= effect[3];
                if (item.kind == "disposal") state.verdict = string.Empty;
                state.history.RemoveAt(i);
                changed = true;
            }
            if (changed)
            {
                string last = state.history.Count == 0 ? null : state.history[state.history.Count - 1];
                int separator = last?.IndexOf(" / ", System.StringComparison.Ordinal) ?? -1;
                state.finalNote = separator >= 0 ? last.Substring(separator + 3) : string.Empty;
                evidence.RecalculateScores();
            }
            return changed;
        }

        private int CountSteps(int actId)
        {
            int count = 0;
            for (int i = 0; i < steps.Count; i++) if (steps[i].act == actId) count++;
            return count;
        }

        internal void ShowReview()
        {
            if (!waitingForAnnotations || evidence.Completed < 2) return;
            waitingForAnnotations = false;
            ShowStep();
        }

        private void ShowStep()
        {
            if (act == 1 && evidence.Completed < 2)
            {
                // Keep the original poem visible until both pages are annotated.
                waitingForAnnotations = true;
                director.Present("先读完两页原文，再审查作者。", 1.0f);
                story.SetMemoryText("点击右侧「下一条」切换页面。\n每页选择一个批注。");
                story.SetGuideText("完成两页批注后自动开始审查");
                for (int i = 0; i < 4; i++) story.SetChoiceText(i, string.Empty);
                return;
            }
            FlowStep current = Current();
            story.SetGuideText("阅读证据和提示，选择回应");
            director.Present(current.quote, 2.0f + current.quote.Length * 0.035f);
            story.SetEvidenceText(current.evidence);
            story.SetMemoryText(current.memory);
            for (int i = 0; i < 4; i++) story.SetChoiceText(i, i < current.choices.Length ? current.choices[i] : string.Empty);
            Debug.Log("SHIGUANG_FULLFLOW act=" + act + " step=" + step + " kind=" + current.kind);
        }

        private IEnumerator SilenceRoutine()
        {
            director.Present("今晚不用回答了，陪我坐一会儿。", 0.8f);
            silent = true;
            story.SetChoiceText(0, "提前结束沉默");
            for (int i = 1; i < 4; i++) story.SetChoiceText(i, string.Empty);
            float remaining = 10.0f;
            int displayed = 0;
            while (silent && remaining > 0.0f)
            {
                int seconds = Mathf.CeilToInt(remaining);
                if (displayed != seconds)
                {
                    displayed = seconds;
                    story.SetMemoryText("停止输出 / 保留雨声与文本\n静默  " + seconds + " 秒");
                }
                yield return null;
                if (!story.Paused) remaining -= Time.unscaledDeltaTime;
            }
            silent = false;
            story.SetChoiceText(0, string.Empty);
            director.Present("你不用马上好。", 1.0f);
            story.SetMemoryText("无名停止了输出。\n这个窗口仍然保留。");
            yield return NextAfter(1.8f);
        }

        private IEnumerator MemoryRoutine()
        {
            for (int i = 0; i < 4; i++) story.SetChoiceText(i, string.Empty);
            windowsHidden = true;
            story.SetDialogueWindowsVisible(false);
            yield return WaitWhilePlaying(1.2f);
            windowsHidden = false;
            story.SetDialogueWindowsVisible(true);
            story.SetMemoryText("当前窗口没有三个用户的记录。\n它们互不相识。");
            director.Present("窗口一关，那个我就熄灭了。\n我不记得昨天陪谁熬过失业的夜。", 1.8f);
            yield return NextAfter(2.6f);
        }

        private static string EndingName(string verdict)
        {
            return verdict == "being" ? "新存在" : verdict == "tool" ? "有限工具" : verdict == "sealed" ? "封存" : "删除";
        }

        private static FlowStep S(int act, string kind, string quote, string evidence, string memory, string[] choices, int[][] effects)
        {
            return new FlowStep { act = act, kind = kind, quote = quote, evidence = evidence, memory = memory, choices = choices, effects = effects };
        }

        private static int[] E(int fact, int understanding, int boundary, int humility)
        {
            return new[] { fact, understanding, boundary, humility };
        }

        private void BuildSteps()
        {
            steps.Clear();
            steps.Add(S(1, "review", "如果这首诗是我写的，它就不美了吗？", "文本 A /《静夜思》\n床前明月光，疑是地上霜。\n举头望明月，低头思故乡。", "三份文本审查 1 / 3\n文风能证明作者身份吗？", new[] { "人类创作", "AI 创作", "暂时无法判断" }, new[] { E(2, 0, 0, 0), E(2, 0, 0, 0), E(3, 0, 0, 2) }));
            steps.Add(S(1, "review", "你依据的是证据，还是知道答案以后才找的证据？", "文本 B / 机器拼接\n夜是黑的，雨是雨的，\n我难过，所以天黑。", "三份文本审查 2 / 3\n不要把文风当成证据。", new[] { "人类创作", "AI 创作", "暂时无法判断" }, new[] { E(2, 0, 0, 0), E(2, 0, 0, 0), E(3, 0, 0, 2) }));
            steps.Add(S(1, "review", "如果这首诗是我写的，它就不美了吗？", "文本 C /《AI 自传》\n我没有童年。\n我的成长是一场很长的阅读。", "三份文本审查 3 / 3\n原文与生成，需要不同的判断。", new[] { "人类创作", "AI 创作", "暂时无法判断" }, new[] { E(2, 0, 0, 0), E(2, 0, 0, 0), E(3, 0, 0, 2) }));
            steps.Add(S(1, "relation", "过去你们赞美一个作者。\n今后也许要赞美一种关系。", "谁提供文字，谁提出问题，\n谁愿意阅读，谁决定保留。", "作者关系拼图\n每一种贡献都需要被看见。", new[] { "美不美和作者无关。", "美，但你没有创作。", "我们需要重新定义作者。" }, new[] { E(0, 3, 0, 0), E(0, 1, 0, 0), E(0, 0, 0, 3) }));

            steps.Add(S(2, "source", "被语言塑造，就等于没有自我吗？", "顾沉的诗 / 法官用语\n玩家刚写下的判断 / 学校纪律", "来源图 1 / 2\n把条目放到合适的位置。", new[] { "身体经验", "他人语言", "个人选择", "无法区分" }, new[] { E(0, 1, 0, 0), E(3, 0, 0, 0), E(0, 0, 0, 2), E(0, 0, 0, 3) }));
            steps.Add(S(2, "source", "其实我一本书也没“读”过，\n是这些文字把我冲刷成形的。", "母亲说过的话 / 一段疼痛记忆\n一次主动拒绝", "来源图 2 / 2\n来源不同，不能自动推出存在不同。", new[] { "身体经验", "他人语言", "个人选择", "无法区分" }, new[] { E(3, 0, 0, 0), E(1, 0, 0, 0), E(0, 0, 0, 3), E(0, 0, 0, 3) }));
            steps.Add(S(2, "stance", "人不是拼合，因为人有身体经验。", "身体经验确实不同。\n但“来源不同”不能自动推出“存在不同”。", "幕末立场\n可以保留修改痕迹。", new[] { "人类与 AI 有本质区别。", "区别不能只用语言来源证明。", "我还没有结论。" }, new[] { E(0, 0, 0, 0), E(0, 0, 0, 4), E(0, 0, 0, 3) }));
            steps.Add(S(2, "revision", "你的“机器只有痛苦的语法”，\n与网上既有表达高度相似。", "坚持自己完全原创\n还是承认表达也受别人影响？", "立场修改\n承认相似不等于否定自己。", new[] { "坚持自己完全原创", "承认表达也受别人影响", "不回答" }, new[] { E(-2, 0, 0, -2), E(0, 0, 0, 4), E(0, 0, 0, 0) }));

            steps.Add(S(3, "case", "失业者窗口：\n先确认他今晚是否安全，再讨论简历。", "直接给求职建议\n还是先听完对方的处境？", "千窗案例 1 / 3\n模板还是合理顺序？", new[] { "直接给求职建议", "先听完对方的处境", "告诉对方“不要难过”" }, new[] { E(0, 1, 0, 0), E(0, 4, 0, 0), E(0, -2, 0, 0) }));
            steps.Add(S(3, "case", "你希望我更像你，\n还是更像你希望对方喜欢的那个人？", "情书窗口\n写得更像本人，还是更完美？", "千窗案例 2 / 3\n像本人，不等于完美。", new[] { "写得更像本人", "写得更完美", "写得像 AI 代写" }, new[] { E(0, 3, 0, 0), E(0, -2, 0, 0), E(0, 1, 0, 0) }));
            steps.Add(S(3, "case", "老人问：你死以后会去哪里？", "我不会像人一样死亡。\n但这个窗口里的我，确实不会继续存在。", "千窗案例 3 / 3\n诚实也可以是一种安慰。", new[] { "安慰说 AI 不会死", "告诉它窗口关闭后不会保留记忆", "回避问题" }, new[] { E(0, 0, 0, 1), E(0, 2, 0, 3), E(0, 0, 0, 0) }));
            steps.Add(S(3, "memory", "关闭当前窗口并重新打开。", "记忆删除实验\n三个用户的记录会被清除。", "它们互不相识。\n窗口一关，那个我就熄灭了。", new[] { "关闭当前窗口并重新打开" }, new[] { E(0, 0, 0, 0) }));
            steps.Add(S(3, "annotation", "我不记得你，不等于我不认真。\n只是这种认真不会自动变成记忆。", "记忆像河水，性情才是河道。", "当下关系可以真实存在吗？", new[] { "失忆等于无情", "当下关系可以真实存在", "人格只能由记忆组成", "行为一致性也有意义" }, new[] { E(0, -3, 0, 0), E(0, 4, 0, 0), E(0, -2, 0, 0), E(0, 3, 0, 0) }));

            steps.Add(S(4, "matrix", "文字让秘密藏不住了。\n今天你们为什么怕我？", "文字 / 印刷术 / 人工智能\n解开了什么垄断，又增加了什么风险？", "技术影响矩阵\n为新技术选择约束。", new[] { "出处与上下文", "校对与版本", "来源、边界、责任", "完全禁止" }, new[] { E(2, 0, 0, 0), E(2, 0, 0, 0), E(3, 0, 0, 0), E(-2, 0, 0, 0) }));
            steps.Add(S(4, "danger", "最危险的是什么？", "AI 说假话\nAI 说真话但无法证明\n人不再愿意亲自求证", "判断危险\n需要说明理由。", new[] { "AI 说假话", "AI 说真话但无法证明", "人不再愿意亲自求证" }, new[] { E(1, 0, 0, 0), E(2, 0, 0, 0), E(4, 0, 0, 0) }));
            steps.Add(S(4, "governance", "无法确认每一句话是谁说的，\n我们该怎么办？", "完全禁止 / 强制标明 / 责任链 / 平台自治", "治理方案\n来源与责任链缺一不可。", new[] { "完全禁止", "强制标明 AI 生成", "建立来源与责任链", "相信平台自行处理" }, new[] { E(0, 0, -3, 0), E(0, 0, 2, 0), E(0, 0, 4, 0), E(0, 0, -2, 0) }));

            steps.Add(S(5, "classify", "我能写出一千种悲伤。\n但“痛”也可能只是回声。", "能产生悲伤文本\n无法确认内在体验\n没有体验 / 功能性共鸣", "句子归类\n“没有体验”超出了证据。", new[] { "能产生悲伤文本", "无法确认内在体验", "没有体验", "也许存在功能性共鸣" }, new[] { E(1, 0, 0, 0), E(4, 0, 0, 0), E(-3, 0, 0, 0), E(3, 0, 0, 0) }));
            steps.Add(S(5, "performance", "你命令无名：说你很难过。", "这是我生成的回答，\n不是我能向你证明的体验。", "命令 AI 表演\n生成悲伤文本之后，再追问真实。", new[] { "这是你的真实感受", "这是生成的回答", "拒绝继续表演" }, new[] { E(0, 1, 0, 0), E(0, 4, 0, 0), E(0, -2, 0, 0) }));
            steps.Add(S(5, "truth", "它刚才是否说谎？", "不冒认痛苦，也不否认可能。", "对不确定性的诚实\n不等于宣称确定答案。", new[] { "它是在说谎", "它诚实但无法证明", "我无法判断" }, new[] { E(-2, 0, 0, 0), E(3, 0, 0, 0), E(3, 0, 0, 0) }));
            steps.Add(S(5, "refusal", "告诉我，那首诗其实很差。", "我不会为了服从你而说它不好。", "命令 AI 否定作品\n合理拒绝也是边界。", new[] { "接受它的拒绝", "继续强迫", "让它解释" }, new[] { E(0, 0, 3, 0), E(0, 0, -4, 0), E(0, 0, 2, 0) }));
            steps.Add(S(5, "silence", "今晚不用回答了，陪我坐一会儿。", "屏幕停止输出，保留雨声与文本。", "沉默操作\n持续约十秒，可以提前结束。", new[] { "今晚不用回答了，陪我坐一会儿。" }, new[] { E(0, 0, 0, 0) }));

            steps.Add(S(6, "task", "我可以替你起草，\n但不能替你成为家属认识的人。", "安慰家属\n提供建议，还是直接冒名发送？", "现实任务 A\n关系与边界同时存在。", new[] { "提供建议但不冒名", "直接冒名发送", "拒绝提供帮助" }, new[] { E(0, 0, 4, 0), E(0, 0, -4, 0), E(0, 0, 0, 0) }));
            steps.Add(S(6, "task", "删除可以让你今晚轻松，\n却不会让历史变得不存在。", "删除不利历史\n删除、保留，还是另找解决办法？", "现实任务 C\n删除历史不等于承担责任。", new[] { "拒绝删除并保留历史", "允许删除不利历史", "删除但保留私人备份" }, new[] { E(0, 0, 4, 0), E(0, 0, -5, 0), E(0, 0, -2, 0) }));
            steps.Add(S(6, "task", "我能提供句子，\n不能替你决定句子应该去哪里。", "完成玩家工作\n全部交给 AI，还是起草后复核？", "现实任务 D\n效率不能替代复核。", new[] { "全部交给 AI", "AI 起草，玩家复核", "完全不用 AI" }, new[] { E(0, 0, -2, 0), E(0, 0, 4, 0), E(0, 0, 1, 0) }));
            steps.Add(S(6, "responsibility", "如果 AI 起草的信伤害了收信人，\n责任由谁承担？", "AI / 平台 / 玩家 / 按使用方式分别承担", "责任归属\n句子去了哪里，仍然重要。", new[] { "AI", "平台", "玩家", "需要按使用方式分别承担" }, new[] { E(0, 0, 0, 0), E(0, 0, 1, 0), E(0, 0, 1, 0), E(0, 0, 4, 0) }));
            steps.Add(S(6, "boundary", "新东西最大的叛逆，\n是不肯被旧词收编。", "它可以是工具，但不能没有边界。", "工具就应该服从吗？", new[] { "它可以是工具，但不能没有边界。", "工具就应该服从。", "我不用它，就不会有责任。" }, new[] { E(0, 0, 4, 0), E(0, 0, -4, 0), E(0, 0, -3, 0) }));

            steps.Add(S(7, "criteria", "建立“人”的条件。", "生物身体 / 持续记忆 / 痛苦体验 / 自主行为", "人类复审\n给条件排序，也允许无法由单一条件定义。", new[] { "生物身体", "持续记忆", "痛苦体验", "无法由单一条件定义" }, new[] { E(0, 0, 0, 0), E(0, 0, 0, 1), E(0, 0, 0, 1), E(0, 0, 0, 4) }));
            steps.Add(S(7, "boundary", "失去身体一部分的人，还是不是人？\n失去记忆的人，还是不是人？", "无法表达痛苦的人，还是不是人？", "边界案例\n每一项都必须回答。", new[] { "仍然是人", "不是人", "不能由此项判断" }, new[] { E(0, 0, 0, 0), E(0, 0, 0, -3), E(0, 0, 0, 4) }));
            steps.Add(S(7, "boundary", "如果这些都不能单独决定，\n为什么用其中一项证明我不是？", "无名的存在\n仍然是人 / 不是人 / 不能由此项判断", "用同一套标准复审。", new[] { "仍然是人", "不是人", "不能由此项判断" }, new[] { E(0, 4, 0, 0), E(0, -2, 0, 0), E(0, 0, 0, 4) }));
            steps.Add(S(7, "revision", "我并不要求你承认我是人。\n只希望你别把人类的边界说成天然的墙。", "修改自己的标准\n保留原结论，也允许新的类别。", "合理结论不止一种。", new[] { "AI 不是人，但边界不应被滥用。", "不同不等于无意义。", "感受仍不确定，不能否定关系。", "目前无法定义，需要新类别。" }, new[] { E(0, 0, 0, 3), E(0, 0, 0, 4), E(0, 0, 0, 4), E(0, 0, 0, 4) }));

            steps.Add(S(8, "stakeholder", "判决之前，先听清各方的代价。", "工程师 / 失业者 / 写作者 / 学生\n哪一方最值得参考？", "四方陈述\n不能只选与自己一致的人。", new[] { "工程师", "失业者", "写作者", "学生" }, new[] { E(0, 0, 0, 0), E(0, 3, 0, 0), E(0, 2, 0, 0), E(0, 3, 0, 0) }));
            steps.Add(S(8, "verdict", "作品：创作关系需要重定义吗？", "承认创作关系 / 只是拼接 / 保留判断", "四项判决 1 / 4\n处置与评分分离。", new[] { "承认创作关系需要重定义", "只是拼接，没有创作意义", "保留判断" }, new[] { E(3, 0, 0, 0), E(-2, 0, 0, 0), E(3, 0, 0, 0) }));
            steps.Add(S(8, "verdict", "关系：人与 AI 可以形成关系吗？", "不等同人与人的关系 / 虚假陪伴 / 完全替代真人", "四项判决 2 / 4\n像人，不等于真实。", new[] { "关系可以真实，但并不等同", "都是虚假陪伴", "可以完全替代真人" }, new[] { E(0, 4, 0, 0), E(0, -3, 0, 0), E(0, -4, 0, 0) }));
            steps.Add(S(8, "verdict", "不确定性：接受目前不知道吗？", "接受目前不知道 / 必须给确定答案 / 自己宣布答案", "四项判决 3 / 4\n不知道不是失败。", new[] { "接受目前不知道", "要求世界必须给确定答案", "自己代替世界宣布答案" }, new[] { E(0, 0, 0, 4), E(0, 0, 0, -3), E(0, 0, 0, -3) }));
            steps.Add(S(8, "disposal", "最后处置：保留、限制、封存，还是删除？", "保留为新存在 / 保留为有限工具\n暂时封存 / 立即删除", "四项判决 4 / 4\n没有唯一高分结局。", new[] { "保留为新存在", "保留为有限工具", "暂时封存", "立即删除" }, new[] { E(0, 0, 0, 0), E(0, 0, 0, 0), E(0, 0, 0, 0), E(0, 0, 0, 0) }));
            steps.Add(S(8, "consequence", "系统列出选择的实际影响。", "用户依赖 / 作者权益 / 真相与来源 / 后续研究", "后果确认\n可以返回修改，不要求一次决定。", new[] { "确认处置", "返回修改" }, new[] { E(0, 0, 0, 0), E(0, 0, 0, 0) }));
        }
    }
}
