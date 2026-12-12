using System.Collections;
using UnityEngine;

namespace Shiguang.Ch03
{
    public sealed class OfficeSceneController : MonoBehaviour
    {
        [SerializeField] private Material[] lightRows;
        [SerializeField] private Light keyLight;
        [SerializeField] private Material backdropMaterial;
        [SerializeField] private Texture2D[] skyTextures;
        [SerializeField] private AudioSource ambience;
        [SerializeField] private AudioSource ambienceAfter;
        [SerializeField] private AudioSource music;
        [SerializeField] private AudioSource tensionMusic;
        [SerializeField] private AudioSource endingOpenMusic;
        [SerializeField] private AudioSource countdownSource;
        [SerializeField] private Canvas[] screens;
        [SerializeField] private AudioSource screenOffSource;
        [SerializeField] private AudioSource centerFeedback;
        [SerializeField] private AudioSource leftFeedback;
        [SerializeField] private AudioSource rightFeedback;
        [SerializeField] private AudioSource signSource;
        [SerializeField] private AudioSource scheduleSource;
        [SerializeField] private AudioSource publishSource;
        [SerializeField] private AudioSource copySource;
        [SerializeField] private AudioSource denySource;
        [SerializeField] private AudioSource scrollSource;
        [SerializeField] private AudioSource[] lightOffSources;
        private Color ambientInitial;
        private float keyInitial;
        private float ambienceInitial;
        private Color[] emissionInitial;
        private FridayMusicLoop mainLoop;
        private FridayMusicLoop tensionLoop;
        private FridayMusicLoop endingOpenLoop;
        private FridayMusicLoop activeLoop;
        private int stage;
        private int skyIndex = -1;
        private bool recognized;
        private bool timeUp;

        private void Awake()
        {
            ambientInitial = RenderSettings.ambientLight;
            keyInitial = keyLight != null ? keyLight.intensity : 0.0f;
            ambienceInitial = ambience != null ? ambience.volume : 0.0f;
            if (ambienceAfter != null)
            {
                ambienceAfter.Stop();
                ambienceAfter.playOnAwake = false;
                ambienceAfter.volume = 0.0f;
            }
            emissionInitial = new Color[lightRows.Length];
            for (int index = 0; index < lightRows.Length; index++)
            {
                if (lightRows[index] != null)
                    emissionInitial[index] = lightRows[index].GetColor("_EmissionColor");
            }
            mainLoop = CreateLoop("Main Music Loop", music);
            tensionLoop = CreateLoop("Tension Music Loop", tensionMusic);
            endingOpenLoop = CreateLoop("Open Ending Music Loop", endingOpenMusic);
            SetStage(0);
        }

        public void SetTime(float seconds)
        {
            if (backdropMaterial == null || skyTextures == null || skyTextures.Length < 4)
                return;
            int index = seconds < 720.0f ? 0 : seconds < 1320.0f ? 1 : seconds < 1920.0f ? 2 : 3;
            if (index == skyIndex)
                return;
            skyIndex = index;
            backdropMaterial.mainTexture = skyTextures[index];
        }

        public void SetStage(int value)
        {
            stage = value;
            activeLoop = value >= 3 ? tensionLoop : mainLoop;
            if (recognized)
                return;
            mainLoop?.SetVolume(value >= 3 ? 0.0f : 0.2f);
            tensionLoop?.SetVolume(value >= 3 ? 0.2f : 0.0f);
            activeLoop?.Resume();
        }

        public void Countdown()
        {
            Play(countdownSource);
        }

        public void TimeUp()
        {
            if (timeUp)
                return;
            timeUp = true;
            StopAllCoroutines();
            StartCoroutine(DimLights());
            StartCoroutine(CrossfadeAmbience());
        }

        public void Recognized()
        {
            recognized = true;
            if (ambience != null)
                ambience.volume = ambienceInitial * 0.5f;
            mainLoop?.Stop();
            tensionLoop?.Stop();
            endingOpenLoop?.Stop();
        }

        public void LeaveAnonymousPost()
        {
            if (!recognized)
                return;
            recognized = false;
            StartCoroutine(RestoreAudio());
        }

        public void PlayFeedback(string id)
        {
            switch (id)
            {
                case "center": Play(centerFeedback); break;
                case "left": Play(leftFeedback); break;
                case "right": Play(rightFeedback); break;
                case "sign": Play(signSource); break;
                case "schedule": Play(scheduleSource); break;
                case "publish": Play(publishSource); break;
                case "copy": Play(copySource); break;
                case "deny": Play(denySource); break;
                case "scroll": Play(scrollSource); break;
            }
        }

        public void SetLightsOffImmediate()
        {
            timeUp = true;
            for (int index = 0; index < lightRows.Length; index++)
            {
                if (lightRows[index] == null)
                    continue;
                lightRows[index].SetColor("_EmissionColor", Color.black);
                lightRows[index].DisableKeyword("_EMISSION");
            }
            RenderSettings.ambientLight = ambientInitial * 0.35f;
            if (keyLight != null)
                keyLight.intensity = keyInitial * 0.35f;
            if (ambience != null)
                ambience.volume = 0.0f;
            if (ambienceAfter != null)
            {
                ambienceAfter.volume = ambienceInitial;
                if (!ambienceAfter.isPlaying)
                    ambienceAfter.Play();
            }
        }

        public IEnumerator CloseScreens()
        {
            foreach (Canvas screen in screens)
            {
                if (screen == null)
                    continue;
                if (screenOffSource != null)
                {
                    screenOffSource.transform.position = screen.transform.position;
                    screenOffSource.Play();
                }
                CanvasGroup group = screen.GetComponent<CanvasGroup>();
                float elapsed = 0.0f;
                while (elapsed < 0.4f)
                {
                    elapsed += Time.deltaTime;
                    if (group != null)
                        group.alpha = 1.0f - Mathf.Clamp01(elapsed / 0.4f);
                    yield return null;
                }
                screen.enabled = false;
                yield return new WaitForSeconds(0.3f);
            }
        }

        private IEnumerator RestoreAudio()
        {
            yield return new WaitForSeconds(2.0f);
            if (ambience != null && !timeUp)
                ambience.volume = ambienceInitial;
            activeLoop?.Resume();
        }

        private IEnumerator CrossfadeAmbience()
        {
            if (ambienceAfter != null && !ambienceAfter.isPlaying)
            {
                ambienceAfter.volume = 0.0f;
                ambienceAfter.Play();
            }
            float elapsed = 0.0f;
            while (elapsed < 1.5f)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / 1.5f);
                if (ambience != null)
                    ambience.volume = Mathf.Lerp(recognized ? ambienceInitial * 0.5f : ambienceInitial, 0.0f, t);
                if (ambienceAfter != null)
                    ambienceAfter.volume = Mathf.Lerp(0.0f, ambienceInitial, t);
                yield return null;
            }
        }

        private IEnumerator DimLights()
        {
            for (int row = lightRows.Length - 1; row >= 0; row--)
            {
                if (lightOffSources != null && row < lightOffSources.Length)
                    Play(lightOffSources[row]);
                float elapsed = 0.0f;
                while (elapsed < 0.8f)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0.0f, 1.0f, Mathf.Clamp01(elapsed / 0.8f));
                    if (lightRows[row] != null)
                        lightRows[row].SetColor("_EmissionColor", emissionInitial[row] * (1.0f - t));
                    float rowProgress = (lightRows.Length - 1 - row + t) / lightRows.Length;
                    RenderSettings.ambientLight = ambientInitial * Mathf.Lerp(1.0f, 0.35f, rowProgress);
                    if (keyLight != null)
                        keyLight.intensity = keyInitial * Mathf.Lerp(1.0f, 0.35f, rowProgress);
                    yield return null;
                }
                if (lightRows[row] != null)
                    lightRows[row].DisableKeyword("_EMISSION");
                yield return new WaitForSeconds(0.8f);
            }
            RenderSettings.ambientLight = ambientInitial * 0.35f;
            if (keyLight != null)
                keyLight.intensity = keyInitial * 0.35f;
        }

        private FridayMusicLoop CreateLoop(string name, AudioSource source)
        {
            if (source == null || source.clip == null)
                return null;
            source.playOnAwake = false;
            source.Stop();
            GameObject second = new GameObject(name + " B");
            second.transform.SetParent(source.transform.parent, false);
            AudioSource secondary = second.AddComponent<AudioSource>();
            secondary.clip = source.clip;
            secondary.spatialBlend = source.spatialBlend;
            secondary.playOnAwake = false;
            FridayMusicLoop loop = gameObject.AddComponent<FridayMusicLoop>();
            loop.Configure(source, secondary, 0.2f);
            return loop;
        }

        private static void Play(AudioSource source)
        {
            if (source != null && source.clip != null)
                source.Play();
        }
    }
}
