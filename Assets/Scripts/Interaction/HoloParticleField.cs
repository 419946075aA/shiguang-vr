using TMPro;
using UnityEngine;

namespace Shiguang.Interaction
{
    public sealed class HoloParticleField : MonoBehaviour
    {
        [SerializeField] private TMP_FontAsset serif;
        [SerializeField] private Material particleMaterial;
        [SerializeField] private Transform evidenceOrigin;

        private readonly string glyphs = "字问念情痛人神鬼器河道窗记忆";
        private TextMeshPro[] glyphTexts;
        private Vector3[] glyphOrigins;
        private float[] glyphPhases;
        private ParticleSystem dust;
        private ParticleSystem burst;
        private bool built;

        public void Configure(TMP_FontAsset font, Material material, Transform origin)
        {
            serif = font;
            particleMaterial = material;
            evidenceOrigin = origin;
        }

        private void Start()
        {
            Build();
        }

        public void Build()
        {
            if (built) return;
            built = true;
            var previousRandom = Random.state;
            try
            {
                Random.InitState(20261211);
                CreateGlyphs();
            }
            finally { Random.state = previousRandom; }
            dust = CreateDust();
            burst = CreateBurst();
            if (Application.isPlaying)
            {
                dust.Play();
                burst.Play();
            }
            else
            {
                dust.Simulate(3.0f, true, true);
            }
            Debug.Log("SHIGUANG_HOLO_PARTICLES glyphs=" + glyphTexts.Length + " dust=72");
        }

        private void Update()
        {
            if (glyphTexts == null) return;
            float time = Time.unscaledTime;
            for (int i = 0; i < glyphTexts.Length; i++)
            {
                float phase = glyphPhases[i];
                Vector3 position = glyphOrigins[i];
                position.y += Mathf.Repeat(time * (0.018f + (i % 4) * 0.004f) + phase * 0.15f, 0.62f) - 0.31f;
                position.x += (Mathf.PerlinNoise(phase * 8.0f, time * 0.07f) - 0.5f) * 0.18f;
                position.y += (Mathf.PerlinNoise(phase * 5.0f + 17.0f, time * 0.06f) - 0.5f) * 0.10f;
                position.z += (Mathf.PerlinNoise(phase * 6.0f + 31.0f, time * 0.05f) - 0.5f) * 0.08f;
                glyphTexts[i].transform.position = position;
                float turn = (Mathf.PerlinNoise(phase * 9.0f + 11.0f, time * 0.08f) - 0.5f) * 22.0f;
                glyphTexts[i].transform.rotation = Quaternion.Euler(0.0f, 0.0f, turn);
                Color color = glyphTexts[i].color;
                color.a = 0.22f + (Mathf.Sin(time * 0.55f + phase * 8.0f) * 0.5f + 0.5f) * 0.32f;
                glyphTexts[i].color = color;
            }
        }

        public void Burst()
        {
            if (burst == null || evidenceOrigin == null) return;
            for (int i = 0; i < 22; i++)
            {
                Vector3 direction = Random.onUnitSphere;
                direction.z = Mathf.Abs(direction.z) * 0.35f;
                ParticleSystem.EmitParams emit = new ParticleSystem.EmitParams
                {
                    position = evidenceOrigin.position,
                    velocity = direction * Random.Range(0.10f, 0.28f),
                    startLifetime = Random.Range(0.65f, 1.25f),
                    startSize = Random.Range(0.012f, 0.026f),
                    startColor = new Color(0.86f, 0.72f, 0.43f, 0.86f)
                };
                burst.Emit(emit, 1);
            }
            Debug.Log("SHIGUANG_HOLO_PARTICLE_BURST 22");
        }

        private void CreateGlyphs()
        {
            const int count = 30;
            glyphTexts = new TextMeshPro[count];
            glyphOrigins = new Vector3[count];
            glyphPhases = new float[count];
            for (int i = 0; i < count; i++)
            {
                float side = i % 2 == 0 ? -1.0f : 1.0f;
                float x = side * Random.Range(0.65f, 1.85f);
                float y = Random.Range(0.55f, 2.15f);
                float z = -Random.Range(1.25f, 3.8f);
                GameObject item = new GameObject("Floating Glyph " + glyphs[i % glyphs.Length]);
                item.transform.SetParent(transform, false);
                item.transform.position = new Vector3(x, y, z);
                item.transform.rotation = Quaternion.Euler(0.0f, 0.0f, Random.Range(-12.0f, 12.0f));
                item.transform.localScale = Vector3.one * Random.Range(0.014f, 0.026f);
                TextMeshPro text = item.AddComponent<TextMeshPro>();
                text.font = serif;
                text.text = glyphs[i % glyphs.Length].ToString();
                text.fontSize = 18.0f;
                text.alignment = TextAlignmentOptions.Center;
                text.color = i % 5 == 0 ? new Color(0.83f, 0.70f, 0.43f, 0.56f) : new Color(0.51f, 0.70f, 0.72f, 0.46f);
                text.ForceMeshUpdate();
                glyphTexts[i] = text;
                glyphOrigins[i] = item.transform.position;
                glyphPhases[i] = Random.value;
            }
        }

        private ParticleSystem CreateDust()
        {
            GameObject item = new GameObject("Rising Luminous Dust");
            item.transform.SetParent(transform, false);
            ParticleSystem system = item.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.duration = 8.0f;
            main.loop = true;
            main.maxParticles = 72;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5.0f, 9.0f);
            main.startSpeed = 0.0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.010f, 0.026f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(0.43f, 0.70f, 0.75f, 0.40f),
                new Color(0.87f, 0.73f, 0.45f, 0.64f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 9.0f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(3.2f, 2.0f, 2.8f);
            item.transform.position = new Vector3(0.0f, 1.25f, -2.4f);
            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.012f, 0.012f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.018f, 0.045f);
            velocity.z = new ParticleSystem.MinMaxCurve(-0.008f, 0.008f);
            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(FadeGradient());
            ConfigureRenderer(system);
            return system;
        }

        private ParticleSystem CreateBurst()
        {
            GameObject item = new GameObject("Evidence Gold Burst");
            item.transform.SetParent(transform, false);
            ParticleSystem system = item.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = 88;
            main.startLifetime = 1.0f;
            main.startSpeed = 0.0f;
            main.startSize = 0.02f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0.0f;
            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(FadeGradient());
            ConfigureRenderer(system);
            return system;
        }

        private void ConfigureRenderer(ParticleSystem system)
        {
            ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = particleMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sortMode = ParticleSystemSortMode.Distance;
        }

        private static Gradient FadeGradient()
        {
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(Color.white, 1.0f) },
                new[] { new GradientAlphaKey(0.0f, 0.0f), new GradientAlphaKey(0.85f, 0.16f), new GradientAlphaKey(0.55f, 0.66f), new GradientAlphaKey(0.0f, 1.0f) });
            return gradient;
        }
    }
}
