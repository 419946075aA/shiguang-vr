using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace Shiguang.Ch04
{
    [Serializable]
    public sealed class SeventhCallTiming
    {
        public string file;
        public string speaker;
        public string text;
        public float gap_after_sec;
        public string conversation;
        public float duration_sec;
    }

    [Serializable]
    public sealed class SeventhCallTimingList
    {
        public SeventhCallTiming[] items;
    }

    [Serializable]
    public sealed class SeventhNamedClip
    {
        public string name;
        public AudioClip clip;
    }

    public sealed class SeventhAudioController : MonoBehaviour
    {
        [SerializeField] private AudioSource rainSource;
        [SerializeField] private AudioSource officeSource;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource leftSource;
        [SerializeField] private AudioSource rightSource;
        [SerializeField] private AudioSource phoneSource;
        [SerializeField] private AudioSource callBackground;
        [SerializeField] private SeventhNamedClip[] sfxClips;
        [SerializeField] private SeventhNamedClip[] musicClips;
        [SerializeField] private SeventhNamedClip[] voiceClips;
        [SerializeField] private AudioClip rainHeavy;
        [SerializeField] private AudioClip rainLight;
        [SerializeField] private AudioClip zhouHome;
        [SerializeField] private AudioClip taxiLuo;
        private SeventhCallTiming[] timings;
        private Coroutine musicRoutine;
        private Coroutine callRoutine;
        private Coroutine rainRoutine;

        public event Action<string> Subtitle;
        public event Action<string> CallEnded;

        private void Awake()
        {
            if (rainSource != null)
            {
                rainSource.loop = true;
                rainSource.Play();
            }
            TextAsset asset = Resources.Load<TextAsset>("Content/ch04_call_timings");
            if (asset != null)
            {
                try
                {
                    SeventhCallTimingList list = JsonUtility.FromJson<SeventhCallTimingList>("{\"items\":" + asset.text.Trim() + "}");
                    timings = list?.items;
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("CH04_CALL_TIMINGS_FAILED " + exception.Message);
                    timings = Array.Empty<SeventhCallTiming>();
                }
            }
        }

        public void PlaySfx(string name)
        {
            AudioClip clip = Find(sfxClips, name);
            if (clip == null) return;
            if (name.StartsWith("msg_") || name.StartsWith("phone_")) phoneSource?.PlayOneShot(clip);
            else if (name.StartsWith("preflight") || name.StartsWith("submit") || name.StartsWith("withdraw")) rightSource?.PlayOneShot(clip);
            else leftSource?.PlayOneShot(clip);
        }

        public void PlayMusic(string name)
        {
            AudioClip clip = Find(musicClips, name);
            if (clip == null || musicSource == null) return;
            if (musicRoutine != null) StopCoroutine(musicRoutine);
            musicRoutine = StartCoroutine(CrossfadeMusic(clip));
        }

        public void PlayVoice(string file)
        {
            StopCall();
            PlayVoiceClip(file);
        }

        public void PlayCall(string conversation)
        {
            if (callRoutine != null)
                StopCoroutine(callRoutine);
            callRoutine = StartCoroutine(PlayCallRoutine(conversation));
        }

        public void StopCall()
        {
            if (callRoutine != null)
                StopCoroutine(callRoutine);
            callRoutine = null;
            phoneSource?.Stop();
            callBackground?.Stop();
        }

        public void RestoreRain()
        {
            ChangeRain(rainLight, 12.0f);
        }

        public void Submit()
        {
            ChangeRain(rainLight, 3.0f);
        }

        public void EndChapter(string ending)
        {
            if (rainSource != null) rainSource.Stop();
            PlayMusic("music_ending_" + ending.ToLowerInvariant());
        }

        private IEnumerator PlayCallRoutine(string conversation)
        {
            if (timings == null)
                yield break;
            AudioClip background = conversation.StartsWith("M04-05") ? zhouHome : taxiLuo;
            if (callBackground != null && background != null)
            {
                callBackground.clip = background;
                callBackground.loop = true;
                callBackground.Play();
            }
            foreach (SeventhCallTiming timing in timings.Where(item => item.conversation == conversation))
            {
                AudioClip clip = Find(voiceClips, timing.file);
                if (clip == null) continue;
                Subtitle?.Invoke(timing.text);
                PlayVoiceClip(timing.file);
                yield return new WaitForSeconds(clip.length + timing.gap_after_sec);
            }
            callBackground?.Stop();
            callRoutine = null;
            CallEnded?.Invoke(conversation);
        }

        private void PlayVoiceClip(string file)
        {
            AudioClip clip = Find(voiceClips, file);
            if (clip == null || phoneSource == null) return;
            phoneSource.clip = clip;
            phoneSource.Play();
        }

        private IEnumerator CrossfadeMusic(AudioClip next)
        {
            float elapsed = 0.0f;
            float start = musicSource.volume;
            while (elapsed < 2.0f)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(start, 0.0f, elapsed / 2.0f);
                yield return null;
            }
            musicSource.clip = next;
            musicSource.loop = true;
            musicSource.Play();
            elapsed = 0.0f;
            while (elapsed < 2.0f)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(0.0f, 0.2f, elapsed / 2.0f);
                yield return null;
            }
            musicRoutine = null;
        }

        private void ChangeRain(AudioClip clip, float duration)
        {
            if (rainSource == null || clip == null) return;
            if (rainRoutine != null) StopCoroutine(rainRoutine);
            rainRoutine = StartCoroutine(FadeRain(clip, duration));
        }

        private IEnumerator FadeRain(AudioClip clip, float duration)
        {
            float start = rainSource.volume;
            float elapsed = 0.0f;
            while (elapsed < duration * 0.5f)
            {
                elapsed += Time.deltaTime;
                rainSource.volume = Mathf.Lerp(start, 0.0f, elapsed / (duration * 0.5f));
                yield return null;
            }
            rainSource.clip = clip;
            rainSource.loop = true;
            rainSource.Play();
            elapsed = 0.0f;
            while (elapsed < duration * 0.5f)
            {
                elapsed += Time.deltaTime;
                rainSource.volume = Mathf.Lerp(0.0f, 0.35f, elapsed / (duration * 0.5f));
                yield return null;
            }
            rainRoutine = null;
        }

        private static AudioClip Find(SeventhNamedClip[] clips, string name)
        {
            if (clips == null) return null;
            foreach (SeventhNamedClip item in clips)
            {
                if (item.name == name)
                    return item.clip;
            }
            return null;
        }
    }
}
