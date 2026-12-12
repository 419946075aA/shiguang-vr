using System;
using System.Collections.Generic;
using Shiguang.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Shiguang.Ch03
{
    public sealed class FridayUI
    {
        public readonly TMP_FontAsset Sans;
        public readonly TMP_FontAsset Serif;
        public readonly TMP_FontAsset Mono;

        public FridayUI(TMP_FontAsset sans, TMP_FontAsset serif, TMP_FontAsset mono)
        {
            Sans = sans;
            Serif = serif;
            Mono = mono;
        }

        public RectTransform Panel(Transform parent, string name, Vector2 position, Vector2 size, string color = null)
        {
            GameObject item = new GameObject(name, typeof(RectTransform));
            item.transform.SetParent(parent, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.localPosition = position;
            if (!string.IsNullOrEmpty(color))
            {
                UnityEngine.UI.Image image = item.AddComponent<UnityEngine.UI.Image>();
                image.color = Color(color);
                image.raycastTarget = false;
            }
            return rect;
        }

        public TextMeshProUGUI Text(Transform parent, string value, Vector2 position, Vector2 size, float fontSize = 24.0f,
            string color = "1E2230", TMP_FontAsset font = null, TextAlignmentOptions alignment = TextAlignmentOptions.Left)
        {
            RectTransform rect = Panel(parent, "Text", position, size);
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font != null ? font : Sans;
            text.text = value ?? string.Empty;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color(color);
            text.raycastTarget = false;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;
            return text;
        }

        public FridayButton Button(Transform parent, string label, Vector2 position, Vector2 size, Action action,
            string accent = "8E7CF0", float fontSize = 22.0f, bool solid = false, string hoverAccent = null)
        {
            RectTransform rect = Panel(parent, label, position, size, solid ? accent : "FFFFFF");
            FridayButton button = rect.gameObject.AddComponent<FridayButton>();
            BoxCollider collider = rect.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(size.x, size.y, 3.0f);
            TextMeshProUGUI text = Text(rect, label, Vector2.zero, size * 0.94f, fontSize,
                solid ? "FFFFFF" : accent, Sans, TextAlignmentOptions.Center);
            button.Configure(action, rect.GetComponent<UnityEngine.UI.Image>(), text,
                Color(solid ? accent : "FFFFFF"), Color(hoverAccent ?? (solid ? "5F4FC7" : "E7E1FC")), Color(solid ? "FFFFFF" : accent));
            return button;
        }

        public FridayScrollView Scroll(Transform parent, string name, Vector2 position, Vector2 size, string background = "F2EFE8")
        {
            RectTransform viewport = Panel(parent, name, position, size, background);
            viewport.gameObject.AddComponent<RectMask2D>();
            FridayScrollView scroll = viewport.gameObject.AddComponent<FridayScrollView>();
            BoxCollider collider = viewport.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(size.x, size.y, 1.0f);
            collider.center = new Vector3(0.0f, 0.0f, 4.0f);
            FridayButton surface = viewport.gameObject.AddComponent<FridayButton>();
            surface.Configure(null, viewport.GetComponent<UnityEngine.UI.Image>(), null,
                Color(background), Color(background), Color("565C6E"));
            RectTransform content = Panel(viewport, "Content", Vector2.zero, new Vector2(size.x, 0.0f));
            content.pivot = new Vector2(0.5f, 1.0f);
            content.anchorMin = new Vector2(0.5f, 1.0f);
            content.anchorMax = new Vector2(0.5f, 1.0f);
            content.anchoredPosition = Vector2.zero;
            scroll.Configure(viewport, content);
            return scroll;
        }

        public static Color Color(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            return color;
        }
    }

    public sealed class FridayButton : MonoBehaviour, IVRPointerTarget, IVRDragTarget, IVRDragCancelHandler, IVRPointerHitFilter
    {
        private Action action;
        private UnityEngine.UI.Image background;
        private TMP_Text label;
        private Color normal;
        private Color hover;
        private Color normalText;
        private int hoveringHands;
        private bool dragged;
        private bool interactable = true;
        private FridayScrollView scroll;
        private IVRGestureSurface gesture;

        public RectTransform Rect => transform as RectTransform;
        public bool IsInteractable => interactable;

        public void Configure(Action click, UnityEngine.UI.Image image, TMP_Text text, Color normalColor, Color hoverColor, Color textColor)
        {
            action = click;
            background = image;
            label = text;
            normal = normalColor;
            hover = hoverColor;
            normalText = textColor;
            scroll = GetComponentInParent<FridayScrollView>(true);
            gesture = scroll;
            Apply();
        }

        public void ConfigureGesture(IVRGestureSurface surface)
        {
            gesture = surface;
        }

        // RectMask2D clips graphics but does not clip the corresponding BoxCollider.
        public bool ContainsHit(Vector3 point) => scroll == null || scroll.ContainsHit(point);

        public void SetInteractable(bool value)
        {
            interactable = value;
            Apply();
        }

        public void SetText(string value)
        {
            if (label != null)
                label.text = value;
        }

        public void OnPointerEnter(XRNode node)
        {
            hoveringHands |= 1 << (int)node;
            Apply();
        }

        public void OnPointerExit(XRNode node)
        {
            hoveringHands &= ~(1 << (int)node);
            Apply();
        }

        public void OnPointerClick(XRNode node)
        {
            Click();
        }

        public void OnDragStart(XRNode node, Transform controller)
        {
            dragged = false;
            if (gesture == null) return;
            if (gesture.HasOtherController(controller)) dragged = true;
            else gesture.Begin(controller);
        }

        public void OnDrag(XRNode node, Transform controller)
        {
            if (gesture == null || gesture.HasOtherController(controller))
                return;
            gesture.Drag(controller);
            dragged |= gesture.Dragged;
        }

        public void OnDragEnd(XRNode node, Transform controller)
        {
            EndScroll(controller);
            if (!dragged && isActiveAndEnabled && (hoveringHands & (1 << (int)node)) != 0)
                Click();
        }

        public void OnDragCancel(XRNode node, Transform controller) => EndScroll(controller);

        private void EndScroll(Transform controller)
        {
            if (gesture != null && !gesture.HasOtherController(controller)) gesture.End();
        }

        private void Click()
        {
            if (interactable)
                action?.Invoke();
        }

        private void Apply()
        {
            if (background != null)
                background.color = interactable ? (hoveringHands != 0 ? hover : normal) : FridayUI.Color("E9E4D9");
            if (label != null)
                label.color = interactable ? normalText : FridayUI.Color("8B90A0");
        }
    }

    public sealed class FridayScrollView : MonoBehaviour, IVRGestureSurface
    {
        private readonly List<RectTransform> items = new List<RectTransform>();
        private RectTransform viewport;
        private RectTransform content;
        private float contentHeight;
        private float offset;
        private float startOffset;
        private float startPointerY;
        private Transform dragController;

        public bool Locked { get; set; }
        public bool Dragged { get; private set; }
        public float MaxOffset => Mathf.Max(0.0f, contentHeight - viewport.rect.height);
        public IReadOnlyList<RectTransform> Items => items;

        public void Configure(RectTransform viewportRect, RectTransform contentRect)
        {
            viewport = viewportRect;
            content = contentRect;
        }

        public RectTransform AddItem(string name, float height)
        {
            RectTransform item = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            item.transform.SetParent(content, false);
            item.pivot = new Vector2(0.5f, 1.0f);
            item.anchorMin = new Vector2(0.5f, 1.0f);
            item.anchorMax = new Vector2(0.5f, 1.0f);
            item.sizeDelta = new Vector2(viewport.rect.width, height);
            item.anchoredPosition = new Vector2(0.0f, -contentHeight);
            contentHeight += height;
            content.sizeDelta = new Vector2(viewport.rect.width, contentHeight);
            items.Add(item);
            UpdateVisibility(item);
            return item;
        }

        public bool ContainsHit(Vector3 point) => viewport != null && viewport.rect.Contains(viewport.InverseTransformPoint(point));

        public bool HasOtherController(Transform controller) => dragController != null && dragController != controller;

        public void Begin(Transform controller)
        {
            if (HasOtherController(controller)) return;
            Dragged = false;
            if (Locked || !TryPointerY(controller, out float y))
                return;
            dragController = controller;
            startOffset = offset;
            startPointerY = y;
        }

        public void Drag(Transform controller)
        {
            if (dragController != controller || Locked || !TryPointerY(controller, out float y))
                return;
            float delta = y - startPointerY;
            Dragged |= Mathf.Abs(delta) > 5.0f;
            if (Dragged) SetOffset(startOffset + delta);
        }

        public void End()
        {
            dragController = null;
        }

        public void SetOffset(float value)
        {
            float next = Mathf.Clamp(value, 0.0f, MaxOffset);
            if (Mathf.Approximately(next, offset)) return;
            offset = next;
            content.anchoredPosition = new Vector2(0.0f, offset);
            UpdateVisibility();
        }

        public void ScrollToBottom()
        {
            SetOffset(MaxOffset);
        }

        public void ScrollTo(RectTransform item)
        {
            if (item == null)
                return;
            float top = -item.anchoredPosition.y;
            SetOffset(top - (viewport.rect.height - item.rect.height) * 0.5f);
        }

        public bool IsFullyVisible(RectTransform item)
        {
            if (item == null || !item.gameObject.activeInHierarchy)
                return false;
            float top = -item.anchoredPosition.y;
            float bottom = top + item.rect.height;
            return top >= offset - 1.0f && bottom <= offset + viewport.rect.height + 1.0f;
        }

        private bool TryPointerY(Transform controller, out float y)
        {
            y = 0.0f;
            Ray ray = new Ray(controller.position, controller.forward);
            Plane plane = new Plane(viewport.forward, viewport.position);
            if (!plane.Raycast(ray, out float enter)) return false;
            y = viewport.InverseTransformPoint(ray.GetPoint(enter)).y;
            return true;
        }

        private void UpdateVisibility()
        {
            if (viewport == null)
                return;
            foreach (RectTransform item in items) UpdateVisibility(item);
        }

        private void UpdateVisibility(RectTransform item)
        {
            float top = -item.anchoredPosition.y;
            float bottom = top + item.rect.height;
            bool visible = bottom >= offset - 2.0f && top <= offset + viewport.rect.height + 2.0f;
            if (item.gameObject.activeSelf != visible)
                item.gameObject.SetActive(visible);
        }
    }
}
