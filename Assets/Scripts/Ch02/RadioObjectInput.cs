using UnityEngine;

namespace Shiguang.Ch02
{
    public sealed class RadioObjectInput : MonoBehaviour
    {
        public int index;
        public RadioFlowController flow;

        public void Screw()
        {
            flow.ScrewRemoved(index);
            flow.ScrewBack(index);
        }

        public void Battery()
        {
            flow.InstallBattery(index);
        }
    }
}
