using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch01
{
    [Serializable]
    public sealed class EchoMessage
    {
        public string id;
        public string time;
        public string sender;
        public string text;
        public float delay;
        public string source;
        public string phase;
    }

    [Serializable]
    public sealed class EchoMessageData
    {
        public EchoMessage[] messages;
    }

    public sealed class EchoConversationController : MonoBehaviour
    {
        [SerializeField] private TMP_Text conversationText;
        [SerializeField] private AudioSource familySource;
        [SerializeField] private AudioSource echoSource;
        [SerializeField] private AudioSource humanSource;
        [SerializeField] private AudioSource guardianSource;
        [SerializeField] private AudioClip familySfx;
        [SerializeField] private AudioClip echoSfx;
        [SerializeField] private AudioClip humanSfx;
        [SerializeField] private AudioClip guardianSfx;
        private EchoMessageData data;
        private Coroutine playback;

        public event Action<EchoMessage> MessageArrived;

        private void Awake()
        {
            TextAsset asset = Resources.Load<TextAsset>("Content/messages_ec0788");
            data = JsonUtility.FromJson<EchoMessageData>(asset.text);
        }

        public void ShowHistory()
        {
            StopPlayback();
            conversationText.text = string.Empty;
            foreach (EchoMessage message in data.messages.Where(message => message.phase == "history"))
                Append(message, false);
        }

        public void ShowLog()
        {
            StopPlayback();
            conversationText.text = "时间 | 发送方 | 延迟 | 来源 | 状态\n";
            foreach (EchoMessage message in data.messages.Where(message => message.phase == "act1"))
            {
                string delay = message.delay > 0.0f ? message.delay.ToString("0.0") + "s" : "—";
                conversationText.text += message.time + " | " + SenderName(message.sender) + " | " + delay + " | " + message.source + "\n";
            }
        }

        public void PlayPhase(string phase)
        {
            StopPlayback();
            conversationText.text = string.Empty;
            playback = StartCoroutine(PlayMessages(phase));
        }

        public void StopPlayback()
        {
            if (playback != null)
                StopCoroutine(playback);
            playback = null;
        }

        public void AppendInquiry(string question, string time, string[] answers)
        {
            StopPlayback();
            Append(new EchoMessage
            {
                id = "inquiry",
                time = time,
                sender = "customer",
                text = question,
                source = "客服"
            }, false);
            playback = StartCoroutine(AppendAnswers(answers));
        }

        private IEnumerator AppendAnswers(string[] answers)
        {
            for (int index = 0; index < answers.Length; index++)
            {
                yield return new WaitForSeconds(2.0f + index * 2.0f);
                Append(new EchoMessage
                {
                    id = "answer",
                    time = string.Empty,
                    sender = "human",
                    text = answers[index],
                    delay = 2.0f + index * 2.0f,
                    source = "未知设备 · 新登录"
                }, true);
            }
            playback = null;
        }

        private IEnumerator PlayMessages(string phase)
        {
            foreach (EchoMessage message in data.messages.Where(message => message.phase == phase))
            {
                if (message.delay > 0.0f)
                    yield return new WaitForSeconds(message.delay);
                Append(message, true);
            }
            playback = null;
        }

        private void Append(EchoMessage message, bool audible)
        {
            if (conversationText != null)
            {
                string color = message.sender == "human" ? "F2544E" : message.sender == "echo" ? "45C4D6" : message.sender == "guardian" ? "A78BFA" : "5B9BF5";
                conversationText.text += "<color=#" + color + ">" + message.time + "  " + SenderName(message.sender) + "</color>\n" + message.text + "\n\n";
            }
            if (audible)
                PlayCue(message.sender);
            MessageArrived?.Invoke(message);
        }

        private void PlayCue(string sender)
        {
            AudioSource source = sender == "human" ? humanSource : sender == "echo" ? echoSource : sender == "guardian" ? guardianSource : familySource;
            AudioClip clip = sender == "human" ? humanSfx : sender == "echo" ? echoSfx : sender == "guardian" ? guardianSfx : familySfx;
            if (source != null && clip != null)
                source.PlayOneShot(clip);
        }

        private static string SenderName(string sender)
        {
            switch (sender)
            {
                case "echo": return "应答体";
                case "human": return "人工输入";
                case "guardian": return "监护人";
                case "system": return "系统";
                case "customer": return "客服";
                default: return "家属端";
            }
        }
    }
}
