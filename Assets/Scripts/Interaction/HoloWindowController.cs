using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloWindowController : MonoBehaviour
    {
        [SerializeField] private HoloWindow[] windows;
        [SerializeField] private Renderer baseline;

        private readonly List<HoloEvidenceChip> activeChips = new List<HoloEvidenceChip>();
        private int nextEvidence;
        private float time;

        public IReadOnlyList<HoloEvidenceChip> ActiveChips => activeChips;
        public event Action<int> EvidenceEmitted;

        private void Start()
        {
            if (baseline != null) baseline.enabled = true;
            Debug.Log("SHIGUANG_HOLO_READY windows=" + (windows == null ? 0 : windows.Length));
        }

        private void Update()
        {
            time += Time.unscaledDeltaTime;
            if (baseline != null)
            {
                Color color = baseline.material.color;
                color.a = 0.35f + Mathf.Sin(time * 1.2f) * 0.08f;
                baseline.material.color = color;
            }
        }

        public void EmitEvidence()
        {
            nextEvidence++;
            EvidenceEmitted?.Invoke(nextEvidence);
            Debug.Log("SHIGUANG_HOLO_EVIDENCE " + nextEvidence);
        }

        public void ToggleMemory()
        {
            if (windows == null) return;
            foreach (HoloWindow window in windows)
                if (window.WindowId == "memory") window.Toggle();
        }

        public void NotifyToggled(HoloWindow window)
        {
            Debug.Log("SHIGUANG_HOLO_TOGGLE " + window.WindowId + " " + window.IsOpen);
        }
    }
}
