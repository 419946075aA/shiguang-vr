using Shiguang.Interaction;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;

namespace Shiguang.Ch02
{
    public sealed class RadioScrew : MonoBehaviour, IVRPointerTarget, IVRDragTarget
    {
        [SerializeField] private Vector3 localAxis = Vector3.up;
        public UnityEvent onTick = new UnityEvent();
        public UnityEvent onComplete = new UnityEvent();
        private RadioTurnInput turn;
        private float degrees;
        private float nextTick = 90.0f;

        private void OnEnable() => ResetProgress();

        private void ResetProgress()
        {
            degrees = 0.0f;
            nextTick = 90.0f;
        }

        public void OnDragStart(XRNode node, Transform controller)
        {
            turn.Begin(controller, transform, transform.TransformDirection(localAxis));
        }

        public void OnDrag(XRNode node, Transform controller)
        {
            if (!isActiveAndEnabled) return;
            float delta = turn.Read(controller, transform, transform.TransformDirection(localAxis));
            degrees += Mathf.Abs(delta);
            transform.Rotate(localAxis, delta, Space.Self);
            if (degrees >= nextTick)
            {
                nextTick += 90.0f;
                onTick?.Invoke();
            }
            if (degrees >= 720.0f)
            {
                // Accepted screws are hidden by the flow. Rejected attempts
                // (before reading the notebook) must still be retryable.
                ResetProgress();
                onComplete?.Invoke();
            }
        }

        public void OnDragEnd(XRNode node, Transform controller) { }
        public void OnPointerEnter(XRNode node) { }
        public void OnPointerExit(XRNode node) { }
        public void OnPointerClick(XRNode node) { }

    }
}
