using Shiguang.Interaction;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;

namespace Shiguang.Ch02
{
    public sealed class RadioHoldTarget : MonoBehaviour, IVRPointerTarget, IVRDragTarget, IVRDragCancelHandler
    {
        [SerializeField] private float holdSeconds = 3.0f;
        [SerializeField] private Transform pressTarget;
        [SerializeField] private Vector3 pressOffset = new Vector3(0.0f, -0.004f, 0.0f);
        public UnityEvent onHold = new UnityEvent();
        public UnityEvent onShortHold = new UnityEvent();
        private float startTime;
        private bool holding;
        private bool fired;
        private bool shortFired;
        private Vector3 initialPosition;

        private void Awake()
        {
            if (pressTarget == null) pressTarget = transform;
            initialPosition = pressTarget.localPosition;
        }

        public void ConfigureSeconds(float seconds)
        {
            holdSeconds = seconds;
        }

        public void OnDragStart(XRNode node, Transform controller)
        {
            holding = true;
            fired = false;
            shortFired = false;
            startTime = Time.time;
            if (pressTarget != null) pressTarget.localPosition = initialPosition + pressOffset;
        }

        public void OnDrag(XRNode node, Transform controller)
        {
            if (!holding || fired)
                return;
            float elapsed = Time.time - startTime;
            if (!shortFired && elapsed >= 1.5f)
            {
                shortFired = true;
                onShortHold?.Invoke();
            }
            if (elapsed < holdSeconds)
                return;
            fired = true;
            onHold?.Invoke();
        }

        public void OnDragEnd(XRNode node, Transform controller)
        {
            holding = false;
            if (pressTarget != null) pressTarget.localPosition = initialPosition;
        }

        public void OnDragCancel(XRNode node, Transform controller) => OnDragEnd(node, controller);
        public void OnPointerEnter(XRNode node) { }
        public void OnPointerExit(XRNode node) { }
        public void OnPointerClick(XRNode node) { }
    }
}
