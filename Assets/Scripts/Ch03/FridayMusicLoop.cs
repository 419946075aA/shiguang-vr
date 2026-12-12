using UnityEngine;

namespace Shiguang.Ch03
{
    public sealed class FridayMusicLoop : MonoBehaviour
    {
        private AudioSource primary;
        private AudioSource secondary;
        private AudioSource active;
        private float volume = 0.2f;
        private float targetVolume = 0.2f;
        private float fadeDuration = 1.2f;
        private bool crossfading;
        private float crossfadeElapsed;
        private bool suppressed;

        public void Configure(AudioSource first, AudioSource second, float initialVolume)
        {
            primary = first;
            secondary = second;
            active = primary;
            volume = targetVolume = initialVolume;
            foreach (AudioSource source in new[] { primary, secondary })
            {
                if (source == null)
                    continue;
                source.loop = false;
                source.playOnAwake = false;
                source.volume = 0.0f;
            }
        }

        public void Play()
        {
            if (suppressed || active == null || active.clip == null)
                return;
            if (!active.isPlaying)
            {
                active.time = 0.0f;
                active.Play();
            }
            targetVolume = volume;
        }

        public void Stop()
        {
            suppressed = true;
            targetVolume = 0.0f;
            primary?.Stop();
            secondary?.Stop();
            crossfading = false;
        }

        public void Resume()
        {
            suppressed = false;
            Play();
        }

        public void SetVolume(float value)
        {
            volume = Mathf.Clamp01(value);
            if (!suppressed)
                targetVolume = volume;
        }

        private void Update()
        {
            if (primary == null || secondary == null)
                return;
            if (suppressed)
            {
                primary.volume = 0.0f;
                secondary.volume = 0.0f;
                return;
            }
            if (active != null && active.isPlaying && active.clip != null && !crossfading)
            {
                float remaining = active.clip.length - active.time;
                if (remaining <= fadeDuration)
                {
                    AudioSource next = active == primary ? secondary : primary;
                    next.clip = active.clip;
                    next.time = 0.0f;
                    next.volume = 0.0f;
                    next.Play();
                    crossfading = true;
                    crossfadeElapsed = 0.0f;
                }
            }
            if (crossfading)
            {
                crossfadeElapsed += Time.deltaTime;
                float t = Mathf.Clamp01(crossfadeElapsed / fadeDuration);
                AudioSource next = active == primary ? secondary : primary;
                active.volume = targetVolume * (1.0f - t);
                next.volume = targetVolume * t;
                if (t >= 1.0f)
                {
                    active.Stop();
                    active = next;
                    crossfading = false;
                }
            }
            else if (active != null)
            {
                active.volume = Mathf.MoveTowards(active.volume, targetVolume, Time.deltaTime * 0.1f);
            }
            AudioSource inactive = active == primary ? secondary : primary;
            if (inactive != null && !crossfading)
                inactive.volume = 0.0f;
        }
    }
}
