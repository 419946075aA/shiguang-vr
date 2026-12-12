using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch01
{
    [Serializable]
    public sealed class EchoProfileData
    {
        public string[] profile;
        public string[] traits;
        public string[] ticket;
    }

    [Serializable]
    public sealed class EchoClueData
    {
        public string[] conclusion;
    }

    public sealed class EchoWorkstationController : MonoBehaviour
    {
        [SerializeField] private TMP_Text content;
        [SerializeField] private EchoFlowController flow;
        [SerializeField] private EchoConversationController conversation;
        [SerializeField] private EchoAudioDirector audioDirector;
        private EchoProfileData profile;
        private EchoClueData clues;

        private void Awake()
        {
            profile = JsonUtility.FromJson<EchoProfileData>(Resources.Load<TextAsset>("Content/profile_ec0788").text);
            clues = JsonUtility.FromJson<EchoClueData>(Resources.Load<TextAsset>("Content/clues").text);
        }

        public void ViewLog()
        {
            conversation.ShowLog();
            flow.ViewLog();
        }

        public void Compare()
        {
            content.text = "语言特征：\n· " + string.Join("\n· ", profile.traits) + "\n\n错字、撤回、档案外的东西。";
            flow.CompleteComparison();
        }

        public void CompleteBoard()
        {
            content.text = string.Join("\n", clues.conclusion);
            flow.CompleteBoard();
            conversation.PlayPhase("act1_end");
        }

        public void ReadTicket()
        {
            content.text = string.Join("\n", profile.ticket);
            flow.ReadTicket();
        }

        public void ReadProtocol()
        {
            content.text = "《夜班处置规程 v3.2》\n第七条　身份核验仅用于确认操作者身份，不记录登录位置与设备信息。";
            flow.ReadProtocol();
        }

        public void PlayV3()
        {
            audioDirector.PlayV3();
        }

        public void WitnessProbe()
        {
            conversation.PlayPhase("probe");
            StartCoroutine(CompleteProbe());
        }

        private IEnumerator CompleteProbe()
        {
            yield return new WaitForSeconds(12.0f);
            flow.WitnessProbe();
        }
    }
}
