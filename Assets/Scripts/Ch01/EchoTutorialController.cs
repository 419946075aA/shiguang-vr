using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch01
{
    [Serializable]
    public sealed class EchoTutorialData
    {
        public string ticket;
        public string[] handover;
        public string[] profile;
        public string[] traits;
        public string[] messages;
        public string voicemail;
        public string[] choices;
        public string[] actions;
        public string[] closingNotes;
    }

    public sealed class EchoTutorialController : MonoBehaviour
    {
        [SerializeField] private TMP_Text content;
        [SerializeField] private AudioSource voicemailSource;
        [SerializeField] private AudioClip voicemailClip;
        [SerializeField] private EchoFlowController flow;
        [SerializeField] private EchoConversationController conversation;
        private EchoTutorialData data;
        private bool voicemailPlaying;

        private void Awake()
        {
            TextAsset asset = Resources.Load<TextAsset>("Content/tutorial_ec0412");
            data = JsonUtility.FromJson<EchoTutorialData>(asset.text);
        }

        private void Start()
        {
            ShowHandover();
        }

        public void ShowHandover()
        {
            content.text = string.Join("\n", data.handover);
        }

        public void ViewProfile()
        {
            content.text = string.Join("\n", data.profile) + "\n\n语言特征：\n· " + string.Join("\n· ", data.traits);
            flow.ViewProfile();
        }

        public void PlayTutorialVoicemail()
        {
            if (voicemailPlaying)
                return;
            content.text = data.voicemail;
            voicemailSource.clip = voicemailClip;
            voicemailSource.Play();
            StartCoroutine(CompleteVoicemail());
        }

        public void SubmitDowngrade()
        {
            flow.CompleteTutorial("降级");
        }

        public void SubmitContinue()
        {
            flow.CompleteTutorial("继续会话");
        }

        public void SubmitClose()
        {
            flow.CompleteTutorial("引导办理关闭");
        }

        private IEnumerator CompleteVoicemail()
        {
            voicemailPlaying = true;
            yield return new WaitForSeconds(voicemailClip.length);
            voicemailPlaying = false;
            flow.PlayTutorialVoicemail();
        }
    }
}
