using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Interaction
{
    public sealed class GrabbableObject : MonoBehaviour, IVRPointerTarget, IVRDragTarget, IVRDragCancelHandler
    {
        private Transform homeParent;
        private Vector3 homePosition;
        private Quaternion homeRotation;
        private Vector3 positionOffset;
        private Quaternion rotationOffset;
        private Rigidbody body;
        private bool wasKinematic;
        internal IVRPointerTarget ClickTarget { get; private set; }

        private void Awake()
        {
            homeParent = transform.parent;
            homePosition = transform.localPosition;
            homeRotation = transform.localRotation;
            body = GetComponent<Rigidbody>();
            // GetComponentInParent may return either handler on a shared prop.
            foreach (IVRPointerTarget target in GetComponents<IVRPointerTarget>())
            {
                if (ReferenceEquals(target, this)) continue;
                ClickTarget = target;
                break;
            }
        }

        public void OnDragStart(XRNode node, Transform controller)
        {
            // A distant handset must come within reach of the headset to answer.
            positionOffset = Vector3.ClampMagnitude(controller.InverseTransformPoint(transform.position), 0.10f);
            rotationOffset = Quaternion.Inverse(controller.rotation) * transform.rotation;
            if (body != null)
            {
                wasKinematic = body.isKinematic;
                body.isKinematic = true;
            }
        }

        public void OnDrag(XRNode node, Transform controller)
        {
            transform.SetPositionAndRotation(controller.TransformPoint(positionOffset), controller.rotation * rotationOffset);
        }

        public void OnDragEnd(XRNode node, Transform controller)
        {
            if (body != null) body.isKinematic = wasKinematic;
        }

        public void OnDragCancel(XRNode node, Transform controller)
        {
            ReturnHome();
            OnDragEnd(node, controller);
        }
        public void OnPointerEnter(XRNode node) { }
        public void OnPointerExit(XRNode node) { }
        public void OnPointerClick(XRNode node) { }

        public void ReturnHome()
        {
            transform.SetParent(homeParent, false);
            transform.SetLocalPositionAndRotation(homePosition, homeRotation);
        }

        public void SnapTo(Transform socket)
        {
            transform.SetPositionAndRotation(socket.position, socket.rotation);
        }
    }
}
