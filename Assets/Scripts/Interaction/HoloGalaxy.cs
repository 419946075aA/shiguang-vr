using DG.Tweening;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloGalaxy : MonoBehaviour
    {
        [SerializeField] private Material particleMaterial;

        private ParticleSystem[] systems;
        private float[] baseRates;
        private float[] radialSpeeds;
        private bool built;

        public void Configure(Material material)
        {
            particleMaterial = material;
        }

        private void Start()
        {
            Build();
        }

        public void Build()
        {
            if (built) return;
            built = true;
            systems = new[]
            {
                CreateLayer("Inner Thought Orbit", 520, 26.0f, 14.0f, 0.88f, 0.012f, 0.009f, 0.021f, new Vector3(66, 0, 18), new Color(0.88f, 0.72f, 0.42f, 0.75f)),
                CreateLayer("Middle Memory Orbit", 720, 30.0f, 20.0f, -0.56f, 0.022f, 0.012f, 0.030f, new Vector3(26, 0, -34), new Color(0.35f, 0.70f, 0.82f, 0.65f)),
                CreateLayer("Outer Thousand Windows", 960, 38.0f, 26.0f, 0.24f, 0.038f, 0.010f, 0.028f, new Vector3(80, 0, 52), new Color(0.56f, 0.76f, 0.82f, 0.46f))
            };
            baseRates = new[] { 26.0f, 30.0f, 38.0f };
            radialSpeeds = new[] { 0.012f, 0.022f, 0.038f };
            foreach (ParticleSystem system in systems)
            {
                if (Application.isPlaying) system.Play();
                else system.Simulate(5.0f, true, true);
            }
            Debug.Log("SHIGUANG_HOLO_GALAXY layers=3 maxParticles=2200");
        }

        public void SetMood(Color color, float activity, float gather)
        {
            Build();
            for (int i = 0; i < systems.Length; i++)
            {
                ParticleSystem.MainModule main = systems[i].main;
                Color tint = Color.Lerp(color, new Color(0.86f, 0.72f, 0.43f), i == 0 ? 0.48f : 0.08f);
                tint.a = i == 0 ? 0.75f : i == 1 ? 0.62f : 0.44f;
                main.startColor = tint;
                ParticleSystem.EmissionModule emission = systems[i].emission;
                emission.rateOverTimeMultiplier = baseRates[i] * Mathf.Max(0.12f, activity);
                ParticleSystem.VelocityOverLifetimeModule velocity = systems[i].velocityOverLifetime;
                velocity.radial = new ParticleSystem.MinMaxCurve(radialSpeeds[i] * (1.0f - gather * 1.55f));
            }
            transform.DOKill(true);
            transform.DOScale(Vector3.one * (1.0f - gather * 0.52f), 1.25f).SetEase(Ease.InOutCubic).SetLink(gameObject);
        }

        public void Pulse()
        {
            if (systems == null || systems.Length < 3) return;
            systems[2].Emit(70);
        }

        private ParticleSystem CreateLayer(string name, int maxParticles, float rate, float lifetime, float orbital, float radial, float minSize, float maxSize, Vector3 rotation, Color color)
        {
            GameObject item = new GameObject(name);
            item.transform.SetParent(transform, false);
            item.transform.localRotation = Quaternion.Euler(rotation);
            ParticleSystem system = item.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.prewarm = true;
            main.maxParticles = maxParticles;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.82f, lifetime);
            main.startSpeed = 0.0f;
            main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.simulationSpeed = 0.72f;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.035f;
            shape.scale = new Vector3(1.0f, 0.0f, 1.0f);
            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.orbitalY = new ParticleSystem.MinMaxCurve(orbital * 0.86f, orbital * 1.14f);
            velocity.radial = radial;
            ParticleSystem.NoiseModule noise = system.noise;
            noise.enabled = true;
            noise.strength = 0.018f;
            noise.frequency = 0.38f;
            noise.scrollSpeed = 0.18f;
            noise.damping = true;
            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = system.colorOverLifetime;
            colorOverLifetime.enabled = true;
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(FadeGradient());
            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = system.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1.0f, new AnimationCurve(new Keyframe(0.0f, 0.0f), new Keyframe(0.12f, 1.0f), new Keyframe(0.72f, 0.9f), new Keyframe(1.0f, 0.0f)));
            ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = name.StartsWith("Outer") ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
            if (renderer.renderMode == ParticleSystemRenderMode.Stretch)
            {
                renderer.velocityScale = 0.08f;
                renderer.lengthScale = 1.25f;
            }
            renderer.sharedMaterial = particleMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sortMode = ParticleSystemSortMode.Distance;
            return system;
        }

        private static Gradient FadeGradient()
        {
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) },
                new[] { new GradientAlphaKey(0.0f, 0.0f), new GradientAlphaKey(1.0f, 0.12f), new GradientAlphaKey(0.86f, 0.70f), new GradientAlphaKey(0.0f, 1.0f) });
            return gradient;
        }
    }
}
