using DG.Tweening;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloEnergyCore : MonoBehaviour
    {
        [SerializeField] private Material coreMaterial;
        [SerializeField] private Material waveMaterial;

        private Vector3 baseScale;
        private LineRenderer[] waves;
        private Tween coreTween;
        private int waveIndex;
        private float moodScale = 1.0f;
        private bool built;

        public void Configure(Material core, Material wave)
        {
            coreMaterial = core;
            waveMaterial = wave;
            baseScale = transform.localScale;
        }

        private void Start()
        {
            Build();
            PlayOpening();
        }

        public void Build()
        {
            if (built) return;
            built = true;
            if (baseScale == Vector3.zero) baseScale = transform.localScale;
            waves = new LineRenderer[3];
            for (int i = 0; i < waves.Length; i++) waves[i] = CreateWave(i);
        }

        public void PlayOpening()
        {
            coreTween?.Kill();
            transform.localScale = baseScale * 0.08f;
            coreTween = transform.DOScale(baseScale * moodScale, 2.1f).SetEase(Ease.OutExpo);
        }

        public void SetMood(Color color, float activity, float gather)
        {
            // Restoring a chapter can call SetMood before this component's Start.
            Build();
            if (coreMaterial != null)
            {
                coreMaterial.SetColor("_CoreColor", color);
                coreMaterial.SetColor("_RimColor", Color.Lerp(color, Color.white, 0.38f));
                coreMaterial.SetFloat("_Activity", activity);
            }
            moodScale = 1.0f - gather * 0.42f;
            coreTween?.Kill();
            coreTween = transform.DOScale(baseScale * moodScale, 1.1f).SetEase(Ease.InOutCubic);
        }

        public void Pulse()
        {
            coreTween?.Kill();
            coreTween = DOTween.Sequence()
                .Append(transform.DOScale(baseScale * moodScale * 1.18f, 0.24f).SetEase(Ease.OutCubic))
                .Append(transform.DOScale(baseScale * moodScale, 0.82f).SetEase(Ease.InOutSine));
            if (waves == null) return;
            LineRenderer wave = waves[waveIndex % waves.Length];
            waveIndex++;
            wave.transform.DOKill();
            wave.transform.localScale = Vector3.one * 0.18f;
            wave.transform.DOScale(Vector3.one * 3.1f, 1.45f).SetEase(Ease.OutCubic).SetLink(wave.gameObject);
            Color color = wave.startColor;
            color.a = 0.72f;
            wave.startColor = color;
            wave.endColor = color;
            DOTween.To(() => color.a, value =>
            {
                color.a = value;
                wave.startColor = color;
                wave.endColor = color;
            }, 0.0f, 1.45f).SetEase(Ease.InSine).SetTarget(wave.transform).SetLink(wave.gameObject);
            Debug.Log("SHIGUANG_HOLO_CORE_WAVE " + waveIndex);
        }

        private LineRenderer CreateWave(int index)
        {
            GameObject item = new GameObject("Energy Shockwave " + index);
            item.transform.SetParent(transform, false);
            item.transform.localRotation = Quaternion.Euler(index == 0 ? 18.0f : index == 1 ? 66.0f : -34.0f, index * 27.0f, index * 31.0f);
            LineRenderer line = item.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 97;
            line.widthMultiplier = 0.009f;
            line.sharedMaterial = waveMaterial;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            Color color = index == 1 ? new Color(0.86f, 0.72f, 0.43f, 0.0f) : new Color(0.42f, 0.75f, 0.84f, 0.0f);
            line.startColor = color;
            line.endColor = color;
            for (int i = 0; i < line.positionCount; i++)
            {
                float angle = i / 96.0f * Mathf.PI * 2.0f;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0.0f));
            }
            item.transform.localScale = Vector3.one * 0.18f;
            return line;
        }

        private void OnDestroy()
        {
            coreTween?.Kill();
        }
    }
}
