using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch02
{
    [Serializable]
    public sealed class RadioLine
    {
        public AudioClip clip;
        public string speaker;
        [TextArea] public string text;
    }

    [Serializable]
    public sealed class RadioSegment
    {
        public string id;
        public float frequency;
        public string label;
        public RadioLine[] lines;
    }

    public sealed class RadioSignalController : MonoBehaviour
    {
        [SerializeField] private RadioSegment[] segments;
        [SerializeField] private AudioSource staticSource;
        [SerializeField] private AudioSource driftSource;
        [SerializeField] private AudioSource tapeSource;
        [SerializeField] private AudioSource voiceSource;
        [SerializeField] private TMP_Text subtitle;
        [SerializeField] private Transform leftReel;
        [SerializeField] private Transform rightReel;
        [SerializeField] private Transform headCarriage;
        [SerializeField] private Transform tuningNeedle;
        [SerializeField] private Transform signalNeedle;
        [SerializeField] private float frequency = 87.0f;
        [SerializeField] private float volume = 5.0f;
        private RadioSegment playing;
        private Coroutine playback;
        private bool segmentCompletedAtCurrentFrequency;
        private bool powered;
        private bool paused;
        private Vector3 headStart;
        private Vector3 needleStart;

        public event Action<string> SegmentCompleted;
        public float SignalStrength { get; private set; }
        public float Frequency => frequency;
        public float Volume => volume;
        public bool IsPlaying => playing != null;
        public string CurrentSegmentId => playing?.id;

        private void Awake()
        {
            if (subtitle != null)
                subtitle.transform.parent.gameObject.SetActive(false);
            if (headCarriage != null) headStart = headCarriage.localPosition;
            if (tuningNeedle != null) needleStart = tuningNeedle.localPosition;
            PlayLoop(staticSource);
            PlayLoop(driftSource);
            PlayLoop(tapeSource);
        }

        public void SetPowered(bool value)
        {
            powered = value;
            if (!powered)
                StopPlayback();
        }

        public void SetPaused(bool value)
        {
            if (paused == value)
                return;
            paused = value;
            foreach (AudioSource source in new[] { staticSource, driftSource, tapeSource, voiceSource })
            {
                if (source == null)
                    continue;
                if (paused) source.Pause();
                else source.UnPause();
            }
        }

        public void SetFrequency(float next)
        {
            if (Mathf.Abs(next - frequency) > 0.01f)
            {
                frequency = next;
                segmentCompletedAtCurrentFrequency = false;
                StopPlayback();
            }
        }

        public void SetVolume(float next)
        {
            volume = Mathf.Clamp(next, 0.0f, 10.0f);
            if (volume < 3.0f)
                StopPlayback();
        }

        public void PlaySpecific(string id)
        {
            if (!powered)
                return;
            RadioSegment segment = segments.FirstOrDefault(item => item.id == id);
            if (segment == null)
                return;
            StopPlayback();
            playback = StartCoroutine(PlaySegment(segment));
        }

        private void Update()
        {
            if (paused)
                return;
            if (!powered)
            {
                if (staticSource != null) staticSource.volume = 0.0f;
                if (driftSource != null) driftSource.volume = 0.0f;
                if (tapeSource != null) tapeSource.volume = 0.0f;
                if (voiceSource != null) voiceSource.volume = 0.0f;
                UpdateMechanism(0.0f);
                return;
            }
            RadioSegment nearest = null;
            float strength = 0.0f;
            if (segments != null)
            {
                foreach (RadioSegment segment in segments)
                {
                    if (segment.frequency <= 0.0f)
                        continue;
                    float candidate = Mathf.Max(0.0f, 1.0f - Mathf.Abs(frequency - segment.frequency) / 1.5f);
                    if (candidate > strength)
                    {
                        strength = candidate;
                        nearest = segment;
                    }
                }
            }
            SignalStrength = strength;
            float level = volume / 10.0f;
            if (staticSource != null)
                staticSource.volume = Mathf.Lerp(0.42f, 0.08f, strength) * level * (playing == null ? 1.0f : 0.2f);
            if (driftSource != null)
                driftSource.volume = strength > 0.2f && strength < 0.87f ? 0.28f * level : 0.0f;
            if (tapeSource != null)
                tapeSource.volume = playing == null ? 0.0f : 0.22f * level;
            if (voiceSource != null)
                voiceSource.volume = level;
            if (playing == null && !segmentCompletedAtCurrentFrequency && strength >= 0.87f && volume >= 3.0f && nearest != null)
                playback = StartCoroutine(PlaySegment(nearest));
            UpdateMechanism(strength);
        }

        private IEnumerator PlaySegment(RadioSegment segment)
        {
            playing = segment;
            if (subtitle != null)
                subtitle.transform.parent.gameObject.SetActive(true);
            foreach (RadioLine line in segment.lines)
            {
                if (line.clip == null)
                    continue;
                if (subtitle != null)
                    subtitle.text = segment.label + "\n" + line.speaker + "  " + line.text;
                voiceSource.clip = line.clip;
                voiceSource.Play();
                yield return new WaitForSeconds(line.clip.length + 0.12f);
            }
            string id = segment.id;
            playing = null;
            playback = null;
            segmentCompletedAtCurrentFrequency = true;
            if (subtitle != null)
            {
                subtitle.text = string.Empty;
                subtitle.transform.parent.gameObject.SetActive(false);
            }
            SegmentCompleted?.Invoke(id);
        }

        private void StopPlayback()
        {
            if (playback != null)
                StopCoroutine(playback);
            playback = null;
            playing = null;
            if (voiceSource != null)
                voiceSource.Stop();
            if (subtitle != null)
            {
                subtitle.text = string.Empty;
                subtitle.transform.parent.gameObject.SetActive(false);
            }
        }

        private void UpdateMechanism(float strength)
        {
            if (playing != null)
            {
                if (leftReel != null) leftReel.Rotate(Vector3.up, 80.0f * Time.deltaTime, Space.Self);
                if (rightReel != null) rightReel.Rotate(Vector3.up, -80.0f * Time.deltaTime, Space.Self);
            }
            float normalized = Mathf.Clamp01((frequency - 87.0f) / 21.0f);
            if (headCarriage != null)
                headCarriage.localPosition = headStart + Vector3.right * (normalized * 0.06f);
            if (tuningNeedle != null)
                tuningNeedle.localPosition = needleStart + Vector3.right * ((normalized - 0.5f) * 0.28f);
            if (signalNeedle != null)
                signalNeedle.localRotation = Quaternion.Euler(0.0f, Mathf.Lerp(-55.0f, 55.0f, strength), 0.0f);
        }

        private static void PlayLoop(AudioSource source)
        {
            if (source == null || source.clip == null)
                return;
            source.loop = true;
            source.Play();
        }
    }
}
