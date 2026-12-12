using System.Collections;
using UnityEngine;

namespace Shiguang.Ch10
{
    public sealed class Ch10MusicController : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0, 1)] private float volume = 0.14f;
        [SerializeField] private float crossfadeSeconds = 3.0f;
        private AudioSource first;
        private AudioSource second;
        private bool firstActive;
        private bool transitioning;
        private float startedAt;

        private void Start()
        {
            if (clip == null) return;
            first = CreateSource("CH10 Piano A");
            second = CreateSource("CH10 Piano B");
            first.clip = second.clip = clip;
            first.volume = volume;
            second.volume = 0;
            first.Play();
            firstActive = true;
            startedAt = Time.time;
            Debug.Log("CH10_MUSIC " + clip.name + " xfade=" + crossfadeSeconds);
        }

        private void Update()
        {
            if (clip == null || transitioning || first == null) return;
            if (Time.time - startedAt >= Mathf.Max(1.0f, clip.length - crossfadeSeconds))
                StartCoroutine(Crossfade());
        }

        private AudioSource CreateSource(string name)
        {
            GameObject item = new GameObject(name);
            item.transform.SetParent(transform, false);
            AudioSource source = item.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0;
            return source;
        }

        private IEnumerator Crossfade()
        {
            transitioning = true;
            AudioSource outgoing = firstActive ? first : second;
            AudioSource incoming = firstActive ? second : first;
            incoming.time = 0;
            incoming.volume = 0;
            incoming.Play();
            float elapsed = 0;
            while (elapsed < crossfadeSeconds)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / crossfadeSeconds);
                outgoing.volume = Mathf.Lerp(volume, 0, t);
                incoming.volume = Mathf.Lerp(0, volume, t);
                yield return null;
            }
            outgoing.Stop();
            outgoing.volume = 0;
            incoming.volume = volume;
            firstActive = !firstActive;
            startedAt = Time.time;
            transitioning = false;
        }
    }
}
