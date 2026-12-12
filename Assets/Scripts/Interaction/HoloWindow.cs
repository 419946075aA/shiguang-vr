using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Interaction
{
    public sealed class HoloWindow : MonoBehaviour, IVRPointerTarget, IVRDragTarget, IVRDragCancelHandler
    {
        [SerializeField] private string windowId = "evidence";
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private BoxCollider hitCollider;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private Transform[] outlines;
        [SerializeField] private Vector3 baseScale = Vector3.one;
        [SerializeField] private float openScale = 1.0f;
        [SerializeField] private float closedScale = 0.82f;
        [SerializeField] private float openAlpha = 0.86f;
        [SerializeField] private float closedAlpha = 0.18f;
        [SerializeField] private float hoverAlpha = 1.0f;

        [SerializeField] private HoloWindowController controller;
        private Vector3 targetPosition;
        private float targetScale;
        private float targetAlpha;
        private bool isOpen = true;
        private bool dragging;
        private bool moved;
        private Vector3 dragStartPosition;
        private Vector3 dragStartControllerPosition;
        private Sequence entrance;

        public string WindowId => windowId;
        public bool IsOpen => isOpen;
        public TMP_Text BodyText => bodyText;

        public void Configure(HoloWindowController owner, string id, CanvasGroup canvasGroup, BoxCollider collider, Transform root, Transform[] outlineObjects)
        {
            controller = owner;
            windowId = id;
            group = canvasGroup;
            hitCollider = collider;
            visualRoot = root;
            outlines = outlineObjects;
            baseScale = visualRoot != null ? visualRoot.localScale : Vector3.one;
            targetPosition = transform.position;
            targetScale = openScale;
            targetAlpha = openAlpha;
        }

        private void Start()
        {
            if (controller == null) controller = FindObjectOfType<HoloWindowController>();
            targetPosition = transform.position;
            targetScale = openScale;
            targetAlpha = openAlpha;
            ApplyImmediate();
        }

        private void Update()
        {
            float blend = 1.0f - Mathf.Exp(-8.0f * Time.unscaledDeltaTime);
            // Stop writing to the world-space canvas once the interpolation settles.
            Vector3 position = transform.position;
            if (!position.Equals(targetPosition))
                transform.position = position == targetPosition ? targetPosition : Vector3.Lerp(position, targetPosition, blend);
            if (visualRoot != null)
            {
                Vector3 scale = visualRoot.localScale;
                Vector3 goal = baseScale * targetScale;
                if (!scale.Equals(goal))
                    visualRoot.localScale = (scale - goal).sqrMagnitude < 1e-14f ? goal : Vector3.Lerp(scale, goal, blend);
            }
            if (group != null && group.alpha != targetAlpha)
                group.alpha = Mathf.Approximately(group.alpha, targetAlpha) ? targetAlpha : Mathf.Lerp(group.alpha, targetAlpha, blend);
        }

        private void ApplyImmediate()
        {
            if (visualRoot != null) visualRoot.localScale = baseScale * targetScale;
            if (group != null) group.alpha = targetAlpha;
        }

        public void PlayEntrance(float delay)
        {
            entrance?.Kill();
            gameObject.SetActive(true);
            enabled = false;
            if (group != null) group.alpha = 0.0f;
            if (visualRoot != null) visualRoot.localScale = baseScale * 0.96f;
            entrance = DOTween.Sequence();
            entrance.SetDelay(delay);
            if (group != null) entrance.Append(group.DOFade(openAlpha, 0.85f).SetEase(Ease.OutCubic));
            if (visualRoot != null) entrance.Join(visualRoot.DOScale(baseScale, 1.05f).SetEase(Ease.OutCubic));
            entrance.AppendCallback(() => { enabled = true; });
        }

        public void ShowImmediately()
        {
            entrance?.Kill();
            gameObject.SetActive(true);
            enabled = true;
            SetOpen(true);
            ApplyImmediate();
        }

        public void SetOpen(bool value)
        {
            isOpen = value;
            targetScale = isOpen ? openScale : closedScale;
            targetAlpha = isOpen ? openAlpha : closedAlpha;
            if (hitCollider != null) hitCollider.enabled = true;
        }

        public void SetHovered(bool value)
        {
            targetAlpha = value ? hoverAlpha : (isOpen ? openAlpha : closedAlpha);
        }

        public void Toggle()
        {
            SetOpen(!isOpen);
            controller?.NotifyToggled(this);
        }

        public void OnPointerEnter(XRNode node)
        {
            SetHovered(true);
        }

        public void OnPointerExit(XRNode node)
        {
            SetHovered(false);
        }

        public void OnPointerClick(XRNode node)
        {
            Toggle();
        }

        public void OnDragStart(XRNode node, Transform controllerTransform)
        {
            dragging = true;
            moved = false;
            dragStartPosition = transform.position;
            dragStartControllerPosition = controllerTransform.position;
        }

        public void OnDrag(XRNode node, Transform controllerTransform)
        {
            if (!dragging) return;
            Vector3 delta = controllerTransform.position - dragStartControllerPosition;
            if (delta.sqrMagnitude > 0.00002f) moved = true;
            Vector3 next = dragStartPosition + delta;
            next.y = Mathf.Clamp(next.y, 0.75f, 1.75f);
            next.x = Mathf.Clamp(next.x, -1.0f, 1.0f);
            targetPosition = next;
        }

        public void OnDragEnd(XRNode node, Transform controllerTransform)
        {
            if (!dragging) return;
            dragging = false;
            if (!moved) Toggle();
        }

        public void OnDragCancel(XRNode node, Transform controllerTransform) => dragging = false;

        private void OnDisable() => dragging = false;

        private void OnDestroy()
        {
            entrance?.Kill();
        }
    }
}
