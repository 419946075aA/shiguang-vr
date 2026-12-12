using System;
using Shiguang.Interaction;
using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Ch02
{
    // Distant ray grabs can turn by rolling the wrist. Close grabs can also
    // follow a circle around the shaft. Count only the stronger movement.
    internal struct RadioTurnInput
    {
        private Vector3 previousDirection;
        private Quaternion previousRotation;

        public void Begin(Transform controller, Transform target, Vector3 axis)
        {
            previousDirection = Vector3.ProjectOnPlane(controller.position - target.position, axis);
            previousRotation = controller.rotation;
        }

        public float Read(Transform controller, Transform target, Vector3 axis)
        {
            Vector3 last = previousDirection;
            Quaternion relative = Quaternion.Inverse(previousRotation) * controller.rotation;
            Begin(controller, target, axis);
            float roll = -Mathf.DeltaAngle(0f, 2f * Mathf.Atan2(relative.z, relative.w) * Mathf.Rad2Deg);
            // Near the shaft, small position noise can reverse the projected direction.
            float orbit = last.sqrMagnitude < 0.0001f || previousDirection.sqrMagnitude < 0.0001f
                ? 0f : Vector3.SignedAngle(last, previousDirection, axis);
            if (Mathf.Abs(orbit) > 75f) orbit = 0f;
            if (Mathf.Abs(roll) > 75f) roll = 0f;
            return Mathf.Abs(roll) > Mathf.Abs(orbit) ? roll : orbit;
        }
    }

    public sealed class RadioKnob : MonoBehaviour, IVRPointerTarget, IVRDragTarget
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 localAxis = Vector3.back;
        [SerializeField] private float minValue;
        [SerializeField] private float maxValue = 10.0f;
        [SerializeField] private float step = 0.5f;
        [SerializeField] private float unitsPerTurn = 10.0f;
        [SerializeField] private float value;
        private Quaternion startRotation;
        private float startValue;
        private float currentValue;
        private float degrees;
        private RadioTurnInput turn;

        public event Action<float> ValueChanged;
        public float Value => currentValue;

        private void Awake()
        {
            if (target == null)
                target = transform;
            currentValue = Mathf.Clamp(value, minValue, maxValue);
            startRotation = target.localRotation;
            startValue = currentValue;
        }

        public void SetValue(float next)
        {
            float clamped = Mathf.Clamp(next, minValue, maxValue);
            currentValue = Mathf.Clamp(Mathf.Round(clamped / step) * step, minValue, maxValue);
            float appliedDegrees = (currentValue - startValue) / unitsPerTurn * 360.0f;
            target.localRotation = startRotation * Quaternion.AngleAxis(appliedDegrees, localAxis);
            startRotation = target.localRotation;
            startValue = currentValue;
            degrees = 0f;
            ValueChanged?.Invoke(currentValue);
        }

        public void OnDragStart(XRNode node, Transform controller)
        {
            startRotation = target.localRotation;
            startValue = currentValue;
            degrees = 0.0f;
            turn.Begin(controller, target, target.TransformDirection(localAxis));
        }

        public void OnDrag(XRNode node, Transform controller)
        {
            float delta = turn.Read(controller, target, target.TransformDirection(localAxis));
            // Discard motion past an end stop so reversing responds immediately.
            degrees = Mathf.Clamp(degrees + delta, (minValue - startValue) * 360f / unitsPerTurn,
                (maxValue - startValue) * 360f / unitsPerTurn);
            float raw = Mathf.Clamp(startValue + degrees / 360.0f * unitsPerTurn, minValue, maxValue);
            float next = Mathf.Round(raw / step) * step;
            if (Mathf.Abs(next - currentValue) < step * 0.25f)
                return;
            currentValue = Mathf.Clamp(next, minValue, maxValue);
            float appliedDegrees = (currentValue - startValue) / unitsPerTurn * 360.0f;
            target.localRotation = startRotation * Quaternion.AngleAxis(appliedDegrees, localAxis);
            ValueChanged?.Invoke(currentValue);
        }

        public void OnDragEnd(XRNode node, Transform controller) { }
        public void OnPointerEnter(XRNode node) { }
        public void OnPointerExit(XRNode node) { }
        public void OnPointerClick(XRNode node) { }

    }
}
