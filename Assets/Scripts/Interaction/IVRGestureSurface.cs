using UnityEngine;

namespace Shiguang.Interaction
{
    public interface IVRGestureSurface
    {
        bool Dragged { get; }
        bool HasOtherController(Transform controller);
        void Begin(Transform controller);
        void Drag(Transform controller);
        void End();
    }
}
