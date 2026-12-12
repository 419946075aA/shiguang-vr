using System.Collections;
using UnityEngine;

namespace Shiguang.Ch01
{
    public sealed class EchoAudioDirector : MonoBehaviour
    {
        [SerializeField] private EchoFlowController flow;
        [SerializeField] private AudioSource leftSource;
        [SerializeField] private AudioSource leftRearSource;
        [SerializeField] private AudioSource rearSource;
        [SerializeField] private AudioSource rearFanSource;
        [SerializeField] private AudioClip vm1;
        [SerializeField] private AudioClip vm2;
        [SerializeField] private AudioClip vm3;
        [SerializeField] private AudioClip fanHum;
        private Coroutine current;
        private AudioSource activeVoice;

        public void PlayV1() => Play(1);
        public void PlayV2() => Play(2);
        public void PlayV3() => Play(3);

        private void Play(int index)
        {
            if (flow.State.ending != "none") return;
            StopVoicemail();
            current = StartCoroutine(PlayVoicemail(index));
        }

        private void OnDisable() => StopVoicemail();

        private void StopVoicemail()
        {
            if (current == null) return;
            StopCoroutine(current);
            current = null;
            if (activeVoice != null) activeVoice.Stop();
            if (rearFanSource != null) rearFanSource.Stop();
            activeVoice = null;
        }

        private IEnumerator PlayVoicemail(int index)
        {
            if (index == 3)
            {
                rearFanSource.clip = fanHum;
                rearFanSource.loop = true;
                rearFanSource.Play();
                activeVoice = rearSource;
                rearSource.clip = vm3;
                rearSource.Play();
                yield return new WaitForSeconds(11.0f);
                rearFanSource.Stop();
            }
            else
            {
                AudioSource source = index == 1 ? leftRearSource : leftSource;
                activeVoice = source;
                AudioClip clip = index == 1 ? vm1 : vm2;
                source.clip = clip;
                source.Play();
                yield return new WaitForSeconds(clip.length);
            }
            flow.PlayVoicemail(index);
            current = null;
            activeVoice = null;
        }
    }
}
