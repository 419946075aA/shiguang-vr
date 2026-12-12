using DG.Tweening;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloRoomLighting : MonoBehaviour
    {
        [SerializeField] private Light deskLight;
        [SerializeField] private Light rimLight;
        [SerializeField] private Light screenLight;

        private float deskIntensity = 1.55f;
        private float rimIntensity = 1.65f;
        private float screenIntensity = 0.45f;
        private bool opening;

        public void Configure(Light desk, Light rim, Light screen)
        {
            deskLight = desk;
            rimLight = rim;
            screenLight = screen;
        }

        private void Start()
        {
            if (deskLight != null) deskLight.intensity = 0.0f;
            if (rimLight != null) rimLight.intensity = 0.0f;
            if (screenLight != null) screenLight.intensity = 0.0f;
            if (deskLight != null) deskLight.DOIntensity(deskIntensity, 2.2f).SetEase(Ease.OutCubic).SetLink(deskLight.gameObject);
            if (rimLight != null) rimLight.DOIntensity(rimIntensity, 2.6f).SetEase(Ease.OutCubic).SetLink(rimLight.gameObject);
            if (screenLight != null)
            {
                opening = true;
                screenLight.DOIntensity(screenIntensity, 2.0f).SetEase(Ease.OutCubic).SetLink(screenLight.gameObject)
                    .OnComplete(() => opening = false);
            }
        }

        public void PreviewFull()
        {
            if (deskLight != null) deskLight.intensity = deskIntensity;
            if (rimLight != null) rimLight.intensity = rimIntensity;
            if (screenLight != null) screenLight.intensity = screenIntensity;
        }

        private void Update()
        {
            if (!opening && screenLight != null) screenLight.intensity = screenIntensity + Mathf.Sin(Time.unscaledTime * 0.55f) * 0.05f;
        }

        public void Pulse()
        {
            if (deskLight != null)
            {
                deskLight.DOKill();
                DOTween.Sequence().SetTarget(deskLight).SetLink(deskLight.gameObject)
                    .Append(deskLight.DOIntensity(deskIntensity + 0.65f, 0.20f).SetEase(Ease.OutCubic))
                    .Append(deskLight.DOIntensity(deskIntensity, 0.85f).SetEase(Ease.InOutSine));
            }
        }
    }
}
