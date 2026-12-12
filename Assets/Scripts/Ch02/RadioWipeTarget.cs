using Shiguang.Interaction;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;

namespace Shiguang.Ch02
{
    public sealed class RadioWipeTarget : MonoBehaviour, IVRPointerTarget, IVRDragTarget
    {
        public UnityEvent onStroke = new UnityEvent();
        private float anchor;
        private int direction;

        public void OnDragStart(XRNode node, Transform controller)
        {
            anchor = Vector3.Dot(controller.position - transform.position, transform.right);
            direction = 0;
        }

        public void OnDrag(XRNode node, Transform controller)
        {
            float current = Vector3.Dot(controller.position - transform.position, transform.right);
            float delta = current - anchor;
            // Measure reversals from the latest extreme, even when the hand
            // never crosses the point where the grip was first pressed.
            if (direction * delta > 0f)
            {
                anchor = current;
                return;
            }
            if (Mathf.Abs(delta) < 0.02f) return;
            bool reversed = direction != 0;
            direction = delta > 0f ? 1 : -1;
            anchor = current;
            if (reversed) onStroke?.Invoke();
        }

        public void OnDragEnd(XRNode node, Transform controller) { }
        public void OnPointerEnter(XRNode node) { }
        public void OnPointerExit(XRNode node) { }
        public void OnPointerClick(XRNode node) { }
    }
}
