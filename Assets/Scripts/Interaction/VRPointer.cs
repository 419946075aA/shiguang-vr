using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Interaction
{
    public interface IVRPointerTarget
    {
        void OnPointerEnter(XRNode node);
        void OnPointerExit(XRNode node);
        void OnPointerClick(XRNode node);
    }

    public interface IVRDragTarget
    {
        void OnDragStart(XRNode node, Transform controller);
        void OnDrag(XRNode node, Transform controller);
        void OnDragEnd(XRNode node, Transform controller);
    }

    public interface IVRDragCancelHandler
    {
        void OnDragCancel(XRNode node, Transform controller);
    }

    public interface IVRPointerHitFilter
    {
        bool ContainsHit(Vector3 point);
    }

    [RequireComponent(typeof(LineRenderer))]
    public sealed class VRPointer : MonoBehaviour
    {
        [SerializeField] private XRNode node = XRNode.RightHand;
        [SerializeField] private float length = 5.0f;
        private LineRenderer line;
        private InputDevice device;
        private IVRPointerTarget current;
        private IVRDragTarget dragging;
        private bool triggerWasPressed;
        private bool gripWasPressed;
        private bool waitForRelease;
        private float nextDeviceRefresh;
        private static readonly HashSet<IVRDragTarget> ActiveDrags = new HashSet<IVRDragTarget>();
        private static RaycastHit[] hits = new RaycastHit[32];

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.positionCount = 2;
            line.useWorldSpace = true;
            line.startWidth = 0.0025f;
            line.endWidth = 0.001f;
        }

        private void Update()
        {
            if (Time.unscaledTime >= nextDeviceRefresh)
            {
                device = Rig.GetController(node);
                nextDeviceRefresh = Time.unscaledTime + (device.isValid ? 1.0f : 0.2f);
            }
            if (!device.isValid || device.TryGetFeatureValue(CommonUsages.isTracked, out bool tracked) && !tracked)
            {
                CancelInput();
                return;
            }
            bool hasTrigger = device.TryGetFeatureValue(CommonUsages.trigger, out float trigger);
            bool hasGrip = device.TryGetFeatureValue(CommonUsages.grip, out float grip);
            if ((!hasTrigger && !hasGrip) || (!hasTrigger && triggerWasPressed) || (!hasGrip && gripWasPressed))
            {
                CancelInput();
                return;
            }
            line.enabled = true;
            Vector3 start = transform.position;
            Vector3 end = start + transform.forward * length;
            IVRPointerTarget next = FindTarget(start, transform.forward, length, out RaycastHit selectedHit);
            if (next != null) end = selectedHit.point;
            if (next != current)
            {
                if (current as Component != null) current.OnPointerExit(node);
                current = next;
                current?.OnPointerEnter(node);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.Log("SHIGUANG_HOVER " + node + " " + (next == null ? "none" : selectedHit.collider.name));
#endif
            }
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            ProcessButtons(trigger, grip);
        }

        private void ProcessButtons(float trigger, float grip)
        {
            bool pressed = trigger > (triggerWasPressed ? 0.55f : 0.72f);
            bool gripped = grip > (gripWasPressed ? 0.55f : 0.72f);
            bool held = pressed || gripped;
            bool wasHeld = triggerWasPressed || gripWasPressed;
            if (waitForRelease)
            {
                waitForRelease = trigger > 0.55f || grip > 0.55f;
                return;
            }
            if (dragging != null && dragging as Component == null)
                EndDrag(true);
            if (held && !wasHeld && current as Component != null)
            {
                IVRDragTarget target = current as IVRDragTarget;
                // A prop such as the radio phone has separate trigger and grip actions.
                if (target == null && gripped)
                    target = ((Component)current).GetComponent<IVRDragTarget>();
                if (target != null && ActiveDrags.Add(target))
                {
                    dragging = target;
                    dragging.OnDragStart(node, transform);
                    if (device.isValid)
                        device.SendHapticImpulse(0, 0.2f, 0.04f);
                }
            }
            if (pressed && !triggerWasPressed && current as Component != null &&
                dragging == null && !(current is IVRDragTarget))
            {
                current.OnPointerClick(node);
                if (device.isValid)
                    device.SendHapticImpulse(0, 0.2f, 0.04f);
            }
            if (held && dragging as Component != null)
                dragging.OnDrag(node, transform);
            if (!held) EndDrag(false);
            triggerWasPressed = pressed;
            gripWasPressed = gripped;
        }

        private void EndDrag(bool cancelled)
        {
            IVRDragTarget target = dragging;
            if (target == null) return;
            dragging = null;
            ActiveDrags.Remove(target);
            if (target as Component == null) return;
            // Some targets interpret an ordinary release as a click.
            if (!cancelled) target.OnDragEnd(node, transform);
            else if (target is IVRDragCancelHandler handler) handler.OnDragCancel(node, transform);
        }

        private void CancelInput()
        {
            EndDrag(true);
            if (current as Component != null) current.OnPointerExit(node);
            current = null;
            if (line != null) line.enabled = false;
            triggerWasPressed = gripWasPressed = false;
            waitForRelease = true;
        }

        private void OnDisable() => CancelInput();

        private void OnApplicationPause(bool paused)
        {
            if (paused) CancelInput();
        }

        public static IVRPointerTarget FindTarget(Vector3 origin, Vector3 direction, float length, out RaycastHit selectedHit)
        {
            IVRPointerTarget next = null;
            selectedHit = default;
            float bestDistance = float.MaxValue;
            int bestDepth = -1;
            // A saturated NonAlloc buffer can omit the nearest hit. Grow and retry.
            int count;
            while ((count = Physics.RaycastNonAlloc(origin, direction, hits, length, ~0, QueryTriggerInteraction.Collide)) == hits.Length)
                hits = new RaycastHit[hits.Length * 2];
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = hits[i];
                IVRPointerTarget candidate = hit.collider.GetComponentInParent<IVRPointerTarget>();
                if (candidate is GrabbableObject grab && grab.ClickTarget as Component != null)
                    candidate = grab.ClickTarget;
                Component component = candidate as Component;
                if (component == null) continue;
                if (component is Behaviour behaviour && !behaviour.isActiveAndEnabled) continue;
                if (candidate is IVRPointerHitFilter filter && !filter.ContainsHit(hit.point)) continue;
                int depth = 0;
                Transform parent = component.transform;
                while (parent.parent != null)
                {
                    depth++;
                    parent = parent.parent;
                }
                bool closer = hit.distance < bestDistance - 0.0002f;
                bool sameSurfaceChild = Mathf.Abs(hit.distance - bestDistance) <= 0.0002f && depth > bestDepth;
                if (!closer && !sameSurfaceChild) continue;
                next = candidate;
                selectedHit = hit;
                bestDistance = hit.distance;
                bestDepth = depth;
            }
            return next;
        }
    }
}
