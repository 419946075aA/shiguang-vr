using UnityEngine;

namespace Shiguang.Ch02
{
    public sealed class RadioWordcardInput : MonoBehaviour
    {
        public int group;
        public int choice;
        public RadioFlowController flow;

        public void Select()
        {
            flow.SelectWordcard(group, choice);
        }
    }
}
