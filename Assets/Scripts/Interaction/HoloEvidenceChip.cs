using DG.Tweening;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloEvidenceChip : MonoBehaviour
    {
        [SerializeField] private Transform destination;
        [SerializeField] private float duration = 1.35f;
        [SerializeField] private float arcHeight = 0.16f;

        private CanvasGroup group;
        private TrailRenderer trail;
        private Sequence flight;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            trail = GetComponent<TrailRenderer>();
        }

        public void Emit()
        {
            flight?.Kill();
            Vector3 start = transform.position;
            Vector3 end = destination != null ? destination.position : start;
            gameObject.SetActive(true);
            if (group == null) group = GetComponent<CanvasGroup>();
            if (trail == null) trail = GetComponent<TrailRenderer>();
            if (group != null) group.alpha = 1.0f;
            if (trail != null)
            {
                trail.Clear();
                trail.emitting = true;
            }
            Vector3[] path =
            {
                start,
                Vector3.Lerp(start, end, 0.32f) + Vector3.up * arcHeight,
                Vector3.Lerp(start, end, 0.72f) + Vector3.up * arcHeight * 0.72f,
                end
            };
            flight = DOTween.Sequence();
            flight.Append(transform.DOPath(path, duration, PathType.CatmullRom).SetEase(Ease.InOutCubic));
            if (group != null) flight.Insert(duration * 0.72f, group.DOFade(0.0f, duration * 0.28f).SetEase(Ease.InSine));
            flight.AppendCallback(() =>
            {
                if (trail != null) trail.emitting = false;
                if (group != null) group.alpha = 0.0f;
            });
        }

        private void OnDestroy()
        {
            flight?.Kill();
        }
    }
}
