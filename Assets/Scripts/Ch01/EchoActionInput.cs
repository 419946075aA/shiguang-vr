using UnityEngine;

namespace Shiguang.Ch01
{
    public sealed class EchoActionInput : MonoBehaviour
    {
        public int index;
        public string id;
        public EchoFlowController flow;

        public void Card() => flow.ToggleCard(id);
        public void Recipient() => flow.ToggleRecipient(id);
        public void Trust() => flow.ChooseTrust(index);
        public void VerificationResponse() => flow.ChooseVerificationResponse(index);
        public void CloseCase() => flow.CloseCase(index);
    }
}
