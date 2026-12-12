using System.Collections;
using UnityEngine;

namespace Shiguang.Ch01
{
    public sealed class EchoPhoneController : MonoBehaviour
    {
        [SerializeField] private EchoFlowController flow;
        [SerializeField] private EchoAudioDirector audioDirector;
        [SerializeField] private Transform handset;
        [SerializeField] private Transform handsetSocket;
        [SerializeField] private AudioSource ringSource;
        [SerializeField] private AudioSource callSource;
        [SerializeField] private AudioSource feedbackSource;
        [SerializeField] private AudioClip ringClip;
        [SerializeField] private AudioClip pickClip;
        [SerializeField] private AudioClip hangClip;
        [SerializeField] private AudioClip r1Clip;
        [SerializeField] private AudioClip r2Clip;
        [SerializeField] private AudioClip r3Clip;
        private int current;
        private float ringElapsed;
        private bool playing;
        private Coroutine callTimeout;

        public void CancelCalls()
        {
            StopAllCoroutines();
            callTimeout = null;
            current = 0;
            playing = false;
            ringSource?.Stop();
            callSource?.Stop();
        }

        public void RingAfterDelay(int id, float delay)
        {
            StartCoroutine(RingDelayed(id, delay));
        }

        public void Ring(int id)
        {
            if (current != 0 || flow.State.ending != "none" || flow.State.callR1 == "answered" && id == 1 || flow.State.callR2 == "answered" && id == 2 || flow.State.callR3 == "answered" && id == 3)
                return;
            current = id;
            ringElapsed = 0.0f;
            if (ringSource != null && ringClip != null)
            {
                ringSource.clip = ringClip;
                ringSource.loop = true;
                ringSource.Play();
            }
        }

        private void Update()
        {
            if (current != 0 && !playing)
            {
                ringElapsed += Time.deltaTime;
                if (handset != null && Camera.main != null && Vector3.Distance(handset.position, Camera.main.transform.position) < 0.25f)
                    Answer();
                else if (ringElapsed >= 12.0f)
                    Miss();
            }
            if (playing && handset != null && handsetSocket != null && Vector3.Distance(handset.position, handsetSocket.position) < 0.08f)
                FinishCall();
        }

        private IEnumerator RingDelayed(int id, float delay)
        {
            yield return new WaitForSeconds(delay);
            Ring(id);
        }

        private void Answer()
        {
            if (current == 0)
                return;
            int id = current;
            ringSource?.Stop();
            PlayFeedback(pickClip);
            flow.SetCallState(id, "answered");
            AudioClip clip = id == 1 ? r1Clip : id == 2 ? r2Clip : r3Clip;
            if (callSource != null && clip != null)
            {
                callSource.clip = clip;
                callSource.Play();
                playing = true;
                callTimeout = StartCoroutine(WaitForCall(clip.length));
            }
            else
            {
                FinishCall();
            }
        }

        private IEnumerator WaitForCall(float duration)
        {
            yield return new WaitForSeconds(duration);
            callTimeout = null;
            FinishCall();
        }

        private void Miss()
        {
            int id = current;
            current = 0;
            ringSource?.Stop();
            flow.SetCallState(id, "missed");
            if (id == 1 && callSource != null && r1Clip != null)
            {
                callSource.clip = r1Clip;
                callSource.Play();
            }
            if (id == 2 && audioDirector != null)
                audioDirector.PlayV1();
        }

        private void FinishCall()
        {
            if (current == 0)
                return;
            if (callTimeout != null)
            {
                StopCoroutine(callTimeout);
                callTimeout = null;
            }
            int id = current;
            current = 0;
            playing = false;
            callSource?.Stop();
            PlayFeedback(hangClip);
            if (id == 3)
                flow.UnlockCallClue();
        }

        private void PlayFeedback(AudioClip clip)
        {
            if (feedbackSource != null && clip != null)
                feedbackSource.PlayOneShot(clip);
        }
    }
}
