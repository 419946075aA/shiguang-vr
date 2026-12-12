using Shiguang.Interaction;
using UnityEngine;

namespace Shiguang.Ch10
{
    public sealed class Ch10Gesture : MonoBehaviour, IVRGestureSurface
    {
        private Ch10Chapter chapter;
        private RectTransform surface;
        private Transform dragController;
        private Vector2 startPointer;
        private bool completed;

        public bool Dragged { get; private set; }

        public void Configure(Ch10Chapter owner, RectTransform screen)
        {
            chapter = owner;
            surface = screen;
        }

        public bool HasOtherController(Transform controller) => dragController != null && dragController != controller;

        public void Begin(Transform controller)
        {
            if (HasOtherController(controller) || !TryPointer(controller, out Vector2 point))
                return;
            dragController = controller;
            BeginAt(point);
        }

        public void Drag(Transform controller)
        {
            if (dragController != controller || !TryPointer(controller, out Vector2 point))
                return;
            DragTo(point);
        }

        public void End()
        {
            dragController = null;
        }

        public void BeginAt(Vector2 point)
        {
            startPointer = point;
            Dragged = false;
            completed = false;
        }

        public void DragTo(Vector2 point)
        {
            if (completed || chapter == null) return;
            Vector2 delta = point - startPointer;
            Dragged |= delta.magnitude > 14.0f;
            if (Mathf.Abs(delta.x) < 42.0f && Mathf.Abs(delta.y) < 52.0f) return;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y) * 1.15f)
                completed = chapter.Swipe(Mathf.Clamp(Mathf.RoundToInt(delta.x), -1, 1), 0);
            else if (Mathf.Abs(delta.y) > Mathf.Abs(delta.x) * 1.15f)
                completed = chapter.Swipe(0, Mathf.Clamp(Mathf.RoundToInt(delta.y), -1, 1));
        }

        private bool TryPointer(Transform controller, out Vector2 point)
        {
            point = Vector2.zero;
            if (surface == null) return false;
            Ray ray = new Ray(controller.position, controller.forward);
            Plane plane = new Plane(surface.forward, surface.position);
            if (!plane.Raycast(ray, out float enter)) return false;
            point = surface.InverseTransformPoint(ray.GetPoint(enter));
            return true;
        }
    }
}
