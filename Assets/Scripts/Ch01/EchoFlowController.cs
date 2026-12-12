using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Shiguang.Ch01
{
    [Serializable]
    public sealed class EchoFlowSave
    {
        public bool tutorialDone;
        public string tutorialChoice;
        public bool profileViewed;
        public bool tutorialVoicemailHeard;
        public bool alertShown;
        public bool logViewed;
        public bool compareDone;
        public bool boardConclusion;
        public bool shadowVisible;
        public bool pageReadProtocol;
        public bool ticketRead;
        public bool vm1Heard;
        public bool vm2Heard;
        public bool vm3Heard;
        public bool guardianMsgSeen;
        public bool probeSeen;
        public int trust;
        public string[] askedQuestions = Array.Empty<string>();
        public bool verifyStarted;
        public int verifyStep;
        public bool verifyPassed;
        public bool delivered;
        public bool frozen;
        public bool reported;
        public bool familyFrozen;
        public bool promiseCover;
        public string[] recipients = Array.Empty<string>();
        public int closingNote = -1;
        public int clock;
        public string phase = "prologue";
        public string ending = "none";
        public string callR1 = "none";
        public string callR2 = "none";
        public string callR3 = "none";
        public bool clue12;
        public string[] clues = Array.Empty<string>();
    }

    [Serializable]
    public sealed class EchoQuestion
    {
        public string id;
        public string[] cards;
        public string[] answers;
        public string clue;
        public int trust;
        public bool trustKey;
    }

    [Serializable]
    public sealed class EchoQuestionData
    {
        public string[] commonCards;
        public string[] clueCards;
        public EchoQuestion[] questions;
        public string failure;
    }

    public sealed class EchoFlowController : MonoBehaviour
    {
        [SerializeField] private EchoConversationController conversation;
        [SerializeField] private EchoEndingController endingController;
        [SerializeField] private EchoPhoneController phone;
        private EchoFlowSave state = new EchoFlowSave();
        private EchoQuestionData questions;
        private readonly List<string> selectedCards = new List<string>();
        private readonly HashSet<string> selectedRecipients = new HashSet<string>();

        public event Action<float> ProgressChanged;
        public event Action<string> EndingUnlocked;
        public EchoFlowSave State => state;
        public string CurrentTime => ((23 + state.clock / 60) % 24).ToString("00") + ":" + (state.clock % 60).ToString("00");
        public IReadOnlyList<string> SelectedCards => selectedCards;
        public IReadOnlyCollection<string> SelectedRecipients => selectedRecipients;

        private void Awake()
        {
            questions = JsonUtility.FromJson<EchoQuestionData>(Resources.Load<TextAsset>("Content/questions").text);
        }

        public void ViewProfile()
        {
            state.profileViewed = true;
        }

        public void PlayTutorialVoicemail()
        {
            state.tutorialVoicemailHeard = true;
            phone?.Ring(1);
        }

        public void CompleteTutorial(string choice)
        {
            if (state.tutorialDone || state.ending != "none") return;
            state.tutorialDone = true;
            state.tutorialChoice = choice;
            state.alertShown = true;
            state.clock = 41;
            state.phase = "act1";
            conversation?.PlayPhase("act1");
            Progress(0.08f);
        }

        public void ViewLog()
        {
            if (state.logViewed || state.ending != "none") return;
            state.logViewed = true;
            state.clock = 50;
            AddClue("clue_1");
            Progress(0.14f);
        }

        public void CompleteComparison()
        {
            if (state.compareDone || state.ending != "none") return;
            state.compareDone = true;
            state.clock = 62;
            AddClue("clue_2");
            AddClue("clue_3");
            AddClue("clue_4");
            Progress(0.22f);
        }

        public void CompleteBoard()
        {
            if (!state.logViewed || !state.compareDone || state.boardConclusion || state.ending != "none")
                return;
            state.boardConclusion = true;
            state.shadowVisible = true;
            state.clock = 72;
            state.phase = "act2";
            conversation?.PlayPhase("act1_end");
            StartCoroutine(BeginActTwo());
            Progress(0.32f);
        }

        private IEnumerator BeginActTwo()
        {
            yield return new WaitForSeconds(3.0f);
            if (state.phase != "act2" || state.ticketRead) yield break;
            state.clock = 75;
            phone?.Ring(2);
            conversation?.PlayPhase("act2");
        }

        public void ReadProtocol()
        {
            state.pageReadProtocol = true;
        }

        public void ReadTicket()
        {
            if (state.ticketRead || state.ending != "none") return;
            state.ticketRead = true;
            state.guardianMsgSeen = true;
            state.clock = 40;
            AddClue("clue_5");
            AddClue("clue_6");
            Progress(0.4f);
        }

        public void PlayVoicemail(int index)
        {
            if (state.ending != "none") return;
            switch (index)
            {
                case 1:
                    state.vm1Heard = true;
                    AddClue("clue_8");
                    break;
                case 2:
                    state.vm2Heard = true;
                    AddClue("clue_9");
                    break;
                case 3:
                    state.vm3Heard = true;
                    if (!state.probeSeen) state.clock = 55;
                    AddClue("clue_10");
                    break;
            }
            if (!state.probeSeen) Progress(0.48f);
        }

        public void WitnessProbe()
        {
            if (!state.ticketRead || !state.vm3Heard || state.probeSeen || state.ending != "none")
                return;
            state.probeSeen = true;
            state.phase = "act3";
            state.clock = 55;
            AddClue("clue_11");
            conversation?.PlayPhase("probe");
            Progress(0.62f);
        }

        public void ToggleCard(string card)
        {
            if (!questions.commonCards.Contains(card) && !questions.clueCards.Contains(card))
                return;
            if (questions.clueCards.Contains(card) && card != "沈知远" && !state.clues.Contains("clue_11"))
                return;
            if (selectedCards.Contains(card))
                selectedCards.Remove(card);
            else if (selectedCards.Count < 4)
                selectedCards.Add(card);
        }

        public void SendInquiry()
        {
            string[] cards = selectedCards.ToArray();
            selectedCards.Clear();
            EchoQuestion question = questions.questions.FirstOrDefault(item => item.cards.All(cards.Contains));
            if (question == null || (question.id == "Q7" && !state.verifyStarted))
            {
                conversation?.AppendInquiry(string.Join(" ", cards) + "\n" + questions.failure, CurrentTime, Array.Empty<string>());
                return;
            }
            AskQuestion(question.id, cards);
        }

        public void AskQuestion(string id)
        {
            EchoQuestion question = questions.questions.FirstOrDefault(item => item.id == id);
            if (question != null)
                AskQuestion(id, question.cards);
        }

        private void AskQuestion(string id, string[] cards)
        {
            EchoQuestion question = questions.questions.FirstOrDefault(item => item.id == id);
            if (question == null || (id == "Q7" && !state.verifyStarted))
                return;
            if (id != "Q7" && state.askedQuestions.Contains(id))
                return;
            if (id == "Q7" && state.askedQuestions.Contains(id) && state.trust >= 0)
                return;
            state.askedQuestions = state.askedQuestions.Concat(new[] { id }).ToArray();
            if (!string.IsNullOrEmpty(question.clue))
                AddClue(question.clue);
            state.trust = Mathf.Clamp(state.trust + question.trust, -2, 4);
            conversation?.AppendInquiry(string.Join(" ", cards), CurrentTime, question.answers);
        }

        public void StartVerification()
        {
            if (!state.probeSeen || state.verifyStarted || state.ending != "none")
                return;
            state.verifyStarted = true;
            state.clock = 59;
            conversation?.PlayPhase("verify_start");
            Progress(0.68f);
        }

        public void ChooseVerificationResponse(int index)
        {
            if (!state.verifyStarted || state.verifyPassed)
                return;
            if (index == 1) Freeze();
            if (index == 2) ReportLocation();
        }

        public void ChooseTrust(int index)
        {
            if (!state.verifyStarted || !state.askedQuestions.Contains("Q7") || state.verifyPassed || state.verifyStep > 0 || state.ending != "none")
                return;
            if (index == 0) state.trust = Mathf.Clamp(state.trust + 2, -2, 4);
            if (index == 1) state.trust = Mathf.Clamp(state.trust + 1, -2, 4);
            if (index == 2)
            {
                state.trust = Mathf.Clamp(state.trust - 1, -2, 4);
                state.askedQuestions = state.askedQuestions.Where(id => id != "Q7").ToArray();
            }
            if (state.trust >= 1)
                StartCoroutine(RunVerification());
        }

        private IEnumerator RunVerification()
        {
            // A scene change stops the coroutine. Resume the pending step on re-entry.
            state.verifyStep = Mathf.Clamp(state.verifyStep, 1, 3);
            while (state.verifyStep < 3)
            {
                Progress(state.verifyStep == 1 ? 0.70f : 0.74f);
                yield return new WaitForSeconds(20.0f);
                state.clock = state.verifyStep == 1 ? 68 : 70;
                conversation?.PlayPhase("verify_" + state.verifyStep);
                state.verifyStep++;
            }
            Progress(0.78f);
            yield return new WaitForSeconds(20.0f);
            PassVerification();
        }

        public void PassVerification()
        {
            if (state.verifyPassed || state.ending != "none") return;
            state.verifyStarted = true;
            state.verifyPassed = true;
            state.verifyStep = 3;
            state.clock = 72;
            conversation?.PlayPhase("verify_3");
            phone?.RingAfterDelay(3, 3.0f);
            Progress(0.82f);
        }

        public void ToggleRecipient(string id)
        {
            if (!state.verifyPassed || state.delivered)
                return;
            if (!selectedRecipients.Add(id))
                selectedRecipients.Remove(id);
        }

        public void Deliver()
        {
            if (!state.verifyPassed || state.delivered || selectedRecipients.Count == 0 || state.ending != "none")
                return;
            state.recipients = selectedRecipients.ToArray();
            state.delivered = true;
            state.clock = 83;
            conversation?.PlayPhase("delivered");
            Progress(0.95f);
        }

        public void CloseCase(int note)
        {
            if (!state.delivered || state.ending != "none")
                return;
            state.closingNote = note;
            state.clock = 90;
            End("deliver");
        }

        public void Freeze()
        {
            if (state.ending != "none") return;
            state.frozen = true;
            End("freeze");
        }

        public void ReportLocation()
        {
            if (state.ending != "none") return;
            state.reported = true;
            End("freeze");
        }

        public void FreezeFamily()
        {
            if (state.ending != "none") return;
            state.familyFrozen = true;
            End("misjudge");
        }

        public void PromiseCover()
        {
            if (state.ending != "none") return;
            state.promiseCover = true;
            End("double");
        }

        public void Timeout()
        {
            if (!state.probeSeen || state.verifyStarted || state.ending != "none")
                return;
            state.clock = 90;
            End("timeout");
        }

        public void SetCallState(int id, string value)
        {
            if (id == 1) state.callR1 = value;
            if (id == 2) state.callR2 = value;
            if (id == 3) state.callR3 = value;
        }

        public void UnlockCallClue()
        {
            state.clue12 = true;
            AddClue("clue_12");
        }

        public string Save()
        {
            return JsonUtility.ToJson(state);
        }

        public void Load(string json)
        {
            StopAllCoroutines();
            phone?.CancelCalls();
            selectedCards.Clear();
            selectedRecipients.Clear();
            if (!string.IsNullOrEmpty(json))
                state = JsonUtility.FromJson<EchoFlowSave>(json) ?? new EchoFlowSave();
            state.clues ??= Array.Empty<string>();
            state.askedQuestions ??= Array.Empty<string>();
            state.recipients ??= Array.Empty<string>();
            if (string.IsNullOrEmpty(state.ending)) state.ending = "none";
            if (state.ending != "none")
            {
                endingController?.Show(state.ending);
                return;
            }
            if (state.verifyStarted && !state.verifyPassed && state.verifyStep > 0)
                StartCoroutine(RunVerification());
            if (state.verifyPassed && !state.clue12)
            {
                if (state.callR3 == "answered") UnlockCallClue();
                else if (state.callR3 != "missed") phone?.RingAfterDelay(3, 3.0f);
            }
        }

        private void AddClue(string clue)
        {
            if (state.clues.Contains(clue))
                return;
            state.clues = state.clues.Concat(new[] { clue }).ToArray();
        }

        private void End(string ending)
        {
            StopAllCoroutines();
            phone?.CancelCalls();
            conversation?.StopPlayback();
            state.ending = ending;
            Progress(1.0f);
            endingController?.Show(ending);
            EndingUnlocked?.Invoke(ending);
        }

        private void Progress(float value)
        {
            ProgressChanged?.Invoke(value);
        }
    }
}
