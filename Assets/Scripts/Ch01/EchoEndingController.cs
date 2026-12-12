using System;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch01
{
    [Serializable]
    public sealed class EchoRecipientLines
    {
        public string regulator;
        public string press;
        public string zhou;
    }

    [Serializable]
    public sealed class EchoEndingContent
    {
        public string id;
        public string name;
        public string[] lines;
        public EchoRecipientLines recipients;
        public string[] subtitle;
    }

    [Serializable]
    public sealed class EchoEndingData
    {
        public EchoEndingContent[] endings;
    }

    public sealed class EchoEndingController : MonoBehaviour
    {
        [SerializeField] private EchoFlowController flow;
        [SerializeField] private GameObject panel;
        [SerializeField] private TMP_Text content;
        private EchoEndingData data;

        private void Awake()
        {
            data = JsonUtility.FromJson<EchoEndingData>(Resources.Load<TextAsset>("Content/endings").text);
            if (panel != null) panel.SetActive(false);
        }

        public void Show(string id)
        {
            EchoEndingContent ending = data.endings.FirstOrDefault(item => item.id == id);
            if (ending == null)
                return;
            string text = ending.name + "\n\n" + string.Join("\n", ending.lines);
            if (id == "deliver" && ending.recipients != null)
            {
                foreach (string recipient in flow.State.recipients)
                {
                    if (recipient == "regulator") text += "\n" + ending.recipients.regulator;
                    if (recipient == "press") text += "\n" + ending.recipients.press;
                    if (recipient == "zhou") text += "\n" + ending.recipients.zhou;
                }
            }
            text += "\n\n" + string.Join("\n", ending.subtitle);
            if (content != null) content.text = text;
            if (panel != null) panel.SetActive(true);
        }
    }
}
