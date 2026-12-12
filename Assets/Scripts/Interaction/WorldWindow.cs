using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Interaction
{
    public sealed class WorldWindow : MonoBehaviour, IVRPointerTarget, IVRDragTarget, IVRDragCancelHandler
    {
        [SerializeField] private bool facePlayer = true;
        [SerializeField] private float minimumScale = 0.8f;
        [SerializeField] private float maximumScale = 1.4f;
        private Camera playerCamera;
        private Plane dragPlane;
        private Vector3 startPosition;
        private Vector3 startHit;
        private float uniformScale = 1.0f;
        private bool dragging;

        private void Awake()
        {
            playerCamera = Camera.main;
            uniformScale = transform.localScale.x;
        }

        public void OnDragStart(XRNode node, Transform controller)
        {
            dragging = true;
            startPosition = transform.position;
            dragPlane = new Plane(transform.forward, startPosition);
            startHit = Hit(controller);
        }

        public void OnDrag(XRNode node, Transform controller)
        {
            Vector3 hit = Hit(controller);
            Vector3 next = startPosition + hit - startHit;
            if (playerCamera != null && Vector3.Distance(next, playerCamera.transform.position) < 0.5f)
                return;
            transform.position = next;
        }

        public void OnDragEnd(XRNode node, Transform controller)
        {
            dragging = false;
        }

        public void OnDragCancel(XRNode node, Transform controller) => OnDragEnd(node, controller);

        public void SetScale(float scale)
        {
            float baseScale = uniformScale <= 0.0f ? 1.0f : uniformScale;
            transform.localScale = Vector3.one * (baseScale * Mathf.Clamp(scale, minimumScale, maximumScale));
        }

        public void OnPointerEnter(XRNode node) { }
        public void OnPointerExit(XRNode node) { }
        public void OnPointerClick(XRNode node) { }

        private Vector3 Hit(Transform controller)
        {
            Ray ray = new Ray(controller.position, controller.forward);
            return dragPlane.Raycast(ray, out float distance) ? ray.GetPoint(distance) : controller.position + controller.forward;
        }

        private void LateUpdate()
        {
            if (!facePlayer || dragging || playerCamera == null)
                return;
            Vector3 direction = playerCamera.transform.position - transform.position;
            direction.y = 0.0f;
            if (direction.sqrMagnitude < 0.001f)
                return;
            Quaternion target = Quaternion.LookRotation(-direction.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, 120.0f * Time.deltaTime);
        }
    }
}
