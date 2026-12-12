using TMPro;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloSceneDirector : MonoBehaviour
    {
        [SerializeField] private HoloWindowController controller;
        [SerializeField] private HoloAtmosphere atmosphere;
        [SerializeField] private TMP_Text primaryQuote;
        [SerializeField] private CanvasGroup titleGroup;
        [SerializeField] private HoloParticleField particles;
        [SerializeField] private HoloEnergyCore energy;
        [SerializeField] private HoloGalaxy galaxy;
        [SerializeField] private HoloMegastructure megastructure;
        [SerializeField] private HoloRoomLighting roomLights;
        [SerializeField] private float revealDuration = 4.2f;

        private float revealTime;
        private bool revealing;
        private bool paused;

        public void SetPaused(bool value)
        {
            paused = value;
        }

        public void SetParticles(HoloParticleField field)
        {
            particles = field;
        }

        public void SetEnergy(HoloEnergyCore core, HoloGalaxy thoughtGalaxy)
        {
            energy = core;
            galaxy = thoughtGalaxy;
        }

        public void SetMegastructure(HoloMegastructure mega)
        {
            megastructure = mega;
        }

        public void SetRoomLights(HoloRoomLighting lights)
        {
            roomLights = lights;
        }

        public void Configure(HoloWindowController owner, HoloAtmosphere field, TMP_Text quote, CanvasGroup title)
        {
            controller = owner;
            atmosphere = field;
            primaryQuote = quote;
            titleGroup = title;
        }

        private void Start()
        {
            if (controller != null) controller.EvidenceEmitted += OnEvidence;
            if (primaryQuote != null)
            {
                primaryQuote.maxVisibleCharacters = 0;
                revealing = true;
            }
        }

        private void OnDestroy()
        {
            if (controller != null) controller.EvidenceEmitted -= OnEvidence;
        }

        private void Update()
        {
            if (paused) return;
            if (revealing && primaryQuote != null)
            {
                revealTime += Time.unscaledDeltaTime;
                primaryQuote.maxVisibleCharacters = Mathf.CeilToInt(primaryQuote.text.Length * Mathf.Clamp01(revealTime / revealDuration));
                if (revealTime >= revealDuration) revealing = false;
            }
            if (titleGroup != null) titleGroup.alpha = 0.90f + Mathf.Sin(Time.unscaledTime * 0.42f) * 0.08f;
        }

        private void OnEvidence(int index)
        {
            if (atmosphere != null) atmosphere.Pulse();
            if (particles != null) particles.Burst();
            if (energy != null) energy.Pulse();
            if (galaxy != null) galaxy.Pulse();
            if (megastructure != null) megastructure.Pulse();
            if (roomLights != null) roomLights.Pulse();
        }

        public void Present(string text, float duration)
        {
            if (primaryQuote == null) return;
            primaryQuote.text = text;
            primaryQuote.maxVisibleCharacters = 0;
            revealDuration = Mathf.Max(0.4f, duration);
            revealTime = 0.0f;
            revealing = true;
        }

        public void PreviewComplete()
        {
            revealing = false;
            if (primaryQuote != null) primaryQuote.maxVisibleCharacters = primaryQuote.text.Length;
            if (titleGroup != null) titleGroup.alpha = 1.0f;
        }
    }
}
