using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Shiguang.Interaction
{
    public sealed class VRPointerTarget : MonoBehaviour, IVRPointerTarget
    {
        [SerializeField] private Renderer highlightRenderer;
        [SerializeField] private Graphic highlightGraphic;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color hoverColor = new Color(0.85f, 0.64f, 0.25f);
        public UnityEvent onClick = new UnityEvent();
        private int hoveringHands;

        public void ConfigureGraphic(Graphic graphic, Color accent)
        {
            highlightGraphic = graphic;
            normalColor = graphic.color;
            hoverColor = Color.Lerp(normalColor, accent, 0.45f);
            hoverColor.a = Mathf.Max(normalColor.a, 0.92f);
            if (hoveringHands != 0) highlightGraphic.color = hoverColor;
        }

        public void OnPointerEnter(XRNode node)
        {
            hoveringHands |= 1 << (int)node;
            if (highlightRenderer != null) highlightRenderer.material.color = hoverColor;
            if (highlightGraphic != null) highlightGraphic.color = hoverColor;
        }

        public void OnPointerExit(XRNode node)
        {
            hoveringHands &= ~(1 << (int)node);
            if (hoveringHands != 0) return;
            if (highlightRenderer != null) highlightRenderer.material.color = normalColor;
            if (highlightGraphic != null) highlightGraphic.color = normalColor;
        }

        public void OnPointerClick(XRNode node)
        {
            Debug.Log("SHIGUANG_CLICK " + name + " " + node);
            onClick?.Invoke();
        }
    }
}
